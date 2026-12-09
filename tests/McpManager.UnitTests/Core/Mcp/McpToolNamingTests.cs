using AwesomeAssertions;
using McpManager.Core.Mcp;
using Xunit;

namespace McpManager.UnitTests.Core.Mcp;

public class McpToolNamingTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GetExposedName_NoPrefix_ReturnsOriginalName(string prefix)
    {
        McpToolNaming.GetExposedName(prefix, "get_state").Should().Be("get_state");
    }

    [Fact]
    public void GetExposedName_WithPrefix_PrependsPrefixLiterally()
    {
        McpToolNaming.GetExposedName("ha_", "get_state").Should().Be("ha_get_state");
        McpToolNaming.GetExposedName("ha", "get_state").Should().Be("haget_state");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void NormalizePrefix_Blank_ReturnsNull(string prefix)
    {
        McpToolNaming.NormalizePrefix(prefix).Should().BeNull();
    }

    [Fact]
    public void NormalizePrefix_TrimsWhitespace()
    {
        McpToolNaming.NormalizePrefix("  ha_ ").Should().Be("ha_");
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("ha_", true)]
    [InlineData("my-server_2", true)]
    [InlineData("ha ", false)]
    [InlineData("ha.", false)]
    [InlineData("hä_", false)]
    [InlineData("ha_\n", false)]
    public void IsValidPrefix_ChecksAllowedCharacters(string prefix, bool expected)
    {
        McpToolNaming.IsValidPrefix(prefix).Should().Be(expected);
    }

    [Fact]
    public void IsValidPrefix_LongerThanMax_IsInvalid()
    {
        var tooLong = new string('a', McpToolNaming.MaxPrefixLength + 1);
        var maxLength = new string('a', McpToolNaming.MaxPrefixLength);

        McpToolNaming.IsValidPrefix(tooLong).Should().BeFalse();
        McpToolNaming.IsValidPrefix(maxLength).Should().BeTrue();
    }
}
