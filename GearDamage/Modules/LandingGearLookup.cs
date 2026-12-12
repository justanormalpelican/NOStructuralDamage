using NOStructuralDamage.GearDamage.Components;
using NOStructuralDamage.GearDamage.Systems;

namespace NOStructuralDamage.GearDamage.Modules;

public class CacheLandingGearModule : IGearDamageModule
{
    private Aircraft _aircraft;
    private LandingGear _landingGear;
    public void Initialise(LandingGear landingGear, Aircraft aircraft)
    {
        _aircraft   = aircraft;
        _landingGear = landingGear;
        LandingGearLookup.AddLandingGear(aircraft, landingGear);
    }

    public void Tick() {}

    public void Destroy()
    {
        LandingGearLookup.RemoveLandingGear(_aircraft, _landingGear);
    }
}

