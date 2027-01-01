#if NET40
using DiscordRPC;
using DiscordRPC.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TitanicHook.Core.OsuInterop;
using TitanicHook.Core.OsuInterop.Types;

namespace TitanicHook.Core.Features;

public class DiscordRpcManager : IDisposable
{
    private const string APP_ID = "1317510005850636298";
    private DiscordRpcClient rpcClient;
    private Button[] buttons = { };
    private GameState _gameState;

    public DiscordRpcManager()
    {
        _gameState = new GameState();
        rpcClient = new DiscordRpcClient(APP_ID);

        rpcClient.Logger = new ConsoleLogger()
        {
#if DEBUG
            Level = LogLevel.Trace
#else
                Level = LogLevel.None
#endif
        };
        rpcClient.Initialize();

        rpcClient.SetPresence(DefaultPresence());
        RefreshButtons();

        _gameState.OnGameStateUpdate += UpdatePresence;
    }

    /// <summary>
    /// Updates Discord Presence
    /// </summary>
    private void UpdatePresence(GameState gameState)
    {
        string state = "";
        string details = "";
        Mods currentMods = Mods.None;

        SongData songData;
        if (gameState.CanProvideSong)
            songData = gameState.Song;
        else
            songData = new SongData();

        if (gameState.CanProvidePlayMode && songData.IsPlaying)
        {
            switch (gameState.PlayMode)
            {
                case PlayModes.Osu:
                    state = "Clicking circles";
                    break;
                case PlayModes.Taiko:
                    state = "Bashing drums";
                    break;
                case PlayModes.CatchTheBeat:
                    state = "Catching fruit";
                    break;
                case PlayModes.OsuMania:
                    state = "Smashing keys";
                    break;
                default:
                    // What the hell?
                    state = "";
                    break;
            }

            if (gameState.CanProvideMods)
                currentMods = gameState.Mods;
        }      

        // Set the beatmap name
        if (songData.IsPlaying)
        {
           details = $"{songData.Artist} - {songData.Title} [{songData.Difficulty}]";

            // Set mods
            if (currentMods != Mods.None)
                details += $" +{ModsHelper.ConvertMods(currentMods)}";
        } else
        {
            details = "Idle";
        }

        details = ClampUtf8String(details, 128);
        state = ClampUtf8String(state, 128);

        rpcClient.UpdateDetails(details);
        rpcClient.UpdateState(state);
    }

    private void RefreshButtons()
    {
        buttons = new Button[] { };
        //rpcClient.UpdateButtons(buttons);
    }

    private RichPresence DefaultPresence()
    {
        return new RichPresence
        {
            State = "Idle",
            Buttons = buttons,
        };
    }

    public void Dispose()
    {
        rpcClient.Dispose();
        _gameState.OnGameStateUpdate -= UpdatePresence;
    }

    private static string ClampUtf8String(string value, int maxBytes = 128)
    {
        if (string.IsNullOrEmpty(value) || maxBytes <= 0)
            return string.Empty;

        Encoding utf8 = Encoding.UTF8;

        if (utf8.GetByteCount(value) <= maxBytes)
            return value;

        const string suffix = "...";
        int suffixBytes = utf8.GetByteCount(suffix);

        if (maxBytes <= suffixBytes)
        {
            int shortLength = Utf8PrefixLength(value, maxBytes, utf8);
            return value.Substring(0, shortLength);
        }

        int prefixLength =
            Utf8PrefixLength(value, maxBytes - suffixBytes, utf8);

        return value.Substring(0, prefixLength) + suffix;
    }

    private static int Utf8PrefixLength(string value, int maxBytes, Encoding encoding)
    {
        int index = 0;
        int usedBytes = 0;

        while (index < value.Length)
        {
            // Keep UTF-16 surrogate pairs, such as emoji, together.
            int charCount = char.IsSurrogatePair(value, index) ? 2 : 1;
            int charBytes =
                encoding.GetByteCount(value.Substring(index, charCount));

            if (usedBytes + charBytes > maxBytes)
                break;

            usedBytes += charBytes;
            index += charCount;
        }

        return index;
    }
}
#endif
