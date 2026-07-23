using Enzo;
using PushpaGG;
using KrishuMemoryLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using systemsp;
using Sohan;

namespace FreeProject_Ob54
{
    public partial class Hack : Form
    {
        // ===== NO RECOIL =====
        private string NoRecoilS = "30 48 2D E9 02 8B 2D ED FC 50 9F E5 00 40 A0 E1 05 50 8F E0 00 00 D5 E5 00 00 50 E3 04 00 00 1A E8 00 9F E5 00 00 9F E7 EC C2 92 EB 01 00 A0 E3";
        private string NoRecoilR = "30 48 A0 E3 1E FF 2F E1 FC 50 9F E5 00 40 A0 E1 05 50 8F E0 00 00 D5 E5 00 00 50 E3 04 00 00 1A E8 00 9F E5 00 00 9F E7 EC C2 92 EB 01 00 A0 E3";
        private bool NoRecoilToggle = false;

        // ===== PARTICLES =====
        private List<Particle> particles = new List<Particle>();
        private Timer particleTimer = new Timer();
        private Random random = new Random();
        private bool isParticleRunning = false;
        private Color particleColor = Color.FromArgb(128, 0, 255);
        private int particleCount = 30;
        private float particleSpeed = 1.0f;
        private ParticleType selectedShape = ParticleType.Circle;
        private bool isFormClosing = false;

        // ===== PARTICLE DIRECTION =====
        private enum ParticleDirection { Center, Top, Bottom, Left, Right }
        private ParticleDirection currentDirection = ParticleDirection.Center;

        // ===== OVERLAY =====
        private Overlay overlay;

        // ===== MEMORY =====
        private KrishuMemory memory = new KrishuMemory();

        // ===== MEMORY VARIABLES =====
        private string[] TaskName = new string[] { "HD-Player" };
        private EnzoMem Memory = new EnzoMem();
        private string AimbotPattern = "FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 ?? ?? ?? ?? 00 00 00 00 ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 A5 43";

        // ===== DLL INJECTION CONSTANTS =====
        private const uint PROCESS_ALL_ACCESS = 0x1F0FFF;
        private const uint MEM_COMMIT = 0x1000;
        private const uint MEM_RESERVE = 0x2000;
        private const uint PAGE_READWRITE = 0x04;
        private const uint MEM_RELEASE = 0x8000;
        private const uint GET_MODULE_HANDLE_EX_FLAG_PIN = 0x00000001;
        private const uint INFINITE = 0xFFFFFFFF;

