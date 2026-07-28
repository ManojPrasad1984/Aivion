namespace Aivion.Abstractions.AI;

/// <summary>
/// Produces a text response from a configured artificial intelligence provider.
/// </summary>
public interface IChatCompletionService
{
    /// <summary>
    /// Completes a chat request.
    /// </summary>
    /// <param name="request">The validated chat request.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The provider response.</returns>
    Task<ChatCompletion> CompleteAsync(ChatCompletionRequest request, CancellationToken cancellationToken);
}
