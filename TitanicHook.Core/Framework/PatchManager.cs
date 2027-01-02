using System;
using System.Collections.Generic;
using System.Linq;

namespace TitanicHook.Core.Framework;

/// <summary>
/// Manager for patches
/// </summary>
public static class PatchManager
{
    /// <summary>
    /// Applies a patch
    /// </summary>
    /// <param name="patch">Instance of the patch</param>
    /// <returns>Whether the patch was applied successfully</returns>
    public static bool Apply(TitanicPatch patch)
    {
        // TODO: Add checks to not apply the same patch 2 times
        patch.Patch();
        AppliedPatches.Add(patch);
        return true;
    }

    /// <summary>
    /// Checks if a patch of specific type is applied
    /// </summary>
    /// <param name="patchType">Type of the patch</param>
    /// <returns></returns>
    public static bool IsPatchApplied(Type patchType)
    {
        return AppliedPatches.Any(p => p.GetType() == patchType);
    }

    private static List<TitanicPatch> AppliedPatches = [];
}
