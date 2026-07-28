namespace Aivion.Infrastructure.AI;

/// <summary>
/// Configuration for the OpenAI Responses API integration.
/// </summary>
public sealed class OpenAiOptions
{
    /// <summary>
    /// Gets the configuration section name.
    /// </summary>
    public const string SectionName = "OpenAI";

    /// <summary>
    /// Gets or sets the OpenAI API key. Configure this through user secrets or the <c>OpenAI__ApiKey</c> environment variable.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the model used for text responses.
    /// </summary>
    public string Model { get; set; } = "gpt-5.4-nano";

    /// <summary>
    /// Gets or sets the base endpoint for the OpenAI API.
    /// </summary>
    public Uri BaseAddress { get; set; } = new("https://api.openai.com/v1/");
}
