namespace Aivion.IntegrationTests;

/// <summary>
/// Integration tests validating solution infrastructure.
/// </summary>
public sealed class FoundationTests
{
    /// <summary>
    /// Ensures the integration test project is wired into the solution.
    /// </summary>
    [Fact]
    public void ProjectShouldLoadSuccessfully()
    {
        Assert.True(true);
    }
}
