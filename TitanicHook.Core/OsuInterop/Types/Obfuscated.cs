using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace TitanicHook.Core.OsuInterop.Types;

/// <summary>
/// Reads fields obfuscated with osu!'s in-memory obfuscator
/// </summary>
/// <typeparam name="T"></typeparam>
public class Obfuscated<T>
{
    public Obfuscated(FieldInfo field)
    {
        /*
        if (typeof(T) != typeof(int) || typeof(T) != typeof(uint))
            throw new NotImplementedException("Obfuscated value reader is not implemented for non 32-bit integers");*/

        if (!field.IsStatic)
            throw new NotImplementedException("Obfuscated value reader is not implemented for non-static fields");

        GetFieldInstance = CreateFieldInstanceGetter(field);
    }

    public T GetValue()
    {
        uint obfuscatedValue;
        uint key;
        unsafe
        {
            byte* ptr = (byte*)*(int*)GetFieldInstance();
            obfuscatedValue = *(uint*)(ptr + 0x8);
            key = *(uint*)(ptr + 0xc);
        }
        uint deobfuscated = obfuscatedValue ^ key;

        return (T)Convert.ChangeType(deobfuscated, typeof(T));
    }

    private GetFieldInstanceDelegate CreateFieldInstanceGetter(FieldInfo field)
    {
        var dm = new DynamicMethod($"__fieldPointerGetter_ObfuscatedT_{field.Name}", typeof(IntPtr), Type.EmptyTypes, field.DeclaringType.Module, true);

        ILGenerator il = dm.GetILGenerator();
        il.Emit(OpCodes.Ldsflda, field);
        il.Emit(OpCodes.Conv_U);
        il.Emit(OpCodes.Ret);

        return (GetFieldInstanceDelegate)dm.CreateDelegate(typeof(GetFieldInstanceDelegate));
    }

    private GetFieldInstanceDelegate GetFieldInstance;
    private delegate IntPtr GetFieldInstanceDelegate();
}