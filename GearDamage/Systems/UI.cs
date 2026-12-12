using UnityEngine;
using UnityEngine.UI;
using NuclearOption.UIStyleSystem;
using HarmonyLib;

namespace NOStructuralDamage.GearDamage.Systems;

public static class GearJamUI
{
    private static readonly AccessTools.FieldRef<GearIndicator, Aircraft>           s_aircraftRef         = AccessTools.FieldRefAccess<GearIndicator, Aircraft>("aircraft");
    private static readonly AccessTools.FieldRef<GearIndicator, float>              s_speedLimitRef       = AccessTools.FieldRefAccess<GearIndicator, float>("speedLimit");
    private static readonly AccessTools.FieldRef<GearIndicator, Image>              s_gearIconRef         = AccessTools.FieldRefAccess<GearIndicator, Image>("gearIcon");
    public static void UpdateGearWarningThreshold(GearIndicator instance)
    {
        s_speedLimitRef(instance) = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.MaxGearSpeed.Value);
    }

    public static void UpdateGearJamWarning(GearIndicator instance)
    {
        Aircraft aircraft = s_aircraftRef(instance);
        if (!AircraftHelper.AnyGearsJammed(aircraft)) return;
        
        Image gearIcon = s_gearIconRef(instance);
        
        Plugin.Log.LogDebug("Flashing!");
        // Flash on and off every half a second
        gearIcon.color = ThemeManager.Active.ColorTheme.Alert;
        gearIcon.enabled = Mathf.Floor(Time.timeSinceLevelLoad * 2) % 2 == 0;
    }
}