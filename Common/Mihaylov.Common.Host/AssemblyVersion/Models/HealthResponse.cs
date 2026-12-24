using System.Collections.Generic;

namespace Mihaylov.Common;

/// <summary>
/// Represents the overall health status and results of the health checks.
/// </summary>
/// <param name="IsHealthy">Gets a value indicating whether the service is healthy.</param>
/// <param name="Status">The overall health status.</param>
/// <param name="TotalDurationMs">The total execution duration of the health checks, in milliseconds.</param>
/// <param name="Checks">The results of the individual health checks.</param>
public record HealthResponse(bool IsHealthy, string Status, double TotalDurationMs, 
    IEnumerable<HealthCheckResponse> Checks) : IHealthResponse;

/// <summary>
/// Represents the health status and response duration of a named health check.
/// </summary>
/// <param name="Name">The name of the health check.</param>
/// <param name="Status">The health status reported by the health check.</param>
/// <param name="DurationMs">The health check duration, in milliseconds.</param>
public record HealthCheckResponse(string Name, string Status, double DurationMs);
