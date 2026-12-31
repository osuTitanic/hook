// SPDX-License-Identifier: GPL-3.0-or-later
// SPDX-FileCopyrightText: 2025 Oreeeee

using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Harmony;
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;

namespace TitanicHook.Core.Hooks.Misc;

public class StartProcessHook : TitanicPatch
{
    public const string HookName = "sh.Titanic.Hook.StartProcess";
    
    /// <summary>
    /// Regex for the copyright link
    /// </summary>
    private static readonly Regex CopyrightRegex = new Regex(@"^https?:\/\/osu\.ppy\.sh\/?$");
    
    public StartProcessHook() : base(HookName)
    {
        TargetMethods = [GetTargetMethod()];
        Prefixes = [AccessTools.Method(typeof(StartProcessHook), nameof(ProcessStartPrefix))];
    }

    private static MethodInfo? GetTargetMethod()
    {
        return typeof(Process)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.Name == "Start" &
                                 m.GetParameters().Length == 1 &&
                                 m.GetParameters()[0].ParameterType.FullName == "System.Diagnostics.ProcessStartInfo");
    }

    #region Hook

    private static bool ProcessStartPrefix(ref ProcessStartInfo __0)
    {
        Logging.HookTrigger(HookName);

        // osu! restarts
        if (__0.FileName == "osu!.exe")
        {
            __0.FileName = Process.GetCurrentProcess().ProcessName + ".exe"; // Handles both cases of Hook being loaded through launcher (the args are spoofed) or through injector
            __0.Arguments = "-go"; // Note: osu!-provided arguments won't get passed to the child, however I think it's doesn't ever need to
            goto original;
        }
        
        // Do not replace the link for copyright button
        if (CopyrightRegex.IsMatch(__0.FileName)) goto original;
        
        if (__0.FileName.Contains("ppy.sh")) // TODO: Make regex check for URLs
        {
            __0.FileName = __0.FileName.Replace("ppy.sh", EntryPoint.Config.ServerName);
        }

    original:
        return true;
    }

    #endregion
}
