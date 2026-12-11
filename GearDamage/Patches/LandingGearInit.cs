using BepInEx;
using HarmonyLib;
using System;

using NOStructuralDamage.GearDamage.Modules;
using NOStructuralDamage.GearDamage.Components;
using NOStructuralDamage.Utils.Unity;

namespace NOStructuralDamage.GearDamage.Patches;

[HarmonyPatch(typeof(LandingGear), "Awake")]
public static class LandingGearInitPatch
{
    static void Postfix(LandingGear __instance)
    {
        Plugin.Log.LogInfo($"[DEBUG] LandingGearInitPatch fired on {__instance.name}");
        if (!__instance.gameObject.GetComponent<GearDamageController>().IsAlive())
        {
            GearDamageController controller = __instance.gameObject.AddComponent<GearDamageController>();
            controller.Initialise(
                [
                    new GearDoorBreakModule(),
                    new JamTrackerModule()
                ]
            );
        }
    }
}