        // ===== DLL INJECTION APIS =====
        [DllImport("kernel32.dll")]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll")]
        private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll")]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll")]
        private static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandleEx(uint dwFlags, string lpModuleName, out IntPtr hModule);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint dwFreeType);

        [DllImport("kernel32.dll")]
        private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        // ===== DLL INJECTION VARIABLES =====
        private string displayName = "AimVisible";

        private string heisenburgDllPath = "HeisenburgX.dll";
        private string asherMenuDllPath = "AsherMenu.dll";
        private string chamsBlueDllPath = "chamsblue.dll";
        private string blueWhiteDllPath = "BLUE_AND_WHITE.dll";

        private bool isHeisenburgInjected = false;
        private bool isAsherMenuInjected = false;
        private bool isChamsBlueInjected = false;
        private bool isBlueWhiteInjected = false;

        private IntPtr hProcess = IntPtr.Zero;

        // ===== 1. AIMBOT NECK =====
        private long NeckReadOffset = 0xB8;
        private long NeckWriteOffset = 0xB4;

        private readonly Dictionary<long, byte[]> NeckOriginal1 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> NeckOriginal2 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> NeckReplaced1 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> NeckReplaced2 = new Dictionary<long, byte[]>();
        private bool NeckToggle = false;

        // ===== 2. SHOULDER LEFT =====
        private long ShoulderLeftReadOffset = 0xF4;
        private long ShoulderLeftWriteOffset = 0xB4;

        private readonly Dictionary<long, byte[]> ShoulderLeftOriginal1 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> ShoulderLeftOriginal2 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> ShoulderLeftReplaced1 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> ShoulderLeftReplaced2 = new Dictionary<long, byte[]>();
        private bool ShoulderLeftToggle = false;

        private readonly Dictionary<long, byte[]> ShoulderRightOriginal1 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> ShoulderRightOriginal2 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> ShoulderRightReplaced1 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> ShoulderRightReplaced2 = new Dictionary<long, byte[]>();
        private bool ShoulderRightToggle = false;

        // ===== 4. NECK RIGHT =====
        private long NeckRightReadOffset = 0xE4;
        private long NeckRightWriteOffset = 0xB4;

        private readonly Dictionary<long, byte[]> NeckRightOriginal1 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> NeckRightOriginal2 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> NeckRightReplaced1 = new Dictionary<long, byte[]>();
        private readonly Dictionary<long, byte[]> NeckRightReplaced2 = new Dictionary<long, byte[]>();
        private bool NeckRightToggle = false;

        // ===== FEATURE PATTERNS =====
        private string SniperSwitchS = "3F 00 00 80 3E 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01";
        private string SniperSwitchR = "01 00 00 80 00 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01";

        private string SpeedHackS = "02 2B 07 3D 02 2B 07 3D 02 2B 07 3D 00 00 00 00 9B 6C F2 41";
        private string SpeedHackR = "E3 A5 9B 3C E3 A5 9B 3C 02 2B 07 3D 00 00 00 00 9B 6C F2 41";

        private string CameraLeftS = "00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 80 7F 00 00 80 7F 00 00 80 7F 00 00 80 FF";
        private string CameraLeftR = "00 00 00 00 00 00 00 40 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 80 7F 00 00 80 7F 00 00 80 7F 00 00 80 FF";

        private string Scope2xS = "33 33 93 3F 8F C2 F5 3C CD CC CC 3D 02 00 00 00 EC 51 B8 3D CD CC 4C 3F 00 00 00 00 00 00 A0 42 00 00 C0 3F 33 33 13 40 00 00 F0 3F 00 00 80 3F 01 00";
        private string Scope2xR = "33 33 93 3F 8F C2 F5 3C CD CC CC 3D 02 00 00 00 EC 51 B8 3D CD CC 4C 3F 00 00 00 00 00 00 A0 42 00 00 C0 3F 33 33 13 40 00 00 F0 3F 00 00 29 5C 01 00";

        private string Scope4xS = "20 40 CD CC 8C 3F 8F C2 F5 3C CD CC CC 3D 04 00 00 00 29 5C 8F 3D 00 00 00 3F 00 00 F0 41 00 00 48 42 00 00 00 3F 33 33 13 40 00 00 D0 3F 00 00 80 3F 01";
        private string Scope4xR = "20 40 CD CC 8C 3F 8F C2 F5 3C CD CC CC 3D 3F 00 00 00 29 5C 8F 3D 00 00 00 3F 00 00 F0 41 00 00 48 42 00 00 00 3F 33 33 13 40 00 00 D0 3F 00 00 80 5C 01";

        // ===== CHAMS PATTERNS =====
        private string ChamsBlueS = "FF FF 08 00 00 00 00 00 60 40 CD CC 8C 3F 8F C2 F5 3C CD CC CC 3D 06 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00";
        private string ChamsBlueR = "FF FF 08 00 00 00 00 00 60 40 CD CC 8C 3F 8F C2 F5 3C CD CC CC 3D 06 00 00 00 00 00 FF FF 00 00 00 00 00 00 00 00 00 00";

        // ===== FEATURE TOGGLES =====
        private bool SniperSwitchToggle = false;
        private bool SniperAimToggle = false;
        private bool SpeedHackToggle = false;
        private bool CameraLeftToggle = false;
        private bool Scope4xToggle = false;
        private bool Scope2xToggle = false;
        private bool ChamsBlueToggle = false;
        private bool ChamsWhiteToggle = false;

        public Hack(KrishuMemory mem)
        {
            InitializeComponent();
            memory = mem;

            if (memory != null && memory.IsAttached)
            {
                lblStatus.Text = " Connected Croxy Cheats";
                lblStatus.ForeColor = Color.Lime;
            }
            else
            {
                lblStatus.Text = "⚪ Not Attached!";
                lblStatus.ForeColor = Color.FromArgb(200, 200, 200);
            }

            this.DoubleBuffered = true;
            SetupParticleTimer();
            this.Paint += Hack_Paint;
            this.MouseClick += Hack_MouseClick;
            this.FormClosing += Hack_FormClosing;

            btnColor.BackColor = Color.FromArgb(128, 0, 255);

            StartParticles();

            // Set initial button states
            SetButtonState(guna2Button2, "OFF");
            SetButtonState(guna2Button4, "OFF");
            SetButtonState(guna2Button6, "OFF");
            SetButtonState(guna2Button8, "OFF");
            SetButtonState(guna2Button12, "ON");   // No Recoil ON button
            SetButtonState(guna2Button5, "OFF");   // No Recoil OFF button
            SetButtonState(guna2Button15, "OFF");
            SetButtonState(guna2Button17, "OFF");
            SetButtonState(guna2Button19, "OFF");
            SetButtonState(guna2Button21, "OFF");
            SetButtonState(guna2Button23, "OFF");
            SetButtonState(guna2Button25, "OFF");
            SetButtonState(guna2Button26, "OFF");
            SetButtonState(guna2Button27, "OFF");

            SetButtonState(guna2Button14, "ON");
            SetButtonState(guna2Button16, "ON");
            SetButtonState(guna2Button18, "ON");
            SetButtonState(guna2Button20, "ON");
            SetButtonState(guna2Button22, "ON");
            SetButtonState(guna2Button24, "ON");
            SetButtonState(guna2Button9, "ON");

            // ===== OVERLAY SHOW =====
            overlay = new Overlay();
            overlay.ShowOverlay();
        }

        // =============================================
        // ===== FORM CLOSING HANDLER =====
        // =============================================
        private void Hack_FormClosing(object sender, FormClosingEventArgs e)
        {
            isFormClosing = true;

            if (particleTimer != null)
            {
                particleTimer.Stop();
                particleTimer.Dispose();
                particleTimer = null;
            }

            if (overlay != null)
            {
                overlay.HideOverlay();
                overlay.Close();
                overlay.Dispose();
                overlay = null;
            }
        }

        // =============================================
        // ===== SHAPE SELECTION =====
        // =============================================
        private void CmbShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selected = cmbShape.SelectedItem.ToString();
                selectedShape = (ParticleType)Enum.Parse(typeof(ParticleType), selected);

                if (isParticleRunning)
                {
                    particles.Clear();
                    SpawnParticles();
                    this.Invalidate();
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Shape Error: {ex.Message}";
                lblStatus.ForeColor = Color.Red;
            }
        }

        // =============================================
        // ===== DIRECTION SELECTION =====
        // =============================================
        private void CmbDirection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                currentDirection = (ParticleDirection)cmbDirection.SelectedIndex;
                if (isParticleRunning)
                {
                    particles.Clear();
                    SpawnParticles();
                    this.Invalidate();
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Direction Error: {ex.Message}";
                lblStatus.ForeColor = Color.Red;
            }
        }

        // =============================================
        // ===== PARTICLES =====
        // =============================================

        private void StartParticles()
        {
            if (isFormClosing) return;
            isParticleRunning = true;
            btnStart.Text = "⏹ STOP";
            btnStart.BackColor = Color.FromArgb(180, 0, 0);
            particleTimer.Start();

            particles.Clear();
            SpawnParticles();
        }

        private void SpawnParticles()
        {
            if (isFormClosing) return;
            int sw = this.ClientSize.Width;
            int sh = this.ClientSize.Height;

            for (int i = 0; i < particleCount; i++)
            {
                float x = 0, y = 0;
                float vx = 0, vy = 0;

                switch (currentDirection)
                {
                    case ParticleDirection.Top:
                        x = random.Next(0, sw);
                        y = -10;
                        vx = (float)(random.NextDouble() * 1.5f - 0.75f);
                        vy = (float)(random.NextDouble() * 1.5f + 0.5f);
                        break;
                    case ParticleDirection.Bottom:
                        x = random.Next(0, sw);
                        y = sh + 10;
                        vx = (float)(random.NextDouble() * 1.5f - 0.75f);
                        vy = -(float)(random.NextDouble() * 1.5f + 0.5f);
                        break;
                    case ParticleDirection.Left:
                        x = -10;
                        y = random.Next(0, sh);
                        vx = (float)(random.NextDouble() * 1.5f + 0.5f);
                        vy = (float)(random.NextDouble() * 1.5f - 0.75f);
                        break;
                    case ParticleDirection.Right:
                        x = sw + 10;
                        y = random.Next(0, sh);
                        vx = -(float)(random.NextDouble() * 1.5f + 0.5f);
                        vy = (float)(random.NextDouble() * 1.5f - 0.75f);
                        break;
                    default:
                        x = random.Next(50, sw - 50);
                        y = random.Next(50, sh - 50);
                        float angle = (float)(random.NextDouble() * Math.PI * 2);
                        float speed = (float)(random.NextDouble() * 1.8f);
                        vx = (float)Math.Cos(angle) * speed;
                        vy = (float)Math.Sin(angle) * speed;
                        break;
                }

                Particle p = new Particle(x, y, particleColor, selectedShape);
                p.Size = random.Next(3, 7);
                p.VX = vx;
                p.VY = vy;
                particles.Add(p);
            }
        }

        private void StopParticles()
        {
            isParticleRunning = false;
            btnStart.Text = "▶ START";
            btnStart.BackColor = Color.FromArgb(0, 150, 0);
            if (particleTimer != null)
            {
                particleTimer.Stop();
            }
            particles.Clear();
            this.Invalidate();
        }

        private void SetupParticleTimer()
        {
            particleTimer.Interval = 16;
            particleTimer.Tick += ParticleTimer_Tick;
        }

        private void UpdateParticles()
        {
            if (isFormClosing || this.IsDisposed || !this.IsHandleCreated)
            {
                return;
            }

            try
            {
                Point mousePos = this.PointToClient(Cursor.Position);
                int sw = this.ClientSize.Width;
                int sh = this.ClientSize.Height;

                for (int i = particles.Count - 1; i >= 0; i--)
                {
                    Particle p = particles[i];
                    float dx = mousePos.X - p.X;
                    float dy = mousePos.Y - p.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);

                    if (dist < 250 && dist > 0)
                    {
                        float force = 0.02f / (dist + 1);
                        p.VX += dx * force;
                        p.VY += dy * force;
                    }

                    float cs = (float)Math.Sqrt(p.VX * p.VX + p.VY * p.VY);
                    float ms = particleSpeed * 2.5f;
                    if (cs > ms) { p.VX = (p.VX / cs) * ms; p.VY = (p.VY / cs) * ms; }

                    p.VX *= 0.985f;
                    p.VY *= 0.985f;
                    p.Update();

                    if (p.X < -50) p.X = sw + 50;
                    if (p.X > sw + 50) p.X = -50;
                    if (p.Y < -50) p.Y = sh + 50;
                    if (p.Y > sh + 50) p.Y = -50;

                    if (!p.IsAlive()) particles.RemoveAt(i);
                }

                int cc = particles.Count;
                if (cc < particleCount && isParticleRunning)
                {
                    int toSpawn = particleCount - cc;
                    for (int i = 0; i < toSpawn; i++)
                    {
                        float x = 0, y = 0;
                        float vx = 0, vy = 0;

                        switch (currentDirection)
                        {
                            case ParticleDirection.Top:
                                x = random.Next(0, sw);
                                y = -10;
                                vx = (float)(random.NextDouble() * 1.5f - 0.75f);
                                vy = (float)(random.NextDouble() * 1.5f + 0.5f);
                                break;
                            case ParticleDirection.Bottom:
                                x = random.Next(0, sw);
                                y = sh + 10;
                                vx = (float)(random.NextDouble() * 1.5f - 0.75f);
                                vy = -(float)(random.NextDouble() * 1.5f + 0.5f);
                                break;
                            case ParticleDirection.Left:
                                x = -10;
                                y = random.Next(0, sh);
                                vx = (float)(random.NextDouble() * 1.5f + 0.5f);
                                vy = (float)(random.NextDouble() * 1.5f - 0.75f);
                                break;
                            case ParticleDirection.Right:
                                x = sw + 10;
                                y = random.Next(0, sh);
                                vx = -(float)(random.NextDouble() * 1.5f + 0.5f);
                                vy = (float)(random.NextDouble() * 1.5f - 0.75f);
                                break;
                            default:
                                x = random.Next(0, sw);
                                y = random.Next(0, sh);
                                float angle = (float)(random.NextDouble() * Math.PI * 2);
                                float speed = (float)(random.NextDouble() * 1.8f);
                                vx = (float)Math.Cos(angle) * speed;
                                vy = (float)Math.Sin(angle) * speed;
                                break;
                        }

                        Particle p = new Particle(x, y, particleColor, selectedShape);
                        p.Size = random.Next(3, 7);
                        p.VX = vx;
                        p.VY = vy;
                        particles.Add(p);
                    }
                }
                lblInfo.Text = $"Particles: {particles.Count}";
            }
            catch (ObjectDisposedException)
            {
                // Form is disposed, ignore
            }
            catch (Exception)
            {
                // Ignore other exceptions during update
            }
        }

        // =============================================
        // ===== EVENT HANDLERS =====
        // =============================================

        private void SpeedBar_Scroll(object sender, EventArgs e)
        {
            particleSpeed = speedBar.Value / 2.0f;
            lblSpeed.Text = $"{particleSpeed:F1}";
        }

        private void CountBar_Scroll(object sender, EventArgs e)
        {
            particleCount = countBar.Value;
            lblCount.Text = $"{particleCount}";
            if (isParticleRunning)
            {
                particles.Clear();
                SpawnParticles();
            }
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (isParticleRunning)
            {
                StopParticles();
            }
            else
            {
                StartParticles();
            }
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            try
            {
                ColorDialog dialog = new ColorDialog();
                dialog.Color = particleColor;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    particleColor = dialog.Color;

                    btnColor.BackColor = particleColor;

                    foreach (var p in particles) p.Color = particleColor;

                    guna2Button1.FillColor = particleColor;
                    guna2Button3.FillColor = particleColor;
                    guna2Button7.FillColor = particleColor;

                    if (guna2Button6.Text == "ON" || guna2Button6.Text.Contains("✓"))
                        guna2Button6.FillColor = particleColor;
                    if (guna2Button9.Text == "ON" || guna2Button9.Text.Contains("✓"))
                        guna2Button9.FillColor = particleColor;
                    if (guna2Button12.Text == "ON" || guna2Button12.Text.Contains("✓"))
                        guna2Button12.FillColor = particleColor;
                    if (guna2Button14.Text == "ON" || guna2Button14.Text.Contains("✓"))
                        guna2Button14.FillColor = particleColor;
                    if (guna2Button16.Text == "ON" || guna2Button16.Text.Contains("✓"))
                        guna2Button16.FillColor = particleColor;
                    if (guna2Button18.Text == "ON" || guna2Button18.Text.Contains("✓"))
                        guna2Button18.FillColor = particleColor;
                    if (guna2Button20.Text == "ON" || guna2Button20.Text.Contains("✓"))
                        guna2Button20.FillColor = particleColor;
                    if (guna2Button22.Text == "ON" || guna2Button22.Text.Contains("✓"))
                        guna2Button22.FillColor = particleColor;
                    if (guna2Button24.Text == "ON" || guna2Button24.Text.Contains("✓"))
                        guna2Button24.FillColor = particleColor;
                    if (guna2Button26.Text == "ON" || guna2Button26.Text.Contains("✓"))
                        guna2Button26.FillColor = particleColor;
                    if (guna2Button27.Text == "ON" || guna2Button27.Text.Contains("✓"))
                        guna2Button27.FillColor = particleColor;

                    lblName.Text = $"Asher Paid Project Premium";
                    lblName.ForeColor = particleColor;

                    lblStatus.Text = $"🎨 Theme: {particleColor.Name}";
                    lblStatus.ForeColor = Color.Lime;

                    this.Invalidate();
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"❌ Error: {ex.Message}";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void Hack_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isParticleRunning || isFormClosing) return;
            for (int i = 0; i < 15; i++)
            {
                Particle p = new Particle(e.X, e.Y, particleColor, selectedShape);
                float angle = (float)(random.NextDouble() * Math.PI * 2);
                float speed = (float)(random.NextDouble() * 3f);
                p.VX = (float)Math.Cos(angle) * speed;
                p.VY = (float)Math.Sin(angle) * speed;
                p.Size = random.Next(3, 6);
                particles.Add(p);
            }
        }

        private void ParticleTimer_Tick(object sender, EventArgs e)
        {
            if (isParticleRunning && !isFormClosing && !this.IsDisposed)
            {
                UpdateParticles();
                this.Invalidate();
            }
        }

        // =============================================
        // ===== PAINT EVENT =====
        // =============================================

        private void Hack_Paint(object sender, PaintEventArgs e)
        {
            if (isFormClosing || this.IsDisposed) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.CompositingQuality = CompositingQuality.HighQuality;

            foreach (var p in particles)
            {
                float op = p.GetOpacity();
                Color col = Color.FromArgb((int)(op * 255), p.Color.R, p.Color.G, p.Color.B);

                using (SolidBrush b = new SolidBrush(col))
                using (Pen pen = new Pen(col, 1f))
                {
                    float x = p.X - p.Size / 2;
                    float y = p.Y - p.Size / 2;
                    float h = p.Size / 2f;

                    switch (p.Type)
                    {
                        case ParticleType.Circle:
                            e.Graphics.FillEllipse(b, x, y, p.Size, p.Size);
                            break;
                        case ParticleType.Square:
                            e.Graphics.FillRectangle(b, x, y, p.Size, p.Size);
                            break;
                        case ParticleType.Triangle:
                            e.Graphics.FillPolygon(b, new PointF[] {
                                new PointF(p.X, p.Y - h),
                                new PointF(p.X - h, p.Y + h),
                                new PointF(p.X + h, p.Y + h)
                            });
                            break;
                        case ParticleType.Star:
                            DrawStar(e.Graphics, b, p.X, p.Y, h);
                            break;
                        case ParticleType.Diamond:
                            e.Graphics.FillPolygon(b, new PointF[] {
                                new PointF(p.X, p.Y - h),
                                new PointF(p.X + h, p.Y),
                                new PointF(p.X, p.Y + h),
                                new PointF(p.X - h, p.Y)
                            });
                            break;
                        case ParticleType.Cross:
                            e.Graphics.FillRectangle(b, p.X - h / 3, p.Y - h, h * 0.66f, p.Size);
                            e.Graphics.FillRectangle(b, p.X - h, p.Y - h / 3, p.Size, h * 0.66f);
                            break;
                        case ParticleType.Ring:
                            e.Graphics.DrawEllipse(pen, x, y, p.Size, p.Size);
                            break;
                        case ParticleType.Sparkle:
                            DrawSparkle(e.Graphics, b, p.X, p.Y, h);
                            break;
                        case ParticleType.Bolt:
                            DrawBolt(e.Graphics, pen, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Flame:
                            DrawFlame(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Shuriken:
                            DrawShuriken(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Energy:
                            DrawEnergy(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Orb:
                            DrawOrb(e.Graphics, b, col, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Shard:
                            DrawShard(e.Graphics, b, p.X, p.Y, p.Size, p.Rotation);
                            break;
                        case ParticleType.Vortex:
                            DrawVortex(e.Graphics, pen, col, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Plasma:
                            DrawPlasma(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Nova:
                            DrawNova(e.Graphics, b, pen, col, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Comet:
                            DrawComet(e.Graphics, b, col, p.X, p.Y, p.Size, p.Rotation);
                            break;
                        case ParticleType.Ripple:
                            DrawRipple(e.Graphics, pen, col, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Pulse:
                            DrawPulse(e.Graphics, b, col, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Hexagon:
                            DrawHexagon(e.Graphics, b, p.X, p.Y, h);
                            break;
                        case ParticleType.Crescent:
                            DrawCrescent(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Arrow:
                            DrawArrow(e.Graphics, b, p.X, p.Y, p.Size, p.Rotation);
                            break;
                        case ParticleType.Infinity:
                            DrawInfinity(e.Graphics, pen, col, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Lightning:
                            DrawLightning(e.Graphics, pen, col, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Drop:
                            DrawDrop(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Crown:
                            DrawCrown(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Shield:
                            DrawShield(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Skull:
                            DrawSkull(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                        case ParticleType.Wings:
                            DrawWings(e.Graphics, b, p.X, p.Y, p.Size);
                            break;
                    }
                }
            }
        }

        // =============================================
        // ===== DRAW FUNCTIONS =====
        // =============================================

        private void DrawStar(Graphics g, Brush b, float cx, float cy, float s)
        {
            PointF[] pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                float a = (float)(i * Math.PI / 5 - Math.PI / 2);
                float r = (i % 2 == 0) ? s : s * 0.4f;
                pts[i] = new PointF(cx + (float)Math.Cos(a) * r, cy + (float)Math.Sin(a) * r);
            }
            g.FillPolygon(b, pts);
        }

        private void DrawSparkle(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            g.FillEllipse(b, cx - h / 2, cy - h / 2, h, h);
            PointF[] pts = {
                new PointF(cx, cy - s),
                new PointF(cx + s * 0.3f, cy - s * 0.3f),
                new PointF(cx + s, cy),
                new PointF(cx + s * 0.3f, cy + s * 0.3f),
                new PointF(cx, cy + s),
                new PointF(cx - s * 0.3f, cy + s * 0.3f),
                new PointF(cx - s, cy),
                new PointF(cx - s * 0.3f, cy - s * 0.3f)
            };
            g.FillPolygon(b, pts);
        }

        private void DrawBolt(Graphics g, Pen p, float cx, float cy, float s)
        {
            float h = s / 2f;
            PointF[] pts = {
                new PointF(cx, cy - h),
                new PointF(cx - h * 0.3f, cy - h * 0.1f),
                new PointF(cx + h * 0.2f, cy + h * 0.1f),
                new PointF(cx - h * 0.4f, cy + h * 0.5f),
                new PointF(cx + h * 0.3f, cy + h * 0.3f),
                new PointF(cx - h * 0.2f, cy + h * 0.8f),
                new PointF(cx + h * 0.4f, cy + h * 0.6f),
                new PointF(cx - h * 0.1f, cy + h)
            };
            g.DrawLines(p, pts);
        }

        private void DrawFlame(Graphics g, Brush b, float cx, float cy, float s)
        {
            GraphicsPath path = new GraphicsPath();
            float h = s / 2f;
            path.AddBezier(cx, cy - h, cx + h * 0.8f, cy - h * 0.3f, cx + h * 0.6f, cy + h * 0.3f, cx + h * 0.3f, cy + h);
            path.AddBezier(cx + h * 0.3f, cy + h, cx - h * 0.3f, cy + h, cx - h * 0.6f, cy + h * 0.3f, cx - h * 0.8f, cy - h * 0.3f);
            path.AddBezier(cx - h * 0.8f, cy - h * 0.3f, cx - h * 0.3f, cy - h * 0.6f, cx, cy - h * 0.8f, cx, cy - h);
            path.CloseFigure();
            g.FillPath(b, path);
        }

        private void DrawShuriken(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            for (int i = 0; i < 4; i++)
            {
                float a = i * (float)Math.PI / 2;
                float x1 = cx + (float)Math.Cos(a) * h * 0.3f;
                float y1 = cy + (float)Math.Sin(a) * h * 0.3f;
                float x2 = cx + (float)Math.Cos(a) * h;
                float y2 = cy + (float)Math.Sin(a) * h;
                float x3 = cx + (float)Math.Cos(a + 0.5f) * h * 0.5f;
                float y3 = cy + (float)Math.Sin(a + 0.5f) * h * 0.5f;
                g.FillPolygon(b, new PointF[] { new PointF(x1, y1), new PointF(x2, y2), new PointF(x3, y3) });
            }
            g.FillEllipse(b, cx - h * 0.2f, cy - h * 0.2f, h * 0.4f, h * 0.4f);
        }

        private void DrawEnergy(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            for (int i = 0; i < 6; i++)
            {
                float a = i * (float)Math.PI / 3;
                float x = cx + (float)Math.Cos(a) * h * 0.7f;
                float y = cy + (float)Math.Sin(a) * h * 0.7f;
                g.FillEllipse(b, x - h * 0.25f, y - h * 0.25f, h * 0.5f, h * 0.5f);
            }
            g.FillEllipse(b, cx - h * 0.3f, cy - h * 0.3f, h * 0.6f, h * 0.6f);
        }

        private void DrawOrb(Graphics g, Brush b, Color c, float cx, float cy, float s)
        {
            float h = s / 2f;
            for (int i = 0; i < 3; i++)
            {
                float r = h * (1 + i * 0.3f);
                using (Pen p = new Pen(c, 1f - i * 0.3f)) { p.DashStyle = DashStyle.Dash; g.DrawEllipse(p, cx - r, cy - r, r * 2, r * 2); }
            }
            g.FillEllipse(b, cx - h * 0.5f, cy - h * 0.5f, h, h);
            using (SolidBrush hl = new SolidBrush(Color.FromArgb(80, 255, 255, 255))) { g.FillEllipse(hl, cx - h * 0.2f, cy - h * 0.3f, h * 0.3f, h * 0.2f); }
        }

        private void DrawShard(Graphics g, Brush b, float cx, float cy, float s, float rot)
        {
            float h = s / 2f;
            PointF[] pts = { new PointF(cx, cy - h), new PointF(cx + h * 0.5f, cy), new PointF(cx + h * 0.2f, cy + h * 0.5f), new PointF(cx - h * 0.2f, cy + h * 0.5f), new PointF(cx - h * 0.5f, cy) };
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(pts);
            Matrix m = new Matrix();
            m.RotateAt(rot * 180 / (float)Math.PI, new PointF(cx, cy));
            path.Transform(m);
            g.FillPath(b, path);
        }

        private void DrawVortex(Graphics g, Pen p, Color c, float cx, float cy, float s)
        {
            float h = s / 2f;
            for (int i = 0; i < 3; i++) { float r = h * (0.5f + i * 0.25f); using (Pen pp = new Pen(c, 1f - i * 0.3f)) { pp.DashStyle = DashStyle.Dash; g.DrawEllipse(pp, cx - r, cy - r, r * 2, r * 2); } }
            for (int i = 0; i < 4; i++) { float a = i * (float)Math.PI / 2; float x = cx + (float)Math.Cos(a) * h * 0.4f; float y = cy + (float)Math.Sin(a) * h * 0.4f; g.DrawLine(p, cx, cy, x, y); }
        }

        private void DrawPlasma(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            for (int i = 0; i < 8; i++) { float a = i * (float)Math.PI / 4; float r = h * (0.6f + (float)Math.Sin(i * 0.5f) * 0.3f); float x = cx + (float)Math.Cos(a) * r; float y = cy + (float)Math.Sin(a) * r; g.FillEllipse(b, x - h * 0.2f, y - h * 0.2f, h * 0.4f, h * 0.4f); }
            g.FillEllipse(b, cx - h * 0.3f, cy - h * 0.3f, h * 0.6f, h * 0.6f);
        }

        private void DrawNova(Graphics g, Brush b, Pen p, Color c, float cx, float cy, float s)
        {
            float h = s / 2f;
            for (int i = 0; i < 8; i++) { float a = i * (float)Math.PI / 4; float x1 = cx + (float)Math.Cos(a) * h * 0.2f; float y1 = cy + (float)Math.Sin(a) * h * 0.2f; float x2 = cx + (float)Math.Cos(a) * h; float y2 = cy + (float)Math.Sin(a) * h; g.DrawLine(p, x1, y1, x2, y2); }
            g.FillEllipse(b, cx - h * 0.3f, cy - h * 0.3f, h * 0.6f, h * 0.6f);
        }

        private void DrawComet(Graphics g, Brush b, Color c, float cx, float cy, float s, float rot)
        {
            float h = s / 2f;
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(cx - h * 0.4f, cy - h * 0.4f, h * 0.8f, h * 0.8f);
            float tail = rot + (float)Math.PI;
            for (int i = 0; i < 5; i++) { float t = i / 5f; float x = cx + (float)Math.Cos(tail) * h * t * 1.5f; float y = cy + (float)Math.Sin(tail) * h * t * 1.5f; float ts = h * (1 - t) * 0.3f; using (SolidBrush tb = new SolidBrush(Color.FromArgb((int)(c.A * (1 - t)), c.R, c.G, c.B))) { g.FillEllipse(tb, x - ts, y - ts, ts * 2, ts * 2); } }
            Matrix m = new Matrix();
            m.RotateAt(rot * 180 / (float)Math.PI, new PointF(cx, cy));
            path.Transform(m);
            g.FillPath(b, path);
        }

        private void DrawRipple(Graphics g, Pen p, Color c, float cx, float cy, float s)
        {
            float h = s / 2f;
            for (int i = 0; i < 3; i++) { float r = h * (0.3f + i * 0.3f); using (Pen pp = new Pen(c, 1f - i * 0.3f)) { g.DrawEllipse(pp, cx - r, cy - r, r * 2, r * 2); } }
        }

        private void DrawPulse(Graphics g, Brush b, Color c, float cx, float cy, float s)
        {
            float h = s / 2f;
            using (Pen p = new Pen(c, 1.5f)) { g.DrawEllipse(p, cx - h, cy - h, h * 2, h * 2); }
            g.FillEllipse(b, cx - h * 0.3f, cy - h * 0.3f, h * 0.6f, h * 0.6f);
            for (int i = 0; i < 4; i++) { float a = i * (float)Math.PI / 2; float x = cx + (float)Math.Cos(a) * h * 0.7f; float y = cy + (float)Math.Sin(a) * h * 0.7f; g.FillEllipse(b, x - h * 0.1f, y - h * 0.1f, h * 0.2f, h * 0.2f); }
        }

        private void DrawHexagon(Graphics g, Brush b, float cx, float cy, float s)
        {
            PointF[] pts = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                float a = (float)(i * Math.PI / 3 - Math.PI / 6);
                pts[i] = new PointF(cx + (float)Math.Cos(a) * s, cy + (float)Math.Sin(a) * s);
            }
            g.FillPolygon(b, pts);
        }

        private void DrawCrescent(Graphics g, Brush b, float cx, float cy, float s)
        {
            GraphicsPath path = new GraphicsPath();
            float h = s / 2f;
            path.AddArc(cx - h, cy - h, s, s, 30, 300);
            path.AddArc(cx - h * 0.5f, cy - h * 0.7f, s * 0.8f, s * 0.8f, 200, 120);
            path.CloseFigure();
            g.FillPath(b, path);
        }

        private void DrawArrow(Graphics g, Brush b, float cx, float cy, float s, float rot)
        {
            float h = s / 2f;
            GraphicsPath path = new GraphicsPath();
            path.AddLine(cx - h, cy - h, cx + h, cy);
            path.AddLine(cx + h, cy, cx - h, cy + h);
            path.AddLine(cx - h, cy + h, cx - h, cy - h);
            path.AddLine(cx - h * 0.3f, cy - h * 0.1f, cx - h * 0.3f, cy + h * 0.1f);
            path.AddLine(cx - h * 0.3f, cy + h * 0.1f, cx + h * 0.8f, cy + h * 0.1f);
            path.AddLine(cx + h * 0.8f, cy + h * 0.1f, cx + h * 0.8f, cy - h * 0.1f);
            path.AddLine(cx + h * 0.8f, cy - h * 0.1f, cx - h * 0.3f, cy - h * 0.1f);
            Matrix m = new Matrix();
            m.RotateAt(rot * 180 / (float)Math.PI, new PointF(cx, cy));
            path.Transform(m);
            g.FillPath(b, path);
        }

        private void DrawInfinity(Graphics g, Pen p, Color c, float cx, float cy, float s)
        {
            float h = s / 2f;
            using (Pen pp = new Pen(c, 1.5f))
            {
                g.DrawArc(pp, cx - h * 1.2f, cy - h * 0.6f, h * 0.8f, h * 1.2f, 45, 180);
                g.DrawArc(pp, cx - h * 1.2f, cy - h * 0.6f, h * 0.8f, h * 1.2f, 45, -180);
                g.DrawArc(pp, cx + h * 0.4f, cy - h * 0.6f, h * 0.8f, h * 1.2f, 225, 180);
                g.DrawArc(pp, cx + h * 0.4f, cy - h * 0.6f, h * 0.8f, h * 1.2f, 225, -180);
            }
        }

        private void DrawLightning(Graphics g, Pen p, Color c, float cx, float cy, float s)
        {
            float h = s / 2f;
            PointF[] pts = {
                new PointF(cx, cy - h),
                new PointF(cx - h * 0.3f, cy - h * 0.2f),
                new PointF(cx + h * 0.1f, cy - h * 0.1f),
                new PointF(cx - h * 0.4f, cy + h * 0.4f),
                new PointF(cx + h * 0.2f, cy + h * 0.2f),
                new PointF(cx - h * 0.5f, cy + h),
                new PointF(cx + h * 0.3f, cy + h * 0.3f),
                new PointF(cx - h * 0.1f, cy + h * 0.1f),
                new PointF(cx + h * 0.4f, cy - h * 0.3f)
            };
            using (Pen pp = new Pen(c, 2.5f))
            {
                g.DrawLines(pp, pts);
            }
        }

        private void DrawDrop(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            GraphicsPath path = new GraphicsPath();
            path.AddBezier(cx, cy - h, cx + h, cy - h * 0.3f, cx + h, cy + h * 0.3f, cx, cy + h);
            path.AddBezier(cx, cy + h, cx - h, cy + h * 0.3f, cx - h, cy - h * 0.3f, cx, cy - h);
            path.CloseFigure();
            g.FillPath(b, path);
        }

        private void DrawCrown(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            PointF[] pts = {
                new PointF(cx - h, cy + h * 0.8f),
                new PointF(cx - h * 0.7f, cy - h * 0.5f),
                new PointF(cx - h * 0.4f, cy + h * 0.2f),
                new PointF(cx, cy - h),
                new PointF(cx + h * 0.4f, cy + h * 0.2f),
                new PointF(cx + h * 0.7f, cy - h * 0.5f),
                new PointF(cx + h, cy + h * 0.8f)
            };
            g.FillPolygon(b, pts);
            g.FillRectangle(b, cx - h * 0.5f, cy + h * 0.6f, h, h * 0.3f);
        }

        private void DrawShield(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            GraphicsPath path = new GraphicsPath();
            path.AddBezier(cx - h, cy + h, cx - h, cy - h * 0.3f, cx - h * 0.3f, cy - h, cx, cy - h * 0.7f);
            path.AddBezier(cx + h * 0.3f, cy - h, cx + h, cy - h * 0.3f, cx + h, cy + h, cx, cy + h * 0.7f);
            path.CloseFigure();
            g.FillPath(b, path);
            DrawStar(g, b, cx, cy, h * 0.4f);
        }

        private void DrawSkull(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            g.FillEllipse(b, cx - h * 0.7f, cy - h * 0.6f, h * 1.4f, h * 1.3f);
            g.FillRectangle(b, cx - h * 0.5f, cy + h * 0.5f, h, h * 0.5f);
            using (Brush black = new SolidBrush(Color.Black))
            {
                g.FillEllipse(black, cx - h * 0.4f, cy - h * 0.3f, h * 0.25f, h * 0.3f);
                g.FillEllipse(black, cx + h * 0.15f, cy - h * 0.3f, h * 0.25f, h * 0.3f);
                g.FillPolygon(black, new PointF[] {
                    new PointF(cx, cy + h * 0.05f),
                    new PointF(cx - h * 0.1f, cy + h * 0.2f),
                    new PointF(cx + h * 0.1f, cy + h * 0.2f)
                });
                for (int i = -3; i <= 3; i++)
                {
                    g.FillRectangle(black, cx + i * h * 0.12f, cy + h * 0.55f, h * 0.08f, h * 0.2f);
                }
            }
        }

        private void DrawWings(Graphics g, Brush b, float cx, float cy, float s)
        {
            float h = s / 2f;
            GraphicsPath path = new GraphicsPath();
            path.AddBezier(cx - h, cy, cx - h * 1.5f, cy - h * 0.7f, cx - h * 1.2f, cy + h * 0.3f, cx - h * 0.3f, cy + h * 0.2f);
            path.AddBezier(cx - h * 0.8f, cy + h * 0.5f, cx - h * 0.5f, cy + h * 0.3f, cx - h * 0.3f, cy + h * 0.1f, cx, cy);
            path.AddBezier(cx + h, cy, cx + h * 1.5f, cy - h * 0.7f, cx + h * 1.2f, cy + h * 0.3f, cx + h * 0.3f, cy + h * 0.2f);
            path.AddBezier(cx + h * 0.8f, cy + h * 0.5f, cx + h * 0.5f, cy + h * 0.3f, cx + h * 0.3f, cy + h * 0.1f, cx, cy);
            g.FillPath(b, path);
        }

        // =============================================
        // ===== EXIT BUTTON - SAFE =====
        // =============================================
        private void label7_Click(object sender, EventArgs e)
        {
            isFormClosing = true;

            if (particleTimer != null)
            {
                particleTimer.Stop();
                particleTimer.Dispose();
                particleTimer = null;
            }

            if (overlay != null)
            {
                overlay.HideOverlay();
                overlay.Close();
                overlay.Dispose();
                overlay = null;
            }

            this.Close();
        }

        // =============================================
        // ===== EXISTING METHODS =====
        // =============================================

        private void SetButtonState(Guna.UI2.WinForms.Guna2Button btn, string state)
        {
            if (btn == null) return;
            btn.Text = state;
            if (state == "ON" || state.Contains("✓"))
            {
                btn.FillColor = particleColor;
            }
            else
            {
                btn.FillColor = Color.FromArgb(180, 0, 0);
            }
        }

        private void UpdateLabel(string text, Color? color = null)
        {
            if (lblStatus.InvokeRequired)
            {
                lblStatus.Invoke(new Action(() => UpdateLabel(text, color)));
            }
            else
            {
                lblStatus.Text = text;
                if (color.HasValue)
                {
                    lblStatus.ForeColor = color.Value;
                }
            }
        }

        private string FindDLL(string dllName)
        {
            string[] searchPaths = new string[]
            {
                Path.Combine(Application.StartupPath, dllName),
                Path.Combine(Application.StartupPath, "Debug", dllName),
                Path.Combine(Application.StartupPath, "Release", dllName),
                Path.Combine(Application.StartupPath, "bin", dllName),
                Path.Combine(Application.StartupPath, "..\\..\\", dllName),
                @"C:\Users\ASHER\source\repos\FreeProject Ob54\FreeProject Ob54\" + dllName,
                Path.Combine(Path.GetTempPath(), dllName)
            };

            foreach (string path in searchPaths)
            {
                try
                {
                    string fullPath = Path.GetFullPath(path);
                    if (File.Exists(fullPath))
                    {
                        return fullPath;
                    }
                }
                catch { }
            }

            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                string[] resources = assembly.GetManifestResourceNames();

                foreach (string res in resources)
                {
                    if (res.Contains(dllName) || res.EndsWith(dllName))
                    {
                        string tempPath = Path.Combine(Path.GetTempPath(), dllName);
                        using (Stream stream = assembly.GetManifestResourceStream(res))
                        {
                            if (stream != null)
                            {
                                byte[] bytes = new byte[stream.Length];
                                stream.Read(bytes, 0, bytes.Length);
                                File.WriteAllBytes(tempPath, bytes);
                                return tempPath;
                            }
                        }
                    }
                }
            }
            catch { }

            return null;
        }

        private bool InjectDLL(string dllFileName, string displayName, ref bool isInjected)
        {
            try
            {
                if (isInjected)
                {
                    Sohan.NotificationForm.ShowNotification(displayName, "Already injected!", Sohan.NotificationType.Info);
                    return false;
                }

                Process[] processes = Process.GetProcessesByName("HD-Player");
                if (processes.Length == 0)
                {
                    Sohan.NotificationForm.ShowNotification(displayName, "HD-Player not found!", Sohan.NotificationType.NotFound);
                    return false;
                }

                string dllPath = FindDLL(dllFileName);

                if (string.IsNullOrEmpty(dllPath) || !File.Exists(dllPath))
                {
                    Sohan.NotificationForm.ShowNotification(displayName,
                        $"{dllFileName} not found!\nCheck if DLL is in output folder:\n{Application.StartupPath}",
                        Sohan.NotificationType.NotFound);
                    return false;
                }

                Sohan.NotificationForm.ShowNotification(displayName, $"Injecting {dllFileName}...", Sohan.NotificationType.Apply);

                Process targetProcess = processes[0];
                IntPtr hProcess = OpenProcess(PROCESS_ALL_ACCESS, false, targetProcess.Id);

                if (hProcess == IntPtr.Zero)
                {
                    Sohan.NotificationForm.ShowNotification(displayName, "Failed to open process!", Sohan.NotificationType.Failed);
                    return false;
                }

                IntPtr loadLibraryAddr = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");

                if (loadLibraryAddr == IntPtr.Zero)
                {
                    Sohan.NotificationForm.ShowNotification(displayName, "LoadLibrary not found!", Sohan.NotificationType.Error);
                    CloseHandle(hProcess);
                    return false;
                }

                uint dllPathSize = (uint)(dllPath.Length + 1);
                IntPtr allocMemAddress = VirtualAllocEx(hProcess, IntPtr.Zero, dllPathSize, MEM_COMMIT, PAGE_READWRITE);

                if (allocMemAddress == IntPtr.Zero)
                {
                    Sohan.NotificationForm.ShowNotification(displayName, "Memory allocation failed!", Sohan.NotificationType.Failed);
                    CloseHandle(hProcess);
                    return false;
                }

                IntPtr bytesWritten;
                byte[] dllBytes = System.Text.Encoding.ASCII.GetBytes(dllPath);
                bool writeSuccess = WriteProcessMemory(hProcess, allocMemAddress, dllBytes, (uint)(dllBytes.Length + 1), out bytesWritten);

                if (!writeSuccess)
                {
                    Sohan.NotificationForm.ShowNotification(displayName, "Write memory failed!", Sohan.NotificationType.Failed);
                    VirtualFreeEx(hProcess, allocMemAddress, IntPtr.Zero, MEM_RELEASE);
                    CloseHandle(hProcess);
                    return false;
                }

                IntPtr threadHandle = CreateRemoteThread(hProcess, IntPtr.Zero, 0, loadLibraryAddr, allocMemAddress, 0, IntPtr.Zero);

                if (threadHandle == IntPtr.Zero)
                {
                    Sohan.NotificationForm.ShowNotification(displayName, "Thread creation failed!", Sohan.NotificationType.Failed);
                    VirtualFreeEx(hProcess, allocMemAddress, IntPtr.Zero, MEM_RELEASE);
                    CloseHandle(hProcess);
                    return false;
                }

                WaitForSingleObject(threadHandle, 5000);

                isInjected = true;
                System.Media.SystemSounds.Beep.Play();
                Sohan.NotificationForm.ShowNotification(displayName, $"{displayName} Injected Successfully!", Sohan.NotificationType.Success);
                UpdateLabel($"{displayName} Injected", Color.Lime);

                CloseHandle(threadHandle);
                CloseHandle(hProcess);

                return true;
            }
            catch (Exception ex)
            {
                Sohan.NotificationForm.ShowNotification(displayName, $"Error: {ex.Message}", Sohan.NotificationType.Error);
                return false;
            }
        }

        // ===== DLL INJECTION BUTTONS =====
        private void guna2Button6_Click(object sender, EventArgs e)
        {
            bool success = InjectDLL("HeisenburgX.dll", "AimVisible", ref isHeisenburgInjected);
            if (success)
            {
                guna2Button6.Text = "INJECTED ✓";
                guna2Button6.FillColor = Color.FromArgb(0, 150, 0);
            }
        }

        private void guna2Button9_Click(object sender, EventArgs e)
        {
            bool success = InjectDLL("AsherMenu.dll", "AsherMenu", ref isAsherMenuInjected);
            if (success)
            {
                guna2Button9.Text = "INJECTED ✓";
                guna2Button9.FillColor = Color.FromArgb(0, 150, 0);
            }
        }

        private void guna2Button26_Click(object sender, EventArgs e)
        {
            bool success = InjectDLL("chamsblue.dll", "Chams Blue", ref isChamsBlueInjected);
            if (success)
            {
                guna2Button26.Text = "INJECTED ✓";
                guna2Button26.FillColor = Color.FromArgb(0, 150, 0);
                SetButtonState(guna2Button27, "OFF");
            }
        }

        private void guna2Button27_Click(object sender, EventArgs e)
        {
            bool success = InjectDLL("BLUE_AND_WHITE.dll", "Blue & White", ref isBlueWhiteInjected);
            if (success)
            {
                guna2Button27.Text = "INJECTED ✓";
                guna2Button27.FillColor = Color.FromArgb(0, 150, 0);
                SetButtonState(guna2Button26, "OFF");
            }
        }

        // ===== RESTORE METHODS =====
        private void RestoreNeckValues(Dictionary<long, byte[]> dictionary)
        {
            foreach (var entry in dictionary)
            {
                int value = BitConverter.ToInt32(entry.Value, 0);
                Memory.WriteInt(entry.Key, value);
            }
        }

        private void RestoreShoulderLeftValues(Dictionary<long, byte[]> dictionary)
        {
            foreach (var entry in dictionary)
            {
                int value = BitConverter.ToInt32(entry.Value, 0);
                Memory.WriteInt(entry.Key, value);
            }
        }

        private void RestoreNeckRightValues(Dictionary<long, byte[]> dictionary)
        {
            foreach (var entry in dictionary)
            {
                int value = BitConverter.ToInt32(entry.Value, 0);
                Memory.WriteInt(entry.Key, value);
            }
        }

        // ===== AIMBOT NECK =====
        public void NeckOFF()
        {
            if (NeckOriginal1.Count == 0 && NeckOriginal2.Count == 0)
            {
                UpdateLabel("Aimbot Neck not activated yet", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotNeck", "Aimbot Neck not activated yet", Sohan.NotificationType.Error);
                return;
            }

            RestoreNeckValues(NeckOriginal1);
            RestoreNeckValues(NeckOriginal2);
            UpdateLabel("Aimbot Neck Disabled", Color.Red);
            Sohan.NotificationForm.ShowNotification("AimbotNeck", "Aimbot Neck Disabled!", Sohan.NotificationType.Error);

            SetButtonState(guna2Button2, "OFF");
            NeckToggle = false;
        }

        public void NeckON()
        {
            if (NeckReplaced1.Count == 0 && NeckReplaced2.Count == 0)
            {
                UpdateLabel("Aimbot Neck not activated yet", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotNeck", "Aimbot Neck not activated yet", Sohan.NotificationType.Error);
                return;
            }

            RestoreNeckValues(NeckReplaced1);
            RestoreNeckValues(NeckReplaced2);
            UpdateLabel("Aimbot Neck Enabled", Color.Lime);
            Sohan.NotificationForm.ShowNotification("AimbotNeck", "Aimbot Neck Enabled!", Sohan.NotificationType.Success);

            SetButtonState(guna2Button2, "ON");
            NeckToggle = true;
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            if (!Memory.SetProcess(TaskName))
            {
                MessageBox.Show("Process not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Process targetProcess = Process.GetProcessesByName("HD-Player").FirstOrDefault();
                if (targetProcess == null)
                {
                    Sohan.NotificationForm.ShowNotification("AimbotNeck", "HD-Player Not Found", Sohan.NotificationType.NotFound);
                    MessageBox.Show("HD-Player process not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                UpdateLabel("Applying Aimbot Neck...", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotNeck", "Applying Aimbot Neck...", Sohan.NotificationType.Apply);

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                NeckOriginal1.Clear();
                NeckOriginal2.Clear();
                NeckReplaced1.Clear();
                NeckReplaced2.Clear();

                Memory.ClearScanCache();

                IEnumerable<long> addresses = await Memory.AoBScan(AimbotPattern);

                if (addresses == null || !addresses.Any())
                {
                    UpdateLabel("Error Contact Tempest For Help!", Color.Red);
                    Sohan.NotificationForm.ShowNotification("AimbotNeck", "Error Contact Tempest For Help!", Sohan.NotificationType.Error);
                    return;
                }

                foreach (long addr in addresses)
                {
                    long readAddr = addr + NeckReadOffset;
                    long writeAddr = addr + NeckWriteOffset;

                    byte[] readBytes = Memory.ReadMemory(readAddr, 4);
                    byte[] writeBytes = Memory.ReadMemory(writeAddr, 4);

                    if (readBytes == null || writeBytes == null)
                    {
                        Sohan.NotificationForm.ShowNotification("AimbotNeck", "Failed to read Memory", Sohan.NotificationType.Error);
                        MessageBox.Show("Failed to read memory.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        continue;
                    }

                    int readValue = BitConverter.ToInt32(readBytes, 0);
                    int writeValue = BitConverter.ToInt32(writeBytes, 0);

                    NeckOriginal1[writeAddr] = writeBytes;
                    NeckOriginal2[readAddr] = readBytes;

                    Memory.WriteInt(writeAddr, readValue);
                    Memory.WriteInt(readAddr, writeValue);

                    NeckReplaced1[writeAddr] = BitConverter.GetBytes(readValue);
                    NeckReplaced2[readAddr] = BitConverter.GetBytes(writeValue);
                }

                stopwatch.Stop();
                UpdateLabel($"Aimbot Neck Activated   {stopwatch.Elapsed.TotalSeconds:F3}s", Color.Lime);
                Sohan.NotificationForm.ShowNotification("AimbotNeck", "Aimbot Neck Activated!", Sohan.NotificationType.Success);

                SetButtonState(guna2Button2, "ON");
                NeckToggle = true;
            }
            catch (Exception)
            {
                UpdateLabel("Failed Restart emu and try again", Color.Red);
                Sohan.NotificationForm.ShowNotification("AimbotNeck", "Failed Restart emu and try again", Sohan.NotificationType.Failed);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (NeckToggle)
            {
                NeckOFF();
            }
            else
            {
                NeckON();
            }
        }

        // ===== SHOULDER LEFT =====
        public void ShoulderLeftOFF()
        {
            if (ShoulderLeftOriginal1.Count == 0 && ShoulderLeftOriginal2.Count == 0)
            {
                UpdateLabel("Shoulder Left not activated yet", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Shoulder Left not activated yet", Sohan.NotificationType.Error);
                return;
            }

            RestoreShoulderLeftValues(ShoulderLeftOriginal1);
            RestoreShoulderLeftValues(ShoulderLeftOriginal2);
            UpdateLabel("Shoulder Left Disabled", Color.Red);
            Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Shoulder Left Disabled!", Sohan.NotificationType.Error);

            SetButtonState(guna2Button4, "OFF");
            ShoulderLeftToggle = false;
        }

        public void ShoulderLeftON()
        {
            if (ShoulderLeftReplaced1.Count == 0 && ShoulderLeftReplaced2.Count == 0)
            {
                UpdateLabel("Shoulder Left not activated yet", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Shoulder Left not activated yet", Sohan.NotificationType.Error);
                return;
            }

            RestoreShoulderLeftValues(ShoulderLeftReplaced1);
            RestoreShoulderLeftValues(ShoulderLeftReplaced2);
            UpdateLabel("Shoulder Left Enabled", Color.Green);
            Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Shoulder Left Enabled!", Sohan.NotificationType.Success);

            SetButtonState(guna2Button4, "ON");
            ShoulderLeftToggle = true;
        }

        private async void guna2Button3_Click(object sender, EventArgs e)
        {
            if (!Memory.SetProcess(TaskName))
            {
                MessageBox.Show("Process not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Process targetProcess = Process.GetProcessesByName("HD-Player").FirstOrDefault();
                if (targetProcess == null)
                {
                    Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "HD-Player Not Found", Sohan.NotificationType.NotFound);
                    MessageBox.Show("HD-Player process not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                UpdateLabel("Applying Shoulder Left...", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Applying Shoulder Left...", Sohan.NotificationType.Apply);

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                ShoulderLeftOriginal1.Clear();
                ShoulderLeftOriginal2.Clear();
                ShoulderLeftReplaced1.Clear();
                ShoulderLeftReplaced2.Clear();

                Memory.ClearScanCache();

                IEnumerable<long> addresses = await Memory.AoBScan(AimbotPattern);

                if (addresses == null || !addresses.Any())
                {
                    UpdateLabel("Error Contact Tempest For Help!", Color.Red);
                    Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Error Contact Tempest For Help!", Sohan.NotificationType.Error);
                    return;
                }

                foreach (long addr in addresses)
                {
                    long readAddr = addr + ShoulderLeftReadOffset;
                    long writeAddr = addr + ShoulderLeftWriteOffset;

                    byte[] readBytes = Memory.ReadMemory(readAddr, 4);
                    byte[] writeBytes = Memory.ReadMemory(writeAddr, 4);

                    if (readBytes == null || writeBytes == null)
                    {
                        Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Failed to read Memory", Sohan.NotificationType.Error);
                        MessageBox.Show("Failed to read memory.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        continue;
                    }

                    int readValue = BitConverter.ToInt32(readBytes, 0);
                    int writeValue = BitConverter.ToInt32(writeBytes, 0);

                    ShoulderLeftOriginal1[writeAddr] = writeBytes;
                    ShoulderLeftOriginal2[readAddr] = readBytes;

                    Memory.WriteInt(writeAddr, readValue);
                    Memory.WriteInt(readAddr, writeValue);

                    ShoulderLeftReplaced1[writeAddr] = BitConverter.GetBytes(readValue);
                    ShoulderLeftReplaced2[readAddr] = BitConverter.GetBytes(writeValue);
                }

                stopwatch.Stop();
                UpdateLabel($"Shoulder Left Activated   {stopwatch.Elapsed.TotalSeconds:F3}s", Color.Green);
                Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Shoulder Left Activated!", Sohan.NotificationType.Success);

                SetButtonState(guna2Button4, "ON");
                ShoulderLeftToggle = true;
            }
            catch (Exception)
            {
                UpdateLabel("Failed Restart emu and try again", Color.Red);
                Sohan.NotificationForm.ShowNotification("AimbotShoulderLeft", "Failed Restart emu and try again", Sohan.NotificationType.Failed);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (ShoulderLeftToggle)
            {
                ShoulderLeftOFF();
            }
            else
            {
                ShoulderLeftON();
            }
        }

        // ===== NECK RIGHT =====
        public void NeckRightOFF()
        {
            if (NeckRightOriginal1.Count == 0 && NeckRightOriginal2.Count == 0)
            {
                UpdateLabel("Neck Right not activated yet", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Neck Right not activated yet", Sohan.NotificationType.Error);
                return;
            }

            RestoreNeckRightValues(NeckRightOriginal1);
            RestoreNeckRightValues(NeckRightOriginal2);
            UpdateLabel("Neck Right Disabled", Color.Red);
            Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Neck Right Disabled!", Sohan.NotificationType.Error);

            SetButtonState(guna2Button8, "OFF");
            NeckRightToggle = false;
        }

        public void NeckRightON()
        {
            if (NeckRightReplaced1.Count == 0 && NeckRightReplaced2.Count == 0)
            {
                UpdateLabel("Neck Right not activated yet", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Neck Right not activated yet", Sohan.NotificationType.Error);
                return;
            }

            RestoreNeckRightValues(NeckRightReplaced1);
            RestoreNeckRightValues(NeckRightReplaced2);
            UpdateLabel("Neck Right Enabled", Color.Green);
            Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Neck Right Enabled!", Sohan.NotificationType.Success);

            SetButtonState(guna2Button8, "ON");
            NeckRightToggle = true;
        }

        private async void guna2Button7_Click_1(object sender, EventArgs e)
        {
            if (!Memory.SetProcess(TaskName))
            {
                MessageBox.Show("Process not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Process targetProcess = Process.GetProcessesByName("HD-Player").FirstOrDefault();
                if (targetProcess == null)
                {
                    Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "HD-Player Not Found", Sohan.NotificationType.NotFound);
                    MessageBox.Show("HD-Player process not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                UpdateLabel("Applying Neck Right...", Color.Orange);
                Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Applying Neck Right...", Sohan.NotificationType.Apply);

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                NeckRightOriginal1.Clear();
                NeckRightOriginal2.Clear();
                NeckRightReplaced1.Clear();
                NeckRightReplaced2.Clear();

                Memory.ClearScanCache();

                IEnumerable<long> addresses = await Memory.AoBScan(AimbotPattern);

                if (addresses == null || !addresses.Any())
                {
                    UpdateLabel("Error Contact Tempest For Help!", Color.Red);
                    Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Error Contact Tempest For Help!", Sohan.NotificationType.Error);
                    return;
                }

                foreach (long addr in addresses)
                {
                    long readAddr = addr + NeckRightReadOffset;
                    long writeAddr = addr + NeckRightWriteOffset;

                    byte[] readBytes = Memory.ReadMemory(readAddr, 4);
                    byte[] writeBytes = Memory.ReadMemory(writeAddr, 4);

                    if (readBytes == null || writeBytes == null)
                    {
                        Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Failed to read Memory", Sohan.NotificationType.Error);
                        MessageBox.Show("Failed to read memory.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        continue;
                    }

                    int readValue = BitConverter.ToInt32(readBytes, 0);
                    int writeValue = BitConverter.ToInt32(writeBytes, 0);

                    NeckRightOriginal1[writeAddr] = writeBytes;
                    NeckRightOriginal2[readAddr] = readBytes;

                    Memory.WriteInt(writeAddr, readValue);
                    Memory.WriteInt(readAddr, writeValue);

                    NeckRightReplaced1[writeAddr] = BitConverter.GetBytes(readValue);
                    NeckRightReplaced2[readAddr] = BitConverter.GetBytes(writeValue);
                }

                stopwatch.Stop();
                UpdateLabel($"Neck Right Activated   {stopwatch.Elapsed.TotalSeconds:F3}s", Color.Green);
                Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Neck Right Activated!", Sohan.NotificationType.Success);

                SetButtonState(guna2Button8, "ON");
                NeckRightToggle = true;
            }
            catch (Exception)
            {
                UpdateLabel("Failed Restart emu and try again", Color.Red);
                Sohan.NotificationForm.ShowNotification("AimbotNeckRight", "Failed Restart emu and try again", Sohan.NotificationType.Failed);
            }
        }

        private void guna2Button8_Click_1(object sender, EventArgs e)
        {
            if (NeckRightToggle)
            {
                NeckRightOFF();
            }
            else
            {
                NeckRightON();
            }
        }

        // =============================================
        // ===== FAST PATTERN WRITE =====
        // =============================================
        private async Task<bool> FastPatternWrite(string patternS, string patternR, string featureName)
        {
            if (!Memory.SetProcess(TaskName))
            {
                Sohan.NotificationForm.ShowNotification(featureName, "Process not found!", Sohan.NotificationType.Error);
                return false;
            }

            try
            {
                Memory.ClearScanCache();

                byte[] sBytes = patternS.Split(' ').Select(b => Convert.ToByte(b, 16)).ToArray();
                byte[] rBytes = patternR.Split(' ').Select(b => Convert.ToByte(b, 16)).ToArray();

                var addresses = await Memory.AoBScan(patternS);

                if (addresses == null || !addresses.Any())
                {
                    Sohan.NotificationForm.ShowNotification(featureName, "Pattern not found!", Sohan.NotificationType.Error);
                    return false;
                }

                foreach (long addr in addresses)
                {
                    Memory.WriteBytes(addr, sBytes);
                    Memory.WriteBytes(addr, rBytes);
                }

                return true;
            }
            catch (Exception ex)
            {
                Sohan.NotificationForm.ShowNotification(featureName, $"Error: {ex.Message}", Sohan.NotificationType.Error);
                return false;
            }
        }

        // =============================================
        // ===== NO RECOIL =====
        // =============================================

        private async void guna2Button12_Click_1(object sender, EventArgs e)
        {
            if (NoRecoilToggle)
            {
                Sohan.NotificationForm.ShowNotification("No Recoil", "Already Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("No Recoil", "Applying No Recoil...", Sohan.NotificationType.Apply);
            lblStatus.Text = "Applying No Recoil...";
            lblStatus.ForeColor = Color.Orange;

            bool success = await FastPatternWrite(NoRecoilS, NoRecoilR, "No Recoil");
            if (success)
            {
                NoRecoilToggle = true;
                SetButtonState(guna2Button12, "ON ✓");
                SetButtonState(guna2Button5, "OFF");
                lblStatus.Text = "No Recoil Activated!";
                lblStatus.ForeColor = Color.Lime;
                Sohan.NotificationForm.ShowNotification("No Recoil", "Activated Successfully!", Sohan.NotificationType.Success);
            }
            else
            {
                Sohan.NotificationForm.ShowNotification("No Recoil", "Failed to activate!", Sohan.NotificationType.Error);
            }
        }

        private async void guna2Button5_Click_1(object sender, EventArgs e)
        {
            if (!NoRecoilToggle)
            {
                Sohan.NotificationForm.ShowNotification("No Recoil", "Not Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("No Recoil", "Disabling No Recoil...", Sohan.NotificationType.Apply);
            lblStatus.Text = "Disabling No Recoil...";
            lblStatus.ForeColor = Color.Orange;

            bool success = await FastPatternWrite(NoRecoilR, NoRecoilS, "No Recoil");
            if (success)
            {
                NoRecoilToggle = false;
                SetButtonState(guna2Button12, "ON");
                SetButtonState(guna2Button5, "OFF ✓");
                lblStatus.Text = "No Recoil Disabled!";
                lblStatus.ForeColor = Color.Red;
                Sohan.NotificationForm.ShowNotification("No Recoil", "Disabled!", Sohan.NotificationType.Error);
            }
            else
            {
                Sohan.NotificationForm.ShowNotification("No Recoil", "Failed to disable!", Sohan.NotificationType.Error);
            }
        }

        // =============================================
        // ===== SNIPER SWITCH =====
        // =============================================

        private async void guna2Button14_Click(object sender, EventArgs e)
        {
            if (SniperSwitchToggle)
            {
                Sohan.NotificationForm.ShowNotification("Sniper Switch", "Already Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("Sniper Switch", "Applying Sniper Switch...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(SniperSwitchS, SniperSwitchR, "Sniper Switch");
            if (success)
            {
                SniperSwitchToggle = true;
                SetButtonState(guna2Button14, "ON ✓");
                SetButtonState(guna2Button15, "OFF");
                UpdateLabel("Sniper Switch Activated", Color.Lime);
                Sohan.NotificationForm.ShowNotification("Sniper Switch", "Activated Successfully!", Sohan.NotificationType.Success);
            }
        }

        private async void guna2Button15_Click(object sender, EventArgs e)
        {
            if (!SniperSwitchToggle)
            {
                Sohan.NotificationForm.ShowNotification("Sniper Switch", "Not Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("Sniper Switch", "Disabling Sniper Switch...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(SniperSwitchR, SniperSwitchS, "Sniper Switch");
            if (success)
            {
                SniperSwitchToggle = false;
                SetButtonState(guna2Button14, "ON");
                SetButtonState(guna2Button15, "OFF ✓");
                UpdateLabel("Sniper Switch Disabled", Color.Red);
                Sohan.NotificationForm.ShowNotification("Sniper Switch", "Disabled!", Sohan.NotificationType.Error);
            }
        }

        // =============================================
        // ===== SNIPER AIM =====
        // =============================================

        private async void guna2Button16_Click(object sender, EventArgs e)
        {
            if (SniperAimToggle)
            {
                Sohan.NotificationForm.ShowNotification("Sniper Aim", "Already Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("Sniper Aim", "Applying Sniper Aim...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(SniperSwitchS, SniperSwitchR, "Sniper Aim");
            if (success)
            {
                SniperAimToggle = true;
                SetButtonState(guna2Button16, "ON ✓");
                SetButtonState(guna2Button17, "OFF");
                UpdateLabel("Sniper Aim Activated", Color.Lime);
                Sohan.NotificationForm.ShowNotification("Sniper Aim", "Activated Successfully!", Sohan.NotificationType.Success);
            }
        }

        private async void guna2Button17_Click(object sender, EventArgs e)
        {
            if (!SniperAimToggle)
            {
                Sohan.NotificationForm.ShowNotification("Sniper Aim", "Not Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("Sniper Aim", "Disabling Sniper Aim...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(SniperSwitchR, SniperSwitchS, "Sniper Aim");
            if (success)
            {
                SniperAimToggle = false;
                SetButtonState(guna2Button16, "ON");
                SetButtonState(guna2Button17, "OFF ✓");
                UpdateLabel("Sniper Aim Disabled", Color.Red);
                Sohan.NotificationForm.ShowNotification("Sniper Aim", "Disabled!", Sohan.NotificationType.Error);
            }
        }

        // =============================================
        // ===== SPEED HACK =====
        // =============================================

        private async void guna2Button18_Click(object sender, EventArgs e)
        {
            if (SpeedHackToggle)
            {
                Sohan.NotificationForm.ShowNotification("Speed Hack", "Already Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("Speed Hack", "Applying Speed Hack...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(SpeedHackS, SpeedHackR, "Speed Hack");
            if (success)
            {
                SpeedHackToggle = true;
                SetButtonState(guna2Button18, "ON ✓");
                SetButtonState(guna2Button19, "OFF");
                UpdateLabel("Speed Hack Activated", Color.Lime);
                Sohan.NotificationForm.ShowNotification("Speed Hack", "Activated Successfully!", Sohan.NotificationType.Success);
            }
        }

        private async void guna2Button19_Click(object sender, EventArgs e)
        {
            if (!SpeedHackToggle)
            {
                Sohan.NotificationForm.ShowNotification("Speed Hack", "Not Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("Speed Hack", "Disabling Speed Hack...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(SpeedHackR, SpeedHackS, "Speed Hack");
            if (success)
            {
                SpeedHackToggle = false;
                SetButtonState(guna2Button18, "ON");
                SetButtonState(guna2Button19, "OFF ✓");
                UpdateLabel("Speed Hack Disabled", Color.Red);
                Sohan.NotificationForm.ShowNotification("Speed Hack", "Disabled!", Sohan.NotificationType.Error);
            }
        }

        // =============================================
        // ===== CAMERA LEFT =====
        // =============================================

        private async void guna2Button20_Click(object sender, EventArgs e)
        {
            if (CameraLeftToggle)
            {
                Sohan.NotificationForm.ShowNotification("Camera Left", "Already Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("Camera Left", "Applying Camera Left...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(CameraLeftS, CameraLeftR, "Camera Left");
            if (success)
            {
                CameraLeftToggle = true;
                SetButtonState(guna2Button20, "ON ✓");
                SetButtonState(guna2Button21, "OFF");
                UpdateLabel("Camera Left Activated", Color.Lime);
                Sohan.NotificationForm.ShowNotification("Camera Left", "Activated Successfully!", Sohan.NotificationType.Success);
            }
        }

        private async void guna2Button21_Click(object sender, EventArgs e)
        {
            if (!CameraLeftToggle)
            {
                Sohan.NotificationForm.ShowNotification("Camera Left", "Not Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("Camera Left", "Disabling Camera Left...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(CameraLeftR, CameraLeftS, "Camera Left");
            if (success)
            {
                CameraLeftToggle = false;
                SetButtonState(guna2Button20, "ON");
                SetButtonState(guna2Button21, "OFF ✓");
                UpdateLabel("Camera Left Disabled", Color.Red);
                Sohan.NotificationForm.ShowNotification("Camera Left", "Disabled!", Sohan.NotificationType.Error);
            }
        }

        // =============================================
        // ===== 4X SCOPE =====
        // =============================================

        private async void guna2Button22_Click(object sender, EventArgs e)
        {
            if (Scope4xToggle)
            {
                Sohan.NotificationForm.ShowNotification("4x Scope", "Already Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("4x Scope", "Applying 4x Scope...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(Scope4xS, Scope4xR, "4x Scope");
            if (success)
            {
                Scope4xToggle = true;
                SetButtonState(guna2Button22, "ON ✓");
                SetButtonState(guna2Button23, "OFF");
                UpdateLabel("4x Scope Activated", Color.Lime);
                Sohan.NotificationForm.ShowNotification("4x Scope", "Activated Successfully!", Sohan.NotificationType.Success);
            }
        }

        private async void guna2Button23_Click_1(object sender, EventArgs e)
        {
            if (!Scope4xToggle)
            {
                Sohan.NotificationForm.ShowNotification("4x Scope", "Not Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("4x Scope", "Disabling 4x Scope...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(Scope4xR, Scope4xS, "4x Scope");
            if (success)
            {
                Scope4xToggle = false;
                SetButtonState(guna2Button22, "ON");
                SetButtonState(guna2Button23, "OFF ✓");
                UpdateLabel("4x Scope Disabled", Color.Red);
                Sohan.NotificationForm.ShowNotification("4x Scope", "Disabled!", Sohan.NotificationType.Error);
            }
        }

        // =============================================
        // ===== 2X SCOPE =====
        // =============================================

        private async void guna2Button24_Click(object sender, EventArgs e)
        {
            if (Scope2xToggle)
            {
                Sohan.NotificationForm.ShowNotification("2x Scope", "Already Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("2x Scope", "Applying 2x Scope...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(Scope2xS, Scope2xR, "2x Scope");
            if (success)
            {
                Scope2xToggle = true;
                SetButtonState(guna2Button24, "ON ✓");
                SetButtonState(guna2Button25, "OFF");
                UpdateLabel("2x Scope Activated", Color.Lime);
                Sohan.NotificationForm.ShowNotification("2x Scope", "Activated Successfully!", Sohan.NotificationType.Success);
            }
        }

        private async void guna2Button25_Click(object sender, EventArgs e)
        {
            if (!Scope2xToggle)
            {
                Sohan.NotificationForm.ShowNotification("2x Scope", "Not Active!", Sohan.NotificationType.Error);
                return;
            }

            Sohan.NotificationForm.ShowNotification("2x Scope", "Disabling 2x Scope...", Sohan.NotificationType.Apply);
            bool success = await FastPatternWrite(Scope2xR, Scope2xS, "2x Scope");
            if (success)
            {
                Scope2xToggle = false;
                SetButtonState(guna2Button24, "ON");
                SetButtonState(guna2Button25, "OFF ✓");
                UpdateLabel("2x Scope Disabled", Color.Red);
                Sohan.NotificationForm.ShowNotification("2x Scope", "Disabled!", Sohan.NotificationType.Error);
            }
        }

        // =============================================
        // ===== OVERLAY CLEANUP =====
        // =============================================
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isFormClosing = true;

            if (particleTimer != null)
            {
                particleTimer.Stop();
                particleTimer.Dispose();
                particleTimer = null;
            }

            if (overlay != null)
            {
                overlay.HideOverlay();
                overlay.Close();
                overlay.Dispose();
                overlay = null;
            }

            base.OnFormClosing(e);
        }

        // =============================================
        // ===== EMPTY EVENT HANDLERS =====
        // =============================================
        private void guna2Button23_Click(object sender, EventArgs e) { }
        private void guna2Button5_Click(object sender, EventArgs e) { }
        private void guna2Panel7_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel5_Paint(object sender, PaintEventArgs e) { }
        private void Hack_Load(object sender, EventArgs e) { }
        private void Hack_Load_1(object sender, EventArgs e) { }
        private void guna2ControlBox1_Click(object sender, EventArgs e) { }
        private void guna2Panel6_Paint(object sender, PaintEventArgs e) { }
        private void labelStatus_Click(object sender, EventArgs e) { }
        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
        private void lblStatus_click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void guna2DragControl1_Click(object sender, EventArgs e) { }
        private void guna2DragControl2_Click(object sender, EventArgs e) { }
        private void guna2Panel3_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel4_Paint(object sender, PaintEventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void lblStatus_Click_1(object sender, EventArgs e) { }
        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e) { }
        private void guna2Button13_Click(object sender, EventArgs e) { }
        private void guna2Button10_Click(object sender, EventArgs e) { }
        private void guna2Button11_Click(object sender, EventArgs e) { }
        private void guna2ToggleSwitch1_CheckedChanged_1(object sender, EventArgs e) { }
        private void guna2Button12_Click(object sender, EventArgs e) { }
    }
}

// =====================================================================================================================
// =====================================================================================================================
//
// █████╗ ███████╗██╗  ██╗███████╗██████╗
//██╔══██╗██╔════╝██║  ██║██╔════╝██╔══██╗
//███████║███████╗███████║█████╗  ██████╔╝
//██╔══██║╚════██║██╔══██║██╔══╝  ██╔══██╗
//██║  ██║███████║██║  ██║███████╗██║  ██║
//╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝
//
//                          BUILD & DEVELOPED BY
//
// █████╗ ███████╗██╗  ██╗███████╗██████╗
//██╔══██╗██╔════╝██║  ██║██╔════╝██╔══██╗
//███████║███████╗███████║█████╗  ██████╔╝
//██╔══██║╚════██║██╔══██║██╔══╝  ██╔══██╗
//██║  ██║███████║██║  ██║███████╗██║  ██║
//╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝
//                         
//                          JOIN CroxyCheats Now
//
//
// ██████╗██████╗  ██████╗ ██╗  ██╗██╗   ██╗
//██╔════╝██╔══██╗██╔═══██╗╚██╗██╔╝╚██╗ ██╔╝
//██║     ██╔══██╗██║   ██║ ██╔██╗   ╚██╔╝
//╚██████╗██║  ██║╚██████╔╝██╔╝ ██╗   ██║
//╚═════╝╚═╝  ╚═╝ ╚═════╝ ╚═╝  ╚═╝   ╚═╝

// =====================================================================================================================
// =====================================================================================================================

//███████╗██╗     ██╗   ██╗██╗███╗   ██╗    ██╗  ██╗     █████╗ ███████╗██╗  ██╗███████╗██████╗
//██╔════╝██║     ██║   ██║██║████╗  ██║    ╚██╗██╔╝    ██╔══██╗██╔════╝██║  ██║██╔════╝██╔══██╗
//█████╗  ██║     ██║   ██║██║██╔██╗ ██║     ╚███╔╝     ███████║███████╗███████║█████╗  ██████╔╝
//██╔══╝  ██║      ██║ ██╔╝██║██║╚██╗██║     ██╔██╗     ██╔══██║╚════██║██╔══██║██╔══╝  ██╔══██╗
//███████╗███████╗ ╚████╔╝ ██║██║ ╚████║    ██╔╝ ██╗    ██║  ██║███████║██║  ██║███████╗██║  ██║
//╚══════╝╚══════╝  ╚═══╝  ╚═╝╚═╝  ╚═══╝    ╚═╝  ╚═╝    ╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝╚══════╝╚═╝  ╚═╝

//                                     B R O T H E R S 4 A REASON
// =====================================================================================================================
// =====================================================================================================================