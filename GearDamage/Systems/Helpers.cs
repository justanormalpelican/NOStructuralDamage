using UnityEngine;
using System.Collections.Generic;

using NOStructuralDamage.Utils.Unity;


namespace NOStructuralDamage.GearDamage.Systems;

public static class AircraftHelper
{
    public static bool AnyGearsJammed(Aircraft aircraft)
    {
        if (!aircraft.IsAlive()) return false;

        List<LandingGear> gears = LandingGearLookup.GetGears(aircraft);

        if (gears == null) {
            return false;
        }

        foreach (LandingGear gear in gears)
        {
            if (gear.IsJammed())
            {
                Plugin.Log.LogDebug("Gear is jammed.");
                return true;
            }
        }

        return false;
    }
}

public static class GearDoorHelper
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
    }

    private static GameObject GetGameObject(LandingGear.GearDoor door)
    {
        return door.transform.gameObject;
    }
}