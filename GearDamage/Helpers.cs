using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;

using NOStructuralDamage.Utils.Unity;
using NOStructuralDamage.Audio;

namespace NOStructuralDamage.GearDamage.Systems;

/*
    you know when you look at your code and think its the most beautiful thing you've concepted but wake up the next morning to a pile of dogshit?
    that's exactly how im feeling rn...
*/

/// <summary>
/// Locks the gears physical gears in game when jammed.
/// </summary>
public static class GearPositionLockHelper
{
    private static readonly Dictionary<LandingGear, float> FoldSpeeds = [];
    static readonly AccessTools.FieldRef<LandingGear, float> FoldSpeedRef = AccessTools.FieldRefAccess<LandingGear, float>("foldSpeed");
    static readonly AccessTools.FieldRef<LandingGear, AudioSource> FoldSoundRef = AccessTools.FieldRefAccess<LandingGear, AudioSource>("foldSoundSource");

    public static void Initalise()
    {
        JamTracker.OnJamStateChanged += OnJamStateChanged;
    }

    public static void OnJamStateChanged(LandingGear gear, JamRecord _)
    {
        if (!gear.IsAlive()) return;

        if (JamTracker.IsJammed(gear))
        {
            // Only store foldSpeed when first jammed
            if (!FoldSpeeds.ContainsKey(gear))
            {
                FoldSpeeds[gear] = FoldSpeedRef(gear);
                ApplyLock(gear);
            }
        }
        else
        {
            Remove(gear);
        }
    }

    public static void Remove(LandingGear gear)
    {
        if (!gear.HasReference()) return;
        if (!FoldSpeeds.TryGetValue(gear, out float foldSpeed)) return;

        // Return fold speed back to normal
        if (gear.IsAlive()) FoldSpeedRef(gear) = foldSpeed;

        FoldSpeeds.Remove(gear);
    }

    public static void ApplyLock(LandingGear gear)
    {
        if (gear != null && FoldSpeeds.TryGetValue(gear, out float _))
        {
            // Pause animation by halting fold speed
            FoldSpeedRef(gear) = 0f;

            // Violates separation of concerns even if slightly but rules are meant to be broken
            AudioSource foldSound = FoldSoundRef(gear);
            if (foldSound != null && foldSound.isPlaying)
            {
                foldSound.Stop();
            }
        }
    }
}

/// <summary>
/// Associates aircraft with their landing gears for O(1) lookups.
/// </summary>
public static class AircraftLandingGearLookup
{
    private static readonly Dictionary<Aircraft, List<LandingGear>> _table = [];

    public static void AddAircraft(Aircraft aircraft)
    {
        if (!aircraft.IsAlive()) return;
        if (_table.ContainsKey(aircraft)) return;
        
        _table.Add(aircraft, []);
    }

    public static void AddLandingGear(Aircraft aircraft, LandingGear gear)
    {
        if (!aircraft.IsAlive() || !gear.IsAlive()) return;

        if (!_table.TryGetValue(aircraft, out List<LandingGear> gears))
        {
            gears = [];
            _table.Add(aircraft, gears);
        }

        if (!gears.Contains(gear))
        {
            gears.Add(gear);
        }
    }

    public static void RemoveAircraft(Aircraft aircraft)
    {
        if (!aircraft.HasReference()) return;
        _table.Remove(aircraft);
    }

    public static void RemoveLandingGear(Aircraft aircraft, LandingGear gear)
    {
        if (!aircraft.HasReference() || !gear.HasReference()) return;

        if (!_table.TryGetValue(aircraft, out List<LandingGear> gears)) return;

        gears.Remove(gear);
    }

    public static List<LandingGear> GetGears(Aircraft aircraft)
    {
        if (!aircraft.IsAlive()) return [];
        return _table.GetValueOrDefault(aircraft, []);
    }
}

public static class AircraftHelper
{
    public static bool AnyGearsJammed(Aircraft aircraft)
    {
        List<LandingGear> gears = AircraftLandingGearLookup.GetGears(aircraft);
        if (gears == null) return false;

        foreach (LandingGear gear in gears)
        {
            if (gear != null && JamTracker.IsJammed(gear))
            {
                return true;
            }
        }

        return false;
    }
}

public static class GearJamAlert
{
    
    private static          AudioClip       GearJammedAudio;
    private static          float           _lastJam        = -COOLDOWN;
    private const           int             COOLDOWN        = 60;
    public static void Initalise()
    {
        GearJammedAudio = CustomSounds.Get("gearJammed");
        JamTracker.OnJam += OnJam;
    }

    private static void OnJam(LandingGear _, JamRecord __)
    {
        if (Time.time - _lastJam > COOLDOWN)
        {
            _lastJam = Time.time;
            SoundManager.PlayInterfaceOneShot(GearJammedAudio);
        }
    }
}