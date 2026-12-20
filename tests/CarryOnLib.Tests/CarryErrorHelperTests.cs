using CarryOn.Utility;
using Xunit;

namespace CarryOnLib.Tests;

public class CarryErrorHelperTests
{
    [Theory]
    [InlineData("slot-not-empty", "carryon:slot-not-empty")]
    [InlineData("toohot", "carryon:toohot")]
    public void ResolveLangKey_BareCode_GetsCarryOnPrefix(string input, string expected)
    {
        Assert.Equal(expected, CarryErrorHelper.ResolveLangKey(input));
    }

    [Theory]
    [InlineData("carryon:slot-not-empty", "carryon:slot-not-empty")]
    [InlineData("rackemup:shattered", "rackemup:shattered")]
    [InlineData("othermod:custom:error", "othermod:custom:error")]
    public void ResolveLangKey_FullKey_ReturnedVerbatim(string input, string expected)
    {
        Assert.Equal(expected, CarryErrorHelper.ResolveLangKey(input));
    }
}
