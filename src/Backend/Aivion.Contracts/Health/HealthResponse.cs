namespace Aivion.Contracts.Health;

/// <summary>
/// API health response contract.
/// </summary>
/// <param name="Status">The health status.</param>
/// <param name="Service">The service name.</param>
/// <param name="UtcTimestamp">The UTC timestamp.</param>
public sealed record HealthResponse(string Status, string Service, DateTimeOffset UtcTimestamp);
