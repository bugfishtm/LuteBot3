using System.Diagnostics;
using System.Runtime.InteropServices;

namespace LuteBot.LiveInput
{
    /// <summary>
    /// Finds the window of the running game and posts key messages to it
    /// </summary>
    public class MordhauWindow
    {
        public const string ProcessName = "Mordhau-Win64-Shipping";

        private const uint WM_KEYDOWN = 0x0100;
        private const uint WM_KEYUP = 0x0101;
        private const uint WM_CHAR = 0x0102;
        private const int ERROR_ACCESS_DENIED = 5;
        // Marks a key as released.  Without it, Windows also types the character of the released key
        private static readonly IntPtr KeyUpFlags = new IntPtr(unchecked((int)0xC0000001));
        private const int LookupIntervalMs = 1000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        private readonly object lookupLock = new object();
        private readonly string processName;
        private IntPtr handle;
        private uint handleProcessId;
        private long lastLookup = -LookupIntervalMs;

        /// <summary>
        /// True if Windows refused the last key, which happens when the game runs as administrator and LuteBot doesn't
        /// </summary>
        public bool IsAccessDenied { get; private set; }

        public MordhauWindow(string processName = ProcessName)
        {
            this.processName = processName;
        }

        /// <summary>
        /// Gets the game's window, or IntPtr.Zero if the game isn't running
        /// </summary>
        public IntPtr GetHandle()
        {
            lock (lookupLock)
            {
                // Also compare the process: Windows reuses handles, and we don't want to type into some other window
                if (handle != IntPtr.Zero && GetWindowThreadProcessId(handle, out var currentId) != 0 && currentId == handleProcessId)
                    return handle;

                handle = IntPtr.Zero;
                // Searching processes is too slow to repeat for every note
                if (Environment.TickCount64 - lastLookup < LookupIntervalMs)
                    return handle;
                lastLookup = Environment.TickCount64;
                IsAccessDenied = false;

                foreach (var process in Process.GetProcessesByName(processName))
                {
                    using (process)
                    {
                        if (handle != IntPtr.Zero)
                            continue;
                        try
                        {
                            handle = process.MainWindowHandle;
                            handleProcessId = (uint)process.Id;
                        }
                        catch (InvalidOperationException) { } // It closed while we were looking
                    }
                }
                return handle;
            }
        }

        public static bool IsGameRunning()
        {
            var processes = Process.GetProcessesByName(ProcessName);
            foreach (var process in processes)
                process.Dispose();
            return processes.Length > 0;
        }

        public bool PostKeyDown(IntPtr window, Keys key) => Post(window, WM_KEYDOWN, (int)key, IntPtr.Zero);

        public bool PostKeyUp(IntPtr window, Keys key) => Post(window, WM_KEYUP, (int)key, KeyUpFlags);

        /// <summary>
        /// Types a character without pressing its key, so it can only end up in a text field and never triggers a control of the game
        /// </summary>
        public bool PostCharacter(IntPtr window, char character) => Post(window, WM_CHAR, character, IntPtr.Zero);

        private bool Post(IntPtr window, uint message, int value, IntPtr flags)
        {
            bool posted = PostMessage(window, message, (IntPtr)value, flags);
            IsAccessDenied = !posted && Marshal.GetLastWin32Error() == ERROR_ACCESS_DENIED;
            return posted;
        }
    }
}
