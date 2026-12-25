using System.Drawing;
using System.Windows.Forms;

namespace TitanicHook.GUI
{
    partial class Launcher
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Launcher));
            this.changelogBrowser = new System.Windows.Forms.WebBrowser();
            this.updateProgress = new System.Windows.Forms.ProgressBar();
            this.buttonStart = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.statusText = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.autoStart = new System.Windows.Forms.CheckBox();
            this.showAtStartup = new System.Windows.Forms.CheckBox();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabSelect = new System.Windows.Forms.TabPage();
            this.releaseSplit = new System.Windows.Forms.SplitContainer();
            this.releases = new System.Windows.Forms.TreeView();
            this.details = new System.Windows.Forms.Panel();
            this.content = new System.Windows.Forms.Panel();
            this.preview = new System.Windows.Forms.Panel();
            this.previewText = new System.Windows.Forms.Label();
            this.previewImage = new System.Windows.Forms.PictureBox();
            this.releaseHeader = new System.Windows.Forms.TableLayoutPanel();
            this.versionLabel = new System.Windows.Forms.Label();
            this.releasedLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.selectButton = new System.Windows.Forms.Button();
            this.tabChangelog = new System.Windows.Forms.TabPage();
            this.tabExtra = new System.Windows.Forms.TabPage();
            this.extraCheckboxes = new System.Windows.Forms.CheckedListBox();
            this.extrasDescription = new System.Windows.Forms.TextBox();
            this.installExtrasButton = new System.Windows.Forms.Button();
            this.tabSettings = new System.Windows.Forms.TabPage();
            this.settingsPanel = new System.Windows.Forms.Panel();
            this.settingsGeneralGroup = new System.Windows.Forms.GroupBox();
            this.serverNameLabel = new System.Windows.Forms.Label();
            this.serverNameInput = new System.Windows.Forms.TextBox();
            this.disableUpdatesCheck = new System.Windows.Forms.CheckBox();
            this.disableRenamingCheck = new System.Windows.Forms.CheckBox();
            this.settingsLoggingGroup = new System.Windows.Forms.GroupBox();
            this.enableConsoleCheck = new System.Windows.Forms.CheckBox();
            this.logToFileCheck = new System.Windows.Forms.CheckBox();
            this.settingsToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel5.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabSelect.SuspendLayout();
            this.releaseSplit.Panel1.SuspendLayout();
            this.releaseSplit.Panel2.SuspendLayout();
            this.releaseSplit.SuspendLayout();
            this.details.SuspendLayout();
            this.content.SuspendLayout();
            this.preview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.previewImage)).BeginInit();
            this.releaseHeader.SuspendLayout();
            this.tabChangelog.SuspendLayout();
            this.tabExtra.SuspendLayout();
            this.tabSettings.SuspendLayout();
            this.settingsPanel.SuspendLayout();
            this.settingsGeneralGroup.SuspendLayout();
            this.settingsLoggingGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // changelogBrowser
            // 
            this.changelogBrowser.AllowWebBrowserDrop = false;
            this.changelogBrowser.IsWebBrowserContextMenuEnabled = false;
            this.changelogBrowser.Location = new System.Drawing.Point(0, 0);
            this.changelogBrowser.Margin = new System.Windows.Forms.Padding(0);
            this.changelogBrowser.MinimumSize = new System.Drawing.Size(27, 25);
            this.changelogBrowser.Name = "changelogBrowser";
            this.changelogBrowser.ScriptErrorsSuppressed = true;
            this.changelogBrowser.Size = new System.Drawing.Size(784, 490);
            this.changelogBrowser.TabIndex = 4;
            this.changelogBrowser.WebBrowserShortcutsEnabled = false;
            // 
            // updateProgress
            // 
            this.updateProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.updateProgress.Location = new System.Drawing.Point(0, 0);
            this.updateProgress.Margin = new System.Windows.Forms.Padding(4);
            this.updateProgress.MarqueeAnimationSpeed = 1;
            this.updateProgress.Name = "updateProgress";
            this.updateProgress.Size = new System.Drawing.Size(799, 43);
            this.updateProgress.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.updateProgress.TabIndex = 1;
            // 
            // buttonStart
            // 
            this.buttonStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonStart.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonStart.Location = new System.Drawing.Point(0, 0);
            this.buttonStart.Margin = new System.Windows.Forms.Padding(4);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(799, 43);
            this.buttonStart.TabIndex = 2;
            this.buttonStart.Text = "start osu!";
            this.buttonStart.UseVisualStyleBackColor = false;
            this.buttonStart.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.statusText);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 580);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(799, 58);
            this.panel1.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.panel4);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 15);
            this.panel3.Margin = new System.Windows.Forms.Padding(4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(799, 43);
            this.panel3.TabIndex = 4;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.buttonStart);
            this.panel4.Controls.Add(this.updateProgress);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(799, 43);
            this.panel4.TabIndex = 4;
            // 
            // statusText
            // 
            this.statusText.BackColor = System.Drawing.SystemColors.Control;
            this.statusText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.statusText.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.statusText.Dock = System.Windows.Forms.DockStyle.Top;
            this.statusText.Enabled = false;
            this.statusText.Location = new System.Drawing.Point(0, 0);
            this.statusText.Margin = new System.Windows.Forms.Padding(4);
            this.statusText.Name = "statusText";
            this.statusText.ReadOnly = true;
            this.statusText.Size = new System.Drawing.Size(799, 15);
            this.statusText.TabIndex = 0;
            this.statusText.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.statusText.WordWrap = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel5);
            this.panel2.Controls.Add(this.tabControl);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(799, 580);
            this.panel2.TabIndex = 5;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.autoStart);
            this.panel5.Controls.Add(this.showAtStartup);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel5.Location = new System.Drawing.Point(0, 520);
            this.panel5.Margin = new System.Windows.Forms.Padding(4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(799, 60);
            this.panel5.TabIndex = 10;
            // 
            // autoStart
            // 
            this.autoStart.Location = new System.Drawing.Point(16, 20);
            this.autoStart.Margin = new System.Windows.Forms.Padding(4);
            this.autoStart.Name = "autoStart";
            this.autoStart.Size = new System.Drawing.Size(324, 23);
            this.autoStart.TabIndex = 7;
            this.autoStart.Text = "Automatically start osu! after updating";
            this.autoStart.UseVisualStyleBackColor = true;
            // 
            // showAtStartup
            // 
            this.showAtStartup.Checked = true;
            this.showAtStartup.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showAtStartup.Location = new System.Drawing.Point(437, 20);
            this.showAtStartup.Margin = new System.Windows.Forms.Padding(4);
            this.showAtStartup.Name = "showAtStartup";
            this.showAtStartup.Size = new System.Drawing.Size(205, 23);
            this.showAtStartup.TabIndex = 9;
            this.showAtStartup.Text = "Show launcher at startup";
            this.showAtStartup.UseVisualStyleBackColor = true;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabSelect);
            this.tabControl.Controls.Add(this.tabChangelog);
            this.tabControl.Controls.Add(this.tabExtra);
            this.tabControl.Controls.Add(this.tabSettings);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(799, 522);
            this.tabControl.TabIndex = 8;
            // 
            // tabSelect
            // 
            this.tabSelect.Controls.Add(this.releaseSplit);
            this.tabSelect.Location = new System.Drawing.Point(4, 25);
            this.tabSelect.Margin = new System.Windows.Forms.Padding(4);
            this.tabSelect.Name = "tabSelect";
            this.tabSelect.Size = new System.Drawing.Size(791, 493);
            this.tabSelect.TabIndex = 0;
            this.tabSelect.Text = "Select";
            this.tabSelect.UseVisualStyleBackColor = true;
            // 
            // releaseSplit
            // 
            this.releaseSplit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.releaseSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.releaseSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.releaseSplit.IsSplitterFixed = true;
            this.releaseSplit.Location = new System.Drawing.Point(0, 0);
            this.releaseSplit.Margin = new System.Windows.Forms.Padding(4);
            this.releaseSplit.Name = "releaseSplit";
            // 
            // releaseSplit.Panel1
            // 
            this.releaseSplit.Panel1.Controls.Add(this.releases);
            this.releaseSplit.Panel1MinSize = 120;
            // 
            // releaseSplit.Panel2
            // 
            this.releaseSplit.Panel2.Controls.Add(this.details);
            this.releaseSplit.Size = new System.Drawing.Size(791, 493);
            this.releaseSplit.SplitterDistance = 180;
            this.releaseSplit.SplitterWidth = 5;
            this.releaseSplit.TabIndex = 0;
            // 
            // releases
            // 
            this.releases.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.releases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.releases.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.releases.FullRowSelect = true;
            this.releases.HideSelection = false;
            this.releases.ItemHeight = 25;
            this.releases.Location = new System.Drawing.Point(0, 0);
            this.releases.Margin = new System.Windows.Forms.Padding(4);
            this.releases.Name = "releases";
            this.releases.ShowLines = false;
            this.releases.ShowPlusMinus = false;
            this.releases.ShowRootLines = false;
            this.releases.Size = new System.Drawing.Size(178, 491);
            this.releases.TabIndex = 0;
            this.releases.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.OnReleaseSelected);
            // 
            // details
            // 
            this.details.AutoScroll = true;
            this.details.BackColor = System.Drawing.Color.White;
            this.details.Controls.Add(this.content);
            this.details.Dock = System.Windows.Forms.DockStyle.Fill;
            this.details.Location = new System.Drawing.Point(0, 0);
            this.details.Margin = new System.Windows.Forms.Padding(4);
            this.details.Name = "details";
            this.details.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.details.Size = new System.Drawing.Size(604, 491);
            this.details.TabIndex = 0;
            // 
            // content
            // 
            this.content.Controls.Add(this.preview);
            this.content.Controls.Add(this.releaseHeader);
            this.content.Controls.Add(this.descriptionLabel);
            this.content.Controls.Add(this.selectButton);
            this.content.Dock = System.Windows.Forms.DockStyle.Top;
            this.content.Location = new System.Drawing.Point(13, 12);
            this.content.Margin = new System.Windows.Forms.Padding(4);
            this.content.Name = "content";
            this.content.Size = new System.Drawing.Size(578, 465);
            this.content.TabIndex = 0;
            // 
            // preview
            // 
            this.preview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.preview.Controls.Add(this.previewText);
            this.preview.Controls.Add(this.previewImage);
            this.preview.Location = new System.Drawing.Point(0, 0);
            this.preview.Margin = new System.Windows.Forms.Padding(4);
            this.preview.Name = "preview";
            this.preview.Size = new System.Drawing.Size(578, 283);
            this.preview.TabIndex = 0;
            // 
            // previewText
            // 
            this.previewText.BackColor = System.Drawing.Color.White;
            this.previewText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.previewText.ForeColor = System.Drawing.Color.Black;
            this.previewText.Location = new System.Drawing.Point(0, 0);
            this.previewText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.previewText.Name = "previewText";
            this.previewText.Size = new System.Drawing.Size(578, 283);
            this.previewText.TabIndex = 1;
            this.previewText.Text = "Loading preview ...";
            this.previewText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // previewImage
            // 
            this.previewImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewImage.Location = new System.Drawing.Point(0, 0);
            this.previewImage.Margin = new System.Windows.Forms.Padding(4);
            this.previewImage.Name = "previewImage";
            this.previewImage.Size = new System.Drawing.Size(578, 283);
            this.previewImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.previewImage.TabIndex = 0;
            this.previewImage.TabStop = false;
            this.previewImage.Visible = false;
            // 
            // releaseHeader
            // 
            this.releaseHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.releaseHeader.ColumnCount = 4;
            this.releaseHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.releaseHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.releaseHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.releaseHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.releaseHeader.Controls.Add(this.versionLabel, 1, 0);
            this.releaseHeader.Controls.Add(this.releasedLabel, 2, 0);
            this.releaseHeader.Location = new System.Drawing.Point(0, 284);
            this.releaseHeader.Name = "releaseHeader";
            this.releaseHeader.RowCount = 1;
            this.releaseHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.releaseHeader.Size = new System.Drawing.Size(578, 48);
            this.releaseHeader.TabIndex = 1;
            // 
            // versionLabel
            // 
            this.versionLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.versionLabel.AutoSize = true;
            this.versionLabel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.versionLabel.Location = new System.Drawing.Point(233, 11);
            this.versionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.versionLabel.Name = "versionLabel";
            this.versionLabel.Size = new System.Drawing.Size(85, 25);
            this.versionLabel.TabIndex = 0;
            this.versionLabel.Text = "Loading";
            // 
            // releasedLabel
            // 
            this.releasedLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.releasedLabel.AutoSize = true;
            this.releasedLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.releasedLabel.Location = new System.Drawing.Point(326, 14);
            this.releasedLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.releasedLabel.Name = "releasedLabel";
            this.releasedLabel.Size = new System.Drawing.Size(18, 19);
            this.releasedLabel.TabIndex = 1;
            this.releasedLabel.Text = "...";
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.descriptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionLabel.Location = new System.Drawing.Point(4, 332);
            this.descriptionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(570, 90);
            this.descriptionLabel.TabIndex = 3;
            this.descriptionLabel.Text = "Loading releases ...";
            // 
            // selectButton
            // 
            this.selectButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.selectButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectButton.Location = new System.Drawing.Point(4, 426);
            this.selectButton.Margin = new System.Windows.Forms.Padding(4);
            this.selectButton.Name = "selectButton";
            this.selectButton.Size = new System.Drawing.Size(570, 39);
            this.selectButton.TabIndex = 4;
            this.selectButton.Text = "select";
            this.selectButton.UseVisualStyleBackColor = true;
            // 
            // tabChangelog
            // 
            this.tabChangelog.Controls.Add(this.changelogBrowser);
            this.tabChangelog.Location = new System.Drawing.Point(4, 25);
            this.tabChangelog.Margin = new System.Windows.Forms.Padding(4);
            this.tabChangelog.Name = "tabChangelog";
            this.tabChangelog.Padding = new System.Windows.Forms.Padding(4);
            this.tabChangelog.Size = new System.Drawing.Size(791, 493);
            this.tabChangelog.TabIndex = 1;
            this.tabChangelog.Text = "Changelog";
            this.tabChangelog.UseVisualStyleBackColor = true;
            // 
            // tabExtra
            // 
            this.tabExtra.BackColor = System.Drawing.SystemColors.Control;
            this.tabExtra.Controls.Add(this.extraCheckboxes);
            this.tabExtra.Controls.Add(this.extrasDescription);
            this.tabExtra.Controls.Add(this.installExtrasButton);
            this.tabExtra.Location = new System.Drawing.Point(4, 25);
            this.tabExtra.Margin = new System.Windows.Forms.Padding(4);
            this.tabExtra.Name = "tabExtra";
            this.tabExtra.Padding = new System.Windows.Forms.Padding(4);
            this.tabExtra.Size = new System.Drawing.Size(791, 493);
            this.tabExtra.TabIndex = 2;
            this.tabExtra.Text = "Extras";
            // 
            // extraCheckboxes
            // 
            this.extraCheckboxes.CheckOnClick = true;
            this.extraCheckboxes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.extraCheckboxes.FormattingEnabled = true;
            this.extraCheckboxes.HorizontalScrollbar = true;
            this.extraCheckboxes.IntegralHeight = false;
            this.extraCheckboxes.Location = new System.Drawing.Point(4, 30);
            this.extraCheckboxes.Margin = new System.Windows.Forms.Padding(0);
            this.extraCheckboxes.Name = "extraCheckboxes";
            this.extraCheckboxes.Size = new System.Drawing.Size(783, 423);
            this.extraCheckboxes.TabIndex = 5;
            this.extraCheckboxes.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.OnExtraItemCheck);
            // 
            // extrasDescription
            // 
            this.extrasDescription.BackColor = System.Drawing.SystemColors.Control;
            this.extrasDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.extrasDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.extrasDescription.Location = new System.Drawing.Point(4, 4);
            this.extrasDescription.Margin = new System.Windows.Forms.Padding(4);
            this.extrasDescription.Multiline = true;
            this.extrasDescription.Name = "extrasDescription";
            this.extrasDescription.ReadOnly = true;
            this.extrasDescription.Size = new System.Drawing.Size(783, 26);
            this.extrasDescription.TabIndex = 6;
            this.extrasDescription.TabStop = false;
            this.extrasDescription.Text = "Please select any optional packages you would like to install.";
            // 
            // installExtrasButton
            // 
            this.installExtrasButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.installExtrasButton.Enabled = false;
            this.installExtrasButton.Location = new System.Drawing.Point(4, 453);
            this.installExtrasButton.Name = "installExtrasButton";
            this.installExtrasButton.Size = new System.Drawing.Size(783, 36);
            this.installExtrasButton.TabIndex = 7;
            this.installExtrasButton.Text = "Install selected";
            this.installExtrasButton.UseVisualStyleBackColor = true;
            this.installExtrasButton.Click += new System.EventHandler(this.OnInstallExtrasClick);
            // 
            // tabSettings
            // 
            this.tabSettings.BackColor = System.Drawing.SystemColors.Control;
            this.tabSettings.Controls.Add(this.settingsPanel);
            this.tabSettings.Location = new System.Drawing.Point(4, 25);
            this.tabSettings.Margin = new System.Windows.Forms.Padding(4);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Padding = new System.Windows.Forms.Padding(4);
            this.tabSettings.Size = new System.Drawing.Size(791, 493);
            this.tabSettings.TabIndex = 3;
            this.tabSettings.Text = "Settings";
            // 
            // settingsPanel
            // 
            this.settingsPanel.AutoScroll = true;
            this.settingsPanel.Controls.Add(this.settingsGeneralGroup);
            this.settingsPanel.Controls.Add(this.settingsLoggingGroup);
            this.settingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsPanel.Location = new System.Drawing.Point(4, 4);
            this.settingsPanel.Margin = new System.Windows.Forms.Padding(4);
            this.settingsPanel.Name = "settingsPanel";
            this.settingsPanel.Padding = new System.Windows.Forms.Padding(8);
            this.settingsPanel.Size = new System.Drawing.Size(783, 485);
            this.settingsPanel.TabIndex = 0;
            // 
            // settingsGeneralGroup
            // 
            this.settingsGeneralGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsGeneralGroup.Controls.Add(this.serverNameLabel);
            this.settingsGeneralGroup.Controls.Add(this.serverNameInput);
            this.settingsGeneralGroup.Controls.Add(this.disableUpdatesCheck);
            this.settingsGeneralGroup.Controls.Add(this.disableRenamingCheck);
            this.settingsGeneralGroup.Location = new System.Drawing.Point(8, 8);
            this.settingsGeneralGroup.Margin = new System.Windows.Forms.Padding(4);
            this.settingsGeneralGroup.Name = "settingsGeneralGroup";
            this.settingsGeneralGroup.Padding = new System.Windows.Forms.Padding(4);
            this.settingsGeneralGroup.Size = new System.Drawing.Size(767, 128);
            this.settingsGeneralGroup.TabIndex = 0;
            this.settingsGeneralGroup.TabStop = false;
            this.settingsGeneralGroup.Text = "General";
            // 
            // serverNameLabel
            // 
            this.serverNameLabel.AutoSize = true;
            this.serverNameLabel.Location = new System.Drawing.Point(14, 28);
            this.serverNameLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.serverNameLabel.Name = "serverNameLabel";
            this.serverNameLabel.Size = new System.Drawing.Size(98, 16);
            this.serverNameLabel.TabIndex = 0;
            this.serverNameLabel.Text = "Server domain:";
            // 
            // serverNameInput
            // 
            this.serverNameInput.Location = new System.Drawing.Point(130, 25);
            this.serverNameInput.Margin = new System.Windows.Forms.Padding(4);
            this.serverNameInput.Name = "serverNameInput";
            this.serverNameInput.Size = new System.Drawing.Size(240, 22);
            this.serverNameInput.TabIndex = 1;
            this.serverNameInput.TextChanged += new System.EventHandler(this.OnSettingChanged);
            this.serverNameInput.Leave += new System.EventHandler(this.OnServerNameLeave);
            // 
            // disableUpdatesCheck
            // 
            this.disableUpdatesCheck.AutoSize = true;
            this.disableUpdatesCheck.Location = new System.Drawing.Point(14, 60);
            this.disableUpdatesCheck.Margin = new System.Windows.Forms.Padding(4);
            this.disableUpdatesCheck.Name = "disableUpdatesCheck";
            this.disableUpdatesCheck.Size = new System.Drawing.Size(189, 20);
            this.disableUpdatesCheck.TabIndex = 2;
            this.disableUpdatesCheck.Text = "Disable automatic updates";
            this.disableUpdatesCheck.UseVisualStyleBackColor = true;
            this.disableUpdatesCheck.CheckedChanged += new System.EventHandler(this.OnSettingChanged);
            // 
            // disableRenamingCheck
            // 
            this.disableRenamingCheck.AutoSize = true;
            this.disableRenamingCheck.Location = new System.Drawing.Point(14, 90);
            this.disableRenamingCheck.Margin = new System.Windows.Forms.Padding(4);
            this.disableRenamingCheck.Name = "disableRenamingCheck";
            this.disableRenamingCheck.Size = new System.Drawing.Size(204, 20);
            this.disableRenamingCheck.TabIndex = 3;
            this.disableRenamingCheck.Text = "Disable executable renaming";
            this.disableRenamingCheck.UseVisualStyleBackColor = true;
            this.disableRenamingCheck.CheckedChanged += new System.EventHandler(this.OnSettingChanged);
            // 
            // settingsLoggingGroup
            // 
            this.settingsLoggingGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsLoggingGroup.Controls.Add(this.enableConsoleCheck);
            this.settingsLoggingGroup.Controls.Add(this.logToFileCheck);
            this.settingsLoggingGroup.Location = new System.Drawing.Point(8, 144);
            this.settingsLoggingGroup.Margin = new System.Windows.Forms.Padding(4);
            this.settingsLoggingGroup.Name = "settingsLoggingGroup";
            this.settingsLoggingGroup.Padding = new System.Windows.Forms.Padding(4);
            this.settingsLoggingGroup.Size = new System.Drawing.Size(767, 96);
            this.settingsLoggingGroup.TabIndex = 2;
            this.settingsLoggingGroup.TabStop = false;
            this.settingsLoggingGroup.Text = "Debugging";
            // 
            // enableConsoleCheck
            // 
            this.enableConsoleCheck.AutoSize = true;
            this.enableConsoleCheck.Location = new System.Drawing.Point(14, 26);
            this.enableConsoleCheck.Margin = new System.Windows.Forms.Padding(4);
            this.enableConsoleCheck.Name = "enableConsoleCheck";
            this.enableConsoleCheck.Size = new System.Drawing.Size(165, 20);
            this.enableConsoleCheck.TabIndex = 0;
            this.enableConsoleCheck.Text = "Enable debug console";
            this.enableConsoleCheck.UseVisualStyleBackColor = true;
            this.enableConsoleCheck.CheckedChanged += new System.EventHandler(this.OnSettingChanged);
            // 
            // logToFileCheck
            // 
            this.logToFileCheck.AutoSize = true;
            this.logToFileCheck.Location = new System.Drawing.Point(14, 56);
            this.logToFileCheck.Margin = new System.Windows.Forms.Padding(4);
            this.logToFileCheck.Name = "logToFileCheck";
            this.logToFileCheck.Size = new System.Drawing.Size(86, 20);
            this.logToFileCheck.TabIndex = 1;
            this.logToFileCheck.Text = "Log to file";
            this.logToFileCheck.UseVisualStyleBackColor = true;
            this.logToFileCheck.CheckedChanged += new System.EventHandler(this.OnSettingChanged);
            // 
            // settingsToolTip
            // 
            this.settingsToolTip.AutoPopDelay = 10000;
            this.settingsToolTip.InitialDelay = 400;
            this.settingsToolTip.ReshowDelay = 100;
            // 
            // Launcher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ClientSize = new System.Drawing.Size(799, 638);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Launcher";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Titanic!";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabSelect.ResumeLayout(false);
            this.releaseSplit.Panel1.ResumeLayout(false);
            this.releaseSplit.Panel2.ResumeLayout(false);
            this.releaseSplit.ResumeLayout(false);
            this.details.ResumeLayout(false);
            this.content.ResumeLayout(false);
            this.preview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.previewImage)).EndInit();
            this.releaseHeader.ResumeLayout(false);
            this.releaseHeader.PerformLayout();
            this.tabChangelog.ResumeLayout(false);
            this.tabExtra.ResumeLayout(false);
            this.tabExtra.PerformLayout();
            this.tabSettings.ResumeLayout(false);
            this.settingsPanel.ResumeLayout(false);
            this.settingsGeneralGroup.ResumeLayout(false);
            this.settingsGeneralGroup.PerformLayout();
            this.settingsLoggingGroup.ResumeLayout(false);
            this.settingsLoggingGroup.PerformLayout();
            this.ResumeLayout(false);

        }

