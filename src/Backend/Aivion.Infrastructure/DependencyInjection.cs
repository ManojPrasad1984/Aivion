using Aivion.Abstractions.AI;
using Aivion.Abstractions.Modules;
using Microsoft.Extensions.Configuration;
using Aivion.Infrastructure.AI;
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
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The configured service collection.</returns>
    public static IServiceCollection AddAivionInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<OpenAiOptions>().Bind(configuration.GetSection(OpenAiOptions.SectionName));
        services.AddHttpClient<IChatCompletionService, OpenAiChatCompletionService>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<OpenAiOptions>>().Value;
            client.BaseAddress = options.BaseAddress;
            client.Timeout = TimeSpan.FromSeconds(90);
        });
        services.AddSingleton<IPlatformModuleCatalog, InMemoryPlatformModuleCatalog>();
        return services;
    }
}
