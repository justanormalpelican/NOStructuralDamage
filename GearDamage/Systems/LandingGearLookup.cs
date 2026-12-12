using System.Collections.Generic;

using NOStructuralDamage.Utils.Unity;

namespace NOStructuralDamage.GearDamage.Systems;

/// <summary>
/// Associates aircraft with their landing gears for O(1) lookups.
/// </summary>
public static class LandingGearLookup
{
    private static readonly Dictionary<Aircraft, List<LandingGear>> s_table = [];

    public static void AddAircraft(Aircraft aircraft)
    {
        if (!aircraft.IsAlive()) return;
        if (s_table.ContainsKey(aircraft)) return;

        s_table.Add(aircraft, []);
    }

    public static void AddLandingGear(Aircraft aircraft, LandingGear gear)
    {
        if (!aircraft.IsAlive() || !gear.IsAlive()) return;

        if (!s_table.TryGetValue(aircraft, out List<LandingGear> gears))
        {
            gears = [];
            s_table.Add(aircraft, gears);
        }

        if (!gears.Contains(gear))
        {
            gears.Add(gear);
        }
    }

    public static void RemoveAircraft(Aircraft aircraft)
    {
        if (!aircraft.HasReference()) return;
        s_table.Remove(aircraft);
    }

    public static void RemoveLandingGear(Aircraft aircraft, LandingGear gear)
    {
        if (!aircraft.HasReference() || !gear.HasReference()) return;

        if (!s_table.TryGetValue(aircraft, out List<LandingGear> gears)) return;

        gears.Remove(gear);
    }

    public static List<LandingGear> GetGears(Aircraft aircraft)
    {
        if (!aircraft.IsAlive()) return null;
        return s_table.GetValueOrDefault(aircraft, null);
    }
}