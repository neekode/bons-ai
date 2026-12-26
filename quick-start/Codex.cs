using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace BonsAi
{
    // The core workspace has no client dependency. This optional adapter runs an installed
    // native CLI directly. It never interprets PATH shims or commands from the workspace.
    internal static class Codex
    {
        const string Publisher = "OpenAI OpCo, LLC";

        internal static string Find()
        {
            foreach (string dir in Candidates())
            {
                try
                {
                    if (dir.Length < 3 || dir[1] != ':' || dir[2] != '\\' ||
                        new DriveInfo(dir.Substring(0, 3)).DriveType == DriveType.Network) continue;
                    string file = Path.Combine(dir, "codex.exe");
                    if (File.Exists(file) && Verified(file)) return file;
                    if (!File.Exists(Path.Combine(dir, "codex.cmd"))) continue;
                    var package = Path.Combine(dir, "node_modules", "@openai", "codex");
                    foreach (string arch in new[] { "x64", "arm64" })
                    {
                        string target = (arch == "x64" ? "x86_64" : "aarch64") + "-pc-windows-msvc";
                        string vendor = Path.Combine(package, "node_modules", "@openai", "codex-win32-" + arch, "vendor", target);
                        foreach (string sub in new[] { "bin", "codex" })
                        {
                            file = Path.Combine(vendor, sub, "codex.exe");
                            if (File.Exists(file) && Verified(file)) return file;
                        }
                    }
                }
                catch (Exception e)
                {
                    if (!(e is UnauthorizedAccessException || e is IOException || e is ArgumentException ||
                          e is NotSupportedException || e is SecurityException)) throw;
                }
            }
            return null;
        }

        static IEnumerable<string> Candidates()
        {
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "npm");
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "bin");
            foreach (string dir in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
                yield return dir.Trim().Trim('"');
        }

        internal static bool Verified(string path)
        {
            try
            {
                using (var file = OpenSigned(path)) return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
            catch (SecurityException) { return false; }
            catch (System.Security.Cryptography.CryptographicException) { return false; }
        }

        static FileStream OpenSigned(string path)
        {
            if (String.IsNullOrEmpty(path) || !String.Equals(Path.GetFileName(path), "codex.exe", StringComparison.OrdinalIgnoreCase) ||
                path.Length < 3 || path[1] != ':' || path[2] != '\\' || new DriveInfo(path.Substring(0, 3)).DriveType == DriveType.Network)
                throw new SecurityException("Choose a local copy of codex.exe.");
            var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            try
            {
                if (!Authenticode.Valid(path, stream))
                    throw new SecurityException("Windows could not verify this copy of Codex.");
                using (var cert = new X509Certificate2(X509Certificate.CreateFromSignedFile(path)))
                    if (cert.GetNameInfo(X509NameType.SimpleName, false) != Publisher)
                        throw new SecurityException("This program has a different publisher.");
                return stream;
            }
            catch { stream.Dispose(); throw; }
        }

        internal static string Options(bool reduce)
        {
            return reduce ? "-c analytics.enabled=false -c feedback.enabled=false -c otel.exporter=none " +
                "-c otel.trace_exporter=none -c otel.metrics_exporter=none -c otel.log_user_prompt=false " +
                "-c otel.log_agent_responses=false -c otel.log_guardian_assessments=false -c otel.log_sse_deltas=false " : "";
        }

        internal static void Open(string binary, Workspace workspace, bool login, bool reduce)
        {
            if (!workspace.MatchesExisting()) throw new IOException("The workspace changed. Review its files before continuing.");
            using (OpenSigned(binary))
            using (var process = Process.Start(new ProcessStartInfo(binary, Options(reduce) + (login ? "login" : ""))
            {
                WorkingDirectory = login ? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) : workspace.Folder,
                UseShellExecute = false, CreateNoWindow = false
            }))
            {
                if (process == null) throw new IOException("Codex did not start.");
            }
        }

        internal static bool SignIn(string binary, SecureString key, bool reduce)
        {
            using (OpenSigned(binary))
            using (var process = new Process())
            {
                process.StartInfo = new ProcessStartInfo(binary, Options(reduce) + "login --with-api-key")
                {
                    UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true,
                    RedirectStandardOutput = true, RedirectStandardError = true,
                    WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
                };
                if (!process.Start()) return false;
                var output = process.StandardOutput.BaseStream.CopyToAsync(Stream.Null);
                var errors = process.StandardError.BaseStream.CopyToAsync(Stream.Null);
                try
                {
                    using (var input = process.StandardInput) WriteKey(input.BaseStream, key);
                    if (!process.WaitForExit(60000)) return false;
                    return Task.WaitAll(new[] { output, errors }, 3000) && process.ExitCode == 0;
                }
                finally
                {
                    if (!process.HasExited) process.Kill();
                }
            }
        }

        internal static void WriteKey(Stream target, SecureString key)
        {
            if (key == null || key.Length == 0) throw new ArgumentException("Enter your OpenAI API key.");
            var data = new byte[key.Length + 1];
            var ptr = Marshal.SecureStringToGlobalAllocUnicode(key);
            try
            {
                for (int i = 0; i < key.Length; i++)
                {
                    var c = Marshal.ReadInt16(ptr, 2 * i);
                    if (c < 33 || c > 126) throw new ArgumentException("Enter a single key without spaces or line breaks.");
                    data[i] = (byte)c;
                }
                data[data.Length - 1] = 10;
                target.Write(data, 0, data.Length);
                target.Flush();
            }
            finally
            {
                Array.Clear(data, 0, data.Length);
                Marshal.ZeroFreeGlobalAllocUnicode(ptr);
            }
        }
    }

    // Use the Windows trust provider with cached trust information only.
    internal static class Authenticode
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct FileInfo
        {
            internal uint Size;
            [MarshalAs(UnmanagedType.LPWStr)] internal string Path;
            internal IntPtr Handle, KnownSubject;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct TrustData
        {
            internal uint Size;
            internal IntPtr PolicyData, ClientData;
            internal uint Ui, Revocation, Choice;
            internal IntPtr Info;
            internal uint StateAction;
            internal IntPtr State, Url;
            internal uint Flags, Context;
            internal IntPtr SignatureSettings;
        }

        [DllImport("wintrust.dll", ExactSpelling = true)]
        static extern int WinVerifyTrust(IntPtr hwnd, ref Guid action, ref TrustData data);

        internal static bool Valid(string path, FileStream stream)
        {
            var policy = new Guid("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");
            var info = new FileInfo { Size = (uint)Marshal.SizeOf(typeof(FileInfo)),
                Path = path, Handle = stream.SafeFileHandle.DangerousGetHandle() };
            var ptr = Marshal.AllocHGlobal((int)info.Size);
            try
            {
                Marshal.StructureToPtr(info, ptr, false);
                // WTD_UI_NONE, WTD_CHOICE_FILE, WTD_CACHE_ONLY_URL_RETRIEVAL
                var data = new TrustData { Size = (uint)Marshal.SizeOf(typeof(TrustData)),
                    Ui = 2, Choice = 1, Info = ptr, Flags = 0x1000 };
                return WinVerifyTrust(new IntPtr(-1), ref policy, ref data) == 0;
            }
            finally
            {
                Marshal.DestroyStructure(ptr, typeof(FileInfo));
                Marshal.FreeHGlobal(ptr);
                GC.KeepAlive(stream);
            }
        }
    }
}
