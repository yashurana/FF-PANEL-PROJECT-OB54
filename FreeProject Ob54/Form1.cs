using System;
using System.Drawing;
using System.Windows.Forms;
using KeyAuth;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace FreeProject_Ob54
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public static readonly api KeyAuthApp = new api(
             name: "AsheeOntop",
            ownerid: "b7GIoX6har",
            version: "1.0"
        );

        private Timer blinkTimer;
        private bool isBlinkVisible = true;
        private Timer changeLabelTimer;
        private int labelIndex = 0;
        private string[] changingMessages = {
            "✨ a name u can trust",
            "🚀 Paid Panel Available",
            "💎 Croxy x Cheats",
            "🌟 Want a panel?",
            "⚡ Create a ticket or",
            "🔥 Message Croxy Owner",
            "💪 Jeet,Ravan",
            "🎯 a name u can trust"
        };

        private Timer particleTimer;
        private List<Particle> particles = new List<Particle>();
        private Random random = new Random();
        private Color themeColor = Color.FromArgb(128, 0, 255);
        private string currentParticleMode = "All";

        private bool isUserHovered = false;
        private bool isPassHovered = false;

        private enum ParticleType
        {
            Circle, Star, Line, Triangle, Square, Diamond, Cross, Heart, Arrow, Lightning
        }

        public Form1()
        {
            InitializeComponent();

            // Sab se pehle events setup karo
            SetupEvents();
            SetupHoverEffects();

            this.MouseDown += Form_MouseDown;
            this.lblTitle.MouseDown += Form_MouseDown;
            this.lblSubtitle.MouseDown += Form_MouseDown;

            // Theme apply karo
            ApplyTheme(themeColor);
            StartTimers();
            StartParticles();
            Task.Run(async () => await InitializeKeyAuth());
        }

        private Color GetHoverColor(Color baseColor)
        {
            return Color.FromArgb(
                Math.Min(255, baseColor.R + 50),
                Math.Min(255, baseColor.G + 50),
                Math.Min(255, baseColor.B + 50)
            );
        }

        private void ApplyTheme(Color color)
        {
            themeColor = color;

            // Title
            lblTitle.ForeColor = color;

            // Login Button
            btnLogin.BackColor = color;

            // Register Button Border
            btnRegister.FlatAppearance.BorderColor = color;

            // Theme Button Border
            btnChangeColor.FlatAppearance.BorderColor = color;

            // ComboBox
            cmbParticleType.ForeColor = Color.White;
            cmbParticleType.BackColor = Color.FromArgb(30, 30, 35);

            // ===== TEXTBOX BORDER - THEME COLOR =====
            txtUser.BorderColor = color;
            txtPass.BorderColor = color;

            // Agar hovered hai toh hover color set karo
            if (isUserHovered)
                txtUser.BorderColor = GetHoverColor(color);
            if (isPassHovered)
                txtPass.BorderColor = GetHoverColor(color);

            // Particles
            foreach (var particle in particles)
                particle.Color = color;

            UpdateStatus($"🎨 Theme Changed to {color.Name}!", Color.FromArgb(100, 200, 255));
        }

        private void SetupEvents()
        {
            btnClose.Click += (s, e) => Application.Exit();
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            btnChangeColor.Click += BtnChangeColor_Click;
            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
        }

        private void SetupHoverEffects()
        {
            // ===== CLOSE BUTTON =====
            btnClose.MouseEnter += (s, e) => { btnClose.BackColor = Color.FromArgb(200, 30, 30); btnClose.ForeColor = Color.White; };
            btnClose.MouseLeave += (s, e) => { btnClose.BackColor = Color.Transparent; btnClose.ForeColor = Color.FromArgb(150, 150, 150); };

            // ===== MINIMIZE BUTTON =====
            btnMinimize.MouseEnter += (s, e) => { btnMinimize.BackColor = Color.FromArgb(60, 60, 70); btnMinimize.ForeColor = Color.White; };
            btnMinimize.MouseLeave += (s, e) => { btnMinimize.BackColor = Color.Transparent; btnMinimize.ForeColor = Color.FromArgb(150, 150, 150); };

            // ===== LOGIN BUTTON =====
            btnLogin.MouseEnter += (s, e) =>
            {
                btnLogin.BackColor = GetHoverColor(themeColor);
                btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            };
            btnLogin.MouseLeave += (s, e) =>
            {
                btnLogin.BackColor = themeColor;
                btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            };

            // ===== REGISTER BUTTON =====
            btnRegister.MouseEnter += (s, e) =>
            {
                btnRegister.BackColor = GetHoverColor(themeColor);
                btnRegister.ForeColor = Color.White;
                btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                btnRegister.FlatAppearance.BorderColor = GetHoverColor(themeColor);
                btnRegister.FlatAppearance.BorderSize = 2;
            };
            btnRegister.MouseLeave += (s, e) =>
            {
                btnRegister.BackColor = Color.Transparent;
                btnRegister.ForeColor = Color.FromArgb(150, 150, 160);
                btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                btnRegister.FlatAppearance.BorderColor = themeColor;
                btnRegister.FlatAppearance.BorderSize = 2;
            };

            // ===== THEME BUTTON =====
            btnChangeColor.MouseEnter += (s, e) =>
            {
                btnChangeColor.BackColor = GetHoverColor(themeColor);
                btnChangeColor.ForeColor = Color.White;
                btnChangeColor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnChangeColor.FlatAppearance.BorderColor = GetHoverColor(themeColor);
                btnChangeColor.FlatAppearance.BorderSize = 2;
            };
            btnChangeColor.MouseLeave += (s, e) =>
            {
                btnChangeColor.BackColor = Color.Transparent;
                btnChangeColor.ForeColor = Color.White;
                btnChangeColor.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
                btnChangeColor.FlatAppearance.BorderColor = themeColor;
                btnChangeColor.FlatAppearance.BorderSize = 1;
            };

            // ===== USERNAME TEXTBOX =====
            txtUser.MouseEnter += (s, e) =>
            {
                isUserHovered = true;
                txtUser.BorderColor = GetHoverColor(themeColor);
                txtUser.BorderThickness = 3;
            };
            txtUser.MouseLeave += (s, e) =>
            {
                isUserHovered = false;
                txtUser.BorderColor = themeColor;
                txtUser.BorderThickness = 2;
            };
            txtUser.Enter += (s, e) =>
            {
                txtUser.BorderColor = GetHoverColor(themeColor);
                txtUser.BorderThickness = 3;
                if (txtUser.Text == "Username")
                {
                    txtUser.Text = "";
                    txtUser.ForeColor = Color.White;
                }
            };
            txtUser.Leave += (s, e) =>
            {
                txtUser.BorderColor = themeColor;
                txtUser.BorderThickness = 2;
                if (string.IsNullOrWhiteSpace(txtUser.Text))
                {
                    txtUser.Text = "Username";
                    txtUser.ForeColor = Color.Gray;
                }
            };

            // ===== PASSWORD TEXTBOX =====
            txtPass.MouseEnter += (s, e) =>
            {
                isPassHovered = true;
                txtPass.BorderColor = GetHoverColor(themeColor);
                txtPass.BorderThickness = 3;
            };
            txtPass.MouseLeave += (s, e) =>
            {
                isPassHovered = false;
                txtPass.BorderColor = themeColor;
                txtPass.BorderThickness = 2;
            };
            txtPass.Enter += (s, e) =>
            {
                txtPass.BorderColor = GetHoverColor(themeColor);
                txtPass.BorderThickness = 3;
                if (txtPass.Text == "Password")
                {
                    txtPass.Text = "";
                    txtPass.ForeColor = Color.White;
                    txtPass.PasswordChar = '•';
                }
            };
            txtPass.Leave += (s, e) =>
            {
                txtPass.BorderColor = themeColor;
                txtPass.BorderThickness = 2;
                if (string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    txtPass.Text = "Password";
                    txtPass.ForeColor = Color.Gray;
                    txtPass.PasswordChar = '\0';
                }
            };
        }

        private void BtnChangeColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = themeColor;
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    ApplyTheme(colorDialog.Color);
                }
            }
        }

        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        private void cmbParticleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbParticleType.SelectedItem == null) return;
            currentParticleMode = cmbParticleType.SelectedItem.ToString();
            particles.Clear();
            CreateParticles();
        }

        private void CreateParticles()
        {
            int total = 100;
            if (currentParticleMode == "All (10 Shapes)")
            {
                foreach (ParticleType type in Enum.GetValues(typeof(ParticleType)))
                    for (int i = 0; i < total / 10; i++)
                        particles.Add(CreateParticle(type));
            }
            else
            {
                ParticleType selected = GetSelectedType();
                for (int i = 0; i < total; i++)
                    particles.Add(CreateParticle(selected));
            }
        }

        private ParticleType GetSelectedType()
        {
            string mode = currentParticleMode;
            if (mode.Contains("Circle")) return ParticleType.Circle;
            if (mode.Contains("Star")) return ParticleType.Star;
            if (mode.Contains("Line")) return ParticleType.Line;
            if (mode.Contains("Triangle")) return ParticleType.Triangle;
            if (mode.Contains("Square")) return ParticleType.Square;
            if (mode.Contains("Diamond")) return ParticleType.Diamond;
            if (mode.Contains("Cross")) return ParticleType.Cross;
            if (mode.Contains("Heart")) return ParticleType.Heart;
            if (mode.Contains("Arrow")) return ParticleType.Arrow;
            if (mode.Contains("Lightning")) return ParticleType.Lightning;
            return ParticleType.Circle;
        }

        private Particle CreateParticle(ParticleType type)
        {
            var p = new Particle
            {
                X = random.Next(0, this.Width),
                Y = random.Next(0, this.Height),
                SpeedX = (float)(random.NextDouble() * 1.2 - 0.6),
                SpeedY = (float)(random.NextDouble() * 1.2 - 0.6),
                Color = themeColor,
                Opacity = (float)(random.NextDouble() * 0.5 + 0.3),
                Type = type,
                Rotation = 0
            };

            switch (type)
            {
                case ParticleType.Circle: p.Size = random.Next(3, 7); break;
                case ParticleType.Star: p.Size = random.Next(4, 9); p.SpeedX *= 0.8f; p.SpeedY *= 0.8f; break;
                case ParticleType.Line: p.Size = random.Next(8, 16); p.SpeedX *= 1.2f; p.SpeedY *= 1.2f; p.Opacity *= 0.8f; p.Rotation = random.Next(0, 360); break;
                case ParticleType.Triangle: p.Size = random.Next(4, 8); p.SpeedX *= 0.7f; p.SpeedY *= 0.7f; break;
                case ParticleType.Square: p.Size = random.Next(4, 8); p.SpeedX *= 0.8f; p.SpeedY *= 0.8f; break;
                case ParticleType.Diamond: p.Size = random.Next(4, 8); p.SpeedX *= 0.6f; p.SpeedY *= 0.6f; break;
                case ParticleType.Cross: p.Size = random.Next(5, 10); p.SpeedX *= 0.5f; p.SpeedY *= 0.5f; break;
                case ParticleType.Heart: p.Size = random.Next(4, 8); p.SpeedX *= 0.4f; p.SpeedY *= 0.4f; break;
                case ParticleType.Arrow: p.Size = random.Next(6, 12); p.SpeedX *= 0.7f; p.SpeedY *= 0.7f; p.Rotation = random.Next(0, 360); break;
                case ParticleType.Lightning: p.Size = random.Next(5, 10); p.SpeedX *= 0.6f; p.SpeedY *= 0.6f; break;
            }
            return p;
        }

        private void StartParticles()
        {
            currentParticleMode = "All (10 Shapes)";
            if (cmbParticleType != null) cmbParticleType.SelectedIndex = 0;
            CreateParticles();

            particleTimer = new Timer();
            particleTimer.Interval = 25;
            particleTimer.Tick += ParticleTimer_Tick;
            particleTimer.Start();

            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            this.Paint += Form1_Paint;
        }

        private void ParticleTimer_Tick(object sender, EventArgs e)
        {
            foreach (var p in particles)
            {
                p.X += p.SpeedX;
                p.Y += p.SpeedY;
                if (p.Type == ParticleType.Star || p.Type == ParticleType.Line) p.Rotation += 1.5f;
                else if (p.Type == ParticleType.Diamond || p.Type == ParticleType.Triangle) p.Rotation += 1.0f;
                else if (p.Type == ParticleType.Arrow) p.Rotation += 0.5f;

                if (p.X < 0 || p.X > this.Width) p.SpeedX *= -1;
                if (p.Y < 0 || p.Y > this.Height) p.SpeedY *= -1;
                p.X = Math.Max(0, Math.Min(this.Width, p.X));
                p.Y = Math.Max(0, Math.Min(this.Height, p.Y));
            }
            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            foreach (var p in particles)
            {
                using (Brush brush = new SolidBrush(Color.FromArgb((int)(p.Opacity * 255), p.Color)))
                {
                    switch (p.Type)
                    {
                        case ParticleType.Circle: e.Graphics.FillEllipse(brush, p.X - p.Size / 2, p.Y - p.Size / 2, p.Size, p.Size); break;
                        case ParticleType.Star: DrawStar(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                        case ParticleType.Line: DrawLine(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                        case ParticleType.Triangle: DrawTriangle(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                        case ParticleType.Square: DrawSquare(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                        case ParticleType.Diamond: DrawDiamond(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                        case ParticleType.Cross: DrawCross(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                        case ParticleType.Heart: DrawHeart(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                        case ParticleType.Arrow: DrawArrow(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                        case ParticleType.Lightning: DrawLightning(e.Graphics, brush, p.X, p.Y, p.Size, p.Rotation); break;
                    }
                }
            }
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

        private void DrawTriangle(Graphics g, Brush brush, float x, float y, float size, float rot)
        {
            var pts = new PointF[3];
            for (int i = 0; i < 3; i++)
            {
                float a = (float)(i * 2 * Math.PI / 3 - Math.PI / 2 + rot * Math.PI / 180);
                pts[i] = new PointF(x + size * (float)Math.Cos(a), y + size * (float)Math.Sin(a));
            }
            g.FillPolygon(brush, pts);
        }

        private void DrawSquare(Graphics g, Brush brush, float x, float y, float size, float rot)
        {
            var pts = new PointF[4];
            for (int i = 0; i < 4; i++)
            {
                float a = (float)(i * 2 * Math.PI / 4 - Math.PI / 4 + rot * Math.PI / 180);
                pts[i] = new PointF(x + size * (float)Math.Cos(a), y + size * (float)Math.Sin(a));
            }
            g.FillPolygon(brush, pts);
        }

        private void DrawDiamond(Graphics g, Brush brush, float x, float y, float size, float rot)
        {
            var pts = new PointF[4];
            for (int i = 0; i < 4; i++)
            {
                float a = (float)(i * 2 * Math.PI / 4 + rot * Math.PI / 180);
                pts[i] = new PointF(x + size * (float)Math.Cos(a), y + size * (float)Math.Sin(a));
            }
            g.FillPolygon(brush, pts);
        }

        private void DrawCross(Graphics g, Brush brush, float x, float y, float size, float rot)
        {
            float h = size / 2, t = size / 4;
            float a = rot * (float)Math.PI / 180;
            float[] ox = { -h, -t, -t, -h, h, t, t, h, h, t, t, h };
            float[] oy = { -t, -h, h, t, t, h, -h, -t, -t, -h, h, t };
            var pts = new PointF[12];
            for (int i = 0; i < 12; i++)
            {
                pts[i] = new PointF(
                    x + ox[i] * (float)Math.Cos(a) - oy[i] * (float)Math.Sin(a),
                    y + ox[i] * (float)Math.Sin(a) + oy[i] * (float)Math.Cos(a)
                );
            }
            g.FillPolygon(brush, pts);
        }

        private void DrawHeart(Graphics g, Brush brush, float x, float y, float size, float rot)
        {
            var pts = new PointF[20];
            float s = size / 2;
            float a = rot * (float)Math.PI / 180;
            for (int i = 0; i < 20; i++)
            {
                float t = i * 2 * (float)Math.PI / 20;
                float hx = 16 * (float)Math.Pow(Math.Sin(t), 3) / 16 * s;
                float hy = -(13 * (float)Math.Cos(t) - 5 * (float)Math.Cos(2 * t) - 2 * (float)Math.Cos(3 * t) - (float)Math.Cos(4 * t)) / 16 * s;
                pts[i] = new PointF(
                    x + hx * (float)Math.Cos(a) - hy * (float)Math.Sin(a),
                    y + hx * (float)Math.Sin(a) + hy * (float)Math.Cos(a)
                );
            }
            g.FillPolygon(brush, pts);
        }

        private void DrawArrow(Graphics g, Brush brush, float x, float y, float size, float rot)
        {
            float h = size / 2;
            float a = rot * (float)Math.PI / 180;
            float[] ox = { -h, -h * 0.6f, -h * 0.6f, -h * 0.2f, h * 0.2f, h * 0.2f, h };
            float[] oy = { 0, -h * 0.3f, -h * 0.6f, -h * 0.6f, -h * 0.6f, -h * 0.3f, 0 };
            var pts = new PointF[7];
            for (int i = 0; i < 7; i++)
                pts[i] = new PointF(
                    x + ox[i] * (float)Math.Cos(a) - oy[i] * (float)Math.Sin(a),
                    y + ox[i] * (float)Math.Sin(a) + oy[i] * (float)Math.Cos(a)
                );
            g.FillPolygon(brush, pts);
        }

        private void DrawLightning(Graphics g, Brush brush, float x, float y, float size, float rot)
        {
            float h = size / 2;
            float a = rot * (float)Math.PI / 180;
            float[] ox = { -h * 0.3f, -h * 0.5f, -h * 0.1f, -h * 0.2f, h * 0.3f, h * 0.1f, h * 0.5f, -h * 0.1f };
            float[] oy = { -h, -h * 0.3f, -h * 0.1f, h * 0.1f, h * 0.3f, h * 0.5f, h * 0.7f, h * 0.9f };
            var pts = new PointF[8];
            for (int i = 0; i < 8; i++)
                pts[i] = new PointF(
                    x + ox[i] * (float)Math.Cos(a) - oy[i] * (float)Math.Sin(a),
                    y + ox[i] * (float)Math.Sin(a) + oy[i] * (float)Math.Cos(a)
                );
            g.FillPolygon(brush, pts);
        }

        private class Particle
        {
            public float X, Y, SpeedX, SpeedY, Size, Opacity, Rotation;
            public Color Color;
            public ParticleType Type;
        }

        private void StartTimers()
        {
            blinkTimer = new Timer();
            blinkTimer.Interval = 1400;
            blinkTimer.Tick += (s, e) => { isBlinkVisible = !isBlinkVisible; lblTitle.Visible = isBlinkVisible; };
            blinkTimer.Start();

            changeLabelTimer = new Timer();
            changeLabelTimer.Interval = 1000;
            changeLabelTimer.Tick += (s, e) => { labelIndex = (labelIndex + 1) % changingMessages.Length; lblSubtitle.Text = changingMessages[labelIndex]; };
            changeLabelTimer.Start();
        }

        private async Task InitializeKeyAuth()
        {
            UpdateStatus("⏳ Initializing KeyAuth...", Color.Yellow);
            try
            {
                await KeyAuthApp.init();
                UpdateStatus("🟢 Welcome To Croxy x Cheats!", Color.Lime);
            }
            catch (Exception)
            {
                UpdateStatus("🔴 Connection Failed", Color.Red);
            }
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                UpdateStatus("❌ Please enter credentials", Color.Orange);
                MessageBox.Show("Please enter username and password!", "Croxy Cheats",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "LOGGING IN...";
            UpdateStatus("⏳ Checking...", Color.Yellow);

            try
            {
                await KeyAuthApp.login(user, pass);
                if (KeyAuthApp.response.success)
                {
                    Sohan.NotificationForm.ShowNotification("Notification", "Success", Sohan.NotificationType.Success);
                    btnLogin.Text = "✅ LOGGED IN";
                    btnLogin.BackColor = Color.Lime;

                    this.Hide();
                    Adb mainForm = new Adb    ();
                    mainForm.Show();

                    MessageBox.Show("✅ Login Successful!\nWelcome to Croxy x Cheats!", "Croxy Cheats",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    await Task.Delay(3000);
                    btnLogin.Text = "LOGIN";
                    btnLogin.BackColor = themeColor;
                }
                else
                {
                    Sohan.NotificationForm.ShowNotification("Notification", "{KeyAuthApp.response.message}", Sohan.NotificationType.Failed);
                    MessageBox.Show($"Login Failed: {KeyAuthApp.response.message}", "Croxy Cheats",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                   
                }
            }
            catch (Exception ex)
            {
                UpdateStatus("❌ Error", Color.Red);
                MessageBox.Show($"Error: {ex.Message}", "Croxy Cheats",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnLogin.Enabled = true;
            if (btnLogin.Text != "✅ LOGGED IN")
                btnLogin.Text = "LOGIN";
        }

        private async void BtnRegister_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                UpdateStatus("❌ Please enter credentials", Color.Orange);
                MessageBox.Show("Please enter username and password!", "Croxy Cheats",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass.Length < 6)
            {
                UpdateStatus("❌ Password must be 6+ characters", Color.Orange);
                MessageBox.Show("Password must be at least 6 characters!", "Croxy Cheats",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UpdateStatus("⏳ Registering...", Color.Yellow);

            try
            {
                await KeyAuthApp.register(user, pass, "");
                if (KeyAuthApp.response.success)
                {
                    UpdateStatus("✅ Registration Successful!", Color.Lime);
                    MessageBox.Show("✅ Registration Successful!\nPlease login now.", "Croxy Cheats",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    UpdateStatus("❌ Registration Failed", Color.Red);
                    MessageBox.Show($"Registration Failed: {KeyAuthApp.response.message}", "Croxy Cheats",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                UpdateStatus("❌ Error", Color.Red);
                MessageBox.Show($"Error: {ex.Message}", "Croxy Cheats",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatus(string message, Color color)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateStatus(message, color)));
                return;
            }
            Status.Text = message;
            Status.ForeColor = color;
        }

        private void txtUser_TextChanged(object sender, EventArgs e) { }
        private void txtPass_TextChanged(object sender, EventArgs e) { }
        private void lblSubtitle_Click(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) 
        {
            systemsp.memory.Start();
        }
    
        private void Status_Click(object sender, EventArgs e) { }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            particleTimer?.Stop();
            blinkTimer?.Stop();
            changeLabelTimer?.Stop();
            base.OnFormClosed(e);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtPass_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}