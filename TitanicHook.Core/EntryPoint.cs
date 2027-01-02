// SPDX-License-Identifier: GPL-3.0-or-later
// SPDX-FileCopyrightText: 2025 Oreeeee

using System;
#if NET40
using TitanicHook.Core.Features;
#endif
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;
using TitanicHook.Core.Hooks.Connection;
using TitanicHook.Core.Hooks.Fixes;
using TitanicHook.Core.Hooks.Loading;
using TitanicHook.Core.Hooks.Misc;
using TitanicHook.Core.OsuInterop;
using TitanicHook.Core.OsuInterop.Types;
using TitanicHook.Core.OsuInterop.Version;
using TitanicHook.Core.PluginApi;

namespace TitanicHook.Core;

public static class EntryPoint
{
    /// <summary>
    /// Target for injecting with ManagedInjector
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    public static int InjectedTarget(string args)
    {
        WinApi.InitializeConsole();
        InitializeHooks();
        return 0;
    }
    
    /// <summary>
    /// Start hooks
    /// </summary>
    public static void InitializeHooks(Configuration? config = null, string osuPath = "", bool autoUpdated = false)
    {
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            Logging.LogAndShowError("Unhandled exception in injected module " + e.ExceptionObject.ToString());
        };

        if (config != null)
            Config = config;
        
        if (Config.EnableConsole)
            WinApi.InitializeConsole();

        // Try to get osu! path with reflection if it wasn't passed in as arg to this func
        if (osuPath == "")
            osuPath = AssemblyUtils.OsuAssembly.Location;

        if (osuPath != "")
        {
            string currentClientSha256 = ChecksumUtils.CalculateSha256(osuPath);
            if (Config.ClientSha256 == "")
                Config.ClientSha256 = currentClientSha256;

#if !DEBUG
            if (currentClientSha256 != Config.ClientSha256)
            {
                Logging.LogAndShowError("This configuration file was created for a different version of osu!\n" +
                                        $"Please delete {Constants.DefaultConfigName} and try again.");
                Environment.Exit(1);
            }
#endif
        }
        
        Logging.UseConsoleLogging = Config.EnableConsole;
        Logging.UseFileLogging = Config.LogToFile;
        
        if (Config.FirstRun && osuPath != "")
        {
            // Determine is TCP hook required
            int year = AssemblyUtils.DetectOsuYear(osuPath);
            if (year >= 2014)
                Config.HookTcpConnections = false;
        }

#if NET40
        // NOTE: This HAS TO BE THE FIRST PATCH THAT WE APPLY BEFORE MAKING OSU LOOKUPS!
        // TODO: Add an Eazfuscator check.
        PatchManager.Apply(new FixEazStringDec());
#endif

        if (VersionProvider == null)
            InitializeVersionProvider(Config);

        Logging.Info($"osu! version from {VersionProvider.GetProviderName()} provider: {VersionProvider.GetVersion()}");
        int versionNumber = VersionProvider.GetVersionNumber();

        PatchManager.Apply(new WinformSetTitleHook());

        // Pre-b615 builds are not doing links in /np, and it caused crashes in some versions
        if (versionNumber > 615) PatchManager.Apply(new NowPlayingCommandHook());
        
        if (Config.RemoveScoreFetchingDelay) PatchManager.Apply(new RemoveScoreDelayHook());
        if (Config.HookTcpConnections) PatchManager.Apply(new TcpClientHook());
        PatchManager.Apply(new DnsHostByNameHook());
        PatchManager.Apply(new StartProcessHook());
        PatchManager.Apply(new BeatmapSubmissionLinksPatch());
        PatchManager.Apply(new DisableRegistryPatch());

#if NET40
        if (versionNumber >= 659 && versionNumber <= 20121211)
        {
            PatchManager.Apply(new FixLinkFormatterCrash());
            PatchManager.Apply(new AllowNegativeIndexOfStarts());
        }
#endif

        if (Config.HookNetLibHeaders) PatchManager.Apply(new AddHeaderFieldHook());
        if (Config.HookNetLibEncoding) PatchManager.Apply(new NetLibEncodingHook());
        
        if (Config.RemovePeppyDmCheck) PatchManager.Apply(new AskPeppyFix());

        if (versionNumber > 904) PatchManager.Apply(new RemoveBssSizeCheck());
        if (versionNumber >= 20141003) PatchManager.Apply(new DisableDllCleanup());
        if (versionNumber < 422) PatchManager.Apply(new DisableResponseCompression());
        if (versionNumber >= 20140819 && versionNumber <= 20141012) PatchManager.Apply(new RemoveAssemblyResolveHandler());
        PatchManager.Apply(new SongStatusUpdateHook());
        
#if NET40
        PatchManager.Apply(new HostHeaderHook());
        PatchManager.Apply(new CreateRequestHook());
        if (Config.HookCheckCertificate) PatchManager.Apply(new CheckCertificateHook());
#endif
        
#if PLUGIN_SUPPORT
        PluginLoader.LoadPlugins();
        if (PluginLoader.Plugins.Count > 0)
        {
            Notifications.ShowMessage($"Loaded {PluginLoader.Plugins.Count} plugins");
        }
#endif
        
        Logging.Info("All hooked");
        Config.FirstRun = false;
        Config.SaveConfiguration(Config.Filename);
        string fallbackString = "";
#if NET20
        fallbackString = " fallback";
#endif
        string notifMessage = $"Welcome to Titanic! (v{Constants.PatchVersion}{fallbackString})";
        if (autoUpdated)
            notifMessage += "\nUpdated successfully!";
        Notifications.ShowMessage(notifMessage);

        //_state = new GameState();
        //_state.OnGameStateUpdate += HandleGameStateUpdate;
#if NET40
        DiscordRpcManager _discordRpcManager = new DiscordRpcManager();
#endif
    }

    public static void InitializeVersionProvider(Configuration config)
    {
        bool haveVersionFromConfig = config.ReleaseVersion > 0;
        if (haveVersionFromConfig)
        {
            // Launcher is able to get the version directly from titanic, so there's no need to infer it
            VersionProvider = new StaticVersionProvider(config.ReleaseVersion);
        }
        else
        {
            try
            {
                VersionProvider = OsuVersionProvider.GetDefaultVersionProvider();
            }
            catch (Exception e)
            {
                Logging.LogAndShowError("Unable to detect the osu! version! Can't continue");
                return;
            }
        }
    }

    private static void HandleGameStateUpdate(GameState state)
    {
        if (state.CanProvidePlayMode)
            Notifications.ShowMessage($"Current PlayMode: {state.PlayMode}");

        if (state.CanProvidePlayMode)
        {
            SongData song = state.Song;
            Notifications.ShowMessage($"{song.ActionType} {song.Artist} - {song.Title} [{song.Difficulty}]");
        }

        if (state.CanProvideMods)
            Notifications.ShowMessage($"Current mods: {state.Mods}");
    }

    private static GameState _state;
    public static Configuration Config = new ();
    public static OsuVersionProvider VersionProvider = null!;
}
