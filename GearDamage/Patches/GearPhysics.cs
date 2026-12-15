using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace NOStructuralDamage.GearDamage.Systems;
/*
Overrides the constant 0.2f inside a LandingGear instance when
enabled to 1.01f to pass the conditional this.foldAmount < 0.2f that controls raycast physics.
*/

/// <summary>
/// Overrides the toggle to the raycast physics collider on a <see cref="LandingGear" \> via reflection.
/// </summary>
/// <param name="landingGear"></param>
[HarmonyPatch(typeof(LandingGear), "FixedUpdate")]
public static class GearPhysicsOverridePatch
{
    private static readonly HashSet<LandingGear> s_overrided                                = [];
    private static readonly FieldInfo           s_foldAmountField                           = AccessTools.Field(typeof(LandingGear), "foldAmount");
    private static readonly MethodInfo          s_getOverridedConstantIfApplicableMethod    = AccessTools.Method(
                                                                                                                    typeof(GearPhysicsOverridePatch),
                                                                                                                    nameof(GetOverridedConstantIfApplicable)
                                                                                                                );

    /// <summary>
    /// Enables the given landing gear's raycast collider check regardless of gear fold. 
    /// (game natively only enables raycast when foldAmount is < 0.2f i.e nearly extended)
    /// </summary>
    /// <param name="gear"></param>
    public static void Enable(LandingGear gear)
    {
        s_overrided.Add(gear);
    }

    /// <summary>
    /// Disables override of the given landing gear's raycast collider check.
    /// </summary>
    /// <param name="gear"></param>
    public static void Disable(LandingGear gear)
    {
        s_overrided.Remove(gear);
    }

    /// <summary>
    /// Returns 1.01f if the current constant belongs to the given <see cref="LandingGear" />.
    /// </summary>
    /// <param name="gear"></param>
    private static float GetOverridedConstantIfApplicable(LandingGear gear)
    {
        return s_overrided.Contains(gear) ? 1.01f : 0.2f; // 0.2f is the default
    }

    private static List<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);

        for (int i = 0; i < codes.Count; i++)
        {
            // Looks for ldfld LandingGear::foldAmount followed by ldc.r4 0.2
            if (
                codes[i].LoadsField(s_foldAmountField) &&
                codes [i + 1].opcode == OpCodes.Ldc_R4 &&
                (float)codes[i + 1].operand == 0.2f
            )
            {
                // Replace "ldc.r4 0.2" with "ldarg.0 (this)" and "call GetOverridedConstantIfApplicable(this)"
                codes[i + 1] = new CodeInstruction(OpCodes.Ldarg_0);
                codes.Insert(i + 2, new CodeInstruction(OpCodes.Call, s_getOverridedConstantIfApplicableMethod));
            }
        }

        return codes;
    }
}