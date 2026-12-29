using Harmony;
using System.Linq;
using System.Reflection;
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;

namespace TitanicHook.Core.Hooks.Fixes;

/// <summary>
/// Removes some assembly resolve handler that seems to be related to auto-repair but in reality it causes issues
/// </summary>
public class RemoveAssemblyResolveHandler : TitanicPatch
{
    private static readonly string HookName = "sh.Titanic.Hook.RemoveAssemblyResolveHandler";
    public RemoveAssemblyResolveHandler() : base(HookName)
    {
        TargetMethods = [GetTargetMethod()];
        Prefixes = [AccessTools.Method(typeof(RemoveAssemblyResolveHandler), nameof(Prefix))];
    }

    private static MethodInfo? GetTargetMethod()
    {
        MethodInfo? method = AssemblyUtils.OsuAssembly
            .EntryPoint
            .DeclaringType
            .GetMethods(BindingFlags.NonPublic | BindingFlags.Static)
            .Where(m => m.ReturnType.FullName == "System.Reflection.Assembly" && m.GetParameters().Length == 2)
            .FirstOrDefault();

        return method;
    }

    private static bool Prefix() => false;
}
