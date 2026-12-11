using System;
using UnityEngine;
using BepInEx.Configuration;
using NOStructuralDamage.Utils.Conversion;
using NOStructuralDamage.Audio;
namespace NOStructuralDamage;


public static class NOSDConfig
{
    public static readonly SoundFileRecord[] AudioFileRegistry = [
        new SoundFileRecord("gearJammed.wav", AudioType.WAV)
    ];

    public static ConfigEntry<bool>         GlobalEnabled      { get; private set; }
    public static ConfigEntry<SpeedUnit>    SpeedUnits         { get; private set; }
    public static class GearDamage
    {
        public static ConfigEntry<bool>         Enabled                { get; internal set; }
        public static ConfigEntry<float>        MaxGearSpeed         { get; internal set; }
        public static ConfigEntry<float>        TempJamSpeed         { get; internal set; }
        public static ConfigEntry<float>        GearDoorRipSpeed    { get; internal set; }
        public static ConfigEntry<float>        PermJamSpeed         { get; internal set; }
    }

    private static SpeedUnit s_previousUnit;
    
    public static void Initialise(ConfigFile config)
    {
        GlobalEnabled = config.Bind(
            "General",
            "Enabled",
            true,
            "Enables or disables this mod."
        );

        SpeedUnits = config.Bind(
            "General",
            "Speed Unit",
            SpeedUnit.Ms,
            "Unit of measurement used across this configuration file."
        );

        GearDamage.Enabled = config.Bind(
            "Gear Damage",
            "Enabled",
            true,
            "Turns on or off gear damage effects."
        );

        GearDamage.MaxGearSpeed = config.Bind(
            "Gear Damage",
            "Maxiumum Gear Speed",
            138.9f,
            "When reaching this speed, the cockpit will issue a Raise Gear warning."
        );

        GearDamage.TempJamSpeed = config.Bind(
            "Gear Damage",
            "Jam Speed",
            166.7f,
            "Speed required for a non-severe gear jam to occur. (Non-severe jams are temporary)"
        );

        GearDamage.GearDoorRipSpeed = config.Bind(
            "Gear Damage",
            "Maximum Gear Door Speed",
            180.6f,
            "Maximum speed gear doors can withstand until they rip off."
        );

        GearDamage.PermJamSpeed = config.Bind(
            "Gear Damage",
            "Severe Jam Speed",
            194.5f,
            "Speed required for a severe jam to occur. (Severe jams are permanent)"
        );
        
        s_previousUnit = SpeedUnits.Value;
        SpeedUnits.SettingChanged += OnSpeedUnitChanged;
    }

    /// <summary>
    /// Converts the specified value to m/s from the currently selected unit (<see cref="SpeedUnits.Value" />)
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static float ConvertCurrentToMs(float value)
    {  
        return (float)UnitConversion.Convert((double)value, SpeedUnits.Value, SpeedUnit.Ms);
    }

    private static void OnSpeedUnitChanged(object sender, EventArgs e)
    {
        ConfigEntry<float>[] affectedEntries = [
            GearDamage.MaxGearSpeed,
            GearDamage.TempJamSpeed,
            GearDamage.GearDoorRipSpeed,
            GearDamage.PermJamSpeed
        ];

        foreach (ConfigEntry<float> entry in affectedEntries)
        {
            double converted = UnitConversion.Convert(
                entry.Value,
                s_previousUnit,
                SpeedUnits.Value
            );

            entry.Value = (float)Math.Round(converted, 2);
        }

        s_previousUnit = SpeedUnits.Value;
    }
}