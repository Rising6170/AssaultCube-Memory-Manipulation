namespace AssaultCubeCheat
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
            timerMain = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // chkInfiniteAmmo
            // 
            chkInfiniteAmmo.AutoSize = true;
            chkInfiniteAmmo.Location = new Point(233, 62);
            chkInfiniteAmmo.Name = "chkInfiniteAmmo";
            chkInfiniteAmmo.Size = new Size(101, 24);
            chkInfiniteAmmo.TabIndex = 0;
            chkInfiniteAmmo.Text = "checkBox1";
            chkInfiniteAmmo.UseVisualStyleBackColor = true;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chkInfiniteAmmo);
            Name = "MenuForm";
            Text = "MenuForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkInfiniteAmmo;
        private System.Windows.Forms.Timer timerMain;
    }
}
