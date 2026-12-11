using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;

using NOStructuralDamage.GearDamage.Components;
using NOStructuralDamage.Utils.Unity;


namespace NOStructuralDamage.GearDamage.Systems;

public static class AircraftHelper
{
    public static bool AnyGearsJammed(Aircraft aircraft)
    {
        if (!aircraft.IsAlive()) return false;

        GearDamageController[] controllers = aircraft.GetComponentsInChildren<GearDamageController>();
        if (controllers == null) return false;

        foreach (GearDamageController controller in controllers)
        {
            if (controller.IsJammed)
            {
                return true;
            }
        }

        return false;
    }
}