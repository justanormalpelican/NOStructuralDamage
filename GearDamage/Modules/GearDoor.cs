using HarmonyLib;
using System.Collections.Generic;

using NOStructuralDamage.GearDamage.Systems;
using NOStructuralDamage.GearDamage.Components;

namespace NOStructuralDamage.GearDamage.Modules;

public class GearDoorBreakModule() : IGearDamageModule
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
        if (s_foldAmountRef(_landingGear) > 0.8f) return;

        if (_aircraft.speed > NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.GearDoorRipSpeed.Value))
        {
            List<LandingGear.GearDoor> gearDoors = s_gearDoorsRef(_landingGear);
            LandingGear[] landingGears = [.. LandingGearLookup.GetGears(_aircraft)];
            GearDoorHelper.BreakAll(gearDoors, landingGears);
        
            _doorsBroken = true;
        }
    }

    public void Destroy() {}
}
