using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using System;
using System.Diagnostics.CodeAnalysis;

using NOStructuralDamage.Utils.Unity;
using NOStructuralDamage.GearDamage.Components;
using NOStructuralDamage.Audio;

namespace NOStructuralDamage.GearDamage.Modules;

public enum JamState
{
    None,
    Temporary,
    Permanent
}
public class JamTrackerModule : IGearDamageCompositionModule
{
    public bool IsJammed => _jamState != JamState.None;
    private LandingGear _landingGear;
    private Aircraft    _aircraft;
    private JamState    _jamState = JamState.None;
    private GearPositionLock _gearPositionLock;
    private static readonly AccessTools.FieldRef<LandingGear, Aircraft> s_aircraftRef    = AccessTools.FieldRefAccess<LandingGear, Aircraft>("aircraft");
    private static readonly AccessTools.FieldRef<LandingGear, float>    s_foldAmountRef  = AccessTools.FieldRefAccess<LandingGear, float>("foldAmount");

    public void Initialise(LandingGear landingGear, Aircraft aircraft)
    {
        _landingGear = landingGear;
        _aircraft = aircraft;

        _gearPositionLock = new GearPositionLock(_landingGear);
    }

    public void Tick()
    {
        // Prevent jamming inside wheel wells
        if (s_foldAmountRef(_landingGear) > 0.85f) return;
        
        float PermJamSpeed = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.PermJamSpeed.Value);
        float TempJamSpeed = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.TempJamSpeed.Value);

        if (Time.frameCount % 100 == 0)
        {
            Plugin.Log.LogInfo($"[DEBUG] Tick running! Speed: {_aircraft.speed}, Fold: {s_foldAmountRef(_landingGear)}, Jammed: {IsJammed}");
        }
        
        if (_aircraft.speed > PermJamSpeed)
        {
            Jam(JamState.Permanent);
        }
        else if (_aircraft.speed > TempJamSpeed)
        {
            Jam(JamState.Temporary);
        }
        else
        {
            Unjam();
        }

        if (IsJammed)
        {
            _gearPositionLock.ApplyLock();
        }
        else
        {
            _gearPositionLock.RemoveLock();
        }
    }

    public void Destroy() {}

    // Alias for Set(), just for semantics
    public void Jam(JamState state)
    {
        Set(state);
    }

    public void Unjam()
    {
        Set(JamState.None);
    }

    private void Set(JamState state)
    {
        // Prevent downgrading Permanent jams
        if (_jamState == JamState.Permanent) return;
        if (_jamState == JamState.None && state != JamState.None) OnJam();
        
        _jamState = state;
    }

    private static void OnJam()
    {
        GearJamAlert.Play();
    }
}


/// <summary>
/// Locks the gears physical gears in game when jammed.
/// </summary>
public class GearPositionLock(LandingGear landingGear)
{
    private readonly    LandingGear _landingGear        = landingGear; 
    private             float?      _cachedFoldSpeed;
    private             bool        _locked;
    static readonly AccessTools.FieldRef<LandingGear, float> s_foldSpeedRef = AccessTools.FieldRefAccess<LandingGear, float>("foldSpeed");
    static readonly AccessTools.FieldRef<LandingGear, AudioSource> s_foldSoundRef = AccessTools.FieldRefAccess<LandingGear, AudioSource>("foldSoundSource");

    public void ApplyLock()
    {
        if (_locked) return;
        if (!_landingGear.IsAlive()) return;
        
        _cachedFoldSpeed = s_foldSpeedRef(_landingGear);

        // Pause animation by halting fold speed
        s_foldSpeedRef(_landingGear) = 0f;

        // Violates separation of concerns even if slightly but rules are meant to be broken
        AudioSource foldSound = s_foldSoundRef(_landingGear);
        if (foldSound != null && foldSound.isPlaying)
        {
            foldSound.Stop();
        }
        
        _locked = true;
    }

    public void RemoveLock()
    {
        if (!_locked) return;
        if (!_landingGear.IsAlive()) return;

        _cachedFoldSpeed ??= 1f;
        s_foldSpeedRef(_landingGear) = (float)_cachedFoldSpeed;

        _cachedFoldSpeed = null;

        _locked = false;
    }

}

public static class GearJamAlert
{
    
    private static          AudioClip       s_gearJammedAudio;
    private static          float           s_lastJam       = -s_cooldown;
    private const           int             s_cooldown      = 60;
    public static void Initialise()
    {
        s_gearJammedAudio = CustomSounds.Get("gearJammed");
    }

    public static void Play()
    {
        if (s_gearJammedAudio is null) return;

        if (Time.time - s_lastJam > s_cooldown)
        {
            s_lastJam = Time.time;
            SoundManager.PlayInterfaceOneShot(s_gearJammedAudio);
        }
    }
}