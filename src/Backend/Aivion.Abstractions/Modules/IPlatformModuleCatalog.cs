using Aivion.Domain;

namespace Aivion.Abstractions.Modules;

/// <summary>
/// Provides the platform module catalog.
/// </summary>
public interface IPlatformModuleCatalog
{
    /// <summary>
    /// Gets all configured platform modules.
    /// </summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The available platform modules.</returns>
    Task<IReadOnlyCollection<PlatformModule>> GetModulesAsync(CancellationToken cancellationToken);
}
