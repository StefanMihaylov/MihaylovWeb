using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Mihaylov.Common;
using Mihaylov.UI.Mvc.Home.Models.Home;

namespace Mihaylov.UI.Mvc.Home.Services;

public interface IModuleDependencyService
{
    Task<IEnumerable<ModuleDependenciesModel>> GetAsync();

    Task<IEnumerable<ApiVersionCheck>> GetApiVersionChecks();
}

public class ModuleDependencyService(IModuleCatalog catalog, IServiceScopeFactory factory, IMemoryCache cache)
    : IModuleDependencyService
{
    private const string CACHE_KEY = "Home_ModuleDependencies";

    public async Task<IEnumerable<ModuleDependenciesModel>> GetAsync()
    {
        if (cache.TryGetValue(CACHE_KEY, out IReadOnlyList<ModuleDependenciesModel> result))
        {
            return result;
        }

        var tasks = catalog.Modules.Select(async module =>
        {
            var component = await module.GetDependenciesAsync(factory).ConfigureAwait(false);
            var ui = LocalPackageExpander.Expand(component.UiDependencies);

            return new ModuleDependenciesModel(module.Name, new ComponentDependencies(component.ServerDependencies, ui));
        });

        result = await Task.WhenAll(tasks).ConfigureAwait(false);

        var dependencies = await catalog.GetModuleDependenciesAsync(factory).ConfigureAwait(false);

        // an API that did not answer has the "<not loaded>" fallback node: retry soon
        var hasFailures = result.Any(m => m.Server?.Version == "<not loaded>");
        cache.Set(CACHE_KEY, result, hasFailures ? TimeSpan.FromSeconds(30) : TimeSpan.FromMinutes(10));

        return result;
    }

    public async Task<IEnumerable<ApiVersionCheck>> GetApiVersionChecks()
    {
        var versions = await catalog.GetModuleVersionsAsync(factory).ConfigureAwait(false);
        var serverVersions = versions.Select(v => v.ServerModuleInfo)
                                     .Where(i => !string.IsNullOrEmpty(i.Version))
                                     .GroupBy(i => i.ModuleName)
                                     .ToDictionary(g => g.Key, g => g.First().Version);

        var modules = await GetAsync().ConfigureAwait(false);

        var result = modules
            .SelectMany(m => Flatten(m.Server).Concat(Flatten(m.Ui))
                .Where(n => n.Kind == DependencyKind.Swagger)
                .Select(n => new ApiVersionCheck(m.ModuleName, n.Name, n.Version, serverVersions.GetValueOrDefault(n.Name))))
            .Distinct()
            .ToList();

        return result;
    }

    private static IEnumerable<DependencyNode> Flatten(DependencyNode node)
    {
        if (node == null)
        {
            yield break;
        }

        yield return node;

        foreach (var child in node.Dependencies ?? Enumerable.Empty<DependencyNode>())
        {
            foreach (var item in Flatten(child))
            {
                yield return item;
            }
        }
    }
}
