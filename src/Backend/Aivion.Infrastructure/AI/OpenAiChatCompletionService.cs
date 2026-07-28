using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Aivion.Abstractions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Aivion.Infrastructure.AI;

/// <summary>
/// Calls the OpenAI Responses API to generate text completions.
/// </summary>
public sealed class OpenAiChatCompletionService : IChatCompletionService
{
    private readonly HttpClient httpClient;
    private readonly ILogger<OpenAiChatCompletionService> logger;
    private readonly OpenAiOptions options;

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenAiChatCompletionService"/> class.
    /// </summary>
    /// <param name="httpClient">The configured HTTP client.</param>
    /// <param name="options">The OpenAI configuration.</param>
    /// <param name="logger">The logger.</param>
    public OpenAiChatCompletionService(HttpClient httpClient, IOptions<OpenAiOptions> options, ILogger<OpenAiChatCompletionService> logger)
    {
        this.httpClient = httpClient;
        this.options = options.Value;
        this.logger = logger;
    }

    /// <inheritdoc/>
    public async Task<ChatCompletion> CompleteAsync(ChatCompletionRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(this.options.ApiKey))
        {
            throw new AiProviderUnavailableException("The OpenAI API key has not been configured.");
        }

        using var message = new HttpRequestMessage(HttpMethod.Post, "responses")
        {
            Content = JsonContent.Create(new
            {
                model = this.options.Model,
                instructions = request.Instructions,
                input = new[] { new { role = "user", content = request.Message } },
            }),
        };
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", this.options.ApiKey);

        try
        {
            using var response = await this.httpClient.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                this.logger.LogWarning("OpenAI returned HTTP {StatusCode}.", (int)response.StatusCode);
                throw new AiProviderUnavailableException(response.StatusCode == HttpStatusCode.TooManyRequests ? "The AI provider is rate limiting requests." : "The AI provider could not complete the request.");
            }

            await using var content = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using var document = await JsonDocument.ParseAsync(content, cancellationToken: cancellationToken).ConfigureAwait(false);
            var text = ExtractOutputText(document.RootElement);
            var responseId = document.RootElement.GetProperty("id").GetString();
            var model = document.RootElement.GetProperty("model").GetString();
            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(responseId) || string.IsNullOrWhiteSpace(model))
            {
                throw new AiProviderUnavailableException("The AI provider returned an incomplete response.");
            }

            return new ChatCompletion(responseId, model, text);
        }
        catch (HttpRequestException exception)
        {
            this.logger.LogWarning(exception, "OpenAI could not be reached.");
            throw new AiProviderUnavailableException("The AI provider could not be reached.", exception);
        }
        catch (JsonException exception)
        {
            this.logger.LogWarning(exception, "OpenAI returned an invalid response payload.");
            throw new AiProviderUnavailableException("The AI provider returned an invalid response.", exception);
        }
    }

    private static string? ExtractOutputText(JsonElement root)
    {
        if (!root.TryGetProperty("output", out var output) || output.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        var text = new StringBuilder();
        foreach (var item in output.EnumerateArray())
        {
            if (!item.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (var part in content.EnumerateArray())
            {
                if (part.TryGetProperty("type", out var type) && type.GetString() == "output_text" && part.TryGetProperty("text", out var outputText))
                {
                    text.Append(outputText.GetString());
                }
            }
        }

        return text.ToString();
    }
}
