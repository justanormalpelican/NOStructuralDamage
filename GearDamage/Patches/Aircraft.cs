using HarmonyLib;

using NOStructuralDamage.GearDamage.Systems;

namespace NOStructuralDamage.GearDamage.Patches;

[HarmonyPatch(typeof(Aircraft), "OnDestroy")]
public static class AircraftDestroyPatch
{
    public static void Prefix(Aircraft __instance)
    {
        LandingGearLookup.RemoveAircraft(__instance);
    }
}