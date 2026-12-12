using NOStructuralDamage.GearDamage.Systems;

namespace NOStructuralDamage.GearDamage;

public static class GearDamageModule
{
    public static void Initialise()
    {
        GearJamAlert.Initialise();
    }
}