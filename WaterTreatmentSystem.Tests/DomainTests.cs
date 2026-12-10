using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Tests;

/// <summary>اختبارات الحسابات الهندسية في النماذج.</summary>
public class DomainTests
{
    [Theory]
    [InlineData(1000, 50, 95.0)]
    [InlineData(800, 40, 95.0)]
    [InlineData(0, 10, 0)]
    public void SaltRejectionRate_IsCalculatedCorrectly(double inlet, double outlet, double expected)
    {
        var a = new WaterQualityAnalysis { TdsInlet = inlet, TdsOutlet = outlet };
        Assert.Equal(expected, a.SaltRejectionRate);
    }

    [Theory]
    [InlineData(300, 7.2, 0.5, true)]
    [InlineData(501, 7.2, 0.5, false)]  // TDS مرتفع
    [InlineData(300, 6.4, 0.5, false)]  // حموضة منخفضة
    [InlineData(300, 8.6, 0.5, false)]  // قلوية مرتفعة
    [InlineData(300, 7.2, 1.1, false)]  // عكارة مرتفعة
    [InlineData(500, 6.5, 1.0, true)]   // على الحدود تماماً
    public void IsCompliant_FollowsDrinkingWaterLimits(double tdsOut, double ph, double turbidity, bool expected)
    {
        var a = new WaterQualityAnalysis { TdsInlet = 1000, TdsOutlet = tdsOut, Ph = ph, Turbidity = turbidity };
        Assert.Equal(expected, a.IsCompliant);
    }

    [Fact]
    public void Component_PastLifetime_NeedsUrgentReplacement()
    {
        var c = new PlantComponent { LifetimeDays = 90, LastReplacementDate = DateTime.Today.AddDays(-100) };
        Assert.True(c.NeedsUrgentReplacement);
        Assert.Equal(-10, c.DaysRemaining);
        Assert.Equal(100, c.LifeUsedPercent);
    }

    [Fact]
    public void Component_WithinLifetime_IsHealthy()
    {
        var c = new PlantComponent { LifetimeDays = 100, LastReplacementDate = DateTime.Today.AddDays(-25) };
        Assert.False(c.NeedsUrgentReplacement);
        Assert.Equal(75, c.DaysRemaining);
        Assert.Equal(25, c.LifeUsedPercent);
    }
}
