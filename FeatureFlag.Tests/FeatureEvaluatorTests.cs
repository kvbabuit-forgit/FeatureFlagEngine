using FeatureFlag.Core.Entities;
using FeatureFlag.Core.Models;
using FeatureFlag.Core.Services;
using Xunit;

namespace FeatureFlag.Tests;

public class FeatureEvaluatorTests
{
    [Fact]
    public void Returns_Global_Default_When_No_Overrides()
    {
        var feature = new Feature { DefaultEnabled = true };
        var overrides = new List<FeatureOverride>();
        var context = new EvaluationContext();

        var evaluator = new FeatureEvaluator();

        var result = evaluator.IsEnabled(feature, overrides, context);

        Assert.True(result);
    }

    [Fact]
    public void Group_Override_Takes_Priority_Over_Global()
    {
        var feature = new Feature { DefaultEnabled = false };

        var overrides = new List<FeatureOverride>
        {
            new() { Type = OverrideType.Group, TargetId = "admins", Enabled = true }
        };

        var context = new EvaluationContext
        {
            GroupIds = new() { "admins" }
        };

        var evaluator = new FeatureEvaluator();

        var result = evaluator.IsEnabled(feature, overrides, context);

        Assert.True(result);
    }

    [Fact]
    public void User_Override_Takes_Priority_Over_Group()
    {
        var feature = new Feature { DefaultEnabled = false };

        var overrides = new List<FeatureOverride>
        {
            new() { Type = OverrideType.Group, TargetId = "admins", Enabled = true },
            new() { Type = OverrideType.User, TargetId = "user1", Enabled = false }
        };

        var context = new EvaluationContext
        {
            UserId = "user1",
            GroupIds = new() { "admins" }
        };

        var evaluator = new FeatureEvaluator();

        var result = evaluator.IsEnabled(feature, overrides, context);

        Assert.False(result);
    }
}
