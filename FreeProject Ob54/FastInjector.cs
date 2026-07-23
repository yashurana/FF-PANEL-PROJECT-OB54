using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace FreeProject_Ob54
{
    public static class FastInjector
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        private static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttribute, IntPtr dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandleEx(uint dwFlags, string lpModuleName, out IntPtr hModule);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint dwFreeType);

        [DllImport("kernel32.dll")]
        private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder lpString, int nMaxCount);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        private const uint PROCESS_CREATE_THREAD = 0x2;
        private const uint PROCESS_QUERY_INFORMATION = 0x400;
        private const uint PROCESS_VM_OPERATION = 0x8;
        private const uint PROCESS_VM_WRITE = 0x20;
        private const uint PROCESS_VM_READ = 0x10;

        private const uint MEM_COMMIT = 0x1000;
        private const uint MEM_RELEASE = 0x8000;
        private const uint PAGE_READWRITE = 4;
        private const uint GET_MODULE_HANDLE_EX_FLAG_PIN = 0x00000001;

        private const uint WM_KEYDOWN = 0x0100;
        private const uint WM_KEYUP = 0x0101;
        private const int VK_ESCAPE = 0x1B;
        private const uint WM_CLOSE = 0x0010;
        private const int SW_HIDE = 0;

        private static readonly object injectLock = new object();

        public static bool Inject(string dllPath, out IntPtr hProcess, out IntPtr hModule, out IntPtr allocMemAddress)
        {
            hProcess = IntPtr.Zero;
            hModule = IntPtr.Zero;
            allocMemAddress = IntPtr.Zero;

            lock (injectLock)
            {
                try
                {
                    Process[] processes = Process.GetProcessesByName("HD-Player");
                    if (processes.Length == 0) return false;

                    Process targetProcess = processes[0];

                    hProcess = OpenProcess(PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ, false, targetProcess.Id);
                    if (hProcess == IntPtr.Zero) return false;

                    IntPtr loadLibraryAddr = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");
                    allocMemAddress = VirtualAllocEx(hProcess, IntPtr.Zero, (IntPtr)(dllPath.Length + 1), MEM_COMMIT, PAGE_READWRITE);
                    if (allocMemAddress == IntPtr.Zero) return false;

                    byte[] dllBytes = System.Text.Encoding.ASCII.GetBytes(dllPath);
                    IntPtr bytesWritten;
                    if (!WriteProcessMemory(hProcess, allocMemAddress, dllBytes, (uint)(dllBytes.Length + 1), out bytesWritten))
                    {
                        VirtualFreeEx(hProcess, allocMemAddress, IntPtr.Zero, MEM_RELEASE);
                        allocMemAddress = IntPtr.Zero;
                        return false;
                    }

                    IntPtr threadHandle = CreateRemoteThread(hProcess, IntPtr.Zero, IntPtr.Zero, loadLibraryAddr, allocMemAddress, 0, IntPtr.Zero);
                    if (threadHandle == IntPtr.Zero)
                    {
                        VirtualFreeEx(hProcess, allocMemAddress, IntPtr.Zero, MEM_RELEASE);
                        allocMemAddress = IntPtr.Zero;
                        return false;
                    }

                    WaitForSingleObject(threadHandle, 100);

                    try
                    {
                        string moduleName = Path.GetFileNameWithoutExtension(dllPath);
                        GetModuleHandleEx(GET_MODULE_HANDLE_EX_FLAG_PIN, moduleName, out hModule);
                    }
                    catch { hModule = IntPtr.Zero; }

                    return true;
                }
                catch { return false; }
            }
        }

        public static void Unload(ref IntPtr hProcess, ref IntPtr hModule, ref IntPtr allocMemAddress, string dllName)
        {
            try
            {
                if (hModule != IntPtr.Zero)
                {
                    FreeLibrary(hModule);
                    hModule = IntPtr.Zero;
                }

                if (allocMemAddress != IntPtr.Zero && hProcess != IntPtr.Zero)
                {
                    VirtualFreeEx(hProcess, allocMemAddress, IntPtr.Zero, MEM_RELEASE);
                    allocMemAddress = IntPtr.Zero;
                }

                if (hProcess != IntPtr.Zero)
                {
                    hProcess = IntPtr.Zero;
                }

                try
                {
                    EnumWindows(new EnumWindowsProc((hwnd, lParam) =>
                    {
                        System.Text.StringBuilder sb = new System.Text.StringBuilder(256);
                        GetWindowText(hwnd, sb, 256);
                        string title = sb.ToString().ToLower();

                        if (title.Contains(dllName.ToLower()) ||
                            title.Contains("sniper") ||
                            title.Contains("entity") ||
                            title.Contains("overlay") ||
                            title.Contains("count") ||
                            title.Contains("menu"))
                        {
                            PostMessage(hwnd, WM_CLOSE, 0, 0);
                            ShowWindow(hwnd, SW_HIDE);
                        }
                        return true;
                    }), IntPtr.Zero);
                }
                catch { }

                try
                {
                    foreach (var proc in Process.GetProcesses())
                    {
                        try
                        {
                            string name = proc.ProcessName.ToLower();
                            if ((name.Contains("sniper") || name.Contains("entity") || name.Contains("overlay") || name.Contains("menu")) &&
                                proc.Id != Process.GetCurrentProcess().Id && proc.ProcessName != "HD-Player")
                            {
                                proc.Kill();
                            }
                        }
                        catch { }
                    }
                }
                catch { }

                try
                {
                    IntPtr gameHwnd = FindWindow(null, "HD-Player");
                    if (gameHwnd != IntPtr.Zero)
                    {
                        PostMessage(gameHwnd, WM_KEYDOWN, VK_ESCAPE, 0);
                        PostMessage(gameHwnd, WM_KEYUP, VK_ESCAPE, 0);
                    }
                }
                catch { }
            }
            catch { }
        }
    }
}