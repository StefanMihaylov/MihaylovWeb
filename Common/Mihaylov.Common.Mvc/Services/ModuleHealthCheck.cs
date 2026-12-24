using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Mihaylov.Common;

/// <summary>
/// Reports the health of one UI module, read through its API client.
/// </summary>
/// <param name="module">The UI module for which to report health.</param>
/// <param name="factory">The service scope factory used to inspect the module.</param>
public class ModuleHealthCheck(IUiModule module, IServiceScopeFactory factory) : IHealthCheck
{
    /// <summary>
    /// Checks the health of the specified module.
    /// </summary>
    /// <param name="context">The context for the health check.</param>
    /// <param name="cancellationToken">The token that cancels the health check.</param>
    /// <returns>A healthy result when the module is healthy; otherwise, a failed result containing the name and status of the
    /// unhealthy module.</returns>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var health = await module.GetHealthAsync(factory).ConfigureAwait(false);
        if (health.IsHealthy)
        {
            return HealthCheckResult.Healthy();
        }

        return new HealthCheckResult(context.Registration.FailureStatus, health.Status);
    }
}
