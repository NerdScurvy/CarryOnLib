using System;
using CarryOn.Utility;
using Vintagestory.API.Datastructures;
using Xunit;

namespace CarryOnLib.Tests;

public class AttributeTreeExtensionsTests
{
    [Fact]
    public void LookupValue_ReturnsNull_ForNullOrWhitespaceOrMissing()
    {
        IAttribute? root = null;
        Assert.Null(root.LookupValue("a.b"));

        var tree = new TreeAttribute();
        Assert.Null(tree.LookupValue(null!));
        Assert.Null(tree.LookupValue(""));
        Assert.Null(tree.LookupValue("   "));
        Assert.Null(tree.LookupValue("missing"));

        tree["a"] = new StringAttribute("x");
        Assert.Null(tree.LookupValue("a.b")); // intermediate not a tree
    }

    [Fact]
    public void LookupValue_ReturnsNestedAttribute_WhenPathExists()
    {
        var root = new TreeAttribute();
        var a = new TreeAttribute();
        var b = new TreeAttribute();
        var value = new BoolAttribute(true);
        root["a"] = a;
        a["b"] = b;
        b["c"] = value;

        var result = root.LookupValue("a.b.c");

        Assert.Same(value, result);
        Assert.True(root.LookupValue("a") is ITreeAttribute);
    }

    [Fact]
    public void TryGet_ReturnsAttributeOrNull()
    {
        var root = new TreeAttribute();
        var child = new TreeAttribute();
        var leaf = new IntAttribute(7);
        root["child"] = child;
        child["leaf"] = leaf;

        IAttribute? attr = root;
        Assert.Same(leaf, attr.TryGet("child", "leaf"));
        Assert.Null(attr.TryGet("child", "missing"));
        Assert.Null(attr.TryGet("missing", "leaf"));
        Assert.Null(((IAttribute?)null).TryGet("a"));
        Assert.Same(root, attr.TryGet()); // no keys -> returns original attr
    }

    [Fact]
    public void TryGetGeneric_ReturnsTypedAttributeOrNull()
    {
        var root = new TreeAttribute();
        var child = new TreeAttribute();
        child["flag"] = new BoolAttribute(true);
        child["num"] = new IntAttribute(3);
        root["child"] = child;

        IAttribute attr = root;
        Assert.NotNull(attr.TryGet<BoolAttribute>("child", "flag"));
        Assert.True(attr.TryGet<BoolAttribute>("child", "flag")!.value);
        Assert.Null(attr.TryGet<IntAttribute>("child", "flag"));
        Assert.Null(attr.TryGet<BoolAttribute>("child", "missing"));
    }

    [Fact]
    public void Set_CreatesIntermediates_SetsAndRemovesValues()
    {
        IAttribute root = new TreeAttribute();
        var value = new StringAttribute("ok");

        root.Set(value, "a", "b", "c");
        Assert.Equal("ok", root.LookupValue("a.b.c")?.GetValue() as string ?? ((root.LookupValue("a.b.c") as StringAttribute)?.value));

        root.Remove("a", "b", "c");
        Assert.Null(root.LookupValue("a.b.c"));

        // Setting a null terminal value on a path that does not yet exist creates any
        // missing intermediate trees, then removes the terminal key (no-op removal).
        root.Set((IAttribute?)null, "x", "y");
        Assert.NotNull(root.LookupValue("x"));
        Assert.Null(root.LookupValue("x.y"));
    }

    [Fact]
    public void Set_ThrowsForNullRoot_AndNonTreeIntermediate()
    {
        IAttribute? nullRoot = null;
        Assert.Throws<ArgumentNullException>(() => nullRoot!.Set(new BoolAttribute(true), "a"));

        IAttribute root = new TreeAttribute();
        root.Set(new StringAttribute("leaf"), "a");
        var ex = Assert.Throws<ArgumentException>(() => root.Set(new BoolAttribute(true), "a", "b"));
        Assert.Contains("not TreeAttribute", ex.Message);
    }
}
