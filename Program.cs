using BepInEx;
using HarmonyLib;
using UnityEngine;

/*
    NOStructuralDamage
    Features:
        * Decreases G-structural limits for wings/struts
        * Jams gears at high speeds
        * Introduces overspeed structural damage
*/

namespace NOStructuralDamage;

[BepInPlugin("com.justanormaldog.NOStructuralDamage", "NOStructuralDamage", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    internal static BepInEx.Logging.ManualLogSource Log;
    private void Awake()
    {
        NOSDConfig.Initialise(Config);

        if (!NOSDConfig.GLOBAL_ENABLED.Value) return;

        Log = Logger;
        Log.LogInfo("NOStructural Damage loaded.");

        var harmony = new Harmony("com.justanormaldog.NOStructuralDamage");
        harmony.PatchAll();
    }
}

