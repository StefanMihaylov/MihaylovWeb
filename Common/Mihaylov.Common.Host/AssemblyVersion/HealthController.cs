using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Mihaylov.Common;

/// <summary>
/// Anonymous liveness and readiness endpoints for Kubernetes probes, backed by the built-in health checks.
/// </summary>
[AllowAnonymous]
[ApiController]
[Route("health")]
[Produces("application/json")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class HealthController(HealthCheckService healthChecks) : ControllerBase
{
    /// <summary>Liveness: the process responds. Runs no dependency checks.</summary>
    [HttpGet("live", Name = "HealthLive")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(HealthResponse))]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable, Type = typeof(HealthResponse))]
    public async Task<IActionResult> Live(CancellationToken cancellationToken)
    {
        // no checks, so a database outage never restarts the pod
        var report = await healthChecks.CheckHealthAsync(_ => false, cancellationToken);

        return ToResult(report);
    }

    /// <summary>Readiness: the checks tagged "ready" (the host's database).</summary>
    [HttpGet("ready", Name = "HealthReady")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(HealthResponse))]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable, Type = typeof(HealthResponse))]
    public async Task<IActionResult> Ready(CancellationToken cancellationToken)
    {
        var report = await healthChecks.CheckHealthAsync(
            check => check.Tags.Contains(HealthCheckExtensions.ReadyTag), cancellationToken);

        return ToResult(report);
    }

    /// <summary> Checks the health of application dependencies. </summary>
    /// <remarks>Returns a health report containing the status and details of the checks tagged for
    /// dependencies.</remarks>
    /// <param name="cancellationToken">Propagates notification that health check operations should be canceled.</param>
    /// <returns>An HTTP 200 result when dependencies are healthy, or an HTTP 503 result when one or more dependency health
    /// checks fail.</returns>
    [HttpGet("dependencies", Name = "HealthDependencies")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(HealthResponse))]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable, Type = typeof(HealthResponse))]
    public async Task<IActionResult> Dependencies(CancellationToken cancellationToken)
    {
        var report = await healthChecks.CheckHealthAsync(cancellationToken);

        return ToResult(report);
    }


    private IActionResult ToResult(HealthReport report)
    {
        var result = new HealthResponse(
                            report.Status == HealthStatus.Healthy,
                            report.Status.ToString(),
                            report.TotalDuration.TotalMilliseconds,
                            report.Entries.Select(kv =>
                                new HealthCheckResponse(kv.Key, kv.Value.Status.ToString(),
                                    kv.Value.Duration.TotalMilliseconds
                                    )));

        return result.IsHealthy ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
    }
}
