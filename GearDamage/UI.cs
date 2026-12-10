using UnityEngine;
using UnityEngine.UI;
using NuclearOption.UIStyleSystem;
using HarmonyLib;

namespace NOStructuralDamage.GearDamage.Systems;

public static class GearJamUI
{
    private static readonly AccessTools.FieldRef<GearIndicator, Aircraft>           AircraftRef         = AccessTools.FieldRefAccess<GearIndicator, Aircraft>("aircraft");
    private static readonly AccessTools.FieldRef<GearIndicator, float>              SpeedLimitRef       = AccessTools.FieldRefAccess<GearIndicator, float>("speedLimit");
    private static readonly AccessTools.FieldRef<GearIndicator, Image>              GearIconRef         = AccessTools.FieldRefAccess<GearIndicator, Image>("gearIcon");
    public static void UpdateGearWarningThreshold(GearIndicator __instance)
    {
        SpeedLimitRef(__instance) = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.MAX_GEAR_SPEED.Value);
    }

    public static void UpdateGearJamWarning(GearIndicator __instance)
    {
        Aircraft aircraft = AircraftRef(__instance);
        if (!AircraftHelper.AnyGearsJammed(aircraft)) return;
        
        Image gearIcon = GearIconRef(__instance);
    
        // Flash on and off every half a second
        gearIcon.color = ThemeManager.Active.ColorTheme.Alert;
        gearIcon.enabled = Mathf.Floor(Time.timeSinceLevelLoad * 2) % 2 == 0;
    }
}