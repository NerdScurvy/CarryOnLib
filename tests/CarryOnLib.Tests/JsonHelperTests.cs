using System.Collections.Generic;
using CarryOn.Utility;
using Newtonsoft.Json.Linq;
using Vintagestory.API.Datastructures;
using Xunit;

namespace CarryOnLib.Tests;

public class JsonHelperTests
{
    private static JsonObject J(string json) => JsonObject.FromJson(json);

    [Fact]
    public void TryGetBool_ReadsExistingKey()
    {
        var json = J("{\"a\":true,\"b\":false}");

        Assert.True(JsonHelper.TryGetBool(json, "a", out var a));
        Assert.True(a);
        Assert.True(JsonHelper.TryGetBool(json, "b", out var b));
        Assert.False(b);
        Assert.False(JsonHelper.TryGetBool(json, "missing", out var m));
        Assert.False(m);
    }

    [Fact]
    public void TryGetString_ReadsExistingNonNullString()
    {
        var json = J("{\"a\":\"hello\",\"n\":null}");

        Assert.True(JsonHelper.TryGetString(json, "a", out var a));
        Assert.Equal("hello", a);
        Assert.False(JsonHelper.TryGetString(json, "missing", out var missing));
        Assert.Null(missing);

        // null JSON value -> AsString() behavior may yield null
        var hasNull = JsonHelper.TryGetString(json, "n", out var n);
        Assert.False(hasNull);
        Assert.Null(n);
    }

    [Fact]
    public void TryGetInt_ReadsExistingKey()
    {
        var json = J("{\"a\":5}");

        Assert.True(JsonHelper.TryGetInt(json, "a", out var a));
        Assert.Equal(5, a);
        Assert.False(JsonHelper.TryGetInt(json, "missing", out var m));
        Assert.Equal(0, m);
    }

    [Fact]
    public void TryGetFloat_ReadsValidFloat_AndHandlesMissingOrNaN()
    {
        var json = J("{\"a\":1.5,\"i\":2}");

        Assert.True(JsonHelper.TryGetFloat(json, "a", out var a));
        Assert.Equal(1.5f, a, 3);
        Assert.True(JsonHelper.TryGetFloat(json, "i", out var i));
        Assert.Equal(2f, i, 3);

        Assert.False(JsonHelper.TryGetFloat(json, "missing", out var m));
        Assert.True(float.IsNaN(m));
    }

    [Fact]
    public void TryGetVec3f_ParsesArrayAndObjectForms()
    {
        var arr = J("{\"v\":[1,2,3]}");
        Assert.True(JsonHelper.TryGetVec3f(arr, "v", out var va));
        Assert.NotNull(va);
        Assert.Equal(1f, va!.X); Assert.Equal(2f, va.Y); Assert.Equal(3f, va.Z);

        var obj = J("{\"v\":{\"x\":1,\"z\":3}}"); // partial -> missing y defaults to 0
        Assert.True(JsonHelper.TryGetVec3f(obj, "v", out var vo));
        Assert.NotNull(vo);
        Assert.Equal(1f, vo!.X); Assert.Equal(0f, vo.Y); Assert.Equal(3f, vo.Z);

        var emptyObj = J("{\"v\":{}}");
        Assert.False(JsonHelper.TryGetVec3f(emptyObj, "v", out _));
        Assert.False(JsonHelper.TryGetVec3f(arr, "missing", out _));
        Assert.False(JsonHelper.TryGetVec3f(J("{\"v\":[1,2]}"), "v", out _));
    }

    [Fact]
    public void TryGetVec4f_ParsesArrayAndObjectForms()
    {
        var arr = J("{\"v\":[1,2,3,4]}");
        Assert.True(JsonHelper.TryGetVec4f(arr, "v", out var va));
        Assert.NotNull(va);
        Assert.Equal(4f, va!.W);

        var obj = J("{\"v\":{\"y\":2,\"w\":4}}");
        Assert.True(JsonHelper.TryGetVec4f(obj, "v", out var vo));
        Assert.NotNull(vo);
        Assert.Equal(0f, vo!.X); Assert.Equal(2f, vo.Y); Assert.Equal(0f, vo.Z); Assert.Equal(4f, vo.W);

        Assert.False(JsonHelper.TryGetVec4f(J("{\"v\":[1,2,3]}"), "v", out _));
        Assert.False(JsonHelper.TryGetVec4f(J("{\"v\":{}}"), "v", out _));
    }

