using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Reflection;
using System.Collections.Generic;
using System;

namespace NOStructuralDamage.GearDamage;

public static class GearInputSubscriptionHelper
{
    static readonly AccessTools.FieldRef<LandingGear, Aircraft> AircraftRef = AccessTools.FieldRefAccess<LandingGear, Aircraft>("aircraft");
    static readonly MethodInfo Landing_OnSetGearMethod = AccessTools.Method(typeof(LandingGear), "LandingGear_OnSetGear");
    
    public static void Subscribe(LandingGear gear)
    {
        SetSubscribed(gear, true);
    }

    public static void Unsubscribe(LandingGear gear)
    {
        SetSubscribed(gear, false);
    }

    public static void OnJamStateChanged(LandingGear gear, JamState _)
    {
        Aircraft aircraft = AircraftRef(gear);
        if (aircraft == null) return;

        if (JamTracker.IsJammed(gear))
        {
            Unsubscribe(gear);
        }
        else
        {
            Subscribe(gear);

            // Keep gears moving
            Landing_OnSetGearMethod.Invoke(gear, [new Aircraft.OnSetGear { gearState = aircraft.gearState }]);
        }
    }

    private static void SetSubscribed(LandingGear gear, bool subscribed)
    {
        Aircraft aircraft = AircraftRef(gear);
        if (aircraft == null) return;

        // Change type into Action for compat with subscription
        var handler = (Action<Aircraft.OnSetGear>)Delegate.CreateDelegate(
            typeof(Action<Aircraft.OnSetGear>),
            gear,
            Landing_OnSetGearMethod
        );

        // Remove subscription first to prevent subscribing twice
        aircraft.onSetGear -= handler;

        if (subscribed)
        {
            aircraft.onSetGear += handler;
        }
    }
}

/// <summary>
/// Locks the gears physical gears in game when jammed.
/// </summary>
public static class GearPositionLockHelper
{
    private static readonly Dictionary<LandingGear, float> LockedAngles = [];
    static readonly AccessTools.FieldRef<LandingGear, float> FoldAmountRef = AccessTools.FieldRefAccess<LandingGear, float>("foldAmount");
     static readonly MethodInfo UpdateMovingPartsMethod = AccessTools.Method(typeof(LandingGear), "UpdateMovingParts");

    /// <summary>
    /// Stores the angle when first jammed and ensures FoldAmount stays at stored angle until unjammed.
    /// </summary>
    /// <param name="gear"></param>
    /// <param name="state"></param>
    public static void OnJamStateChanged(LandingGear gear, JamState state)
    {
        if (gear == null) return;

        if (state != JamState.None)
        {
            // Only store the angle when first jammed
            if (!LockedAngles.ContainsKey(gear))
            {
                LockedAngles[gear] = FoldAmountRef(gear);
            }
        }
        else
        {
            LockedAngles.Remove(gear);
        }
    }

    public static void Remove(LandingGear gear)
    {
        if (gear == null) return;
        LockedAngles.Remove(gear);
    }

    public static void ApplyLock(LandingGear gear)
    {
        if (gear != null && LockedAngles.TryGetValue(gear, out float lockedAngle))
        {
            FoldAmountRef(gear) = lockedAngle;
            UpdateMovingPartsMethod.Invoke(gear, null);
        }
    }
}
