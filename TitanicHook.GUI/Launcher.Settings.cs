using System;
using TitanicHook.Loader;

namespace TitanicHook.GUI
{
    public partial class Launcher
    {
        private bool initializingSettings;

        private void InitializeSettings()
        {
            // for some god damn reason, i can't add these tooltips in the designer directly so i'll just hardcode them ¯\_(ツ)_/¯
            settingsToolTip.SetToolTip(serverNameLabel, "Domain of the server to connect to (e.g. titanic.sh)");
            settingsToolTip.SetToolTip(serverNameInput, "Domain of the server to connect to (e.g. titanic.sh)");
            settingsToolTip.SetToolTip(disableUpdatesCheck, "Prevents the launcher from automatically installing updates");
            settingsToolTip.SetToolTip(disableRenamingCheck, "Disables automatically renaming osu!.exe to osu!client.dll");
            settingsToolTip.SetToolTip(enableConsoleCheck, "Opens a console window to display debug logs (takes effect on next launch)");
            settingsToolTip.SetToolTip(logToFileCheck, "Writes debug logs to a Titanic!.log file (takes effect on next launch)");

            initializingSettings = true;
            try
            {
                serverNameInput.Text = OsuLoader.Config.ServerName;
                disableUpdatesCheck.Checked = OsuLoader.Config.DisableUpdates;
                disableRenamingCheck.Checked = OsuLoader.Config.DisableExecutableRenaming;
                enableConsoleCheck.Checked = OsuLoader.Config.EnableConsole;
                logToFileCheck.Checked = OsuLoader.Config.LogToFile;
            }
            finally
            {
                initializingSettings = false;
            }
        }

        private void OnSettingChanged(object sender, EventArgs e)
        {
            if (initializingSettings)
                // avoid overwriting settings that are currently being loaded
                return;

            string serverName = serverNameInput.Text.Trim();

            if (!string.IsNullOrEmpty(serverName))
                OsuLoader.Config.ServerName = serverName;

            OsuLoader.Config.DisableUpdates = disableUpdatesCheck.Checked;
            OsuLoader.Config.DisableExecutableRenaming = disableRenamingCheck.Checked;
            OsuLoader.Config.EnableConsole = enableConsoleCheck.Checked;
            OsuLoader.Config.LogToFile = logToFileCheck.Checked;
        }

        private void OnServerNameLeave(object sender, EventArgs e)
        {
            string serverName = serverNameInput.Text.Trim();

            if (string.IsNullOrEmpty(serverName))
            {
                serverNameInput.Text = OsuLoader.Config.ServerName;
            }
            else if (serverName != serverNameInput.Text)
            {
                serverNameInput.Text = serverName;
            }
        }
    }
}
