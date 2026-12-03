using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;

namespace AssaultCubeCheat.Tools
{
    public class GameWatcher
    {
        private const string TargetProcessName = "ac_client";

        // Vérifie si le processus du jeu est actuellement lancé
        public bool IsGameRunning()
        {
            Process[] processes = Process.GetProcessesByName(TargetProcessName);
            if (processes.Length == 0)
            {
                return false;
            }

            bool isRunning = false;

            try
            {
                isRunning = processes[0].HasExited == false;
            }
            catch (Win32Exception)
            {
                isRunning = false;
            }
            catch (InvalidOperationException)
            {
                isRunning = false;
            }
            finally
            {
                for (int i = 0; i < processes.Length; i++)
                {
                    processes[i].Dispose();
                }
            }

            return isRunning;
        }

        // Récupère la position et la taille de la fenêtre du jeu via GetWindowRect
        public bool TryGetGameWindowRect(out Rectangle windowRect)
        {
            windowRect = Rectangle.Empty;

            Process[] processes = Process.GetProcessesByName(TargetProcessName);
            if (processes.Length == 0)
            {
                return false;
            }

            try
            {
                Process gameProcess = processes[0];
                if (gameProcess.HasExited == true)
                {
                    return false;
                }

                IntPtr windowHandle = gameProcess.MainWindowHandle;
                if (windowHandle == IntPtr.Zero)
                {
                    return false;
                }

                // Si la fenêtre est réduite dans la barre des tâches, on ne dessine pas
                if (IsIconic(windowHandle) == true)
                {
                    return false;
                }

                RECT rect;
                if (GetWindowRect(windowHandle, out rect) == false)
                {
                    return false;
                }

                int width = rect.Right - rect.Left;
                int height = rect.Bottom - rect.Top;

                if (width <= 0 || height <= 0)
                {
                    return false;
                }

                windowRect = new Rectangle(rect.Left, rect.Top, width, height);
                return true;
            }
            catch (Win32Exception)
            {
                return false;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
            finally
            {
                for (int i = 0; i < processes.Length; i++)
                {
                    processes[i].Dispose();
                }
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);
    }
}
