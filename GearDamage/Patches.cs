using BepInEx;
using HarmonyLib;

using NOStructuralDamage.Utils.Unity;

namespace NOStructuralDamage.GearDamage.Systems;

[HarmonyPatch(typeof(LandingGear), "OnDestroy")]
public static class LandingGearOnDestroy
{
    static readonly AccessTools.FieldRef<LandingGear, Aircraft> AircraftRef = AccessTools.FieldRefAccess<LandingGear, Aircraft>("aircraft");
    static void Postfix(LandingGear __instance)
    {
        if (!NOSDConfig.GearDamage.ENABLED.Value) return;

        JamTracker.Remove(__instance);
        GearPositionLockHelper.Remove(__instance);
        AircraftLandingGearLookup.RemoveLandingGear(AircraftRef(__instance), __instance);
    }
}

[HarmonyPatch(typeof(Aircraft), "OnDestroy")]
public static class AircraftOnDestroy
{
    static void Postfix(Aircraft __instance)
    {
        if (!NOSDConfig.GearDamage.ENABLED.Value) return;

        AircraftLandingGearLookup.RemoveAircraft(__instance);
    }
}
 
[HarmonyPatch(typeof(LandingGear), "FixedUpdate")]
public static class LandingGearOverspeed
{
    static readonly AccessTools.FieldRef<LandingGear, Aircraft> AircraftRef = AccessTools.FieldRefAccess<LandingGear, Aircraft>("aircraft");
    static readonly AccessTools.FieldRef<LandingGear, float> FoldAmountRef = AccessTools.FieldRefAccess<LandingGear, float>("foldAmount");
    public static void Postfix(LandingGear __instance)
    {
        if (!NOSDConfig.GearDamage.ENABLED.Value) return;

        Aircraft aircraft = AircraftRef(__instance);
        if (aircraft.IsAlive()) return;

        UpdateJamState(__instance, aircraft);
        AssociateWithAircraft(__instance, aircraft);
    }

    private static void UpdateJamState(LandingGear __instance, Aircraft aircraft)
    {
        if (JamTracker.TryGet(__instance, out JamRecord record) && record.State == JamState.Permanent) return;

        // Prevent jamming inside wheel wells
        if (FoldAmountRef(__instance) > 0.85f) return;

        float PermJamSpeed = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.PERM_JAM_SPEED.Value);
        float TempJamSpeed = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.TEMP_JAM_SPEED.Value);

        if (aircraft.speed > PermJamSpeed)
        {
            JamTracker.Jam(__instance, JamState.Permanent);
        }
        else if (aircraft.speed > TempJamSpeed)
        {
            JamTracker.Jam(__instance, JamState.Temporary);
        }
        else
        {
            JamTracker.Unjam(__instance);
        }
    }

    /// <summary>
    /// Associates Aircraft instances with LandingGear instances for future lookups
    /// </summary>
    /// <param name="__instance"></param>
    /// <param name="aircraft"></param>
    private static void AssociateWithAircraft(LandingGear __instance, Aircraft aircraft)
    {
        AircraftLandingGearLookup.AddLandingGear(aircraft, __instance);
    }
}

[HarmonyPatch(typeof(GearIndicator), "Refresh")]
public static class ModifiedGearUI
{
    public static void Prefix(GearIndicator __instance)
    {
        if (!NOSDConfig.GearDamage.ENABLED.Value) return;
        GearJamUI.UpdateGearWarningThreshold(__instance);
    }

    public static void Postfix(GearIndicator __instance)
    {
        if (!NOSDConfig.GearDamage.ENABLED.Value) return;
        GearJamUI.UpdateGearJamWarning(__instance);
    }
}