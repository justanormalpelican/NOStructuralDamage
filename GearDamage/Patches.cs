using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Reflection;
using System.Collections.Generic;
using System;

namespace NOStructuralDamage.GearDamage;

/*
Let Vlo be the maximum operating speed (default: 500 km/h in-game for all aircraft)
Assume units in km/h

    At Vlo + 50, gears will temporarily jam until under Vlo + 50.
    At Vlo + 150, gear doors will rip off.
    At Vlo + 200, gears will permanently jam.

    TODO: Allow Vlo and the different speeds to be configurable.
*/

/// <summary>
/// Subscribe/unsubscribe the player to gear control methods. 
/// </summary>

[HarmonyPatch(typeof(LandingGear), "OnDestroy")]
public static class LandingGearDestroyPatch
{
    static void Postfix(LandingGear __instance)
    {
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
        JamTracker.OnJamStateChanged += GearInputSubscriptionHelper.OnJamStateChanged;
        JamTracker.OnJamStateChanged += GearPositionLockHelper.OnJamStateChanged;
    }

    public static void Postfix(LandingGear __instance)
    {
        Aircraft aircraft = AircraftRef(__instance);
        if (aircraft == null) return;

        UpdateJamState(__instance);
        GearPositionLockHelper.ApplyLock(__instance);
    }

    private static void UpdateJamState(LandingGear __instance)
    {
        if (JamTracker.TryGet(__instance, out JamState state) && state == JamState.Permanent) return;

        Aircraft aircraft = AircraftRef(__instance);
        if (aircraft == null) return;

        // Prevent jamming inside wheel wells
        if (FoldAmountRef(__instance) > 0.85f) return;

        if (aircraft.speed > Config.PERM_JAM_SPEED)
        {
            JamTracker.Jam(__instance, JamState.Permanent);
        }
        else if (aircraft.speed > Config.TEMP_JAM_SPEED)
        {
            JamTracker.Jam(__instance, JamState.Temporary);
        }
        else
        {
            JamTracker.Unjam(__instance);
        }
    }
}