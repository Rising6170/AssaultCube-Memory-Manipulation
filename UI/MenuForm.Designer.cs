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
            chkInfiniteAmmo = new CheckBox();
            chkWallhack = new CheckBox();
            chkAimbot = new CheckBox();
            timerMain = new System.Windows.Forms.Timer(components);
            timerOverlay = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // chkInfiniteAmmo
            // 
            chkInfiniteAmmo.AutoSize = true;
            chkInfiniteAmmo.Location = new Point(12, 12);
            chkInfiniteAmmo.Name = "chkInfiniteAmmo";
            chkInfiniteAmmo.Size = new Size(147, 24);
            chkInfiniteAmmo.TabIndex = 0;
            chkInfiniteAmmo.Text = "Munitions infinies";
            chkInfiniteAmmo.UseVisualStyleBackColor = true;
            chkInfiniteAmmo.CheckedChanged += chkInfiniteAmmo_CheckedChanged;
            // 
            // chkWallhack
            // 
            chkWallhack.AutoSize = true;
            chkWallhack.Location = new Point(12, 42);
            chkWallhack.Name = "chkWallhack";
            chkWallhack.Size = new Size(147, 24);
            chkWallhack.TabIndex = 1;
            chkWallhack.Text = "Wallhack (ESP 2D)";
            chkWallhack.UseVisualStyleBackColor = true;
            chkWallhack.CheckedChanged += chkWallhack_CheckedChanged;
            // 
            // chkAimbot
            // 
            chkAimbot.AutoSize = true;
            chkAimbot.Location = new Point(12, 72);
            chkAimbot.Name = "chkAimbot";
            chkAimbot.Size = new Size(147, 24);
            chkAimbot.TabIndex = 2;
            chkAimbot.Text = "Aimbot (Clic droit)";
            chkAimbot.UseVisualStyleBackColor = true;
            chkAimbot.CheckedChanged += chkAimbot_CheckedChanged;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(313, 450);
            Controls.Add(chkAimbot);
            Controls.Add(chkWallhack);
            Controls.Add(chkInfiniteAmmo);
            Name = "MenuForm";
            Text = "C# AssaultCube cheats";
            Load += MenuForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkInfiniteAmmo;
        private CheckBox chkWallhack;
        private CheckBox chkAimbot;
        private System.Windows.Forms.Timer timerMain;
        private System.Windows.Forms.Timer timerOverlay;
    }
}
