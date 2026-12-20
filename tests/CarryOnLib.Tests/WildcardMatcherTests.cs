using System.Collections.Generic;
using CarryOn.Utility;
using Xunit;

namespace CarryOnLib.Tests;

public class WildcardMatcherTests
{
    [Theory]
    [InlineData("abc", "^abc$")]
    [InlineData("a*c", "^a.*c$")]
    [InlineData("a.b", "^a\\.b$")]
    [InlineData("file(name)*.json", "^file\\(name\\).*\\.json$")]
    public void WildcardToRegex_ConvertsPattern(string pattern, string expected)
    {
        var result = WildcardMatcher.WildcardToRegex(pattern);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void TryGetValueTrimmedIgnoreCase_ReturnsFalse_ForNullOrWhitespace()
    {
        var map = new Dictionary<string, int> { ["a"] = 1 };

        Assert.False(WildcardMatcher.TryGetValueTrimmedIgnoreCase<int>(null!, "a", out _));
        Assert.False(WildcardMatcher.TryGetValueTrimmedIgnoreCase(map, null!, out _));
        Assert.False(WildcardMatcher.TryGetValueTrimmedIgnoreCase(map, "", out _));
        Assert.False(WildcardMatcher.TryGetValueTrimmedIgnoreCase(map, "   ", out _));
    }

    [Fact]
    public void TryGetValueTrimmedIgnoreCase_FindsExactThenTrimmedCaseInsensitive()
    {
        var map = new Dictionary<string, string>
        {
            ["Exact"] = "exact",
            ["  spaced  "] = "spaced"
        };

        Assert.True(WildcardMatcher.TryGetValueTrimmedIgnoreCase(map, "Exact", out var exact));
        Assert.Equal("exact", exact);

        Assert.True(WildcardMatcher.TryGetValueTrimmedIgnoreCase(map, "exact", out var ci));
        Assert.Equal("exact", ci);

        Assert.True(WildcardMatcher.TryGetValueTrimmedIgnoreCase(map, " spaced ", out var spaced));
        Assert.Equal("spaced", spaced);

        Assert.False(WildcardMatcher.TryGetValueTrimmedIgnoreCase(map, "missing", out var missing));
        Assert.Null(missing);
    }

    [Fact]
    public void TryGetTrailingWildcardValue_ReturnsFalse_ForInvalidInputsOrNoMatch()
    {
        var map = new Dictionary<string, int> { ["foo*"] = 1 };

        Assert.False(WildcardMatcher.TryGetTrailingWildcardValue<int>(null!, "foo", out _));
        Assert.False(WildcardMatcher.TryGetTrailingWildcardValue(map, null!, out _));
        Assert.False(WildcardMatcher.TryGetTrailingWildcardValue(map, "", out _));
        Assert.False(WildcardMatcher.TryGetTrailingWildcardValue(map, "bar", out _));
        Assert.False(WildcardMatcher.TryGetTrailingWildcardValue(new Dictionary<string, int> { ["*"] = 1, [""] = 2 }, "x", out _));
    }

    [Fact]
    public void TryGetTrailingWildcardValue_UsesLongestMatchingPrefix_CaseInsensitive()
    {
        var map = new Dictionary<string, string>
        {
            ["carryon:*"] = "short",
            ["carryon:Chest*"] = "long",
            ["other*"] = "other"
        };

        Assert.True(WildcardMatcher.TryGetTrailingWildcardValue(map, "carryon:chest-trunk", out var value));
        Assert.Equal("long", value);

        Assert.True(WildcardMatcher.TryGetTrailingWildcardValue(map, "carryon:crate", out var shortValue));
        Assert.Equal("short", shortValue);
    }

    [Fact]
    public void TryGetTrailingWildcardValue_RespectsCanUseValueFilter()
    {
        var map = new Dictionary<string, int>
        {
            ["abc*"] = 1,
            ["ab*"] = 2
        };

        Assert.True(WildcardMatcher.TryGetTrailingWildcardValue(map, "abcd", out var value, v => v > 1));
        Assert.Equal(2, value);

        Assert.False(WildcardMatcher.TryGetTrailingWildcardValue(map, "abcd", out _, v => v > 10));
    }
}
