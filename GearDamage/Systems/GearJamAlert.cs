using UnityEngine;

using NOStructuralDamage.Audio;

namespace NOStructuralDamage.GearDamage.Systems;

public class GearJamAlert
{
    
    private static  AudioClip       s_gearJammedAudio;
    private         float           _lastJam;
    private         float           _cooldown;
    public void Initialise(float cooldown)
    {
        _lastJam = -cooldown;
        _cooldown = cooldown;

        s_gearJammedAudio = CustomSounds.Get("gearJammed");
    }

    public void Play()
    {
        if (s_gearJammedAudio is null) return;

        if (Time.timeSinceLevelLoad - _lastJam > _cooldown)
        {
            _lastJam = Time.timeSinceLevelLoad;
            SoundManager.PlayInterfaceOneShot(s_gearJammedAudio);
        }
    }
}