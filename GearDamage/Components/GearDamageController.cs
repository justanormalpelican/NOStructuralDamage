using BepInEx;
using HarmonyLib;
using UnityEngine;
using System;

using NOStructuralDamage.GearDamage.Modules;
using System.Collections.Generic;
using NOStructuralDamage.Utils.Unity;

namespace NOStructuralDamage.GearDamage.Components;

// it's so beautiful...

public interface IGearDamageCompositionModule
{
    public void Initialise(LandingGear landingGear, Aircraft aircraft);
    public void Tick();
    public void Destroy();
}
public class GearDamageController : MonoBehaviour
{
    private static readonly AccessTools.FieldRef<LandingGear, Aircraft> s_aircraftRef    = AccessTools.FieldRefAccess<LandingGear, Aircraft>("aircraft");
    private LandingGear                         _landingGear;
    private Aircraft                            _aircraft;
    private List<IGearDamageCompositionModule>  _modules = [];
    private JamTrackerModule                    _jamModule;
    public bool IsJammed => _jamModule?.IsJammed ?? false;

    public void Initialise(List<IGearDamageCompositionModule> modules)
    {
        _landingGear = GetComponent<LandingGear>();
        _aircraft = s_aircraftRef(_landingGear);

        foreach (IGearDamageCompositionModule module in modules)
        {
            Plugin.Log.LogInfo($"[DEBUG] Controller initialised! Aircraft is null? {_aircraft == null}");
            module.Initialise(_landingGear, _aircraft);
            _modules.Add(module);
        }

        _jamModule = GetModule<JamTrackerModule>();
    }

    private void FixedUpdate()
    {
        if (!NOSDConfig.GearDamage.Enabled.Value) return;
        if (!_aircraft.IsAlive()) return;

        foreach (IGearDamageCompositionModule module in _modules)
        {
            module.Tick();
        }
    }

    private void OnDestroy()
    {
        foreach (IGearDamageCompositionModule module in _modules)
        {
            module.Destroy();
        }
    }

    public T GetModule<T>() where T : class, IGearDamageCompositionModule
    {
        for (int i = 0; i < _modules.Count; i++)
        {
            if (_modules[i] is T module)
            {
                return module;
            }
        }

        return null;
    }
}

