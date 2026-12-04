using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AssaultCubeCheat.Memory
{
    public class Memory : IDisposable // Permet d'appeler Dispose() pour fermer proprement le handle Windows à la fin
    {
        // Codes des autorisations demandées à Windows
        private const uint ProcessVmOperation = 0x0008;
        private const uint ProcessVmRead = 0x0010;
        private const uint ProcessVmWrite = 0x0020;

        private Process _targetProcess;
        private IntPtr _processHandle;
        private IntPtr _moduleBase;
        private bool _disposed;

        // getter pour lire _moduleBase depuis l'extérieur
        public IntPtr GetModuleBase()
        {
            return _moduleBase;
        }

        // Méthode pour vérifier si on est bien attaché au processus
        public bool IsAttached()
        {
            if (_processHandle == IntPtr.Zero || _targetProcess == null)
            {
                return false;
            }

            try
            {
                if (_targetProcess.HasExited == true)
                {
                    Detach();
                    return false;
                }

                return true;
            }
            catch (Win32Exception)
            {
                Detach();
                return false;
            }
            catch (InvalidOperationException)
            {
                Detach();
                return false;
            }
        }

        public bool Attach(string processName)
        {
            if (string.IsNullOrWhiteSpace(processName))
            {
                return false;
            }

            Detach();

            Process[] processes = Process.GetProcessesByName(processName);
            if (processes.Length == 0)
            {
                return false;
            }

            Process process = processes[0];

            // Ferme les autres instances si plusieurs ont été trouvées
            for (int i = 1; i < processes.Length; i++)
            {
                processes[i].Dispose();
            }

            try
            {
                if (process.HasExited == true || process.MainModule == null)
                {
                    process.Dispose();
                    return false;
                }

                // On additionne les 3 droits nécessaires
                uint droitsDemandes = ProcessVmOperation + ProcessVmRead + ProcessVmWrite;

                // On demande à Windows l'autorisation d'ouvrir le processus
                IntPtr handle = OpenProcess(droitsDemandes, false, process.Id);

                if (handle == IntPtr.Zero)
                {
                    process.Dispose();
                    return false;
                }

                _targetProcess = process;
                _processHandle = handle;
                _moduleBase = process.MainModule.BaseAddress;

                return true;
            }
            catch (Win32Exception)
            {
                process.Dispose();
                Detach();
                return false;
            }
            catch (InvalidOperationException)
            {
                process.Dispose();
                Detach();
                return false;
            }
        }

        public void Detach()
        {
            if (_processHandle != IntPtr.Zero)
            {
                CloseHandle(_processHandle);
                _processHandle = IntPtr.Zero;
            }

            _moduleBase = IntPtr.Zero;

            if (_targetProcess != null)
            {
                _targetProcess.Dispose();
                _targetProcess = null;
            }
        }

        public int ReadInt(IntPtr address)
        {
            byte[] buffer = new byte[4]; // Un int fait 4 octets
            bool succes = TryReadBytes(address, buffer);

            if (succes == true)
            {
                return BitConverter.ToInt32(buffer, 0);
            }
            else
            {
                return 0;
            }
        }

        public IntPtr ReadPointer(IntPtr address)
        {
            int rawAddress = ReadInt(address);

            if (rawAddress == 0)
            {
                return IntPtr.Zero;
            }
            else
            {
                return new IntPtr(rawAddress);
            }
        }

        public byte[]? ReadBytes(IntPtr address, int size)
        {
            if (size <= 0)
            {
                return null;
            }

            byte[] buffer = new byte[size];
            bool succes = TryReadBytes(address, buffer);

            if (succes == true)
            {
                return buffer;
            }
            else
            {
                return null;
            }
        }

        public float ReadFloat(IntPtr address)
        {
            byte[]? buffer = ReadBytes(address, 4); // Un float fait 4 octets

            if (buffer != null)
            {
                return BitConverter.ToSingle(buffer, 0);
            }
            else
            {
                return 0f;
            }
        }

        public bool WriteInt(IntPtr address, int value)
        {
            if (IsAttached() == false || address == IntPtr.Zero)
            {
                return false;
            }

            byte[] buffer = BitConverter.GetBytes(value);
            IntPtr bytesWritten;

            bool succes = WriteProcessMemory(_processHandle, address, buffer, buffer.Length, out bytesWritten);

            if (succes == true && bytesWritten.ToInt32() == buffer.Length)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool WriteFloat(IntPtr address, float value)
        {
            if (IsAttached() == false || address == IntPtr.Zero)
            {
                return false;
            }

            byte[] buffer = BitConverter.GetBytes(value);
            IntPtr bytesWritten;

            bool succes = WriteProcessMemory(_processHandle, address, buffer, buffer.Length, out bytesWritten);

            if (succes == true && bytesWritten.ToInt32() == buffer.Length)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool TryReadBytes(IntPtr address, byte[] buffer)
        {
            if (IsAttached() == false || address == IntPtr.Zero || buffer.Length == 0)
            {
                return false;
            }

            IntPtr bytesRead;
            bool succes = ReadProcessMemory(_processHandle, address, buffer, buffer.Length, out bytesRead);

            if (succes == true && bytesRead.ToInt32() == buffer.Length)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Dispose()
        {
            if (_disposed == true)
            {
                return;
            }

            Detach();
            _disposed = true;
        }

        // Fonctions système de Windows (kernel32.dll)
        [DllImport("kernel32.dll", SetLastError = true)] // indique que la fonction vient de kernel32.dll et garde le code d'erreur si elle échoue
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out IntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);
    }
}