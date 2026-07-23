namespace FreeProject_Ob54
{
    partial class Adb
    {
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2Button btnAttach;
        private Guna.UI2.WinForms.Guna2Button btnChangeColor;
        private Guna.UI2.WinForms.Guna2Button btnEnterMain;
        private Guna.UI2.WinForms.Guna2Button btnExit;
        public System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Label lblValidity;
        private System.Windows.Forms.Label lblEmulatorDetected;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private Guna.UI2.WinForms.Guna2Panel panelParticles;
        private Guna.UI2.WinForms.Guna2Panel panelMain;
        private System.Windows.Forms.Timer timerParticles;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnAttach = new Guna.UI2.WinForms.Guna2Button();
            this.btnChangeColor = new Guna.UI2.WinForms.Guna2Button();
            this.btnEnterMain = new Guna.UI2.WinForms.Guna2Button();
            this.btnExit = new Guna.UI2.WinForms.Guna2Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblValidity = new System.Windows.Forms.Label();
            this.lblEmulatorDetected = new System.Windows.Forms.Label();
            this.panelMain = new Guna.UI2.WinForms.Guna2Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panelParticles = new Guna.UI2.WinForms.Guna2Panel();
            this.timerParticles = new System.Windows.Forms.Timer(this.components);
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.panelMain.SuspendLayout();
            this.panelParticles.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAttach
            // 
            this.btnAttach.Animated = true;
            this.btnAttach.BorderRadius = 12;
            this.btnAttach.BorderThickness = 1;
            this.btnAttach.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAttach.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAttach.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAttach.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAttach.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(0)))), ((int)(((byte)(255)))));
            this.btnAttach.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAttach.ForeColor = System.Drawing.Color.White;
            this.btnAttach.Location = new System.Drawing.Point(60, 200);
            this.btnAttach.Name = "btnAttach";
            this.btnAttach.Size = new System.Drawing.Size(150, 45);
            this.btnAttach.TabIndex = 0;
            this.btnAttach.Text = "🔗 Attach";
            this.btnAttach.Click += new System.EventHandler(this.btnAttach_Click);
            // 
            // btnChangeColor
            // 
            this.btnChangeColor.BorderRadius = 15;
            this.btnChangeColor.BorderThickness = 1;
            this.btnChangeColor.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnChangeColor.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnChangeColor.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnChangeColor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnChangeColor.FillColor = System.Drawing.Color.Transparent;
            this.btnChangeColor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnChangeColor.ForeColor = System.Drawing.Color.White;
            this.btnChangeColor.Location = new System.Drawing.Point(380, 12);
            this.btnChangeColor.Name = "btnChangeColor";
            this.btnChangeColor.Size = new System.Drawing.Size(80, 35);
            this.btnChangeColor.TabIndex = 1;
            this.btnChangeColor.Text = "🎨 Color";
            this.btnChangeColor.Click += new System.EventHandler(this.btnChangeColor_Click);
            // 
            // btnEnterMain
            // 
            this.btnEnterMain.BorderRadius = 12;
            this.btnEnterMain.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEnterMain.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEnterMain.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEnterMain.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEnterMain.FillColor = System.Drawing.Color.ForestGreen;
            this.btnEnterMain.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnEnterMain.ForeColor = System.Drawing.Color.White;
            this.btnEnterMain.Location = new System.Drawing.Point(235, 200);
            this.btnEnterMain.Name = "btnEnterMain";
            this.btnEnterMain.Size = new System.Drawing.Size(150, 45);
            this.btnEnterMain.TabIndex = 3;
            this.btnEnterMain.Text = "🚀 Enter Main";
            this.btnEnterMain.Visible = false;
            this.btnEnterMain.Click += new System.EventHandler(this.btnEnterMain_Click);
            // 
            // btnExit
            // 
            this.btnExit.BorderRadius = 12;
            this.btnExit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnExit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnExit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnExit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnExit.FillColor = System.Drawing.Color.Crimson;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(410, 200);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 45);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "❌ Exit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblStatus.Location = new System.Drawing.Point(12, 315);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(206, 23);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "⚪ Status: Disconnected";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(55, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(248, 41);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "ADB Connection";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.lblSubtitle.Location = new System.Drawing.Point(57, 53);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(105, 20);
            this.lblSubtitle.TabIndex = 4;
            this.lblSubtitle.Text = "Croxy x Cheats";
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.lblUserInfo.Location = new System.Drawing.Point(12, 270);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(0, 20);
            this.lblUserInfo.TabIndex = 5;
            // 
            // lblValidity
            // 
            this.lblValidity.AutoSize = true;
            this.lblValidity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblValidity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(200)))), ((int)(((byte)(100)))));
            this.lblValidity.Location = new System.Drawing.Point(12, 295);
            this.lblValidity.Name = "lblValidity";
            this.lblValidity.Size = new System.Drawing.Size(0, 20);
            this.lblValidity.TabIndex = 6;
            // 
            // lblEmulatorDetected
            // 
            this.lblEmulatorDetected.AutoSize = true;
            this.lblEmulatorDetected.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmulatorDetected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(255)))), ((int)(((byte)(200)))));
            this.lblEmulatorDetected.Location = new System.Drawing.Point(12, 245);
            this.lblEmulatorDetected.Name = "lblEmulatorDetected";
            this.lblEmulatorDetected.Size = new System.Drawing.Size(0, 20);
            this.lblEmulatorDetected.TabIndex = 7;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.Transparent;
            this.panelMain.Controls.Add(this.lblEmulatorDetected);
            this.panelMain.Controls.Add(this.lblValidity);
            this.panelMain.Controls.Add(this.lblUserInfo);
            this.panelMain.Controls.Add(this.btnExit);
            this.panelMain.Controls.Add(this.btnEnterMain);
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Controls.Add(this.btnChangeColor);
            this.panelMain.Controls.Add(this.lblStatus);
            this.panelMain.Controls.Add(this.btnAttach);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.lblSubtitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(530, 350);
            this.panelMain.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.label1.Location = new System.Drawing.Point(58, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(255, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Free Premium Project For Croxy Army";
            // 
            // panelParticles
            // 
            this.panelParticles.BackColor = System.Drawing.Color.Black;
            this.panelParticles.Controls.Add(this.panelMain);
            this.panelParticles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelParticles.Location = new System.Drawing.Point(0, 0);
            this.panelParticles.Name = "panelParticles";
            this.panelParticles.Size = new System.Drawing.Size(530, 350);
            this.panelParticles.TabIndex = 6;
            this.panelParticles.Paint += new System.Windows.Forms.PaintEventHandler(this.panelParticles_Paint);
            // 
            // timerParticles
            // 
            this.timerParticles.Enabled = true;
            this.timerParticles.Interval = 30;
            this.timerParticles.Tick += new System.EventHandler(this.timerParticles_Tick);
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // Adb
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 350);
            this.Controls.Add(this.panelParticles);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "Adb";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ADB Connection";
            this.Load += new System.EventHandler(this.Adb_Load);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelParticles.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}