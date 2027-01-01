using Harmony;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;
using TitanicHook.Core.OsuInterop.Types;

namespace TitanicHook.Core.Hooks.Misc;

/// <summary>
/// Hooks a function that's called when osu! wants to update the song.
/// It's additionally providing an event that's fired when osu! updates the song.
/// </summary>
public class SongStatusUpdateHook : TitanicPatch
{
    public delegate void SongUpdateHandler(SongData data);
    public static event SongUpdateHandler? OnSongUpdate; // I didn't want this event handler to be static, but it needs to be fired from the Prefix and Harmony prefixes need to be static

    public const string HookName = "sh.Titanic.Hook.SongStatusUpdateHook";

    public SongStatusUpdateHook() : base(HookName)
    {
        TargetMethods = [GetTargetMethod()];
        Prefixes = [AccessTools.Method(typeof(SongStatusUpdateHook), nameof(Prefix))];
    }

    private static MethodInfo? GetTargetMethod()
    {
        MethodInfo? method = AssemblyUtils.OsuTypes
            .Where(
            t => t.IsClass && t.IsNotPublic && t.IsAbstract && t.IsSealed &&
            t.GetMethods(BindingFlags.Static | BindingFlags.NonPublic).Length == 7)
            .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.NonPublic))
            .Where(m => m.ReturnType.FullName == "System.Void" && m.GetParameters().Length == 5
            && SigScanning.GetStrings(m).Length == 0)
            .FirstOrDefault();

        return method;
    }

    private static void Prefix(ref string __1, ref string __2, ref string __3, ref string __4)
    {
        Logging.HookTrigger(HookName);

        if (OnSongUpdate != null)
            OnSongUpdate(new SongData(__1, __2, __3, __4));
    }
}
