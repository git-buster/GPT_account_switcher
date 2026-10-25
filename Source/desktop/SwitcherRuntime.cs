using System;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;

namespace DesktopAccounts {
    public enum EntryChoice { Forward, Replace }
    public static class SwitcherRuntime {
        const long Magic = 0x4750545357525431;
        public static Version Current { get { return Assembly.GetExecutingAssembly().GetName().Version; } }
        static string Name { get { return "Local\\GPTSwitcher.Runtime." + WindowsIdentity.GetCurrent().User.Value; } }
        public static bool OwnExecutable(string path) {
            try {
                OfficialInstall.ValidateLocalPath(path); Safe.PlainPath(path);
                var info = FileVersionInfo.GetVersionInfo(path);
                return Path.GetFileName(path).Equals("ChatGPTAccountSwitcher.exe", StringComparison.OrdinalIgnoreCase) && info.CompanyName == "git-buster" && info.ProductName == "GPT Switcher";
            } catch { return false; }
        }
        public static Version VersionFor(int pid, long started) {
            try { using (var process = Process.GetProcessById(pid)) using (var self = Process.GetCurrentProcess()) {
                if (process.HasExited || process.SessionId != self.SessionId || process.StartTime.ToUniversalTime().ToFileTimeUtc() != started || !OwnExecutable(process.MainModule.FileName)) return null;
                Version result; return Version.TryParse(FileVersionInfo.GetVersionInfo(process.MainModule.FileName).FileVersion, out result) ? result : null;
            } } catch { return null; }
        }
        public static EntryChoice Decide(Version owner, Version incoming, bool olderLegacyFound) {
            if (incoming == null) throw new ArgumentNullException("incoming");
            return owner != null ? (owner < incoming ? EntryChoice.Replace : EntryChoice.Forward) : (olderLegacyFound ? EntryChoice.Replace : EntryChoice.Forward);
        }
        public static IDisposable PublishAt(string name) {
            var memory = MemoryMappedFile.CreateOrOpen(name, 32, MemoryMappedFileAccess.ReadWrite);
            try { using (var view = memory.CreateViewAccessor(0, 32, MemoryMappedFileAccess.Write)) using (var self = Process.GetCurrentProcess()) {
                view.Write(0, 0L); view.Write(8, self.Id); view.Write(16, self.StartTime.ToUniversalTime().ToFileTimeUtc()); view.Write(0, Magic); view.Flush();
            } return memory; } catch { memory.Dispose(); throw; }
        }
        public static Version ReadAt(string name, Func<int, long, Version> verify) {
            try { using (var memory = MemoryMappedFile.OpenExisting(name, MemoryMappedFileRights.Read)) using (var view = memory.CreateViewAccessor(0, 32, MemoryMappedFileAccess.Read)) {
                if (view.ReadInt64(0) != Magic) return null;
                return verify(view.ReadInt32(8), view.ReadInt64(16));
            } } catch { return null; }
        }
        public static IDisposable Publish() { try { return PublishAt(Name); } catch { return null; } }
        public static EntryChoice ExistingChoice() {
            Version owner = ReadAt(Name, VersionFor); bool older = false;
            if (owner == null) using (var self = Process.GetCurrentProcess()) {
                foreach (var process in Process.GetProcessesByName("ChatGPTAccountSwitcher")) using (process) try {
                    if (process.Id == self.Id) continue;
                    var version = VersionFor(process.Id, process.StartTime.ToUniversalTime().ToFileTimeUtc());
                    if (version != null && version < Current) older = true;
                } catch { }
            }
            return Decide(owner, Current, older);
        }
        public static bool AcquireAfterExit(Mutex mutex, Func<bool> requestExit) {
            if (!requestExit()) return false;
            try { return mutex.WaitOne(5000); } catch (AbandonedMutexException) { return true; }
        }
        public static int RequestExitAt(string mutexName, string eventName, int timeout) {
            var timer = Stopwatch.StartNew(); bool signalled = false;
            try { using (var mutex = Mutex.OpenExisting(mutexName)) {
                while (timer.ElapsedMilliseconds < timeout) {
                    if (!signalled) { EventWaitHandle signal; if (EventWaitHandle.TryOpenExisting(eventName, out signal)) using (signal) { signal.Set(); signalled = true; } }
                    bool acquired; try { acquired = mutex.WaitOne(Math.Min(200, Math.Max(1, timeout - (int)timer.ElapsedMilliseconds))); } catch (AbandonedMutexException) { acquired = true; }
                    if (acquired) { mutex.ReleaseMutex(); return 0; }
                }
                return 1;
            } } catch (WaitHandleCannotBeOpenedException) { return 0; } catch { return 1; }
        }
    }
    public static class SwitcherShortcuts {
        public static bool MayRepair(string arguments, Version previous, Version current) { return (String.IsNullOrWhiteSpace(arguments) || arguments == "--background") && previous != null && current != null && previous <= current; }
        public static int RepairIn(string directory, string target) {
            if (!Directory.Exists(directory)) return 0;
            Safe.PlainPath(directory); if (!SwitcherRuntime.OwnExecutable(target)) throw new IOException();
            Version current = Version.Parse(FileVersionInfo.GetVersionInfo(target).FileVersion); int count = 0; object shell = null;
            try {
                shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
                foreach (string file in Directory.EnumerateFiles(directory, "*.lnk", SearchOption.TopDirectoryOnly)) {
                    object link = null;
                    try {
                        Safe.PlainPath(file);
                        string raw = ClientShortcut.Read(file, value => null);
                        if (!SwitcherRuntime.OwnExecutable(raw)) continue;
                        link = shell.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { file });
                        Func<string, string> get = name => link.GetType().InvokeMember(name, BindingFlags.GetProperty, null, link, null) as string;
                        string old = get("TargetPath"), args = get("Arguments");
                        if (!String.Equals(old, raw, StringComparison.OrdinalIgnoreCase) || String.Equals(old, target, StringComparison.OrdinalIgnoreCase)) continue;
                        Version version; if (!Version.TryParse(FileVersionInfo.GetVersionInfo(old).FileVersion, out version) || !MayRepair(args, version, current)) continue;
                        Action<string, string> set = (name, value) => link.GetType().InvokeMember(name, BindingFlags.SetProperty, null, link, new object[] { value });
                        set("TargetPath", target); set("WorkingDirectory", Path.GetDirectoryName(target)); set("IconLocation", target + ",0");
                        link.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null); count++;
                    } catch { /* A locked or unrelated shortcut never invalidates installation. */ }
                    finally { if (link != null && Marshal.IsComObject(link)) Marshal.FinalReleaseComObject(link); }
                }
            } finally { if (shell != null && Marshal.IsComObject(shell)) Marshal.FinalReleaseComObject(shell); }
            return count;
        }
        public static void Repair(string target) {
            foreach (string directory in new[] { Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Environment.GetFolderPath(Environment.SpecialFolder.Programs) }) {
                RepairIn(directory, target); EnsureIn(directory, target);
            }
        }
        public static bool EnsureIn(string directory, string target) {
            if (!SwitcherRuntime.OwnExecutable(target)) throw new IOException("Installed program could not be verified.");
            Safe.PlainPath(directory); Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "GPT Switcher.lnk"); Safe.PlainPath(path);
            if (File.Exists(path)) return false;
            object shell = null, link = null;
            try {
                shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
                link = shell.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { path });
                Action<string, string> set = (name, value) => link.GetType().InvokeMember(name, BindingFlags.SetProperty, null, link, new object[] { value });
                set("TargetPath", target); set("WorkingDirectory", Path.GetDirectoryName(target)); set("Arguments", ""); set("IconLocation", target + ",0"); set("Description", "GPT Switcher");
                link.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
                if (!String.Equals(ClientShortcut.Read(path, value => null), target, StringComparison.OrdinalIgnoreCase)) throw new IOException("Installed shortcut could not be verified.");
                return true;
            } finally {
                if (link != null && Marshal.IsComObject(link)) Marshal.FinalReleaseComObject(link);
                if (shell != null && Marshal.IsComObject(shell)) Marshal.FinalReleaseComObject(shell);
            }
        }
        public static int RemoveIn(string directory, string target) {
            OfficialInstall.ValidateLocalPath(target);
            if (!Path.GetFileName(target).Equals("ChatGPTAccountSwitcher.exe", StringComparison.OrdinalIgnoreCase)) throw new IOException();
            Safe.PlainPath(directory); if (!Directory.Exists(directory)) return 0;
            int count = 0; object shell = null;
            try {
                shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
                foreach (string file in Directory.EnumerateFiles(directory, "*.lnk", SearchOption.TopDirectoryOnly)) {
                    object link = null;
                    try {
                        Safe.PlainPath(file); if (!String.Equals(ClientShortcut.Read(file, value => null), target, StringComparison.OrdinalIgnoreCase)) continue;
                        link = shell.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { file });
                        string args = link.GetType().InvokeMember("Arguments", BindingFlags.GetProperty, null, link, null) as string;
                        if (!String.IsNullOrWhiteSpace(args) && args != "--background") continue;
                        Safe.PlainPath(file); File.Delete(file); count++;
                    } catch { }
                    finally { if (link != null && Marshal.IsComObject(link)) Marshal.FinalReleaseComObject(link); }
                }
            } finally { if (shell != null && Marshal.IsComObject(shell)) Marshal.FinalReleaseComObject(shell); }
            return count;
        }
        public static void Remove(string target) {
            RemoveIn(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), target);
            RemoveIn(Environment.GetFolderPath(Environment.SpecialFolder.Programs), target);
        }
    }
}
