namespace Aivion.Abstractions.AI;

/// <summary>
/// A normalized request for a text completion.
/// </summary>
/// <param name="Message">The user message.</param>
/// <param name="Instructions">Optional system instructions for this completion.</param>
public sealed record ChatCompletionRequest(string Message, string? Instructions);
