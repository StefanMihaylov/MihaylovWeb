using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Mihaylov.Common;

/// <summary>
/// Provides extension methods for mapping host health check endpoints.
/// </summary>
public static class HealthCheckExtensions
{
    /// <summary>
    /// Represents the ready health-check tag.
    /// </summary>
    public const string ReadyTag = "ready";

    /// <summary>
    /// The tag name used to identify dependency health checks.
    /// </summary>
    public const string DependenciesTag = "dependencies";

    /// <summary>
    /// Adds a check that calls the given client. Failure is Degraded by default (optional dependency).
    /// </summary>
    public static IHealthChecksBuilder AddClientCheck<TClient>(this IHealthChecksBuilder builder, string name, Func<TClient, Task<bool>> check,
        IEnumerable<string> tags = null, HealthStatus failureStatus = HealthStatus.Degraded, TimeSpan? timeout = null)
        where TClient : notnull
    {
        var waitTime = timeout ?? TimeSpan.FromSeconds(2);

        return builder.Add(new HealthCheckRegistration(name,
            sp => new ClientHealthCheck<TClient>(sp.GetRequiredService<TClient>(), check, waitTime),
            failureStatus, tags));
    }

    internal class ClientHealthCheck<TClient>(TClient client, Func<TClient, Task<bool>> check, TimeSpan timeout)
        : IHealthCheck where TClient : notnull
    {
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var isHealthy = await check(client).WaitAsync(timeout, cancellationToken).ConfigureAwait(false);

            if (isHealthy)
            {
                return HealthCheckResult.Healthy();
            }

            return new HealthCheckResult(context.Registration.FailureStatus, $"{context.Registration.Name} is not healthy.");
        }
    }
}
