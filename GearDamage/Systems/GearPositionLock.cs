using HarmonyLib;
using UnityEngine;

using NOStructuralDamage.Audio;
using NOStructuralDamage.Utils.Unity;

namespace NOStructuralDamage.GearDamage.Systems;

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

        // Enable physics
        GearPhysicsOverridePatch.Enable(_landingGear);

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

        // Disable physics
        GearPhysicsOverridePatch.Disable(_landingGear);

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