using System;
using System.Reflection;
using CarryOn.API.Common.Models;
using CarryOn.Utility;
using Vintagestory.API.Common;
using Xunit;

namespace CarryOnLib.Tests;

public class AssetResolutionHelperTests
{
    private class WorldProxy : DispatchProxy
    {
        public Item? Item { get; set; }
        public Block? Block { get; set; }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (targetMethod == null) return null;
            if (targetMethod.Name == "GetItem") return Item;
            if (targetMethod.Name == "GetBlock") return Block;
            if (targetMethod.ReturnType == typeof(void)) return null;
            if (targetMethod.ReturnType.IsValueType) return Activator.CreateInstance(targetMethod.ReturnType);
            return null;
        }

        public static IWorldAccessor Create(Item? item = null, Block? block = null)
        {
            var proxy = DispatchProxy.Create<IWorldAccessor, WorldProxy>();
            var typed = (WorldProxy)(object)proxy;
            typed.Item = item;
            typed.Block = block;
            return proxy;
        }
    }

    private class ApiProxy : DispatchProxy
    {
        public IWorldAccessor? WorldAccessor { get; set; }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (targetMethod == null) return null;
            if (targetMethod.Name == "get_World") return WorldAccessor;
            if (targetMethod.Name == "get_Logger") return null;
            if (targetMethod.ReturnType == typeof(void)) return null;
            if (targetMethod.ReturnType.IsValueType) return Activator.CreateInstance(targetMethod.ReturnType);
            return null;
        }

        public static ICoreAPI Create(IWorldAccessor? world)
        {
            var proxy = DispatchProxy.Create<ICoreAPI, ApiProxy>();
            ((ApiProxy)(object)proxy).WorldAccessor = world;
            return proxy;
        }
    }

    [Fact]
    public void TryResolveFallbackAsset_ReturnsFalse_ForNullInputs()
    {
        var api = ApiProxy.Create(WorldProxy.Create());
        var stack = new ItemStack();

        Assert.False(AssetResolutionHelper.TryResolveFallbackAsset(null!, stack, out _, out _));
        Assert.False(AssetResolutionHelper.TryResolveFallbackAsset(ApiProxy.Create(null), stack, out _, out _));
        Assert.False(AssetResolutionHelper.TryResolveFallbackAsset(api, null!, out _, out _));
    }

    [Fact]
    public void TryResolveFallbackAsset_ResolvesItem()
    {
        var item = new Item { Code = new AssetLocation("game", "stick") };
        var api = ApiProxy.Create(WorldProxy.Create(item: item));
        var stack = new ItemStack { Class = EnumItemClass.Item, Id = 1 };

        var ok = AssetResolutionHelper.TryResolveFallbackAsset(api, stack, out var assetType, out var assetName);

        Assert.True(ok);
        Assert.Equal(CarriedGroupAssetType.Item, assetType);
        Assert.Equal("game:stick", assetName);
    }

    [Fact]
    public void TryResolveFallbackAsset_ResolvesBlock()
    {
        var block = new Block { Code = new AssetLocation("game", "soil-low-none") };
        var api = ApiProxy.Create(WorldProxy.Create(block: block));
        var stack = new ItemStack { Class = EnumItemClass.Block, Id = 2 };

        var ok = AssetResolutionHelper.TryResolveFallbackAsset(api, stack, out var assetType, out var assetName);

        Assert.True(ok);
        Assert.Equal(CarriedGroupAssetType.Block, assetType);
        Assert.Equal("game:soil-low-none", assetName);
    }

    [Fact]
    public void TryResolveFallbackAsset_ReturnsFalse_WhenResolvedAssetHasNoCode()
    {
        var item = new Item { Code = null };
        var block = new Block { Code = null };
        var apiItem = ApiProxy.Create(WorldProxy.Create(item: item));
        var apiBlock = ApiProxy.Create(WorldProxy.Create(block: block));

        Assert.False(AssetResolutionHelper.TryResolveFallbackAsset(apiItem, new ItemStack { Class = EnumItemClass.Item, Id = 1 }, out _, out _));
        Assert.False(AssetResolutionHelper.TryResolveFallbackAsset(apiBlock, new ItemStack { Class = EnumItemClass.Block, Id = 2 }, out _, out _));
        Assert.False(AssetResolutionHelper.TryResolveFallbackAsset(apiItem, new ItemStack { Class = (EnumItemClass)999, Id = 3 }, out _, out _));
    }
}
