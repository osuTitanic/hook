using System;
using System.Collections.Generic;
using System.Text;
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;
using TitanicHook.Core.Hooks.Misc;
using TitanicHook.Core.OsuInterop.State;
using TitanicHook.Core.OsuInterop.Types;

namespace TitanicHook.Core.OsuInterop;

/// <summary>
/// Helper class for extracting the game state from memory
/// </summary>
public class GameState : IDisposable
{
    public delegate void GameStateUpdateEvent(GameState state);
    public event GameStateUpdateEvent? OnGameStateUpdate;

    public GameState()
    {
        _playModeState = new PlayModeState();
        _modState = new ModState();

        if (PatchManager.IsPatchApplied(typeof(SongStatusUpdateHook)))
        {
            _canProvideSong = true;
            SongStatusUpdateHook.OnSongUpdate += OnSongUpdateHandler;
        } else
        {
            _canProvideSong = false;
        }
    }

    public SongData Song
    {
        get
        {
            if (!_canProvideSong)
                throw new InvalidOperationException();

            return _songData;
        }
    }

    public PlayModes PlayMode
    {
        get
        {
            if (!_playModeState.HasReference)
                throw new InvalidOperationException();

            return _playModeState.GetPlayMode();
        }
    }

    public Mods Mods
    {
        get
        {
            if (!CanProvideMods)
                throw new InvalidOperationException();

            return _modState.GetMods();
        }
    }

    public bool CanProvidePlayMode => _playModeState.HasReference;
    public bool CanProvideSong => _canProvideSong;
    public bool CanProvideMods => _modState.HasReference;

    private void OnSongUpdateHandler(SongData data)
    {
        Logging.Info("Received song data");
        _songData = data;

        if (OnGameStateUpdate != null)
        {
            Logging.Info("Firing a game state update event");
            OnGameStateUpdate(this);
        }
    }

    public void Dispose()
    {
        if (_canProvideSong)
            SongStatusUpdateHook.OnSongUpdate -= OnSongUpdateHandler;
    }

    private SongData _songData;
    private bool _canProvideSong;
    private PlayModeState _playModeState;
    private ModState _modState;
}
