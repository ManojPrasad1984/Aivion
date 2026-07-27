using Aivion.Domain;

namespace Aivion.UnitTests;

/// <summary>
/// Unit tests for platform modules.
/// </summary>
public sealed class PlatformModuleTests
{
    /// <summary>
    /// Ensures module construction preserves values.
    /// </summary>
    [Fact]
    public void ConstructorShouldPreserveValues()
    {
        var module = new PlatformModule("Agents", "Agent orchestration");
        Assert.Equal("Agents", module.Name);
        Assert.Equal("Agent orchestration", module.Description);
    }
}
