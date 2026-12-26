using System;
using System.Collections.Generic;
using System.Reflection;
using Harmony;
using TitanicHook.Core.Helpers;

namespace TitanicHook.Core.Framework;

/// <summary>
/// Base class which allows for patching multiple methods with multiple
/// prefixes/postfixes/transpilers.
/// </summary>
public abstract class TitanicPatch
{
    /// <summary>
    /// Name of the patch
    /// </summary>
    public string HookName { get; set; }

    /// <summary>
    /// Indicates how errors will get handled when applying the patch
    /// </summary>
    public virtual PatchImportance Importance => PatchImportance.None;

    public MethodBase?[]? TargetMethods { get; set; }
    public MethodInfo[]? Prefixes { get; set; }
    public MethodInfo[]? Postfixes { get; set; }
    public MethodInfo[]? Transpilers { get; set; }

    private HarmonyInstance Harmony;
    
    public TitanicPatch(string hookName)
    {
        HookName = hookName;
        Harmony = HarmonyInstance.Create(HookName);
    }

    public void Patch()
    {
        if (TargetMethods == null || TargetMethods.Length == 0)
        {
            HandleError("No target methods!");
            return;
        }
            
        foreach (MethodBase? method in TargetMethods)
        {
            if (method == null)
                continue;

            Logging.Info($"[{HookName}] Patching {method.Name}");

            ApplyPrefixes(method);
            ApplyPostfixes(method);
            ApplyTranspilers(method);
        }
    }

    private void ApplyPrefixes(MethodBase method)
    {
        if (Prefixes == null || Prefixes.Length == 0)
            return;

        foreach (MethodInfo prefix in Prefixes)
        {
            if (prefix == null)
                continue;

            Logging.Info($"[{HookName}] Applying prefix {prefix.Name} onto {method.Name}");
            try
            {
                Harmony.Patch(method, prefix: new HarmonyMethod(prefix));
            }
            catch (Exception e)
            {
                HandleError($"Fail at prefixing {method.Name} with {prefix.Name}: {e}");
            }
        }
    }

    private void ApplyPostfixes(MethodBase method)
    {
        if (Postfixes == null || Postfixes.Length == 0)
            return;

        foreach (MethodInfo postfix in Postfixes)
        {
            if (postfix == null)
                continue;

            Logging.Info($"[{HookName}] Applying postfix {postfix.Name} onto {method.Name}");
            try
            {
                Harmony.Patch(method, postfix: new HarmonyMethod(postfix));
            }
            catch (Exception e)
            {
                HandleError($"Fail at postfixing {method.Name} with {postfix.Name}: {e}");
            }
        }
    }

    private void ApplyTranspilers(MethodBase method)
    {
        if (Transpilers == null || Transpilers.Length == 0)
            return;

        foreach (MethodInfo transpiler in Transpilers)
        {
            if (transpiler == null)
                continue;

            Logging.Info($"[{HookName}] Transpiling {method.Name} with {transpiler.Name}");
            try
            {
                Harmony.Patch(method, transpiler: new HarmonyMethod(transpiler));
            }
            catch (Exception e)
            {
                HandleError($"Fail at transpiling {method.Name} with {transpiler.Name}: {e}");
            }
        }
    }

    /// <summary>
    /// Handles errors in Patch() based on the Importance
    /// </summary>
    /// <param name="message"></param>
    protected void HandleError(string message)
    {
        switch (Importance)
        {
            case PatchImportance.None:
                Logging.HookError(HookName, message, false);
                break;
            case PatchImportance.Standard:
                Logging.HookError(HookName, message, true);
                break;
            case PatchImportance.Important:
                Logging.HookError(HookName, message, true);
                Logging.LogAndShowError("Important patch failed to apply. Quitting!");
                Environment.Exit(-1);
                break;
        }
    }
}

public enum PatchImportance
{
    /// <summary>
    /// Patch fail will get logged without a load message box
    /// </summary>
    None,
    
    /// <summary>
    /// Patch fail will show a message box but won't stop the program
    /// </summary>
    Standard,
    
    /// <summary>
    /// Patch fail will quit the application
    /// </summary>
    Important,
}
