using System.Collections.Generic;
using System.ComponentModel;

namespace NOStructuralDamage.Utils.Conversion;
public enum SpeedUnit
{
    [Description("m/s")]
    Ms,
    [Description("km/h")]
    Kmh,
    [Description("mp/h")]
    Mph,
    [Description("Knots")]
    Knts,

}

public static class UnitConversion
{
    private static readonly Dictionary<SpeedUnit, double> ToMs = new()
    {
        { SpeedUnit.Ms, 1.0 },
        { SpeedUnit.Kmh, 0.27778 },
        { SpeedUnit.Mph, 0.44704 },
        { SpeedUnit.Knts, 0.5144 }
    };

    public static double Convert(double value, SpeedUnit from, SpeedUnit to)
    {
        double inBase = value * ToMs[from];
        return inBase / ToMs[to];
    }
}
