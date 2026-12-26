// SPDX-License-Identifier: GPL-3.0-or-later
// SPDX-FileCopyrightText: 2025 Oreeeee

using System.Drawing;
using System.Linq;
using System.Reflection;
using Harmony;
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;

namespace TitanicHook.Core.Hooks.Loading;

/// <summary>
/// Hook for ExtractAssociatedIcon so osu! can grab the Hook's icon when being renamed to a .dll
/// Only to be used in TitanicHook.Loader
/// </summary>
public class ExtractIconHook : TitanicPatch
{
    private static string _hookLoaderName = null!;
    public const string HookName = "sh.Titanic.Hook.ExtractIcon";

    public ExtractIconHook(string? hookLoaderName) : base(HookName)
    {
        if (hookLoaderName == null)
            return;
        
        _hookLoaderName = hookLoaderName;

        TargetMethods = [GetTargetMethod()];
        Prefixes = [AccessTools.Method(typeof(ExtractIconHook), nameof(ExtractAssociatedIconPrefix))];
    }

    private static MethodInfo? GetTargetMethod()
    {
        // We want specifically the overload that takes System.String
        return typeof(Icon)
            .GetMethods(BindingFlags.Static | BindingFlags.Public)
            .FirstOrDefault(m => m.Name == "ExtractAssociatedIcon" &&
                                 m.GetParameters().Length == 1 &&
                                 m.GetParameters()[0].ParameterType.FullName == "System.String"
            );
    }
    
    #region Hook
    
    private static void ExtractAssociatedIconPrefix(ref string __0)
    {
        Logging.HookTrigger(HookName);
        __0 = _hookLoaderName; // Change the target icon path
    }
    
    #endregion
}
