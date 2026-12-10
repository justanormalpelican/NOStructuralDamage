using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.IO;

using NOStructuralDamage.Audio;
using NOStructuralDamage.GearDamage;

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
    internal static string                          BaseDirectory;
    private async void Awake()
    {
        Log = Logger;
        BaseDirectory = Path.GetDirectoryName(Info.Location);
        NOSDConfig.Initialise(Config);
        if (!NOSDConfig.GLOBAL_ENABLED.Value) return;

        await CustomSounds.Initalise(NOSDConfig.AudioFileRegistry);

        GearDamageModule.Initalise();
        
        Log.LogInfo("NOStructuralDamage loaded.");

        var harmony = new Harmony("com.justanormaldog.NOStructuralDamage");
        harmony.PatchAll();
    }
}

