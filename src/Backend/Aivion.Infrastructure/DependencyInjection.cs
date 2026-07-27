using Aivion.Abstractions.Modules;
using Aivion.Infrastructure.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace Aivion.Infrastructure;

/// <summary>
/// Registers infrastructure services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure dependencies.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The configured service collection.</returns>
    public static IServiceCollection AddAivionInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPlatformModuleCatalog, InMemoryPlatformModuleCatalog>();
        return services;
    }
}
