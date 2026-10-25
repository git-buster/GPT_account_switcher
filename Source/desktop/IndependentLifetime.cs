using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace DesktopAccounts {
    public sealed class ClientShutdownUnsafeException : IOException { }
    public static class IndependentLifetime {
        static bool brokerValidated;
        static readonly List<EventWaitHandle> brokerProofs = new List<EventWaitHandle>();
        static string ProofName(string nonce, int process) { return EventName(nonce) + ".Child." + process.ToString(System.Globalization.CultureInfo.InvariantCulture); }
        public static bool AcceptBootstrap(string nonce) {
            if (InJob() == false || TrustedBrokerParent()) return true;
            for (int attempt = 0; attempt < 50; attempt++) {
                EventWaitHandle proof;
                if (EventWaitHandle.TryOpenExisting(ProofName(nonce, Process.GetCurrentProcess().Id), out proof)) { using (proof) if (proof.WaitOne(0)) { brokerValidated = true; return true; } }
                Thread.Sleep(20);
            }
            return false;
        }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct StartupInfo {
            public int Size; public string Reserved, Desktop, Title; public uint X, Y, Width, Height, Columns, Rows, Fill, Flags; public ushort Show, ReservedSize; public IntPtr ReservedData, Input, Output, Error;
        }
        [StructLayout(LayoutKind.Sequential)] struct ProcessInfo { public IntPtr Process, Thread; public uint Id, ThreadId; }
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool IsProcessInJob(IntPtr process, IntPtr job, out bool result);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)] static extern bool CreateProcess(string application, StringBuilder command, IntPtr processSecurity, IntPtr threadSecurity, bool inherit, uint flags, IntPtr environment, string directory, ref StartupInfo startup, out ProcessInfo process);
        [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr value);
        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr OpenProcess(uint access, bool inherit, int process);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr process, uint flags, StringBuilder image, ref uint count);
        [DllImport("kernel32.dll")] static extern bool GetProcessTimes(IntPtr process, out long created, out long exited, out long kernel, out long user);
        [DllImport("kernel32.dll")] static extern bool ProcessIdToSessionId(uint process, out uint session);
        public static bool? InJob() { using (var self = Process.GetCurrentProcess()) return InJob(self.Handle); }
        static bool? InJob(IntPtr process) { bool result; return IsProcessInJob(process, IntPtr.Zero, out result) ? (bool?)result : null; }
        public static bool CanCloseClients(bool? inJob, int count) { return count == 0 || inJob == false; }
        public static string ParentDiagnostic() {
            using (var self = Process.GetCurrentProcess()) {
                var parents = ClientLifetime.ParentMap(); int parent; if (parents == null || !parents.TryGetValue(self.Id, out parent)) return "map-unavailable";
                IntPtr handle = OpenProcess(0x1000, false, parent); if (handle == IntPtr.Zero) return "parent-unavailable";
                try { uint size = 32768; var image = new StringBuilder((int)size); if (!QueryFullProcessImageName(handle, 0, image, ref size)) return "image-unavailable"; long created, exited, kernel, user; bool times = GetProcessTimes(handle, out created, out exited, out kernel, out user); return Path.GetFileName(image.ToString()) + "; times=" + times + "; parent-earlier=" + (times && created <= self.StartTime.ToUniversalTime().ToFileTimeUtc()) + "; windows-path=" + image.ToString().StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows), StringComparison.OrdinalIgnoreCase); }
                finally { CloseHandle(handle); }
            }
        }
        public static bool TrustedBrokerParent() {
            try {
                using (var self = Process.GetCurrentProcess()) {
                    var parents = ClientLifetime.ParentMap(); int parent; if (parents == null || !parents.TryGetValue(self.Id, out parent)) return false;
                    IntPtr handle = OpenProcess(0x1000, false, parent); if (handle == IntPtr.Zero) return false;
                    try {
                        uint size = 32768; var image = new StringBuilder((int)size); long created, exited, kernel, user;
                        if (!QueryFullProcessImageName(handle, 0, image, ref size) || !GetProcessTimes(handle, out created, out exited, out kernel, out user) || created > self.StartTime.ToUniversalTime().ToFileTimeUtc()) return false;
                        string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                        if (String.Equals(image.ToString(), Path.Combine(windows, "System32", "wbem", "WmiPrvSE.exe"), StringComparison.OrdinalIgnoreCase) || String.Equals(image.ToString(), Path.Combine(windows, "SysWOW64", "wbem", "WmiPrvSE.exe"), StringComparison.OrdinalIgnoreCase)) return true;
                        uint session; return String.Equals(image.ToString(), Path.Combine(windows, "explorer.exe"), StringComparison.OrdinalIgnoreCase) && ProcessIdToSessionId((uint)parent, out session) && session == self.SessionId;
                    } finally { CloseHandle(handle); }
                }
            } catch { return false; }
        }
        public static bool SafeForClientShutdown() { return brokerValidated || InJob() == false || TrustedBrokerParent(); }
        public static void RequireSafeShutdown(int count) { if (count > 0 && !SafeForClientShutdown()) throw new ClientShutdownUnsafeException(); }
        public static string EventName(string nonce) {
            Guid value; if (nonce == null || nonce.Length != 32 || !Guid.TryParseExact(nonce, "N", out value)) throw new ArgumentException();
            return "Local\\GPTSwitcher.Independent." + WindowsIdentity.GetCurrent().User.Value + "." + nonce;
        }
        public static string Quote(string argument) {
            if (argument == null || argument.IndexOf('\0') >= 0) throw new ArgumentException();
            var result = new StringBuilder("\""); int slashes = 0;
            foreach (char character in argument) {
                if (character == '\\') { slashes++; continue; }
                if (character == '"') result.Append('\\', slashes * 2 + 1).Append('"');
                else result.Append('\\', slashes).Append(character);
                slashes = 0;
            }
            return result.Append('\\', slashes * 2).Append('"').ToString();
        }
        public static bool TryIndependentStart(string executable, string arguments) {
            OfficialInstall.ValidateLocalPath(executable); var startup = new StartupInfo { Size = Marshal.SizeOf(typeof(StartupInfo)) }; ProcessInfo child;
            if (!CreateProcess(executable, new StringBuilder(Quote(executable) + " " + arguments), IntPtr.Zero, IntPtr.Zero, false, 0x01000000 | 0x00000200 | 0x00000400 | 0x08000000, IntPtr.Zero, Path.GetDirectoryName(executable), ref startup, out child)) return false;
            try { return InJob(child.Process) == false; } finally { CloseHandle(child.Thread); CloseHandle(child.Process); }
        }
        public static bool TryShellStart(string executable, string arguments, bool visible = true) {
            OfficialInstall.ValidateLocalPath(executable); object shell = null;
            try {
                shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application", true));
                shell.GetType().InvokeMember("ShellExecute", BindingFlags.InvokeMethod, null, shell, new object[] { executable, arguments, Path.GetDirectoryName(executable), "open", visible ? 1 : 0 });
                return true;
            } catch { return false; } finally { if (shell != null && Marshal.IsComObject(shell)) Marshal.FinalReleaseComObject(shell); }
        }
        public static bool TryManagementStart(string executable, string arguments, bool visible = true) {
            string reason; return TryManagementStart(executable, arguments, visible, out reason);
        }
        public static bool TryManagementStart(string executable, string arguments, bool visible, out string reason, string nonce = null) {
            reason = "unknown";
            OfficialInstall.ValidateLocalPath(executable);
            try {
                using (var processClass = new ManagementClass("Win32_Process"))
                using (var startupClass = new ManagementClass("Win32_ProcessStartup"))
                using (var startup = startupClass.CreateInstance())
                using (var parameters = processClass.GetMethodParameters("Create")) {
                    startup["ShowWindow"] = (ushort)(visible ? 1 : 0);
                    startup["CreateFlags"] = (uint)(0x01000000 | 0x00000200 | 0x00000400 | (visible ? 0 : 0x08000000));
                    parameters["CommandLine"] = Quote(executable) + " " + arguments;
                    parameters["CurrentDirectory"] = Path.GetDirectoryName(executable);
                    parameters["ProcessStartupInformation"] = startup;
                    using (var result = processClass.InvokeMethod("Create", parameters, null)) {
                        uint code = Convert.ToUInt32(result["ReturnValue"]); if (code != 0) { reason = "provider-" + code; return false; }
                        if (nonce != null) brokerProofs.Add(new EventWaitHandle(true, EventResetMode.ManualReset, ProofName(nonce, Convert.ToInt32(result["ProcessId"]))));
                        reason = "broker-created"; return true;
                    }
                }
            } catch (Exception error) { reason = error.GetType().Name; return false; }
        }
        public static bool Relaunch(bool background) {
            string nonce = Guid.NewGuid().ToString("N"), executable = Assembly.GetExecutingAssembly().Location;
            string arguments = "--independent-bootstrap " + nonce + (background ? " --background" : "");
            try { using (var ready = new EventWaitHandle(false, EventResetMode.ManualReset, EventName(nonce))) {
                if (TryIndependentStart(executable, arguments) && ready.WaitOne(5000)) return true;
                string reason;
                if (TryManagementStart(executable, arguments, true, out reason, nonce) && ready.WaitOne(5000)) return true;
                return TryShellStart(executable, arguments) && ready.WaitOne(5000);
            } } finally { foreach (var proof in brokerProofs) proof.Dispose(); brokerProofs.Clear(); }
        }
        public static void SignalReady(string nonce) {
            if (nonce == null || !SafeForClientShutdown()) return;
            try { using (var ready = EventWaitHandle.OpenExisting(EventName(nonce))) ready.Set(); } catch (WaitHandleCannotBeOpenedException) { }
        }
    }
}
