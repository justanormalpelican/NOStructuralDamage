using HarmonyLib;

using NOStructuralDamage.GearDamage.Systems;
using NOStructuralDamage.GearDamage.Components;

namespace NOStructuralDamage.GearDamage.Modules;

public enum JamState
{
    None,
    Temporary,
    Permanent
}
public class JamTrackerModule : IGearDamageModule
{
    public bool IsJammed => _jamState != JamState.None;
    private LandingGear         _landingGear;
    private Aircraft            _aircraft;
    private JamState            _jamState = JamState.None;
    private GearPositionLock    _gearPositionLock;
    private GearJamAlert        _gearJamAlert = new();
    private static readonly AccessTools.FieldRef<LandingGear, Aircraft> s_aircraftRef    = AccessTools.FieldRefAccess<LandingGear, Aircraft>("aircraft");
    private static readonly AccessTools.FieldRef<LandingGear, float>    s_foldAmountRef  = AccessTools.FieldRefAccess<LandingGear, float>("foldAmount");

    public void Initialise(LandingGear landingGear, Aircraft aircraft)
    {
        _landingGear = landingGear;
        _aircraft = aircraft;

        _gearPositionLock = new GearPositionLock(_landingGear);
        _gearJamAlert.Initialise(10f);
    }

    public void Tick()
    {
        // Prevent jamming inside wheel wells
        if (s_foldAmountRef(_landingGear) > 0.8f) return;
        
        float PermJamSpeed = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.PermJamSpeed.Value);
        float TempJamSpeed = NOSDConfig.ConvertCurrentToMs(NOSDConfig.GearDamage.TempJamSpeed.Value);

        if (_aircraft.speed > PermJamSpeed)
        {
            Jam(JamState.Permanent);
        }
        else if (_aircraft.speed > TempJamSpeed)
        {
            Jam(JamState.Temporary);
        }
        else
        {
            Unjam();
        }
    }

    public void Destroy() {}

    // Alias for Set(), just for semantics
    public void Jam(JamState state)
    {
        Set(state);
    }

    public void Unjam()
    {
        Set(JamState.None);
    }

    private void Set(JamState state)
    {
        // Prevent downgrading Permanent jams
        if (_jamState == JamState.Permanent) return;
        if (_jamState == JamState.None && state != JamState.None) OnJam();
        if (_jamState != JamState.None && state == JamState.None) OnUnjam();
        
        _jamState = state;
    }

    private void OnJam()
    {
        _gearPositionLock.ApplyLock();
        _gearJamAlert.Play();
    }

    private void OnUnjam()
    {
        _gearPositionLock.RemoveLock();
    }
}