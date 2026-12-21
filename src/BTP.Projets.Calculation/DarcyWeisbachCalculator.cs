namespace BTP.Projets.Calculation;

/// <summary>
/// Hydraulic properties expressed in SI units.
/// </summary>
public sealed record FluidProperties(
    double DensityKgPerM3,
    double DynamicViscosityPaSeconds);

/// <summary>
/// Geometry of a straight circular pipe, expressed in SI units.
/// </summary>
public sealed record PipeProperties(
    double LengthM,
    double InnerDiameterM,
    double AbsoluteRoughnessM);

/// <summary>
/// Result of a straight-pipe Darcy-Weisbach calculation.
/// The friction factor is the Darcy (not Fanning) friction factor.
/// </summary>
public sealed record DarcyWeisbachResult(
    double AreaM2,
    double VelocityMPerS,
    double ReynoldsNumber,
    double DarcyFrictionFactor,
    double HeadLossM,
    double PressureLossPa);

/// <summary>
/// Calculates straight-pipe friction losses using Darcy-Weisbach.
/// Inputs are SI: m, m3/s, kg/m3 and Pa.s.
/// </summary>
public static class DarcyWeisbachCalculator
{
    /// <summary>
    /// Standard gravitational acceleration used by this calculation baseline (m/s2).
    /// Projects requiring a site-specific value must pass it explicitly.
    /// </summary>
    public const double StandardGravityMPerS2 = 9.80665;

    /// <summary>
    /// Calculates the linear head loss in a straight circular pipe.
    /// The transitional Reynolds range is intentionally unsupported.
    /// </summary>
    public static DarcyWeisbachResult Calculate(
        PipeProperties pipe,
        FluidProperties fluid,
        double flowRateM3PerS,
        double gravityMPerS2 = StandardGravityMPerS2)
    {
        ArgumentNullException.ThrowIfNull(pipe);
        ArgumentNullException.ThrowIfNull(fluid);

        ValidatePositiveFinite(pipe.LengthM, nameof(pipe.LengthM));
        ValidatePositiveFinite(pipe.InnerDiameterM, nameof(pipe.InnerDiameterM));
        ValidateNonNegativeFinite(pipe.AbsoluteRoughnessM, nameof(pipe.AbsoluteRoughnessM));
        ValidatePositiveFinite(fluid.DensityKgPerM3, nameof(fluid.DensityKgPerM3));
        ValidatePositiveFinite(fluid.DynamicViscosityPaSeconds, nameof(fluid.DynamicViscosityPaSeconds));
        ValidateNonNegativeFinite(flowRateM3PerS, nameof(flowRateM3PerS));
        ValidatePositiveFinite(gravityMPerS2, nameof(gravityMPerS2));

        if (pipe.AbsoluteRoughnessM >= pipe.InnerDiameterM)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pipe.AbsoluteRoughnessM),
                "La rugosité absolue doit être inférieure au diamètre intérieur.");
        }

        var area = Math.PI * pipe.InnerDiameterM * pipe.InnerDiameterM / 4.0;
        var velocity = flowRateM3PerS / area;
        EnsureFinite(area, nameof(area));
        EnsureFinite(velocity, nameof(velocity));

        if (flowRateM3PerS == 0.0)
        {
            return new DarcyWeisbachResult(area, 0.0, 0.0, 0.0, 0.0, 0.0);
        }

        var reynolds = fluid.DensityKgPerM3 * velocity * pipe.InnerDiameterM
            / fluid.DynamicViscosityPaSeconds;
        EnsureFinite(reynolds, nameof(reynolds));

        if (reynolds < 2300.0)
        {
            var laminarFactor = 64.0 / reynolds;
            return BuildResult(
                pipe, fluid, area, velocity, reynolds, laminarFactor, gravityMPerS2);
        }

        if (reynolds <= 4000.0)
        {
            throw new NotSupportedException(
                $"Le régime de transition (2300 <= Re <= 4000) n'est pas couvert. Re calculé : {reynolds:G6}.");
        }

        var turbulentFactor = SolveColebrookWhite(
            reynolds,
            pipe.AbsoluteRoughnessM / pipe.InnerDiameterM);

        return BuildResult(
            pipe, fluid, area, velocity, reynolds, turbulentFactor, gravityMPerS2);
    }

    private static DarcyWeisbachResult BuildResult(
        PipeProperties pipe,
        FluidProperties fluid,
        double area,
        double velocity,
        double reynolds,
        double frictionFactor,
        double gravity)
    {
        var headLoss = frictionFactor
            * (pipe.LengthM / pipe.InnerDiameterM)
            * (velocity * velocity / (2.0 * gravity));
        var pressureLoss = fluid.DensityKgPerM3 * gravity * headLoss;

        EnsureFinite(headLoss, nameof(headLoss));
        EnsureFinite(pressureLoss, nameof(pressureLoss));

        return new DarcyWeisbachResult(
            area, velocity, reynolds, frictionFactor, headLoss, pressureLoss);
    }

    // Solves x + 2 log10(e/D / 3.7 + 2.51 x / Re) = 0, where x = 1/sqrt(f).
    // The residual is monotonic for the physical domain; bisection avoids
    // dependence on a fragile initial guess for Newton-style iterations.
    private static double SolveColebrookWhite(double reynolds, double relativeRoughness)
    {
        static double Residual(double x, double re, double roughnessRatio)
        {
            var argument = roughnessRatio / 3.7 + (2.51 * x / re);
            return x + 2.0 * Math.Log10(argument);
        }

        var lower = 0.0;
        var upper = 1000.0;

        if (Residual(upper, reynolds, relativeRoughness) <= 0.0)
        {
            throw new ArithmeticException("Impossible d'encadrer la solution de Colebrook-White.");
        }

        for (var iteration = 0; iteration < 100; iteration++)
        {
            var middle = (lower + upper) / 2.0;
            if (Residual(middle, reynolds, relativeRoughness) > 0.0)
            {
                upper = middle;
            }
            else
            {
                lower = middle;
            }
        }

        var inverseSquareRoot = (lower + upper) / 2.0;
        var factor = 1.0 / (inverseSquareRoot * inverseSquareRoot);
        EnsureFinite(factor, nameof(factor));
        return factor;
    }

    private static void ValidatePositiveFinite(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0.0)
        {
            throw new ArgumentOutOfRangeException(name, "La valeur doit être finie et strictement positive.");
        }
    }

    private static void ValidateNonNegativeFinite(double value, string name)
    {
        if (!double.IsFinite(value) || value < 0.0)
        {
            throw new ArgumentOutOfRangeException(name, "La valeur doit être finie et positive ou nulle.");
        }
    }

    private static void EnsureFinite(double value, string name)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(name, "Le calcul produit une valeur non finie.");
        }
    }
}
