namespace AssaultCubeCheat.UI
{
    partial class MenuForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuForm));
            menuStripMain = new MenuStrip();
            fichierToolStripMenuItem = new ToolStripMenuItem();
            sauvegarderPresetToolStripMenuItem = new ToolStripMenuItem();
            choisirPresetToolStripMenuItem = new ToolStripMenuItem();
            preset1ToolStripMenuItem = new ToolStripMenuItem();
            preset2ToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            optionsToolStripMenuItem = new ToolStripMenuItem();
            langueToolStripMenuItem = new ToolStripMenuItem();
            francaisToolStripMenuItem = new ToolStripMenuItem();
            anglaisToolStripMenuItem = new ToolStripMenuItem();
            chkDisableAll = new CheckBox();
            chkInfiniteAmmo = new CheckBox();
            chkGodMode = new CheckBox();
            chkWallhack = new CheckBox();
            lblWallhackFreq = new Label();
            trackBarWallhackFreq = new TrackBar();
            chkAutoDetectRefreshRate = new CheckBox();
            chkAimbot = new CheckBox();
            lblAimbotPriority = new Label();
            cmbAimbotPriority = new ComboBox();
            timerMain = new System.Windows.Forms.Timer(components);
            timerOverlay = new System.Windows.Forms.Timer(components);
            menuStripMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarWallhackFreq).BeginInit();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.ImageScalingSize = new Size(20, 20);
            menuStripMain.Items.AddRange(new ToolStripItem[] { fichierToolStripMenuItem, editToolStripMenuItem, viewToolStripMenuItem, optionsToolStripMenuItem });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Size = new Size(313, 28);
            menuStripMain.TabIndex = 0;
            menuStripMain.Text = "menuStripMain";
            // 
            // fichierToolStripMenuItem
            // 
            fichierToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sauvegarderPresetToolStripMenuItem, choisirPresetToolStripMenuItem });
            fichierToolStripMenuItem.Name = "fichierToolStripMenuItem";
            fichierToolStripMenuItem.Size = new Size(66, 24);
            fichierToolStripMenuItem.Text = "Fichier";
            // 
            // sauvegarderPresetToolStripMenuItem
            // 
            sauvegarderPresetToolStripMenuItem.Name = "sauvegarderPresetToolStripMenuItem";
            sauvegarderPresetToolStripMenuItem.Size = new Size(240, 26);
            sauvegarderPresetToolStripMenuItem.Text = "Sauvegarder un preset";
            // 
            // choisirPresetToolStripMenuItem
            // 
            choisirPresetToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { preset1ToolStripMenuItem, preset2ToolStripMenuItem });
            choisirPresetToolStripMenuItem.Name = "choisirPresetToolStripMenuItem";
            choisirPresetToolStripMenuItem.Size = new Size(240, 26);
            choisirPresetToolStripMenuItem.Text = "Choisir un preset";
            // 
            // preset1ToolStripMenuItem
            // 
            preset1ToolStripMenuItem.Name = "preset1ToolStripMenuItem";
            preset1ToolStripMenuItem.Size = new Size(144, 26);
            preset1ToolStripMenuItem.Text = "Preset 1";
            // 
            // preset2ToolStripMenuItem
            // 
            preset2ToolStripMenuItem.Name = "preset2ToolStripMenuItem";
            preset2ToolStripMenuItem.Size = new Size(144, 26);
            preset2ToolStripMenuItem.Text = "Preset 2";
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(49, 24);
            editToolStripMenuItem.Text = "Edit";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(55, 24);
            viewToolStripMenuItem.Text = "View";
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { langueToolStripMenuItem });
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new Size(75, 24);
            optionsToolStripMenuItem.Text = "Options";
            // 
            // langueToolStripMenuItem
            // 
            langueToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { francaisToolStripMenuItem, anglaisToolStripMenuItem });
            langueToolStripMenuItem.Name = "langueToolStripMenuItem";
            langueToolStripMenuItem.Size = new Size(140, 26);
            langueToolStripMenuItem.Text = "Langue";
            // 
            // francaisToolStripMenuItem
            // 
            francaisToolStripMenuItem.Checked = true;
            francaisToolStripMenuItem.CheckState = CheckState.Checked;
            francaisToolStripMenuItem.Name = "francaisToolStripMenuItem";
            francaisToolStripMenuItem.Size = new Size(145, 26);
            francaisToolStripMenuItem.Text = "Français";
            // 
            // anglaisToolStripMenuItem
            // 
            anglaisToolStripMenuItem.Name = "anglaisToolStripMenuItem";
            anglaisToolStripMenuItem.Size = new Size(145, 26);
            anglaisToolStripMenuItem.Text = "Anglais";
            // 
            // chkDisableAll
            // 
            chkDisableAll.Appearance = Appearance.Button;
            chkDisableAll.Location = new Point(12, 38);
            chkDisableAll.Name = "chkDisableAll";
            chkDisableAll.Size = new Size(289, 32);
            chkDisableAll.TabIndex = 1;
            chkDisableAll.Text = "Désactiver tous les cheats";
            chkDisableAll.TextAlign = ContentAlignment.MiddleCenter;
            chkDisableAll.UseVisualStyleBackColor = true;
            // 
            // chkInfiniteAmmo
            // 
            chkInfiniteAmmo.AutoSize = true;
            chkInfiniteAmmo.Location = new Point(12, 84);
            chkInfiniteAmmo.Name = "chkInfiniteAmmo";
            chkInfiniteAmmo.Size = new Size(147, 24);
            chkInfiniteAmmo.TabIndex = 2;
            chkInfiniteAmmo.Text = "Munitions infinies";
            chkInfiniteAmmo.UseVisualStyleBackColor = true;
            chkInfiniteAmmo.CheckedChanged += chkInfiniteAmmo_CheckedChanged;
            // 
            // chkGodMode
            // 
            chkGodMode.AutoSize = true;
            chkGodMode.Location = new Point(12, 114);
            chkGodMode.Name = "chkGodMode";
            chkGodMode.Size = new Size(102, 24);
            chkGodMode.TabIndex = 3;
            chkGodMode.Text = "God Mode";
            chkGodMode.UseVisualStyleBackColor = true;
            // 
            // chkWallhack
            // 
            chkWallhack.AutoSize = true;
            chkWallhack.Location = new Point(12, 144);
            chkWallhack.Name = "chkWallhack";
            chkWallhack.Size = new Size(151, 24);
            chkWallhack.TabIndex = 4;
            chkWallhack.Text = "Wallhack (ESP 2D)";
            chkWallhack.UseVisualStyleBackColor = true;
            chkWallhack.CheckedChanged += chkWallhack_CheckedChanged;
            // 
            // lblWallhackFreq
            // 
            lblWallhackFreq.AutoSize = true;
            lblWallhackFreq.Location = new Point(12, 176);
            lblWallhackFreq.Name = "lblWallhackFreq";
            lblWallhackFreq.Size = new Size(259, 20);
            lblWallhackFreq.TabIndex = 5;
            lblWallhackFreq.Text = "Fréquence Wallhack (30 Hz - 480 Hz) :";
            // 
            // trackBarWallhackFreq
            // 
            trackBarWallhackFreq.Location = new Point(12, 199);
            trackBarWallhackFreq.Maximum = 480;
            trackBarWallhackFreq.Minimum = 30;
            trackBarWallhackFreq.Name = "trackBarWallhackFreq";
            trackBarWallhackFreq.Size = new Size(289, 56);
            trackBarWallhackFreq.TabIndex = 6;
            trackBarWallhackFreq.TickFrequency = 30;
            trackBarWallhackFreq.Value = 60;
            // 
            // chkAutoDetectRefreshRate
            // 
            chkAutoDetectRefreshRate.AutoSize = true;
            chkAutoDetectRefreshRate.Location = new Point(12, 250);
            chkAutoDetectRefreshRate.Name = "chkAutoDetectRefreshRate";
            chkAutoDetectRefreshRate.Size = new Size(242, 24);
            chkAutoDetectRefreshRate.TabIndex = 7;
            chkAutoDetectRefreshRate.Text = "Détecter la fréquence de l'écran";
            chkAutoDetectRefreshRate.UseVisualStyleBackColor = true;
            // 
            // chkAimbot
            // 
            chkAimbot.AutoSize = true;
            chkAimbot.Location = new Point(12, 290);
            chkAimbot.Name = "chkAimbot";
            chkAimbot.Size = new Size(155, 24);
            chkAimbot.TabIndex = 8;
            chkAimbot.Text = "Aimbot (Clic droit)";
            chkAimbot.UseVisualStyleBackColor = true;
            chkAimbot.CheckedChanged += chkAimbot_CheckedChanged;
            // 
            // lblAimbotPriority
            // 
            lblAimbotPriority.AutoSize = true;
            lblAimbotPriority.Location = new Point(12, 322);
            lblAimbotPriority.Name = "lblAimbotPriority";
            lblAimbotPriority.Size = new Size(200, 20);
            lblAimbotPriority.TabIndex = 9;
            lblAimbotPriority.Text = "Cible prioritaire de l'aimbot :";
            // 
            // cmbAimbotPriority
            // 
            cmbAimbotPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAimbotPriority.FormattingEnabled = true;
            cmbAimbotPriority.Items.AddRange(new object[] { "HP les plus bas", "Plus proche", "Plus haut dans le classement" });
            cmbAimbotPriority.Location = new Point(12, 346);
            cmbAimbotPriority.Name = "cmbAimbotPriority";
            cmbAimbotPriority.Size = new Size(289, 28);
            cmbAimbotPriority.TabIndex = 10;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(313, 400);
            Controls.Add(cmbAimbotPriority);
            Controls.Add(lblAimbotPriority);
            Controls.Add(chkAimbot);
            Controls.Add(chkAutoDetectRefreshRate);
            Controls.Add(trackBarWallhackFreq);
            Controls.Add(lblWallhackFreq);
            Controls.Add(chkWallhack);
            Controls.Add(chkGodMode);
            Controls.Add(chkInfiniteAmmo);
            Controls.Add(chkDisableAll);
            Controls.Add(menuStripMain);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStripMain;
            Name = "MenuForm";
            Text = "C# AssaultCube cheats";
            Load += MenuForm_Load;
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarWallhackFreq).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripMain;
        private ToolStripMenuItem fichierToolStripMenuItem;
        private ToolStripMenuItem sauvegarderPresetToolStripMenuItem;
        private ToolStripMenuItem choisirPresetToolStripMenuItem;
        private ToolStripMenuItem preset1ToolStripMenuItem;
        private ToolStripMenuItem preset2ToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private ToolStripMenuItem langueToolStripMenuItem;
        private ToolStripMenuItem francaisToolStripMenuItem;
        private ToolStripMenuItem anglaisToolStripMenuItem;
        private CheckBox chkDisableAll;
        private CheckBox chkInfiniteAmmo;
        private CheckBox chkGodMode;
        private CheckBox chkWallhack;
        private Label lblWallhackFreq;
        private TrackBar trackBarWallhackFreq;
        private CheckBox chkAutoDetectRefreshRate;
        private CheckBox chkAimbot;
        private Label lblAimbotPriority;
        private ComboBox cmbAimbotPriority;
        private System.Windows.Forms.Timer timerMain;
        private System.Windows.Forms.Timer timerOverlay;
    }
}
