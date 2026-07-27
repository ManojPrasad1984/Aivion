using Aivion.Abstractions.Modules;
using Aivion.Domain;

namespace Aivion.Infrastructure.Modules;

/// <summary>
/// Provides the initial immutable platform module catalog.
/// </summary>
public sealed class InMemoryPlatformModuleCatalog : IPlatformModuleCatalog
{
    private static readonly IReadOnlyCollection<PlatformModule> Modules =
    [
        new("Agents", "Enterprise AI agent orchestration foundation."),
        new("RAG", "Retrieval augmented generation platform services."),
        new("Workflows", "Auditable enterprise workflow automation."),
        new("Dashboards", "Operational insights and executive reporting."),
    ];

    /// <inheritdoc />
    public Task<IReadOnlyCollection<PlatformModule>> GetModulesAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Modules);
    }
}