    [Fact]
    public void TryGetVec3i_ParsesArrayAndObjectForms()
    {
        var arr = J("{\"v\":[1,2,3]}");
        Assert.True(JsonHelper.TryGetVec3i(arr, "v", out var va));
        Assert.NotNull(va);
        Assert.Equal(1, va!.X); Assert.Equal(2, va.Y); Assert.Equal(3, va.Z);

        var obj = J("{\"v\":{\"x\":1,\"z\":3}}");
        Assert.True(JsonHelper.TryGetVec3i(obj, "v", out var vo));
        Assert.NotNull(vo);
        Assert.Equal(1, vo!.X); Assert.Equal(0, vo.Y); Assert.Equal(3, vo.Z);

        Assert.False(JsonHelper.TryGetVec3i(J("{\"v\":[1,2]}"), "v", out _));
        Assert.False(JsonHelper.TryGetVec3i(J("{\"v\":{}}"), "v", out _));
    }

    [Fact]
    public void TryGetArrayAndObject_JTokenHelpers()
    {
        var json = J("{\"a\":[\"x\",\"y\"],\"o\":{\"k\":1},\"n\":2}");

        Assert.True(JsonHelper.TryGetArray<string>(json, "a", out var sa));
        Assert.NotNull(sa);
        Assert.Equal(new[] { "x", "y" }, sa!);
        Assert.True(JsonHelper.TryGetStringArray(json, "a", out var sa2));
        Assert.Equal(new[] { "x", "y" }, sa2!);
        Assert.False(JsonHelper.TryGetArray<string>(json, "missing", out _));
        Assert.False(JsonHelper.TryGetArray<string>(null!, "a", out _));

        Assert.True(JsonHelper.TryGetObject(json, "o", out var jo));
        Assert.NotNull(jo);
        Assert.Equal(1, (int)jo!["k"]!);
        Assert.False(JsonHelper.TryGetObject(json, "missing", out _));

        Assert.True(JsonHelper.TryGetArray(json, "a", out var ja));
        Assert.NotNull(ja);
        Assert.Equal(2, ja!.Count);
        Assert.False(JsonHelper.TryGetArray(json, "n", out _));

        Assert.True(JsonHelper.TryAsObject(jo, out var cast));
        Assert.Same(jo, cast);
        Assert.False(JsonHelper.TryAsObject(new JArray(), out _));
    }

    [Fact]
    public void IsNullOrUndefined_WorksForTokenTypes()
    {
        Assert.True(JsonHelper.IsNullOrUndefined(null!));
        Assert.True(JsonHelper.IsNullOrUndefined(JValue.CreateNull()));
        Assert.True(JsonHelper.IsNullOrUndefined(JValue.CreateUndefined()));
        Assert.False(JsonHelper.IsNullOrUndefined(new JValue(1)));
    }

    [Fact]
    public void TokenGetters_And_JTokenExtensions_ReturnValuesOrDefaults()
    {
        var dict = new Dictionary<string, JToken>
        {
            ["b"] = new JValue(true),
            ["f"] = new JValue(1.25f),
            ["i"] = new JValue(3),
            ["s"] = new JArray("a", "b"),
            ["x"] = new JValue("nope")
        };

        Assert.True(JsonHelper.TryGetTokenBool(dict, "b", false));
        Assert.False(JsonHelper.TryGetTokenBool(dict, "missing", false));
        Assert.False(JsonHelper.TryGetTokenBool(dict, "x", false));

        Assert.Equal(1.25f, JsonHelper.TryGetTokenFloat(dict, "f", 0), 3);
        Assert.Equal(3f, JsonHelper.TryGetTokenFloat(dict, "i", 0), 3);
        Assert.Equal(9f, JsonHelper.TryGetTokenFloat(dict, "missing", 9f), 3);
        Assert.Equal(9f, JsonHelper.TryGetTokenFloat(dict, "x", 9f), 3);

        Assert.Equal(new[] { "a", "b" }, JsonHelper.TryGetTokenStringArray(dict, "s", []));
        Assert.Equal(new[] { "d" }, JsonHelper.TryGetTokenStringArray(dict, "missing", ["d"]));
        Assert.Equal(new[] { "d" }, JsonHelper.TryGetTokenStringArray(dict, "x", ["d"]));

        // Extension wrappers
        Assert.True(dict.TryGetBool("b", false));
        Assert.Equal(3f, dict.TryGetFloat("i", 0), 3);
        Assert.Equal(new[] { "a", "b" }, dict.TryGetStringArray("s", []));
    }

    [Fact]
    public void ParseFloatMap_ParsesCaseInsensitiveNumericEntries()
    {
        var json = J("{\" A \":1, \"b\":2.5, \"c\":\"x\", \"\":3}");
        var map = JsonHelper.ParseFloatMap(json);

        Assert.Equal(2, map.Count);
        Assert.Equal(1f, map["a"], 3);
        Assert.Equal(1f, map["A"], 3);
        Assert.Equal(2.5f, map["b"], 3);
        Assert.False(map.ContainsKey("c"));

        Assert.Empty(JsonHelper.ParseFloatMap(null!));
        Assert.Empty(JsonHelper.ParseFloatMap(J("null")));
        Assert.Empty(JsonHelper.ParseFloatMap(J("[]")));
    }
}
