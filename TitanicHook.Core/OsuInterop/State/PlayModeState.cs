using Harmony;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using TitanicHook.Core.Helpers;
using TitanicHook.Core.OsuInterop.Types;

namespace TitanicHook.Core.OsuInterop.State;

/// <summary>
/// Extracts the play mode (standard, taiko, catch, mania)
/// </summary>
public class PlayModeState
{
    public PlayModeState() {
        modeGetterReference = AssemblyUtils.OsuTypes
        .Where(t => t.IsClass && t.IsNotPublic && t.BaseType != null)
        .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.NonPublic))
        .Where(m => m.GetParameters().Length == 0 && m.ReturnType.FullName == "osu_common.PlayModes")
        .FirstOrDefault();

        if (modeGetterReference != null)
            modeGetterFunction = MethodInvoker.GetHandler(modeGetterReference);
    }

    public bool HasReference => modeGetterReference != null;

    public PlayModes GetPlayMode()
    {
        if (!HasReference) throw new InvalidOperationException();

        return (PlayModes)modeGetterFunction(null, []);
    }

    private FastInvokeHandler modeGetterFunction;
    private MethodInfo? modeGetterReference;
}
