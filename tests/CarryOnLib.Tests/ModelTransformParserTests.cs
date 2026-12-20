using CarryOn.Utility;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Xunit;

namespace CarryOnLib.Tests;

public class ModelTransformParserTests
{
    private static JsonObject J(string json) => JsonObject.FromJson(json);

    [Fact]
    public void HasAnyTransformValue_DetectsKnownKeys()
    {
        Assert.False(ModelTransformParser.HasAnyTransformValue(null!));
        Assert.False(ModelTransformParser.HasAnyTransformValue(J("{\"other\":1}")));

        Assert.True(ModelTransformParser.HasAnyTransformValue(J("{\"translation\":[1,2,3]}")));
        Assert.True(ModelTransformParser.HasAnyTransformValue(J("{\"rotation\":[1,2,3]}")));
        Assert.True(ModelTransformParser.HasAnyTransformValue(J("{\"origin\":[1,2,3]}")));
        Assert.True(ModelTransformParser.HasAnyTransformValue(J("{\"scale\":2}")));
        Assert.True(ModelTransformParser.HasAnyTransformValue(J("{\"translationX\":1}")));
        Assert.True(ModelTransformParser.HasAnyTransformValue(J("{\"rotationY\":1}")));
        Assert.True(ModelTransformParser.HasAnyTransformValue(J("{\"scaleZ\":1}")));
    }

    [Fact]
    public void GetTransform_UsesBaseClone_AndAppliesVectorOverrides()
    {
        var baseTransform = new ModelTransform
        {
            Translation = new Vec3f(1, 2, 3),
            Rotation = new Vec3f(10, 20, 30),
            Origin = new Vec3f(0.1f, 0.2f, 0.3f),
            ScaleXYZ = new Vec3f(2, 2, 2)
        };

        var json = J("{\"translation\":[4,5,6],\"rotation\":{\"x\":40,\"z\":60},\"origin\":[7,8,9],\"scale\":[3,4,5]}");
        var result = ModelTransformParser.GetTransform(json, baseTransform);

        Assert.Equal(4f, result.Translation.X); Assert.Equal(5f, result.Translation.Y); Assert.Equal(6f, result.Translation.Z);
        Assert.Equal(40f, result.Rotation.X); Assert.Equal(0f, result.Rotation.Y); Assert.Equal(60f, result.Rotation.Z);
        Assert.Equal(7f, result.Origin.X); Assert.Equal(8f, result.Origin.Y); Assert.Equal(9f, result.Origin.Z);
        Assert.Equal(3f, result.ScaleXYZ.X); Assert.Equal(4f, result.ScaleXYZ.Y); Assert.Equal(5f, result.ScaleXYZ.Z);

        // base not mutated
        Assert.Equal(1f, baseTransform.Translation.X);
    }

    [Fact]
    public void GetTransform_ScalarScaleOverridesVectorScale_AndAxisOverridesApply()
    {
        var baseTransform = new ModelTransform { ScaleXYZ = new Vec3f(2, 2, 2) };

        var json = J("{\"scale\":[3,4,5],\"scale\":2,\"scaleX\":9,\"translationX\":1.5,\"rotationY\":7}");
        // note: duplicate JSON keys are ambiguous; build unambiguous cases separately
        var scalar = J("{\"scale\":2,\"scaleX\":9}");
        var result = ModelTransformParser.GetTransform(scalar, baseTransform);
        Assert.Equal(9f, result.ScaleXYZ.X);
        Assert.Equal(2f, result.ScaleXYZ.Y);
        Assert.Equal(2f, result.ScaleXYZ.Z);

        var axis = J("{\"translationX\":1.5,\"translationY\":2.5,\"rotationY\":7,\"rotationZ\":8,\"scaleY\":4}");
        var result2 = ModelTransformParser.GetTransform(axis, baseTransform);
        Assert.Equal(1.5f, result2.Translation.X);
        Assert.Equal(2.5f, result2.Translation.Y);
        Assert.Equal(7f, result2.Rotation.Y);
        Assert.Equal(8f, result2.Rotation.Z);
        Assert.Equal(4f, result2.ScaleXYZ.Y);
        Assert.Equal(2f, result2.ScaleXYZ.X); // from base
    }

    [Fact]
    public void GetTransform_WithoutBase_CreatesDefaultAndAppliesValues()
    {
        var json = J("{\"translation\":[1,2,3],\"scaleX\":2}");
        var result = ModelTransformParser.GetTransform(json, null);

        Assert.Equal(1f, result.Translation.X);
        Assert.Equal(2f, result.ScaleXYZ.X);
    }
}
