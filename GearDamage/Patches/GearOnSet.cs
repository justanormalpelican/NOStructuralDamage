using HarmonyLib;
using UnityEngine;

namespace NOStructuralDamage.GearDamage.Patches;

[HarmonyPatch(typeof(LandingGear), "LandingGear_OnSetGear")]
public class GearOnSetPatch()
{
     private static readonly AccessTools.FieldRef<LandingGear, AudioSource> s_foldSoundRef = AccessTools.FieldRefAccess<LandingGear, AudioSource>("foldSoundSource");
    public static void Postfix(LandingGear __instance)
    {
        AudioSource foldSound = s_foldSoundRef(__instance);
        if (foldSound != null && foldSound.isPlaying)
        {
            foldSound.Stop();
        }
    }
}