#endregion
		
        private System.Windows.Forms.ProgressBar updateProgress;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.WebBrowser changelogBrowser;
        private System.Windows.Forms.CheckedListBox extraCheckboxes;
        private System.Windows.Forms.TextBox statusText;
        private System.Windows.Forms.CheckBox autoStart;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabSelect;
        private System.Windows.Forms.TabPage tabChangelog;
        private System.Windows.Forms.TabPage tabExtra;
        private System.Windows.Forms.TabPage tabSettings;
        private System.Windows.Forms.Panel settingsPanel;
        private System.Windows.Forms.GroupBox settingsGeneralGroup;
        private System.Windows.Forms.Label serverNameLabel;
        private System.Windows.Forms.TextBox serverNameInput;
        private System.Windows.Forms.CheckBox disableUpdatesCheck;
        private System.Windows.Forms.CheckBox disableRenamingCheck;
        private System.Windows.Forms.GroupBox settingsLoggingGroup;
        private System.Windows.Forms.CheckBox enableConsoleCheck;
        private System.Windows.Forms.CheckBox logToFileCheck;
        private System.Windows.Forms.ToolTip settingsToolTip;
        private System.Windows.Forms.SplitContainer releaseSplit;
        private System.Windows.Forms.TreeView releases;
        private System.Windows.Forms.Panel details;
        private System.Windows.Forms.Panel content;
        private System.Windows.Forms.Panel preview;
        private System.Windows.Forms.PictureBox previewImage;
        private System.Windows.Forms.TableLayoutPanel releaseHeader;
        private System.Windows.Forms.Label versionLabel;
        private System.Windows.Forms.Label releasedLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Button selectButton;
        private System.Windows.Forms.TextBox extrasDescription;
        private System.Windows.Forms.Button installExtrasButton;
        private System.Windows.Forms.CheckBox showAtStartup;
        private Label previewText;
    }
}
