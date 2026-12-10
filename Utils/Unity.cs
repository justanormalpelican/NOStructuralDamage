namespace NOStructuralDamage.Utils.Unity;

public static class UnityObjectExtensions
{
    // Use when checking if an object is alive and safe to interact with
    public static bool IsAlive(this UnityEngine.Object obj) => obj != null;

    // Use only in cleanup/OnDestroy paths to check if the C# reference exists
    public static bool HasReference(this object obj) => obj is not null;
}