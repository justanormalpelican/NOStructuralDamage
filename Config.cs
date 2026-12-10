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

    public static ConfigEntry<bool>         GLOBAL_ENABLED      { get; private set; }
    public static ConfigEntry<SpeedUnit>    SPEED_UNITS         { get; private set; }
    public static class GearDamage
    {
        public static ConfigEntry<bool>         ENABLED                { get; internal set; }
        public static ConfigEntry<float>        MAX_GEAR_SPEED         { get; internal set; }
        public static ConfigEntry<float>        TEMP_JAM_SPEED         { get; internal set; }
        public static ConfigEntry<float>        GEAR_DOOR_RIP_SPEED    { get; internal set; }
        public static ConfigEntry<float>        PERM_JAM_SPEED         { get; internal set; }
    }

    private static SpeedUnit _previousUnit;
    
    public static void Initialise(ConfigFile config)
    {
        GLOBAL_ENABLED = config.Bind(
            "General",
            "Enabled",
            true,
            "Enables or disables this mod."
        );

        SPEED_UNITS = config.Bind(
            "General",
            "Speed Unit",
            SpeedUnit.Ms,
            "Unit of measurement used across this configuration file."
        );

        GearDamage.ENABLED = config.Bind(
            "Gear Damage",
            "Enabled",
            true,
            "Turns on or off gear damage effects."
        );

        GearDamage.MAX_GEAR_SPEED = config.Bind(
            "Gear Damage",
            "Maxiumum Gear Speed",
            138.9f,
            "When reaching this speed, the cockpit will issue a Raise Gear warning."
        );

        GearDamage.TEMP_JAM_SPEED = config.Bind(
            "Gear Damage",
            "Jam Speed",
            166.7f,
            "Speed required for a non-severe gear jam to occur. (Non-severe jams are temporary)"
        );

        GearDamage.GEAR_DOOR_RIP_SPEED = config.Bind(
            "Gear Damage",
            "Maximum Gear Door Speed",
            180.6f,
            "Maximum speed gear doors can withstand until they rip off."
        );

        GearDamage.PERM_JAM_SPEED = config.Bind(
            "Gear Damage",
            "Severe Jam Speed",
            194.5f,
            "Speed required for a severe jam to occur. (Severe jams are permanent)"
        );
        
        _previousUnit = SPEED_UNITS.Value;
        SPEED_UNITS.SettingChanged += OnSpeedUnitChanged;
    }

    /// <summary>
    /// Converts the specified value to m/s from the currently selected unit (<see cref="SPEED_UNITS.Value" />)
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static float ConvertCurrentToMs(float value)
    {  
        return (float)UnitConversion.Convert((double)value, SPEED_UNITS.Value, SpeedUnit.Ms);
    }

    private static void OnSpeedUnitChanged(object sender, EventArgs e)
    {
        ConfigEntry<float>[] affectedEntries = [
            GearDamage.MAX_GEAR_SPEED,
            GearDamage.TEMP_JAM_SPEED,
            GearDamage.GEAR_DOOR_RIP_SPEED,
            GearDamage.PERM_JAM_SPEED
        ];

        foreach (ConfigEntry<float> entry in affectedEntries)
        {
            double converted = UnitConversion.Convert(
                entry.Value,
                _previousUnit,
                SPEED_UNITS.Value
            );

            entry.Value = (float)Math.Round(converted, 2);
        }

        _previousUnit = SPEED_UNITS.Value;
    }
}