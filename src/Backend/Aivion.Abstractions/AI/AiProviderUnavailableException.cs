namespace Aivion.Abstractions.AI;

/// <summary>
/// Represents a temporary inability to obtain a response from the configured AI provider.
/// </summary>
public sealed class AiProviderUnavailableException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AiProviderUnavailableException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The underlying exception, if one exists.</param>
    public AiProviderUnavailableException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
