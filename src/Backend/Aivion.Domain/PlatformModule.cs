namespace Aivion.Domain;

/// <summary>
/// Represents an enterprise platform capability surfaced by Aivion.
/// </summary>
/// <param name="Name">The stable module name.</param>
/// <param name="Description">The module description.</param>
public sealed record PlatformModule(string Name, string Description);
