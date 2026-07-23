using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using KrishuMemoryLib;
using System.Diagnostics;
using System.Threading;

namespace FreeProject_Ob54
{
    public partial class Adb : Form
    {
        private Color themeColor = Color.FromArgb(128, 0, 255);
        public KrishuMemory memory = new KrishuMemory();
        private List<Particle> particles = new List<Particle>();
        private Random random = new Random();
        private bool isAttached = false;
        private string detectedEmulator = "";

        // User info from login
        public static string LoggedInUser = "";
        public static string UserValidity = "";

        public Adb()
        {
            InitializeComponent();
            ApplyTheme(themeColor);
            InitializeParticles();

            // Enable form dragging
            this.MouseDown += Adb_MouseDown;
            panelMain.MouseDown += Adb_MouseDown;

            // Show user info if logged in
            if (!string.IsNullOrEmpty(LoggedInUser))
            {
                lblUserInfo.Text = $"👤 User: {LoggedInUser}";
                lblUserInfo.Visible = true;
            }

            if (!string.IsNullOrEmpty(UserValidity))
            {
                lblValidity.Text = $"📅 Validity: {UserValidity}";
                lblValidity.Visible = true;
            }

            // Auto-detect emulator on load
            DetectEmulator();

            // Start particles
            timerParticles.Start();
        }

        private void Adb_Load(object sender, EventArgs e)
        {
            // Particles already started in constructor
        }

        #region Particles

        private void InitializeParticles()
        {
            particles.Clear();
            for (int i = 0; i < 80; i++)
            {
                particles.Add(new Particle
                {
                    X = random.Next(0, 530),
                    Y = random.Next(0, 350),
                    SpeedX = (float)(random.NextDouble() * 2 - 1),
                    SpeedY = (float)(random.NextDouble() * 2 - 1),
                    Size = random.Next(2, 6),
                    Opacity = (float)(random.NextDouble() * 0.5 + 0.2),
                    Type = (ParticleType)random.Next(0, 3)
                });
            }
        }

        private void panelParticles_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            foreach (var p in particles)
            {
                using (Brush brush = new SolidBrush(Color.FromArgb((int)(p.Opacity * 255), themeColor)))
                {
                    switch (p.Type)
                    {
                        case ParticleType.Circle:
                            e.Graphics.FillEllipse(brush, p.X - p.Size / 2, p.Y - p.Size / 2, p.Size, p.Size);
                            break;
                        case ParticleType.Star:
                            DrawStar(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation);
                            break;
                        case ParticleType.Line:
                            DrawLine(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation);
                            break;
                    }
                }
            }
        }

        private void timerParticles_Tick(object sender, EventArgs e)
        {
            foreach (var p in particles)
            {
                p.X += p.SpeedX;
                p.Y += p.SpeedY;
                p.Rotation += 0.5f;

                if (p.X < 0 || p.X > panelParticles.Width)
                    p.SpeedX *= -1;
                if (p.Y < 0 || p.Y > panelParticles.Height)
                    p.SpeedY *= -1;
                p.X = Math.Max(0, Math.Min(panelParticles.Width, p.X));
                p.Y = Math.Max(0, Math.Min(panelParticles.Height, p.Y));
            }
            panelParticles.Invalidate();
        }

