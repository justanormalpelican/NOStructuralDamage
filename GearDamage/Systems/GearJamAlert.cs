using UnityEngine;

using NOStructuralDamage.Audio;

namespace NOStructuralDamage.GearDamage.Systems;

public static class GearJamAlert
{
    
    private static          AudioClip       s_gearJammedAudio;
    private static          float           s_lastJam       = -s_cooldown;
    private const           float           s_cooldown      = 10f;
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