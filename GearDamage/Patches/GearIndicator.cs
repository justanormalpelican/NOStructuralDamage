using BepInEx;
using HarmonyLib;
using System;

using NOStructuralDamage.GearDamage.Systems;

namespace NOStructuralDamage.GearDamage.Patches;

[HarmonyPatch(typeof(GearIndicator), "Refresh")]
public static class GearIndicatorPatch
{
    public static void Prefix(GearIndicator __instance)
    {
        if (!NOSDConfig.GearDamage.Enabled.Value) return;
        GearJamUI.UpdateGearWarningThreshold(__instance);
    }

    public static void Postfix(GearIndicator __instance)
    {
        if (!NOSDConfig.GearDamage.Enabled.Value) return;
        GearJamUI.UpdateGearJamWarning(__instance);
    }
}