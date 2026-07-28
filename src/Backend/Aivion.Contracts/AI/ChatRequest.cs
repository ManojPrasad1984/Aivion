using System.ComponentModel.DataAnnotations;

namespace Aivion.Contracts.AI;

/// <summary>
/// A request to generate an AI response.
/// </summary>
public sealed class ChatRequest
{
    /// <summary>
    /// Gets or sets the user message.
    /// </summary>
    [Required]
    [StringLength(32_000, MinimumLength = 1)]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets optional system instructions for this request.
    /// </summary>
    [StringLength(8_000)]
    public string? Instructions { get; set; }
}
