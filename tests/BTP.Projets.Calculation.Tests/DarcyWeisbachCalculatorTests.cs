using BTP.Projets.Calculation;
using Xunit;

namespace BTP.Projets.Calculation.Tests;

public sealed class DarcyWeisbachCalculatorTests
{
    private static readonly FluidProperties WaterAtReferenceConditions =
        new(1000.0, 0.001);

    [Fact]
    public void CalculatesCircularPipeAreaAndVelocity()
    {
        var pipe = new PipeProperties(100.0, 0.1, 0.00002);
        var result = DarcyWeisbachCalculator.Calculate(
            pipe, WaterAtReferenceConditions, Math.PI * 0.1 * 0.1 / 4.0);

        Assert.Equal(Math.PI * 0.1 * 0.1 / 4.0, result.AreaM2, 12);
        Assert.Equal(1.0, result.VelocityMPerS, 12);
    }

    [Fact]
    public void UsesSixtyFourOverReInLaminarRegime()
    {
        const double diameter = 0.05;
        const double velocity = 0.02;
        var flow = velocity * Math.PI * diameter * diameter / 4.0;
        var pipe = new PipeProperties(20.0, diameter, 0.00001);

        var result = DarcyWeisbachCalculator.Calculate(
            pipe, WaterAtReferenceConditions, flow);

        Assert.Equal(1000.0, result.ReynoldsNumber, 6);
        Assert.Equal(0.064, result.DarcyFrictionFactor, 10);
        Assert.True(result.HeadLossM > 0.0);
        Assert.True(result.PressureLossPa > 0.0);
    }

    [Fact]
    public void SolvesColebrookWhiteInTurbulentRegime()
    {
        const double diameter = 0.1;
        const double velocity = 1.0;
        var flow = velocity * Math.PI * diameter * diameter / 4.0;
        var pipe = new PipeProperties(100.0, diameter, 0.00002);

        var result = DarcyWeisbachCalculator.Calculate(
            pipe, WaterAtReferenceConditions, flow);

        Assert.Equal(100000.0, result.ReynoldsNumber, 6);
        Assert.Equal(0.0190054352, result.DarcyFrictionFactor, 8);
        Assert.Equal(
            result.DarcyFrictionFactor * pipe.LengthM / pipe.InnerDiameterM
            * (result.VelocityMPerS * result.VelocityMPerS
               / (2.0 * DarcyWeisbachCalculator.StandardGravityMPerS2)),
            result.HeadLossM,
            12);
    }

    [Fact]
    public void ReturnsZeroLossForZeroFlow()
    {
        var result = DarcyWeisbachCalculator.Calculate(
            new PipeProperties(10.0, 0.1, 0.00001),
            WaterAtReferenceConditions,
            0.0);

        Assert.Equal(0.0, result.VelocityMPerS);
        Assert.Equal(0.0, result.ReynoldsNumber);
        Assert.Equal(0.0, result.DarcyFrictionFactor);
        Assert.Equal(0.0, result.HeadLossM);
        Assert.Equal(0.0, result.PressureLossPa);
    }

    [Fact]
    public void RejectsTransitionalRegime()
    {
        const double diameter = 0.1;
        const double targetReynolds = 3000.0;
        var velocity = targetReynolds * WaterAtReferenceConditions.DynamicViscosityPaSeconds
            / (WaterAtReferenceConditions.DensityKgPerM3 * diameter);
        var flow = velocity * Math.PI * diameter * diameter / 4.0;

        Assert.Throws<NotSupportedException>(() =>
            DarcyWeisbachCalculator.Calculate(
                new PipeProperties(10.0, diameter, 0.00001),
                WaterAtReferenceConditions,
                flow));
    }

    [Fact]
    public void RejectsNonPositiveDiameter()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DarcyWeisbachCalculator.Calculate(
                new PipeProperties(10.0, 0.0, 0.0),
                WaterAtReferenceConditions,
                0.001));
    }

    [Fact]
    public void RejectsRoughnessGreaterThanOrEqualToDiameter()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            DarcyWeisbachCalculator.Calculate(
                new PipeProperties(10.0, 0.1, 0.1),
                WaterAtReferenceConditions,
                0.001));
    }
}