        private void DrawStar(Graphics g, Brush brush, float x, float y, float size, float rot)
        {
            var pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                float r = i % 2 == 0 ? size : size * 0.4f;
                float a = (float)(i * Math.PI / 5 - Math.PI / 2 + rot * Math.PI / 180);
                pts[i] = new PointF(x + r * (float)Math.Cos(a), y + r * (float)Math.Sin(a));
            }
            g.FillPolygon(brush, pts);
        }

        private void DrawLine(Graphics g, Brush brush, float x, float y, float len, float rot)
        {
            float a = rot * (float)Math.PI / 180;
            using (Pen pen = new Pen(brush, 2))
                g.DrawLine(pen, x - len / 2 * (float)Math.Cos(a), y - len / 2 * (float)Math.Sin(a),
                              x + len / 2 * (float)Math.Cos(a), y + len / 2 * (float)Math.Sin(a));
        }

        private enum ParticleType { Circle, Star, Line }

        private class Particle
        {
            public float X, Y, SpeedX, SpeedY, Size, Opacity, Rotation;
            public ParticleType Type;
        }

        #endregion

        #region Emulator Detection

        private void DetectEmulator()
        {
            string[] emulators = {
                "HD-Player", "bluestacks", "BlueStacks", "Nox", "LDPlayer",
                "MEmu", "MuMu", "SmartGaGa", "GameLoop", "KOPlayer"
            };

            foreach (var emu in emulators)
            {
                if (memory.IsProcessRunning(emu))
                {
                    detectedEmulator = emu;
                    lblEmulatorDetected.Text = $"🖥️ Detected: {emu}";
                    lblEmulatorDetected.ForeColor = Color.LightGreen;
                    lblEmulatorDetected.Visible = true;
                    return;
                }
            }

            detectedEmulator = "None";
            lblEmulatorDetected.Text = "❌ No Emulator Detected";
            lblEmulatorDetected.ForeColor = Color.Red;
            lblEmulatorDetected.Visible = true;
        }

        #endregion

        private void Adb_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                WinApi.ReleaseCapture();
                WinApi.SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        private void ApplyTheme(Color color)
        {
            themeColor = color;
            btnAttach.FillColor = color;
            btnAttach.ForeColor = Color.White;
            lblTitle.ForeColor = color;
            btnChangeColor.BorderColor = color;
            btnChangeColor.ForeColor = color;
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            // Check if any emulator is running
            bool emulatorFound = false;
            string[] emulators = { "HD-Player", "bluestacks", "BlueStacks", "Nox", "LDPlayer", "MEmu", "MuMu", "SmartGaGa", "GameLoop" };

            foreach (var emu in emulators)
            {
                if (memory.IsProcessRunning(emu))
                {
                    emulatorFound = true;
                    detectedEmulator = emu;
                    break;
                }
            }

            if (!emulatorFound)
            {
                lblStatus.Text = "❌ No Emulator Found!";
                lblStatus.ForeColor = System.Drawing.Color.Yellow;
                MessageBox.Show("No emulator found!\nMake sure emulator is running.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool attached = memory.AttachToEmulator();

                if (attached)
                {
                    isAttached = true;
                    lblStatus.Text = $"✅ Attached to {detectedEmulator} (PID: {memory.ProcessId})";
                    lblStatus.ForeColor = System.Drawing.Color.Lime;

                    // Show Enter Main button
                    btnEnterMain.Visible = true;
                    btnAttach.Enabled = false;

                    // Update emulator label
                    lblEmulatorDetected.Text = $"🖥️ Connected: {detectedEmulator} (PID: {memory.ProcessId})";
                    lblEmulatorDetected.ForeColor = Color.Lime;

                    Console.Beep(800, 200);
                }
                else
                {
                    lblStatus.Text = "❌ Failed to attach!";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    MessageBox.Show("Failed to attach to emulator!\nMake sure port is 5555.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Error: " + ex.Message;
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show("Error: " + ex.Message + "\nTry restarting emulator.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnterMain_Click(object sender, EventArgs e)
        {
            if (isAttached && memory.IsAttached)
            {
                timerParticles.Stop();
                this.Hide();
                Hack hackForm = new Hack(memory);
                hackForm.Show();
            }
            else
            {
                MessageBox.Show("Not attached! Please attach first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (isAttached && memory.IsAttached)
            {
                try
                {
                    Process[] processes = Process.GetProcessesByName("HD-Player");
                    foreach (var proc in processes)
                    {
                        try { proc.Kill(); proc.WaitForExit(3000); } catch { }
                    }

                    string[] emulators = { "bluestacks", "Nox", "LDPlayer", "MEmu", "MuMu", "SmartGaGa", "GameLoop" };
                    foreach (var emu in emulators)
                    {
                        Process[] procs = Process.GetProcessesByName(emu);
                        foreach (var proc in procs)
                        {
                            try { proc.Kill(); proc.WaitForExit(3000); } catch { }
                        }
                    }
                    Thread.Sleep(1000);
                }
                catch { }
            }

            timerParticles.Stop();
            Application.Exit();
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = themeColor;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                ApplyTheme(colorDialog1.Color);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerParticles.Stop();
            base.OnFormClosing(e);
        }
    }

    public static class WinApi
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
    }
}