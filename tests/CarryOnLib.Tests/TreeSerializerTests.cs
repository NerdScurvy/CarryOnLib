using CarryOn.API.Common.Models;
using CarryOn.Utility;
using Vintagestory.API.Datastructures;
using Xunit;

namespace CarryOnLib.Tests;

public class TreeSerializerTests
{
    private enum TestMode
    {
        Alpha,
        Beta,
        Gamma
    }

    private class TestConfig
    {
        [TreeValue("boolKey")] public bool BoolValue { get; set; }
        [TreeValue("intKey")] public int IntValue { get; set; }
        [TreeValue("floatKey")] public float FloatValue { get; set; }
        [TreeValue("stringKey")] public string? StringValue { get; set; }
        [TreeValue("arrayKey")] public string[]? ArrayValue { get; set; }
        [TreeValue("optFloatKey")] public float? OptFloatValue { get; set; }
        [TreeValue("optIntKey")] public int? OptIntValue { get; set; }
        [TreeValue("enumKey")] public TestMode EnumValue { get; set; }

        public string? Ignored { get; set; } = "keep";
    }

    [Fact]
    public void ToTreeAndFromTree_RoundTripsSupportedTypes()
    {
        var original = new TestConfig
        {
            BoolValue = true,
            IntValue = 42,
            FloatValue = 1.5f,
            StringValue = "hello",
            ArrayValue = ["a", "b"],
            OptFloatValue = 2.25f,
            OptIntValue = 7,
            EnumValue = TestMode.Beta
        };

        var tree = (ITreeAttribute)TreeSerializer.ToTree(original);
        var loaded = new TestConfig();
        TreeSerializer.FromTree(tree, loaded);

        Assert.True(loaded.BoolValue);
        Assert.Equal(42, loaded.IntValue);
        Assert.Equal(1.5f, loaded.FloatValue, 3);
        Assert.Equal("hello", loaded.StringValue);
        Assert.Equal(new[] { "a", "b" }, loaded.ArrayValue);
        Assert.Equal(2.25f, loaded.OptFloatValue);
        Assert.Equal(7, loaded.OptIntValue);
        Assert.Equal(TestMode.Beta, loaded.EnumValue);
        Assert.Equal("keep", loaded.Ignored);
    }

    [Fact]
    public void ToTree_OmitsNullOptionalValues_AndFromTree_RespectsMissing()
    {
        var original = new TestConfig
        {
            BoolValue = false,
            IntValue = 1,
            FloatValue = 0f,
            StringValue = null,
            ArrayValue = null,
            OptFloatValue = null,
            OptIntValue = null,
            EnumValue = TestMode.Alpha
        };

        var tree = (ITreeAttribute)TreeSerializer.ToTree(original);

        Assert.False(tree.HasAttribute("optFloatKey"));
        Assert.False(tree.HasAttribute("optIntKey"));

        var loaded = new TestConfig
        {
            OptFloatValue = 9f,
            OptIntValue = 9,
            StringValue = "existing",
            ArrayValue = ["z"]
        };
        TreeSerializer.FromTree(tree, loaded);

        Assert.Equal(9f, loaded.OptFloatValue); // missing -> unchanged
        Assert.Equal(9, loaded.OptIntValue);
        // string/array read paths set values even when absent (GetString -> null, ReadStringArray -> [])
        Assert.Null(loaded.StringValue);
        Assert.Empty(loaded.ArrayValue!);
    }

    [Fact]
    public void FromTree_NullTree_IsNoOp()
    {
        var config = new TestConfig { IntValue = 5, StringValue = "x", ArrayValue = ["a"] };

        TreeSerializer.FromTree(null, config);

        Assert.Equal(5, config.IntValue);
        Assert.Equal("x", config.StringValue);
        Assert.Equal(new[] { "a" }, config.ArrayValue);
    }

    [Fact]
    public void FromTree_Enum_ParsesCaseInsensitive_AndIgnoresInvalid()
    {
        var tree = new TreeAttribute();
        tree.SetString("enumKey", "gamma");
        var config = new TestConfig { EnumValue = TestMode.Alpha };
        TreeSerializer.FromTree(tree, config);
        Assert.Equal(TestMode.Gamma, config.EnumValue);

        tree.SetString("enumKey", "not-a-value");
        var config2 = new TestConfig { EnumValue = TestMode.Beta };
        TreeSerializer.FromTree(tree, config2);
        Assert.Equal(TestMode.Beta, config2.EnumValue);

        tree.SetString("enumKey", "");
        var config3 = new TestConfig { EnumValue = TestMode.Beta };
        TreeSerializer.FromTree(tree, config3);
        Assert.Equal(TestMode.Beta, config3.EnumValue);
    }

    [Fact]
    public void ReadStringArray_FallbacksToEmpty_WhenMissing()
    {
        var tree = new TreeAttribute();
        var config = new TestConfig { ArrayValue = ["keep"] };

        TreeSerializer.FromTree(tree, config);

        Assert.NotNull(config.ArrayValue);
        Assert.Empty(config.ArrayValue!);
    }
}
