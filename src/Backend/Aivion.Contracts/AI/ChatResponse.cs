namespace Aivion.Contracts.AI;

/// <summary>
/// A generated AI response.
/// </summary>
/// <param name="ResponseId">The provider response identifier.</param>
/// <param name="Model">The model that generated the response.</param>
/// <param name="Message">The generated message.</param>
public sealed record ChatResponse(string ResponseId, string Model, string Message);
