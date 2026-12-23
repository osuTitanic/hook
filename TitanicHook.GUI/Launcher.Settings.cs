using System;
using TitanicHook.Loader;

namespace TitanicHook.GUI
{
    public partial class Launcher
    {
        private void InitializeSettings()
        {
            serverNameInput.Text = OsuLoader.Config.ServerName;
            disableUpdatesCheck.Checked = OsuLoader.Config.DisableUpdates;
            disableRenamingCheck.Checked = OsuLoader.Config.DisableExecutableRenaming;
            enableConsoleCheck.Checked = OsuLoader.Config.EnableConsole;
            logToFileCheck.Checked = OsuLoader.Config.LogToFile;
        }

        private void OnSettingChanged(object sender, EventArgs e)
        {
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
