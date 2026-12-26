using System.Collections.Generic;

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
    /// <param name="condition">Whether to apply the patch</param>
    /// <returns>Whether the patch was applied successfully</returns>
    public static bool Apply(TitanicPatch patch, bool condition = true)
    {
        if (!condition) return false;
        // TODO: Add checks to not apply the same patch 2 times
        patch.Patch();
        AppliedPatches.Add(patch);
        return true;
    }

    public static List<TitanicPatch> AppliedPatches = [];
}
