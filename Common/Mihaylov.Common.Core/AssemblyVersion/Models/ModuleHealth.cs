namespace Mihaylov.Common
{
    /// <summary>
    /// Represents the health status of an application module.
    /// </summary>
    public class ModuleHealth : IHealthResponse
    {
        /// <summary>
        /// Initializes a new instance with health status and duration information.
        /// </summary>
        /// <param name="name">The name of the module.</param>
        /// <param name="isHealthy">Whether the module is healthy.</param>
        /// <param name="status">The module health status.</param>
        /// <param name="totalDurationMs">The total duration in milliseconds.</param>
        public ModuleHealth(string name, bool isHealthy, string status, double totalDurationMs)
        {
            Name = name; IsHealthy = isHealthy; Status = status; TotalDurationMs = totalDurationMs;
        }

        /// <summary>
        /// Gets the name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets a value indicating whether the module is healthy.
        /// </summary>
        public bool IsHealthy { get; }
        
        /// <summary>
        /// Gets the health status.
        /// </summary>
        public string Status { get; }
        
        /// <summary>
        /// Gets the total duration in milliseconds.
        /// </summary>
        public double TotalDurationMs { get; }

        /// <summary>
        /// Creates module health information from a health response.
        /// </summary>
        /// <param name="name">The name of the module.</param>
        /// <param name="r">The health response to use.</param>
        /// <returns>A module health instance containing the module name and health status.</returns>
        public static ModuleHealth From(string name, IHealthResponse r) => new ModuleHealth(name, r.IsHealthy, r.Status, r.TotalDurationMs);

        /// <summary>
        /// Creates a healthy module health instance.
        /// </summary>
        /// <param name="name">The name of the module.</param>
        /// <returns>A module health instance indicating the module is healthy.</returns>
        public static ModuleHealth Healthy(string name) => new ModuleHealth(name, true, "Healthy", 0);
        
        /// <summary>
        /// Creates an unreachable module health instance.
        /// </summary>
        /// <param name="name">The name of the module.</param>
        /// <returns>A module health instance indicating the module is unreachable.</returns>
        public static ModuleHealth Unreachable(string name) => new ModuleHealth(name, false, "Unreachable", 0);
    }
}
