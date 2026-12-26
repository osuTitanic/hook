// SPDX-License-Identifier: GPL-3.0-or-later
// SPDX-FileCopyrightText: 2025 Oreeeee

using System;
using TitanicHook.Core.Framework;
using TitanicHook.Core.Helpers;
using TitanicHook.Core.Hooks.Connection;
using TitanicHook.Core.Hooks.Fixes;
using TitanicHook.Core.Hooks.Loading;
using TitanicHook.Core.Hooks.Misc;
using TitanicHook.Core.OsuInterop;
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
        Initialize();
        return 0;
    }
    
    /// <summary>
    /// Initializes the application
    /// </summary>
    public static void Initialize(Configuration? config = null, string osuPath = "", bool autoUpdated = false)
    {
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            Logging.LogAndShowError("Unhandled exception in injected module " + e.ExceptionObject.ToString());
        };

        if (config != null)
            Config = config;

        InitializeLogging();
        ValidateChecksum(osuPath);
        
        // TODO: throw this out because I don't think it's required anymore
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

        InitializeVersionProvider();
        InitializeHooks();
        InitializePlugins();
        FinalizeInitialization(autoUpdated);
    }

    private static void InitializeLogging()
    {
        if (Config.EnableConsole)
            WinApi.InitializeConsole();

        Logging.UseConsoleLogging = Config.EnableConsole;
        Logging.UseFileLogging = Config.LogToFile;
    }

    private static void ValidateChecksum(string osuPath)
    {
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
    }

    private static void InitializeVersionProvider()
    {
        // Usually the loader would initialize the version provider, but in case
        // we're loaded through the injector, we need to initialize here
        if (VersionProvider == null)
            VersionProvider = CreateVersionProvider(Config) ?? throw new Exception(""); // should probably make CreateVersionProvider throw an exception in the first place rather than doing this

        Logging.Info($"osu! version from {VersionProvider.GetProviderName()} provider: {VersionProvider.GetVersion()}");
    }

    private static void InitializeHooks()
    {
        int versionNumber = VersionProvider.GetVersionNumber();

        // TODO: Patch instances are always created even when they are not going to be applied.
        // The performance penalty is neglible though

        PatchManager.Apply(new WinformSetTitleHook());
        PatchManager.Apply(new NowPlayingCommandHook(), versionNumber > 615); // Pre-b615 builds are not doing links in /np, and it caused crashes in some versions
        PatchManager.Apply(new RemoveScoreDelayHook(), Config.RemoveScoreFetchingDelay);
        PatchManager.Apply(new TcpClientHook(), Config.HookTcpConnections);
        PatchManager.Apply(new DnsHostByNameHook());
        PatchManager.Apply(new StartProcessHook());
        PatchManager.Apply(new BeatmapSubmissionLinksPatch());
        PatchManager.Apply(new DisableRegistryPatch());

#if NET40
        bool patchLinkFormatter = versionNumber >= 659 && versionNumber <= 20121211;
        PatchManager.Apply(new FixLinkFormatterCrash(), patchLinkFormatter);
        PatchManager.Apply(new AllowNegativeIndexOfStarts(), patchLinkFormatter);
#endif

        PatchManager.Apply(new AddHeaderFieldHook(), Config.HookNetLibHeaders);
        PatchManager.Apply(new NetLibEncodingHook(), Config.HookNetLibEncoding);
        PatchManager.Apply(new AskPeppyFix(), Config.RemovePeppyDmCheck);
        PatchManager.Apply(new RemoveBssSizeCheck(), versionNumber > 904);

#if NET40
        PatchManager.Apply(new HostHeaderHook());
        PatchManager.Apply(new CreateRequestHook());
        PatchManager.Apply(new CheckCertificateHook(), Config.HookCheckCertificate);
#endif
    }

    private static void InitializePlugins()
    {
#if PLUGIN_SUPPORT
        PluginLoader.LoadPlugins();
        if (PluginLoader.Plugins.Count > 0)
        {
            Notifications.ShowMessage($"Loaded {PluginLoader.Plugins.Count} plugins");
        }
#endif
    }

    private static void FinalizeInitialization(bool autoUpdated)
    {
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
    }

    public static OsuVersionProvider? CreateVersionProvider(Configuration config)
    {
        bool haveVersionFromConfig = config.ReleaseVersion > 0;
        if (haveVersionFromConfig)
        {
            // Launcher is able to get the version directly from titanic, so there's no need to infer it
            return new StaticVersionProvider(config.ReleaseVersion);
        }
        else
        {
            try
            {
                return OsuVersionProvider.GetDefaultVersionProvider();
            }
            catch (Exception e)
            {
                Logging.LogAndShowError("Unable to detect the osu! version! Can't continue");
                return null;
            }
        }
    }

    public static Configuration Config = new ();
    public static OsuVersionProvider VersionProvider = null!;
}
