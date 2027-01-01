using Harmony;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using TitanicHook.Core.Helpers;
using TitanicHook.Core.OsuInterop.Types;

namespace TitanicHook.Core.OsuInterop.State;

public class ModState
{
    public ModState() {
        modStateReference = AssemblyUtils.OsuTypes
            .Where(t => t.IsClass && t.IsNotPublic && t.IsSealed && t.IsAbstract &&
            t.GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(m => m.GetParameters().Length > 0 && m.GetParameters()[0].ParameterType.FullName == "osu_common.Mods")
            .Count() > 2)
            .SelectMany(t => t.GetFields(BindingFlags.Static | BindingFlags.NonPublic))
            .Where(f => f.FieldType.FullName == "osu_common.Mods" || 
            (f.FieldType.IsGenericType && f.FieldType.GetGenericArguments()[0].FullName == "osu_common.Mods"))
            .FirstOrDefault();

        modStateIsObfuscated = modStateReference.FieldType.IsGenericType;
        if (modStateReference != null)
        {
            if (modStateIsObfuscated)
                modsDeobfuscator = new Obfuscated<uint>(modStateReference);
            else
                modsGetter = FastAccess.CreateGetterHandler(modStateReference);
        }
            
    }

    public Mods GetMods()
    {
        if (!HasReference) throw new InvalidOperationException();

        if (!modStateIsObfuscated)
        {
            // Simple here
            return (Mods)modsGetter(null);
        }

        return (Mods)modsDeobfuscator.GetValue();
    }

    public bool HasReference => modStateReference != null;

    private GetterHandler modsGetter;
    private Obfuscated<uint> modsDeobfuscator;
    private bool modStateIsObfuscated = false;
    private FieldInfo? modStateReference;
}
