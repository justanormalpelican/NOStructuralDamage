namespace NOStructuralDamage.Utils.Unity;

/*
The distinction between IsAlive and HasReference boils down to "object is null" and
"object == null".

is null bypasses Unity's equality overloads and therefore still returns true when a Unity object
has been destroyed but its C# wrapper has not been cleaned up by the GC.

== null will return true only when an object is alive.

Therefore, whilst is null is standard practice outside of Unity, inside we use == null.

Nonetheless, for cleanup methods we still want to use "is null" to prevent denying cleanup of already
destroyed Unity objects. If an object that is destroyed goes through a cleanup method, "== null" will return true
and deny cleanup whilst is null would allow cleanup as long as the GC has not done its dusting. This can be useful
for post fixes that apply after an object has been destroyed.

Anyways that's the end of my spiel.
*/
public static class UnityObjectExtensions
{
    // Use when checking if an object is alive and safe to interact with
    public static bool IsAlive(this UnityEngine.Object obj) => obj != null;

    // Use only in cleanup/OnDestroy paths to check if the C# reference exists
    public static bool HasReference(this object obj) => obj is not null;
}