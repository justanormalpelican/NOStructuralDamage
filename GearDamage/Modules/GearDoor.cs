using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;

using NOStructuralDamage.GearDamage.Components;

namespace NOStructuralDamage.GearDamage.Modules;

public class GearDoorBreakModule() : IGearDamageCompositionModule
{
    private LandingGear _landingGear;
    private Aircraft    _aircraft;
    private bool        _doorsBroken;
    private static readonly AccessTools.FieldRef<LandingGear, float>                        s_foldAmountRef     = AccessTools.FieldRefAccess<LandingGear, float>("foldAmount");
    private static readonly AccessTools.FieldRef<LandingGear, List<LandingGear.GearDoor>>   s_gearDoorsRef      = AccessTools.FieldRefAccess<LandingGear, List<LandingGear.GearDoor>>("gearDoors");
    
    public void Initialise(LandingGear landingGear, Aircraft aircraft)
    {
        _landingGear = landingGear;
        _aircraft = aircraft;
    }

    public void Tick()
    {
        if (_doorsBroken) return;
        if (s_foldAmountRef(_landingGear) > 0.85f) return;

        if (_aircraft.speed > NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.GearDoorRipSpeed.Value))
        {
            List<LandingGear.GearDoor> gearDoors = s_gearDoorsRef(_landingGear);
            GearDoor.BreakAll(gearDoors);
            _doorsBroken = true;
        }
    }

    public void Destroy() {}
}
public static class GearDoor
{
    
    public static void BreakAll(List<LandingGear.GearDoor> gearDoors)
    {
        if (gearDoors is null) return;

        foreach (LandingGear.GearDoor door in gearDoors)
        {
            Break(door);
        }
    }

    public static void Break(LandingGear.GearDoor door)
    {
        if (door == null || door.transform == null) return;

        GameObject doorObject = GetGameObject(door);
        Rigidbody parentRb = doorObject.GetComponentInParent<Rigidbody>();

        doorObject.transform.SetParent(null, true);

        if (doorObject.GetComponent<Collider>() == null)
        {
            doorObject.AddComponent<BoxCollider>();
        }

        Rigidbody doorRb = doorObject.GetComponent<Rigidbody>();
        if (doorRb == null)
        {
            doorRb = doorObject.AddComponent<Rigidbody>();
            doorRb.mass = 15f;
        }

        // Inherit velocity cause inertia exists
        if (parentRb != null)
        {
            doorRb.velocity = parentRb.velocity;
        }

        // Add spin for cool factor
        doorRb.AddForce(doorObject.transform.right * 3f, ForceMode.Impulse);
        doorRb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);

        // Clear animation to prevent transforms from LandingGear
        door.transform = null;

        // Manual cleanup
        Object.Destroy(doorObject, 60f);
        Plugin.Log.LogDebug("Broke door");
    }

    private static GameObject GetGameObject(LandingGear.GearDoor door)
    {
        return door.transform.gameObject;
    }
}