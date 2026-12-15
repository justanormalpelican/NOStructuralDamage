using UnityEngine;
using System.Collections.Generic;

using NOStructuralDamage.Utils.Unity;
using System.Threading.Tasks;
using System.Linq;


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
                return true;
            }
        }

        return false;
    }
}

public static class GearDoorHelper
{
    
    public static void BreakAll(List<LandingGear.GearDoor> gearDoors, LandingGear[] landingGears)
    {
        if (gearDoors is null) return;

        foreach (LandingGear.GearDoor door in gearDoors)
        {
            Break(door, landingGears);
        }
    }

    public static void Break(LandingGear.GearDoor door, LandingGear[] landingGears)
    {
        if (door == null || door.transform == null) return;

        GameObject doorObject = GetGameObject(door);
        Rigidbody parentRb = doorObject.GetComponentInParent<Rigidbody>();
        Collider doorCollider = doorObject.GetComponent<Collider>();

        doorObject.transform.SetParent(null, true);

        if (doorObject.GetComponent<Collider>() == null)
        {
            doorCollider = doorObject.AddComponent<BoxCollider>();
        }

        Rigidbody doorRb = doorObject.GetComponent<Rigidbody>();
        if (doorRb == null)
        {
            doorRb = doorObject.AddComponent<Rigidbody>();
            doorRb.mass = 15f;
        }

        // Smooth out jitter to prevent rubber banding
        doorRb.interpolation = RigidbodyInterpolation.Interpolate;

        doorRb.drag = 0.05f;
        doorRb.angularDrag = 0.05f;
        doorRb.sleepThreshold = 0f;
        doorRb.useGravity = true;

        if (parentRb != null)
        {
            doorRb.velocity = parentRb.velocity;
            doorRb.angularVelocity = parentRb.angularVelocity;
        }

        // Add spin for cool factor
        Transform aircraftRoot = doorObject.transform.root;

        Vector3 outwardFromPlane = (doorObject.transform.position - aircraftRoot.position).normalized;
        Vector3 movementDir = (outwardFromPlane - aircraftRoot.up).normalized;

        doorRb.AddForce(movementDir * 3f, ForceMode.Impulse);
        doorRb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);

        // // Ignore collisions to prevent ripping gears off (which is impossible for gear doors in real life but in-game it can)
        
        Collider[] gearColliders = [.. landingGears.Select(gear => gear.GetComponentInChildren<Collider>(true))];
        IgnoreCollisions(doorCollider, gearColliders);

        // Clear animation to prevent transforms from LandingGear
        door.transform = null;

        // Manual cleanup
        Object.Destroy(doorObject, 60f);
    }

    private static void IgnoreCollisions(Collider col, Collider[] cols)
    {
        foreach (Collider collider in cols)
        {
            if (!collider.IsAlive() || !col.IsAlive()) continue;
            
            Physics.IgnoreCollision(col, collider, true); 
        }
    }

    private static GameObject GetGameObject(LandingGear.GearDoor door)
    {
        return door.transform.gameObject;
    }
}