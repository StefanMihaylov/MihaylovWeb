using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Mihaylov.Common;

/// <summary>
/// Provides extension methods for registering module health checks.
/// </summary>
/// <remarks>Module health checks report a degraded status when a module is unavailable.</remarks>
public static class ModuleHealthCheckExtensions
{
    /// <summary>
    /// Adds one health check for each module of the catalog, named after the module.
    /// A failure is Degraded. Call it after <c>RegisterModules</c>.
    /// </summary>
    public static IHealthChecksBuilder AddModuleHealthChecks(this IHealthChecksBuilder builder)
    {
        builder.Services.AddOptions<HealthCheckServiceOptions>()
            .Configure<IModuleCatalog, IServiceScopeFactory>((options, catalog, factory) =>
            {
                foreach (var module in catalog.Modules)
                {
                    options.Registrations.Add(new HealthCheckRegistration(
                        module.Name, new ModuleHealthCheck(module, factory), HealthStatus.Degraded, tags: null));
                }
            });

        return builder;
    }
}
