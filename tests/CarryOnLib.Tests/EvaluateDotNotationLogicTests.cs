using CarryOn.Utility;
using CarryOnLib.Tests.Fakes;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Xunit;

namespace CarryOnLib.Tests;

public class EvaluateDotNotationLogicTests
{
    private static (ITreeAttribute Config, TestLogger Logger, ICoreAPI Api) Create()
    {
        var config = new TreeAttribute();
        var logger = new TestLogger();
        var api = ApiDispatchProxy.Create(logger);
        return (config, logger, api);
    }

    private static void SetBool(ITreeAttribute root, string dottedPath, bool value)
    {
        var parts = dottedPath.Split('.');
        ITreeAttribute current = root;
        for (int i = 0; i < parts.Length - 1; i++)
        {
            var key = parts[i];
            if (current[key] is not ITreeAttribute child)
            {
                child = new TreeAttribute();
                current[key] = child;
            }
            current = (ITreeAttribute)child;
        }

        current[parts[^1]] = new BoolAttribute(value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void EmptyOrWhitespace_ReturnsTrue_NoWarnings(string? expression)
    {
        var (config, logger, api) = Create();

        var result = config.EvaluateDotNotationLogic(api, expression!);

        Assert.True(result);
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public void SingleKey_True_ReturnsTrue()
    {
        var (config, logger, api) = Create();
        SetBool(config, "carryon.Carryables.Chest", true);

        var result = config.EvaluateDotNotationLogic(api, "carryon.Carryables.Chest");

        Assert.True(result);
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public void SingleKey_False_ReturnsFalse()
    {
        var (config, logger, api) = Create();
        SetBool(config, "carryon.Carryables.Chest", false);

        var result = config.EvaluateDotNotationLogic(api, "carryon.Carryables.Chest");

        Assert.False(result);
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public void SingleKey_Missing_ReturnsTrue_WithWarning()
    {
        var (config, logger, api) = Create();

        var result = config.EvaluateDotNotationLogic(api, "carryon.Missing.Key");

        Assert.True(result);
        Assert.Single(logger.Warnings);
        Assert.Contains("carryon.Missing.Key", logger.Warnings[0]);
    }

    [Fact]
    public void SingleKey_NonBool_ReturnsTrue_WithWarning()
    {
        var (config, logger, api) = Create();
        config["notBool"] = new StringAttribute("x");

        var result = config.EvaluateDotNotationLogic(api, "notBool");

        Assert.True(result);
        Assert.Single(logger.Warnings);
    }

    [Theory]
    [InlineData("a&b", true, true, true)]
    [InlineData("a&b", true, false, false)]
    [InlineData("a&b", false, true, false)]
    [InlineData("a&b", false, false, false)]
    public void And_EvaluatesCorrectly(string expression, bool a, bool b, bool expected)
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", a);
        SetBool(config, "b", b);

        var result = config.EvaluateDotNotationLogic(api, expression);

        Assert.Equal(expected, result);
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public void And_MultiTerm_AndWhitespace()
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", true);
        SetBool(config, "b", true);
        SetBool(config, "c", false);

        Assert.True(config.EvaluateDotNotationLogic(api, " a & b "));
        Assert.False(config.EvaluateDotNotationLogic(api, "a&b&c"));
        Assert.Empty(logger.Warnings);
    }

    [Theory]
    [InlineData("a|b", false, true, true)]
    [InlineData("a|b", false, false, false)]
    [InlineData("a|b", true, false, true)]
    [InlineData("a|b", true, true, true)]
    public void Or_EvaluatesCorrectly(string expression, bool a, bool b, bool expected)
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", a);
        SetBool(config, "b", b);

        var result = config.EvaluateDotNotationLogic(api, expression);

        Assert.Equal(expected, result);
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public void MixedPrecedence_AndBindsTighterThanOr()
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", false);
        SetBool(config, "b", true);
        SetBool(config, "c", true);
        SetBool(config, "d", false);

        Assert.True(config.EvaluateDotNotationLogic(api, "a|b&c"));   // false | (true&true)
        Assert.True(config.EvaluateDotNotationLogic(api, "b&d|c"));   // (true&false) | true
        Assert.False(config.EvaluateDotNotationLogic(api, "a&b|d&c")); // (false&true) | (false&true)
        Assert.True(config.EvaluateDotNotationLogic(api, "b&c|a&d"));  // (true&true) | (false&false)
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public void MissingKey_InAnd_TreatedAsTrue_WithWarning()
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", true);

        var result = config.EvaluateDotNotationLogic(api, "a&missing");

        Assert.True(result);
        Assert.Single(logger.Warnings);
        Assert.Contains("missing", logger.Warnings[0]);
    }

    // Red-first: malformed/repeated operators should be accepted as equivalent operators
    // (or empty segments ignored) without warnings. These currently fail on implementation.

    [Theory]
    [InlineData("a&&b", true, true, true)]
    [InlineData("a&&b", true, false, false)]
    [InlineData("a&&b", false, true, false)]
    [InlineData("a&&b", false, false, false)]
    public void DoubleAmpersand_EvaluatesAsAnd_NoWarnings(string expression, bool a, bool b, bool expected)
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", a);
        SetBool(config, "b", b);

        var result = config.EvaluateDotNotationLogic(api, expression);

        Assert.Equal(expected, result);
        Assert.Empty(logger.Warnings);
    }

    [Theory]
    [InlineData("a||b", false, true, true)]
    [InlineData("a||b", false, false, false)]
    [InlineData("a||b", true, false, true)]
    [InlineData("a||b", true, true, true)]
    public void DoublePipe_EvaluatesAsOr_NoWarnings(string expression, bool a, bool b, bool expected)
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", a);
        SetBool(config, "b", b);

        var result = config.EvaluateDotNotationLogic(api, expression);

        Assert.Equal(expected, result);
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public void MixedMalformedOperators_EvaluatesCorrectly_NoWarnings()
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", true);
        SetBool(config, "b", false);
        SetBool(config, "c", true);

        var result = config.EvaluateDotNotationLogic(api, "a&&b||c"); // (true&&false)||true

        Assert.True(result);
        Assert.Empty(logger.Warnings);
    }

    [Fact]
    public void LeadingOrTrailingOperators_Ignored_NoWarnings()
    {
        var (config, logger, api) = Create();
        SetBool(config, "a", true);

        Assert.True(config.EvaluateDotNotationLogic(api, "&&a"));
        Assert.True(config.EvaluateDotNotationLogic(api, "a&&"));
        Assert.True(config.EvaluateDotNotationLogic(api, "a&&&b".Replace("b", "a")));
        Assert.Empty(logger.Warnings);
    }
}
