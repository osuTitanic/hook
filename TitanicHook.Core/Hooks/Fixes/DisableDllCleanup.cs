using Harmony;
using System.Linq;
using System.Reflection;
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;

namespace TitanicHook.Core.Hooks.Fixes;

public class DisableDllCleanup : TitanicPatch
{
    private static readonly string HookName = "sh.Titanic.Hook.DisableDllCleanup";

    public DisableDllCleanup() : base(HookName)
    {
        TargetMethods = [GetTargetMethod()];
        Prefixes = [AccessTools.Method(typeof(DisableDllCleanup), nameof(Prefix))];
    }

    private static MethodInfo? GetTargetMethod()
    {
        MethodInfo? method = AssemblyUtils.CommonOrOsuTypes
            .Where(t => t.IsPublic && !t.IsNested)
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .FirstOrDefault(
                m => m.ReturnType.FullName == "System.Boolean" &&
                     m.GetParameters().Length is 1 or 2 &&
                     m.GetParameters()[0].ParameterType.FullName == "System.String" &&
                     SigScanning.GetStrings(m).Any(s => s.Contains("_cleanup")));

        return method;
    }

    private static bool Prefix(ref string __0)
    {
        Logging.HookTrigger(HookName);
        if (__0.EndsWith(".dll")) return false; // Skip the file
        return true; // Let the file delete through
    }
}
