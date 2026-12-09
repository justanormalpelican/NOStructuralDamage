using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NOStructuralDamage.GearDamage;

[HarmonyPatch(typeof(LandingGear), "OnDestroy")]
public static class LandingGearDestroyPatch
{
    static void Postfix(LandingGear __instance)
    {
        if (!NOSDConfig.GearDamage.ENABLED.Value) return;

        JamTracker.Remove(__instance);
        GearPositionLockHelper.Remove(__instance);
    }
}

 
[HarmonyPatch(typeof(LandingGear), "FixedUpdate")]
public static class LandingGearOverspeed
{
    static readonly AccessTools.FieldRef<LandingGear, Aircraft> AircraftRef = AccessTools.FieldRefAccess<LandingGear, Aircraft>("aircraft");
    static readonly AccessTools.FieldRef<LandingGear, float> FoldAmountRef = AccessTools.FieldRefAccess<LandingGear, float>("foldAmount");

    static LandingGearOverspeed()
    {
        JamTracker.OnJamStateChanged += GearPositionLockHelper.OnJamStateChanged;
    }

    public static void Postfix(LandingGear __instance)
    {
        if (!NOSDConfig.GearDamage.ENABLED.Value) return;

        Aircraft aircraft = AircraftRef(__instance);
        if (aircraft == null) return;

        UpdateJamState(__instance);
    }

    private static void UpdateJamState(LandingGear __instance)
    {
        if (JamTracker.TryGet(__instance, out JamState state) && state == JamState.Permanent) return;

        Aircraft aircraft = AircraftRef(__instance);
        if (aircraft == null) return;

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
}

[HarmonyPatch(typeof(GearIndicator), "Refresh")]
public static class ModifiedGearUI
{
    static readonly AccessTools.FieldRef<GearIndicator, float> SpeedLimitRef = AccessTools.FieldRefAccess<GearIndicator, float>("speedLimit");
    public static void Prefix(GearIndicator __instance)
    {
        if (!NOSDConfig.GearDamage.ENABLED.Value) return;
        SpeedLimitRef(__instance) = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.MAX_GEAR_SPEED.Value);
    }
}