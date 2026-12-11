using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;

namespace NOStructuralDamage.GearDamage.Systems;

public static class GearDoorBreak
{
    public static void Initialise()
    {
        LandingGearOverspeed.OnMaxGearDoorSpeedExceeded += OnMaxGearDoorSpeedExceeded;
    }

    public static void OnMaxGearDoorSpeedExceeded(LandingGear gear)
    {
        GearDoor.BreakAll(gear);
    }
}
public static class GearDoor
{
    static readonly AccessTools.FieldRef<LandingGear, List<LandingGear.GearDoor>> GearDoorsRef = AccessTools.FieldRefAccess<LandingGear, List<LandingGear.GearDoor>>("gearDoors");
    public static void BreakAll(LandingGear gear)
    {
        List<LandingGear.GearDoor> gearDoors = GearDoorsRef(gear);

        if (gearDoors is null) return;

        foreach (LandingGear.GearDoor door in gearDoors)
        {
            Break(door);
        }
    }

    public static void Break(LandingGear.GearDoor door)
    {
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

        // Slight spin for coolness factor
        // doorRb.AddForce(doorObject.transform.right * 3f, ForceMode.Impulse);
        // doorRb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);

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