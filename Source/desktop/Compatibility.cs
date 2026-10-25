using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace DesktopAccounts {
    public sealed class HistoryCompatibilityException : IOException { }
    public static class ClientCompatibility {
        // Only a new empty directory is probed. Existing profiles and messages are untouched.
        public static void StorageProbe(string root) {
            Safe.PlainPath(root); string folder = Path.Combine(root, ".compatibility-" + Guid.NewGuid().ToString("N"));
            string target = Path.Combine(folder, "target"), link = Path.Combine(folder, "link");
            Directory.CreateDirectory(target);
            try { HistoryJunction.Create(link, target); if (!HistoryJunction.Matches(link, target)) throw new IOException(); }
            catch (Exception error) { throw new HistoryCompatibilityException { Source = error.GetType().Name }; }
            finally {
                if (HistoryJunction.Matches(link, target)) HistoryJunction.Remove(link, target);
                if (Directory.Exists(link)) throw new HistoryCompatibilityException();
                if (Directory.Exists(target)) Directory.Delete(target, false);
                if (Directory.Exists(folder)) Directory.Delete(folder, false);
            }
        }
        public static void Check(OfficialInstall official, string root) {
            try {
            StorageProbe(root);
            using (var held = official.HoldVerifiedFiles()) {
                var start = new ProcessStartInfo { FileName = official.Cli, Arguments = "--version", UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
                Safe.CleanEnvironment(start, null);
                using (var helper = official.StartVerified(start)) {
                    var output = helper.StandardOutput.ReadToEndAsync(); var errors = helper.StandardError.ReadToEndAsync();
                    if (!helper.WaitForExit(8000)) { helper.Kill(); helper.WaitForExit(1000); throw new HistoryCompatibilityException(); }
                    if (helper.ExitCode != 0 || !output.Wait(1000) || String.IsNullOrWhiteSpace(output.Result) || output.Result.Length > 4096) throw new HistoryCompatibilityException();
                }
            }
            } catch (HistoryCompatibilityException) { throw; } catch { throw new HistoryCompatibilityException(); }
        }
    }
}
