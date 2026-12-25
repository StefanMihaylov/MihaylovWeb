using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyModel;
using Mihaylov.Common;

namespace Mihaylov.UI.Mvc.Home.Services;

/// <summary>Adds the dependencies of local NuGet packages that are loaded in this app.</summary>
internal static class LocalPackageExpander
{
    public static DependencyNode Expand(DependencyNode node)
    {
        return Expand(node, new HashSet<string>());
    }

    private static DependencyNode Expand(DependencyNode node, HashSet<string> path)
    {
        if (node == null)
        {
            return null;
        }

        var source = node;
        if (node.Kind == DependencyKind.Package && node.IsLocal)
        {
            source = Scan(node.Name) ?? ReadFromDepsJson(node) ?? node;
        }

        var key = $"{node.Kind}:{node.Name}";
        if (!path.Add(key))
        {
            return node;   // cycle guard
        }

        var updatedChildren = source.Dependencies?.Select(c => Expand(c, path)).ToList() ?? [];

        // always a copy: the scanner's trees are cached and shared
        var result = new DependencyNode(node.Name, node.Version, source.Framework, node.Kind, updatedChildren);

        path.Remove(key);
        return result;
    }

    private static DependencyNode Scan(string assemblyName)
    {
        try
        {
            var assembly = Assembly.Load(new AssemblyName(assemblyName));
            var result = DependencyScanner.Scan(assembly);
            return result;
        }
        catch
        {
            return null;   // not loaded here: keep the node as it is
        }
    }

    /// <summary>For packages built without dependency metadata, such as Mihaylov.Common.*.</summary>
    private static DependencyNode ReadFromDepsJson(DependencyNode node)
    {
        var library = DependencyContext.Default?.RuntimeLibraries
            .FirstOrDefault(l => string.Equals(l.Name, node.Name, StringComparison.OrdinalIgnoreCase));

        if (library == null)
        {
            return null;
        }

        var children = library.Dependencies
            .Select(d => new DependencyNode(d.Name, d.Version, null, DependencyKind.Package, []))
            .ToList();

        return new DependencyNode(node.Name, node.Version, null, node.Kind, children);
    }
}
