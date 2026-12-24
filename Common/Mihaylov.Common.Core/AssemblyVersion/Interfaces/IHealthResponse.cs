namespace Mihaylov.Common
{
    /// <summary>
    /// Represents the status and total duration of a health check.
    /// </summary>
    public interface IHealthResponse
    {
        /// <summary>
        /// Gets a value indicating whether the service is healthy.
        /// </summary>
        bool IsHealthy { get; }

        /// <summary>
        /// Gets or initializes the status.
        /// </summary>
        string Status { get; }

        /// <summary>
        /// Gets or initializes the total duration of the operation, in milliseconds.
        /// </summary>
        double TotalDurationMs { get; }
    }
}
