using Harmony;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;

namespace TitanicHook.Core.Hooks.Fixes;

/// <summary>
/// Sets a correct value for the Accept-Encoding header for clients that don't support gzip responses.
/// 2008 clients used to lie in the header and stated gzip support despite not being able to read them.
/// This used to somehow work back in the day, but nowadays things like Cloudflare will get in the way.
/// </summary>
public class DisableResponseCompression : TitanicPatch
{
    private static readonly string HookName = "sh.Titanic.Hook.DisableResponseCompression";

    public DisableResponseCompression() : base(HookName)
    {
        TargetMethods = [GetTargetMethod()];
        Transpilers = [AccessTools.Method(typeof(DisableResponseCompression), nameof(Transpiler))];
    }

    private static MethodInfo? GetTargetMethod()
    {
        MethodInfo? method = AssemblyUtils.CommonOrOsuTypes
            .Where(t => t.IsClass && t.BaseType is not null && t.BaseType != typeof(object))
            .SelectMany(t => t.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic))
            .Where(m => m.ReturnType.FullName == "System.Void" && m.GetParameters().Length == 3 && SigScanning.GetStrings(m).Any(s => s == "gzip, deflate"))
            .FirstOrDefault();

        return method;
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (CodeInstruction instruction in ObfHelper.DecAllStrings(instructions))
        {
            if (instruction.opcode == OpCodes.Ldstr && instruction.operand is string s && s == "gzip, deflate")
                instruction.operand = "identity"; // identity inside Accept-Encoding explicitly states that we want a raw, uncompressed response

            yield return instruction;
        }
    }
}
