using HarmonyLib;
using UnityEngine;

using NOStructuralDamage.GearDamage.Modules;
using System.Collections.Generic;
using NOStructuralDamage.Utils.Unity;

namespace NOStructuralDamage.GearDamage.Components;

// it's so beautiful...

public interface IGearDamageModule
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
    private List<IGearDamageModule>  _modules = [];
    private JamTrackerModule                    _jamModule;
    public bool IsJammed => _jamModule?.IsJammed ?? false;

    public void Initialise(List<IGearDamageModule> modules)
    {
        _landingGear = GetComponent<LandingGear>();
        _aircraft = s_aircraftRef(_landingGear);

        foreach (IGearDamageModule module in modules)
        {
            module.Initialise(_landingGear, _aircraft);
            _modules.Add(module);
        }

        _jamModule = GetModule<JamTrackerModule>();
    }

    private void FixedUpdate()
    {
        if (!NOSDConfig.GearDamage.Enabled.Value) return;
        if (!_aircraft.IsAlive()) return;

        foreach (IGearDamageModule module in _modules)
        {
            module.Tick();
        }
    }

    private void OnDestroy()
    {
        foreach (IGearDamageModule module in _modules)
        {
            module.Destroy();
        }
    }

    public T GetModule<T>() where T : class, IGearDamageModule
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

