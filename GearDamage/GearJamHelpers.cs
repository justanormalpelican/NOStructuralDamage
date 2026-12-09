using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;

namespace NOStructuralDamage.GearDamage;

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

    public static void OnJamStateChanged(LandingGear gear, JamState _)
    {
        if (gear == null) return;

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
        if (gear == null) return;
        if (!FoldSpeeds.TryGetValue(gear, out float foldSpeed)) return;

        // Return fold speed back to normal
        FoldSpeedRef(gear) = FoldSpeeds[gear];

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
