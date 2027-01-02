using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TitanicHook.Core.OsuInterop.Types;

public static class ModsHelper
{
    /// <summary>
    /// Mod ID to short name map
    /// </summary>
    private static Dictionary<Mods, string> ModsStrMap = new Dictionary<Mods, string>
        {
            // { Mods.None, "NM" },
            { Mods.NoFail, "NF" },
            { Mods.Easy, "EZ" },
            { Mods.NoVideo, "NV" },
            { Mods.Hidden, "HD" },
            { Mods.HardRock, "HR" },
            { Mods.SuddenDeath, "SD" },
            { Mods.DoubleTime, "DT" },
            { Mods.Relax, "RX" },
            { Mods.HalfTime, "HT" },
            { Mods.Nightcore, "NC" },
            { Mods.Flashlight, "FL" },
            { Mods.Autoplay, "AT" },
            { Mods.SpunOut, "SO" },
            { Mods.Relax2, "AP" }, // Autopilot
            { Mods.Perfect, "PF" },

            // Mania keys
            { Mods.Key1, "K1" },
            { Mods.Key2, "K2" },
            { Mods.Key3, "K3" },
            { Mods.Key4, "K4" },
            { Mods.Key5, "K5" },
            { Mods.Key6, "K6" },
            { Mods.Key7, "K7" },
            { Mods.Key8, "K8" },
            { Mods.Key9, "K9" },
        };

    /// <summary>
    /// Converts mod IDs to string list of short mod names
    /// </summary>
    /// <param name="mods">List of mods as instance of Mods</param>
    /// <returns>String with these short mod names</returns>
    public static string ConvertMods(Mods mods)
    {
            // Remove DT if NC is present
            if ((mods & Mods.Nightcore) == Mods.Nightcore && (mods & Mods.DoubleTime) == Mods.DoubleTime)
                mods &= ~Mods.DoubleTime;

        string ret = "";
        foreach (KeyValuePair<Mods, string> pair in ModsStrMap)
            if ((mods & pair.Key) == pair.Key)
                ret += pair.Value;

        return ret;
    }
}