using NOStructuralDamage.GearDamage.Components;

namespace NOStructuralDamage;

public static class LandingGearExtensions
{
    public static bool IsJammed(this LandingGear gear)
    {
        if (gear == null) return false;
        return gear.TryGetComponent(out GearDamageController controller) && controller.IsJammed;
    }
}