using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Reflection;
using System.Collections.Generic;
using System;

namespace NOStructuralDamage.GearDamage;

public enum JamState
{
    None,
    Temporary,
    Permanent
}

/// <summary>
/// Tracks the <see cref="JamState" /> of landing gears.
/// </summary>
public static class JamTracker
{
    private static readonly Dictionary<LandingGear, JamState> Jammed = [];  
    public static event Action<LandingGear, JamState> OnJamStateChanged;

    public static void Set(LandingGear gear, JamState state = JamState.None)
    {
        if (gear == null) return;

        // Prevent a Permanent from being downgraded into Temporary
        if (TryGet(gear, out JamState current) && current == JamState.Permanent && state != JamState.Permanent) return;
        if (current == state) return;

        Jammed[gear] = state;
        OnJamStateChanged?.Invoke(gear, state);
    }

    public static void Remove(LandingGear gear)
    {
        if (!TryGet(gear, out JamState _)) return;
        Jammed.Remove(gear);

        // Do not invoke OnJamStateChanged() as this method exists for memory clean-up, not state change
    }

    // Alias for Add(), just for semantics
    public static void Jam(LandingGear gear, JamState state)
    {
       Set(gear, state);
    }

    public static void Unjam(LandingGear gear)
    {
        Set(gear, JamState.None);
    }

    public static bool TryGet(LandingGear gear, out JamState data)
    {
        data = JamState.None;
        return gear != null && Jammed.TryGetValue(gear, out data);
    }

    public static bool IsJammed(LandingGear gear)
    {
        return TryGet(gear, out JamState state) && state != JamState.None;
    }
}