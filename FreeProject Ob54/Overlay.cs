using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Timers;

namespace FreeProject_Ob54
{
    public partial class Overlay : Form
    {
        private System.Timers.Timer rainbowTimer;
        private float hue = 0;

        // ============================================================
        // 🔒 LOCKED NAMES - KOI CHANGE NAHI KAR SAKTA
        // ============================================================
        private readonly string line1 = "AsherxCroxy";
        private readonly string line2 = "Ob54 Updated";

        private readonly Font font1 = new Font("Segoe UI", 12, FontStyle.Bold);
        private readonly Font font2 = new Font("Segoe UI", 8, FontStyle.Bold);
        private bool isVisible = false;

        public Overlay()
        {
            InitializeComponent();
            SetupOverlay();
        }

        public void ShowOverlay()
        {
            isVisible = true;
            this.Show();
            StartRainbowEffect();
        }

        public void HideOverlay()
        {
            isVisible = false;
            if (rainbowTimer != null)
            {
                rainbowTimer.Stop();
                rainbowTimer.Dispose();
                rainbowTimer = null;
            }
            this.Hide();
        }

        private void SetupOverlay()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = Color.Black;
            this.TransparencyKey = Color.Black;
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(180, 55);
            this.Paint += Overlay_Paint;
            this.Opacity = 0.0;
            this.SetStyle(ControlStyles.Selectable, false);
            this.AllowTransparency = true;
        }

        private void StartRainbowEffect()
        {
            if (rainbowTimer != null)
            {
                rainbowTimer.Stop();
                rainbowTimer.Dispose();
            }

            rainbowTimer = new System.Timers.Timer(35);
            rainbowTimer.Elapsed += (s, e) =>
            {
                hue += 0.025f;
                if (hue > 1) hue = 0;
                this.Invalidate();
            };
            rainbowTimer.Start();
        }

        private void Overlay_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            Color col1 = ColorFromHSV(hue, 1.0f, 1.0f);
            Color col2 = ColorFromHSV((hue + 0.33f) % 1, 1.0f, 1.0f);
            Color col3 = ColorFromHSV((hue + 0.66f) % 1, 1.0f, 1.0f);

            using (LinearGradientBrush rainbowBrush = new LinearGradientBrush(
                new Rectangle(0, 0, this.Width, 30),
                col1, col3, LinearGradientMode.Horizontal))
            {
                e.Graphics.DrawString(line1, font1, rainbowBrush, new PointF(2, 0));
            }

            using (LinearGradientBrush rainbowBrush2 = new LinearGradientBrush(
                new Rectangle(0, 28, this.Width, 25),
                col2, col1, LinearGradientMode.Horizontal))
            {
                e.Graphics.DrawString(line2, font2, rainbowBrush2, new PointF(2, 28));
            }
        }

        private Color ColorFromHSV(float hue, float saturation, float value)
        {
            int hi = (int)(hue * 6) % 6;
            float f = hue * 6 - (int)(hue * 6);
            float v = value;
            float p = value * (1 - saturation);
            float q = value * (1 - f * saturation);
            float t = value * (1 - (1 - f) * saturation);

            float r = 0, g = 0, b = 0;
            switch (hi)
            {
                case 0: r = v; g = t; b = p; break;
                case 1: r = q; g = v; b = p; break;
                case 2: r = p; g = v; b = t; break;
                case 3: r = p; g = q; b = v; break;
                case 4: r = t; g = p; b = v; break;
                case 5: r = v; g = p; b = q; break;
            }
            return Color.FromArgb((int)(r * 255), (int)(g * 255), (int)(b * 255));
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (rainbowTimer != null)
            {
                rainbowTimer.Stop();
                rainbowTimer.Dispose();
            }
            base.OnFormClosing(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Transparent background
        }

        protected override void OnMouseDown(MouseEventArgs e) { }
        protected override void OnMouseMove(MouseEventArgs e) { }
        protected override void OnMouseUp(MouseEventArgs e) { }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Size = new Size(180, 55);
            this.Location = new Point(
                (Screen.PrimaryScreen.Bounds.Width - 180) / 2,
                5
            );
        }

        private void Overlay_Load(object sender, EventArgs e) { }
    }
}