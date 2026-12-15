using HarmonyLib;

using NOStructuralDamage.Utils.Unity;

namespace NOStructuralDamage.GearDamage.Systems;

/// <summary>
/// Locks the gears physical gears in game when jammed.
/// </summary>
public class GearPositionLock(LandingGear landingGear)
{
    private readonly    LandingGear _landingGear        = landingGear; 
    private             float?      _cachedFoldSpeed;
    private             bool        _locked;
    private static readonly AccessTools.FieldRef<LandingGear, float> s_foldSpeedRef = AccessTools.FieldRefAccess<LandingGear, float>("foldSpeed");
    public void ApplyLock()
    {
        if (_locked) return;
        if (!_landingGear.IsAlive()) return;
        
        _cachedFoldSpeed = s_foldSpeedRef(_landingGear);

        // Pause animation by halting fold speed
        s_foldSpeedRef(_landingGear) = 0f;

        // Enable physics
        GearPhysicsOverridePatch.Enable(_landingGear);

        _locked = true;
    }

    public void RemoveLock()
    {
        if (!_locked) return;
        if (!_landingGear.IsAlive()) return;

        _cachedFoldSpeed ??= 1f;
        s_foldSpeedRef(_landingGear) = (float)_cachedFoldSpeed;

        // Disable physics
        GearPhysicsOverridePatch.Disable(_landingGear);

        _cachedFoldSpeed = null;

        _locked = false;
    }
}