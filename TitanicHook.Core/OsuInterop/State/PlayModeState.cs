using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using TitanicHook.Core.Helpers;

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
    }

    public bool HasReference => modeGetterReference != null;

    public int GetPlayMode()
    {
        if (!HasReference) throw new InvalidOperationException();

        object modeRaw = modeGetterReference.Invoke(null, null);
        return Convert.ToInt32(modeRaw);
    }

    private MethodInfo? modeGetterReference;
}
