using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;

namespace DesktopAccounts {
    public sealed class InstallerIdentity {
        public string Product, Package, Version, Name, Publisher;
        public bool Complete;
    }
    public static class InstallerSources {
        [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiOpenDatabase(string path, IntPtr persist, out uint database);
        [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiDatabaseOpenView(uint database, string sql, out uint view);
        [DllImport("msi.dll")] static extern uint MsiViewExecute(uint view, uint record);
        [DllImport("msi.dll")] static extern uint MsiViewFetch(uint view, out uint record);
        [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiRecordGetString(uint record, uint field, StringBuilder text, ref uint count);
        [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiGetSummaryInformation(uint database, string path, uint count, out uint summary);
        [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiSummaryInfoGetProperty(uint summary, uint property, out uint kind, out int number, IntPtr time, StringBuilder text, ref uint count);
        [DllImport("msi.dll")] static extern uint MsiCloseHandle(uint value);
        [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern int MsiQueryProductState(string product);
        [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiSourceListAddSourceEx(string product, string sid, uint context, uint options, string source, uint index);
        [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiSourceListGetInfo(string product, string sid, uint context, uint options, string property, StringBuilder value, ref uint size);
        public static string Root { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GPTSwitcher", "InstallerSources"); } }
        static void Check(uint code) { if (code != 0) throw new IOException("Installer source operation failed (" + code + ")."); }
        public static string Id(string value) { Guid guid; if (!Guid.TryParseExact(value, "B", out guid)) throw new ArgumentException(); return guid.ToString("B").ToUpperInvariant(); }
        static string Property(uint database, string key) {
            uint view, record; Check(MsiDatabaseOpenView(database, "SELECT `Value` FROM `Property` WHERE `Property`='" + key + "'", out view));
            try { Check(MsiViewExecute(view, 0)); Check(MsiViewFetch(view, out record)); try { uint length = 256; var value = new StringBuilder(257); Check(MsiRecordGetString(record, 1, value, ref length)); return value.ToString(); } finally { MsiCloseHandle(record); } } finally { MsiCloseHandle(view); }
        }
        public static InstallerIdentity Read(string source) {
            source = Path.GetFullPath(source); Safe.PlainPath(source); if (!String.Equals(Path.GetExtension(source), ".msi", StringComparison.OrdinalIgnoreCase) || new FileInfo(source).Length > 67108864) throw new IOException();
            uint database; Check(MsiOpenDatabase(source, IntPtr.Zero, out database));
            try {
                var result = new InstallerIdentity { Product = Id(Property(database, "ProductCode")), Version = Property(database, "ProductVersion"), Name = Property(database, "ProductName"), Publisher = Property(database, "Manufacturer") };
                uint summary; Check(MsiGetSummaryInformation(database, null, 0, out summary));
                try { uint kind, length = 256; int number; var text = new StringBuilder(257); Check(MsiSummaryInfoGetProperty(summary, 9, out kind, out number, IntPtr.Zero, text, ref length)); result.Package = Id(text.ToString()); } finally { MsiCloseHandle(summary); }
                uint view, record; Check(MsiDatabaseOpenView(database, "SELECT `Name` FROM `_Streams` WHERE `Name`='payload.cab'", out view));
                try { Check(MsiViewExecute(view, 0)); result.Complete = MsiViewFetch(view, out record) == 0; if (result.Complete) MsiCloseHandle(record); } finally { MsiCloseHandle(view); }
                return result;
            } finally { MsiCloseHandle(database); }
        }
        public static string DirectoryFor(string root, string product, string package) { Safe.PlainPath(root); return Path.Combine(Path.GetFullPath(root), Id(product), Id(package)); }
        static void PrepareRoot(string root) {
            Safe.PlainPath(root);
            if (!Directory.Exists(root)) {
                Directory.CreateDirectory(root); var acl = new DirectorySecurity(); acl.SetAccessRuleProtection(true, false);
                foreach (var sid in new[] { WindowsIdentity.GetCurrent().User, new SecurityIdentifier("S-1-5-18") }) acl.AddAccessRule(new FileSystemAccessRule(sid, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
                Directory.SetAccessControl(root, acl);
            }
            string own = WindowsIdentity.GetCurrent().User.Value; var current = Directory.GetAccessControl(root);
            if (!current.AreAccessRulesProtected || current.GetAccessRules(true, true, typeof(SecurityIdentifier)).Cast<FileSystemAccessRule>().Any(rule => rule.IdentityReference.Value != own && rule.IdentityReference.Value != "S-1-5-18")) throw new IOException("Installer source directory permissions are not private.");
        }
        static bool Matches(InstallerIdentity value, string product, string package) { return value.Product == Id(product) && value.Package == Id(package) && value.Publisher == "git-buster" && (value.Name == "GPT Switcher" || value.Name == "GPT Switcher validation fixture"); }
        public static string Capture(string source, string product, string package) { return CaptureAt(Root, source, product, package); }
        public static string CaptureAt(string root, string source, string product, string package) {
            root = Path.GetFullPath(root); var identity = Read(source); if (!Matches(identity, product, package)) throw new InvalidDataException("The source is not the matching installer package.");
            string folder = DirectoryFor(root, product, package);
            if (!identity.Complete) {
                if (Directory.Exists(folder)) foreach (string file in Directory.EnumerateFiles(folder, "*.msi")) { var cached = Read(file); if (cached.Complete && Matches(cached, product, package)) return file; }
                throw new IOException("A complete original installer is required.");
            }
            PrepareRoot(root); Safe.PlainPath(folder); Directory.CreateDirectory(folder);
            string destination = Path.Combine(folder, Path.GetFileName(source)); Safe.PlainPath(destination);
            if (String.Equals(Path.GetFullPath(source), destination, StringComparison.OrdinalIgnoreCase)) return destination;
            string temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try { File.Copy(source, temporary, false); var copied = ReadTemporary(temporary); if (!Matches(copied, product, package) || !copied.Complete) throw new IOException(); if (File.Exists(destination)) File.Replace(temporary, destination, null); else File.Move(temporary, destination); }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
            return destination;
        }
        static InstallerIdentity ReadTemporary(string path) {
            // Open the exact copied MSI through a temporary .msi name; no file is executed.
            string readable = path + ".msi";
            try { File.Move(path, readable); return Read(readable); }
            finally { if (File.Exists(readable)) File.Move(readable, path); }
        }
        public static void Register(string product, string package) { RegisterAt(Root, product, package); }
        public static void RegisterAt(string root, string product, string package) {
            product = Id(product); package = Id(package);
            string folder = DirectoryFor(root, product, package); Safe.PlainPath(folder);
            string sid = WindowsIdentity.GetCurrent().User.Value;
            uint count = 32768; var name = new StringBuilder((int)count);
            Check(MsiSourceListGetInfo(product, sid, 2, 0, "PackageName", name, ref count));
            string filename = name.ToString();
            if (filename.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || Path.GetFileName(filename) != filename || !String.Equals(Path.GetExtension(filename), ".msi", StringComparison.OrdinalIgnoreCase)) throw new IOException("Invalid registered installer filename.");
            string selected = Directory.EnumerateFiles(folder, "*.msi").FirstOrDefault(file => { var item = Read(file); return item.Complete && Matches(item, product, package); });
            if (selected == null) throw new IOException("Matching retained installer is missing.");
            string expected = Path.Combine(folder, filename); Safe.PlainPath(expected);
            if (!String.Equals(selected, expected, StringComparison.OrdinalIgnoreCase)) {
                if (File.Exists(expected)) { var existing = Read(expected); if (!existing.Complete || !Matches(existing, product, package)) throw new IOException("Conflicting retained installer."); }
                else File.Copy(selected, expected, false);
            }
            Check(MsiSourceListAddSourceEx(product, sid, 2, 1, folder.TrimEnd('\\') + "\\", 1));
        }
        public static void Remove(string product) {
            RemoveAt(Root, product);
            if (!Directory.Exists(Root)) return;
            foreach (string folder in Directory.EnumerateDirectories(Root).ToArray()) {
                string previous = Id(Path.GetFileName(folder));
                if (MsiQueryProductState(previous) == -1) RemoveAt(Root, previous);
            }
        }
        public static void RemoveAt(string root, string product) {
            root = Path.GetFullPath(root); Safe.PlainPath(root); string folder = Path.Combine(root, Id(product)); Safe.PlainPath(folder);
            if (!Directory.Exists(folder)) return;
            foreach (string package in Directory.EnumerateDirectories(folder)) {
                Id(Path.GetFileName(package)); Safe.PlainPath(package);
                if (Directory.EnumerateDirectories(package).Any()) throw new IOException();
                foreach (string file in Directory.EnumerateFiles(package)) { Safe.PlainPath(file); if (!String.Equals(Path.GetExtension(file), ".msi", StringComparison.OrdinalIgnoreCase) || !Matches(Read(file), product, Path.GetFileName(package))) throw new IOException(); }
            }
            if (Directory.EnumerateFiles(folder).Any()) throw new IOException();
            foreach (string package in Directory.EnumerateDirectories(folder)) { foreach (string file in Directory.EnumerateFiles(package)) File.Delete(file); Directory.Delete(package); }
            Directory.Delete(folder);
            if (!Directory.EnumerateFileSystemEntries(root).Any()) Directory.Delete(root);
        }
    }
}
