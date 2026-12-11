using NOStructuralDamage.GearDamage.Systems;

namespace NOStructuralDamage.GearDamage;

public static class GearDamageModule
{
    public static void Initalise()
    {
        GearPositionLockHelper.Initalise();
        GearJamAlert.Initalise();
        GearDoorBreak.Initialise();
    }
}