using Microsoft.Extensions.DependencyInjection;

namespace Aivion.Application;

/// <summary>
/// Registers application services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds application-layer dependencies.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The configured service collection.</returns>
    public static IServiceCollection AddAivionApplication(this IServiceCollection services) => services;
}
