using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using System;

using NOStructuralDamage.Utils.Unity;

namespace NOStructuralDamage.GearDamage.Systems;

public enum JamState
{
    None,
    Temporary,
    Permanent
}

// I miss C# 9 records man...
public class JamRecord(JamState state)
{
    public JamState State       = state;
}

/// <summary>
/// Tracks the <see cref="JamState" /> of landing gears.
/// </summary>
public static class JamTracker
{
    private static readonly Dictionary<LandingGear, JamRecord> Jammed = [];  
    public static event Action<LandingGear, JamRecord> OnJamStateChanged;
    public static event Action<LandingGear, JamRecord> OnJam;

    public static void Set(LandingGear gear, JamState state)
    {
        if (gear.IsAlive()) return;

        if (!Jammed.ContainsKey(gear))
        {
            Jammed.Add(gear, new JamRecord(state));
        }
        else
        {
            JamRecord current = Jammed[gear];

           // Prevent a Permanent from being downgraded
            if (current.State == JamState.Permanent) return;
            if (current.State == state) return;

            current.State = state;
        }

        if (state != JamState.None)
        {
            OnJam?.Invoke(gear, Jammed[gear]);
        }
        
        OnJamStateChanged?.Invoke(gear, Jammed[gear]);
    }

    public static void Remove(LandingGear gear)
    {
        if (!gear.HasReference()) return;
        Jammed.Remove(gear);

        // Do not invoke OnJamStateChanged() as this method exists for memory clean-up, not state change
    }

    // Alias for Set(), just for semantics
    public static void Jam(LandingGear gear, JamState state)
    {
       Set(gear, state);
    }

    public static void Unjam(LandingGear gear)
    {
        Set(gear, JamState.None);
    }

    public static bool TryGet(LandingGear gear, out JamRecord data)
    {
        data = null;
        return gear != null && Jammed.TryGetValue(gear, out data);
    }

    public static bool IsJammed(LandingGear gear)
    {
        if (gear.IsAlive()) return false;
        return TryGet(gear, out JamRecord record) && record.State != JamState.None;
    }
}