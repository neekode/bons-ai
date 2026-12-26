using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BonsAi
{
    internal static class Tests
    {
        static bool preview;
        static void Check(bool result, string description)
        {
            if (!result) throw new InvalidOperationException(description);
            Console.WriteLine("PASS  " + description);
        }

        static void Reject(Action action, string description)
        {
            try { action(); }
            catch (ArgumentException) { Check(true, description); return; }
            catch (IOException) { Check(true, description); return; }
            throw new InvalidOperationException(description);
        }

        static void Click(QuickStart gui, string id)
        {
            var button = gui.Ui<Button>(id);
            if (!button.IsEnabled) throw new InvalidOperationException("Button disabled: " + id);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }

        static void Render(QuickStart gui, string name, int width, int height)
        {
            FrameworkElement content = (FrameworkElement)gui.Window.Content;
            content.Measure(new Size(width, height));
            content.Arrange(new Rect(0, 0, width, height));
            content.UpdateLayout();
            if (!preview) return;
            var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(content);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name + ".png");
            using (var stream = File.Create(file)) encoder.Save(stream);
        }

        static void SharedCases(string root)
        {
            using (var reader = new StreamReader(Workspace.Resource("cases.json"), Encoding.UTF8))
            {
                var cases = new JavaScriptSerializer().Deserialize<Dictionary<string, string>[]>(reader.ReadToEnd());
                for (int i = 0; i < cases.Length; i++)
                {
                    var item = cases[i];
                    string parent = Directory.CreateDirectory(Path.Combine(root, "case-" + i)).FullName;
                    var project = new Workspace(parent, item["name"], item["description"], "", "");
                    project.Create();
                    var loaded = Workspace.Reopen(Path.Combine(project.Folder, "workspace.json"));
                    string notes = File.ReadAllText(Path.Combine(project.Folder, project.ProjectPath, "README.md"));
                    Check(loaded.Id == item["id"] && loaded.Name == item["name"] && notes.Contains(item["description"]),
                        "shared setup and return case " + (i + 1));
                }
            }
        }

        static void WorkspaceTests(string root)
        {
            var alpha = new Workspace(root, "Café Club & Co.", "For volunteers.", "Try one loan.", "No real names.");
            Check(alpha.Id == "cafe-club-co" && alpha.Folder == Path.Combine(root, "cafe-club-co"), "portable names and exact destination");
            Check(Workspace.Slug("CON") == "project-con" && Workspace.Slug("../outside") == "outside", "reserved names and path syntax stay inside the parent");
            var japanese = new Workspace(root, "種の図書館", "貸し出し", "試す", "");
            japanese.Create();
            Check(japanese.MatchesExisting(), "non-Latin names keep their display value and can reopen");
            string words = String.Join("\t", Enumerable.Repeat("seed", 100));
            Check(Workspace.Words(words) == 100 && new Workspace(root, "A", words, "", "").Description.Length > 0, "exactly 100 words accepted");
            Reject(() => new Workspace(root, "A", words + "\nextra", "", ""), "101 words rejected");
            Reject(() => new Workspace(root, "  ", "", "", ""), "blank name rejected");
            Reject(() => new Workspace("relative", "A", "", "", ""), "relative destination rejected");
            Reject(() => new Workspace(@"\\server\private", "A", "", "", ""), "remote destination rejected");
            Reject(() => new Workspace(root, "A", "sk-" + new string('x', 24), "", ""), "key-like text rejected in project details");
            Reject(() => new Workspace(Path.Combine(root, new string('a', 200)), "A", "", "", ""), "too little room for staged files");
            Reject(() => new Workspace(Path.Combine(root, "missing"), "test", "", "", "").Create(), "missing parents are left alone");
            Check(!Directory.Exists(Path.Combine(root, "missing")), "no guessed directories");
            var git = Directory.CreateDirectory(Path.Combine(root, "repo", ".git", "objects"));
            Reject(() => new Workspace(git.FullName, "sample", "", "", "").Create(), "Git internal directories cannot host projects");
            var broken = new Workspace(root, "Broken", "invalid character \ud800 in note", "", "");
            Reject(broken.Create, "failed final write stops setup");
            Check(!Directory.Exists(broken.Folder) && !Directory.EnumerateDirectories(root, ".bons-ai-*").Any(),
                "interrupted setup leaves no visible folder or partial files");
            var foreign = new Workspace(root, "Unrelated", "", "", "");
            Directory.CreateDirectory(foreign.Folder);
            var keeper = Path.Combine(foreign.Folder, "keep.txt");
            File.WriteAllText(keeper, "only copy");
            Reject(foreign.Create, "nonempty destination refused");
            Check(!foreign.MatchesExisting() && File.ReadAllText(keeper) == "only copy", "unrelated files intact");
            var occupiedFile = Path.Combine(root, "report");
            File.WriteAllText(occupiedFile, "existing");
            Reject(() => new Workspace(root, "Report", "", "", "").Create(), "existing file refused");
            alpha.Create();
            var readme = Path.Combine(alpha.Folder, alpha.ProjectPath, "README.md");
            var note = File.ReadAllText(readme);
            Check(note.Contains("Café Club & Co.") && note.Contains(alpha.First) && note.Contains(alpha.Limits), "user answers become the handoff");
            Check(alpha.MatchesExisting(), "same project resolves without agent history");
            var boundary = Path.Combine(alpha.Folder, "projects", ".git");
            File.WriteAllText(boundary, "gitdir: elsewhere");
            Check(!alpha.MatchesExisting(), "nested checkout prevents an automatic return");
            File.Delete(boundary);
            string map = Path.Combine(alpha.Folder, "workspace.json");
            var original = File.ReadAllText(map);
            File.WriteAllText(map, original.Replace("\"roots\": [", "\"roots\": [{\"id\":\"other\",\"path\":\".\"},"));
            Check(!alpha.MatchesExisting(), "two aliases for the current root require review");
            File.WriteAllText(map, original);
            File.WriteAllText(readme, "updated by owner");
            Reject(alpha.Create, "repeat create cannot overwrite the project");
            Check(File.ReadAllText(readme) == "updated by owner", "owner edits survive");
            File.WriteAllText(Path.Combine(alpha.Folder, "workspace.json"), "{}");
            Check(!alpha.MatchesExisting(), "incomplete map cannot masquerade as a matching workspace");
            Check(!Directory.EnumerateDirectories(root, ".bons-ai-*").Any(), "no staging directories left");
        }

        static void ReopenTests(string root)
        {
            var source = new Workspace(root, "Seed library", "A loan register.", "Check a return.", "Fictional names.");
            source.Create();
            string moved = Path.Combine(root, "My moved copy");
            Directory.Move(source.Folder, moved);
            string map = Path.Combine(moved, "workspace.json");
            string notes = Path.Combine(moved, "projects", "seeds", "README.md");
            Directory.Move(Path.Combine(moved, source.ProjectPath), Path.GetDirectoryName(notes));
            string guide = File.ReadAllText(Path.Combine(moved, "docs", "workspace.md"));
            string example = guide.Split(new[] { "```json" }, StringSplitOptions.None)[1]
                .Split(new[] { "```" }, StringSplitOptions.None)[0].Trim();
            File.WriteAllText(map, example);
            File.WriteAllText(notes, "Two packets left. Check a return.");
            var reopened = Workspace.Reopen(map);
            Check(reopened.MatchesExisting() && reopened.Id == "seeds" && reopened.Name == "Seed library" &&
                reopened.Prompt.Contains("garden-club") && reopened.Folder == moved, "moved guide example keeps distinct workspace and project IDs");
            Check(File.ReadAllText(map) == example && File.ReadAllText(notes) == "Two packets left. Check a return.",
                "return visit leaves the map and updated notes intact");
            var scratchNote = Path.Combine(Path.GetDirectoryName(notes), "temporary.md");
            var wrongCase = Path.Combine(Path.GetDirectoryName(notes), "readme.md");
            File.Move(notes, scratchNote);
            File.Move(scratchNote, wrongCase);
            Reject(() => Workspace.Reopen(map), "a filename case mismatch cannot pass on Windows");
            File.Move(wrongCase, scratchNote);
            File.Move(scratchNote, notes);
            var invalid = Encoding.UTF8.GetBytes(example);
            invalid[example.IndexOf("Garden Club", StringComparison.Ordinal)] = 0xff;
            File.WriteAllBytes(map, invalid);
            Reject(() => Workspace.Reopen(map), "malformed UTF-8 cannot silently change a project name");
            Check(example.Contains("\"formatVersion\": 1,"), "the guide shows the current map version");
            var legacy = example.Replace("\"formatVersion\": 1,", "");
            File.WriteAllText(map, legacy);
            Check(Workspace.Reopen(map).Id == "seeds" && File.ReadAllText(map) == legacy,
                "unversioned maps still open without migration");
            foreach (string value in new[] { "2", "\"1\"", "true", "null" })
            {
                var unsupported = example.Replace("\"formatVersion\": 1,", "\"formatVersion\": " + value + ",");
                File.WriteAllText(map, unsupported);
                Reject(() => Workspace.Reopen(map), "unsupported map version rejected: " + value);
                Check(File.ReadAllText(map) == unsupported, "unsupported map left intact");
            }
            Reject(() => Workspace.Reopen(Path.Combine(moved, "workspace.example.json")), "practice map cannot replace a real workspace");
            File.WriteAllText(map, example.Replace("projects/seeds", "../seeds"));
            Reject(() => Workspace.Reopen(map), "unexpected project path refused");
            Reject(() => QuickStart.TerminalInfo(reopened), "changed route invalidates the terminal handoff");
            File.WriteAllText(map, example.Replace("garden-club", "sk-" + new string('a', 24)));
            Reject(() => Workspace.Reopen(map), "a key-like workspace ID cannot reach a copied prompt");
            File.WriteAllText(map, example.Replace("\"places\": [", "\"places\": [{\"id\":\"extra\",\"kind\":\"node\"},"));
            Reject(() => Workspace.Reopen(map), "multiple projects require an explicit decision");
        }

        static void CredentialTests(string root)
        {
            var fake = Path.Combine(root, "codex.exe");
            File.WriteAllText(fake, "Not an application");
            Check(!Codex.Verified(fake), "unverified executable rejected");
            using (var key = new SecureString())
            using (var buffer = new MemoryStream())
            {
                foreach (var c in "synthetic-test-value") key.AppendChar(c);
                Codex.WriteKey(buffer, key);
                Check(Encoding.ASCII.GetString(buffer.ToArray()) == "synthetic-test-value\n", "key transport is exactly one line on stdin");
                key.AppendChar('\n');
                Reject(() => Codex.WriteKey(buffer, key), "multiline credentials rejected");
            }
            Check(!Codex.Options(false).Any() && Codex.Options(true).Contains("analytics.enabled=false") &&
                Codex.Options(true).Contains("metrics_exporter=none"), "diagnostics switches apply per launch only");
            var codex = Codex.Find();
            Console.WriteLine(codex == null ? "INFO  No signed CLI detected. Offline setup still works." : "INFO  Detected an OpenAI-signed Codex CLI. It was not started.");
        }

        static void WindowTests(string root)
        {
            var gui = new QuickStart();
            gui.Confirm = message => false;
            var project = gui.Ui<TextBox>("Project");
            var parent = gui.Ui<TextBox>("ParentFolder");
            var description = gui.Ui<TextBox>("Description");
            parent.Text = @"C:\Projects";
            Render(gui, "quick-start", 976, 676);
            Click(gui, "Create");
            Check(gui.Current == null && gui.Ui<TextBlock>("Status").Visibility == Visibility.Visible, "empty form shows an error");
            project.Text = "Garden Club";
            description.Text = String.Join(" ", Enumerable.Repeat("seed", 101));
            Check(!gui.Ui<Button>("Create").IsEnabled, "the form blocks over-limit descriptions");
            description.Text = "Help our volunteers track the seed packets we lend and get back. Start with a few fictional loans.";
            Render(gui, "project", 976, 676);
            Render(gui, "narrow", 414, 550);
            Check(gui.Ui<Border>("Art").Visibility == Visibility.Collapsed && gui.Ui<Grid>("Body").ActualWidth >= 340 &&
                gui.Ui<ScrollViewer>("Scroll").ScrollableWidth == 0, "narrow window gives the form the full width");
            Check(gui.Ui<ScrollViewer>("Scroll").ScrollableHeight == 0, "primary action fits a small window");
            Click(gui, "More");
            gui.Ui<TextBox>("First").Text = "Lend one of three packets and check that two remain.";
            gui.Ui<TextBox>("Limits").Text = "Keep volunteer records out of the files.";
            Render(gui, "details", 820, 625);
            Check(gui.Ui<Border>("Art").Visibility == Visibility.Visible && gui.Ui<ScrollViewer>("Scroll").ScrollableHeight > 0,
                "full artwork returns and extra fields can scroll");
            var parentRepo = Path.Combine(root, "A checkout");
            Directory.CreateDirectory(Path.Combine(parentRepo, ".git"));
            parent.Text = parentRepo;
            Click(gui, "Create");
            Check(gui.Current == null && !Directory.Exists(Path.Combine(parentRepo, "garden-club")), "declining a Git warning leaves the checkout intact");
            parent.Text = root;
            Click(gui, "Create");
            if (gui.Current == null) throw new InvalidOperationException(gui.Ui<TextBlock>("Status").Text);
            var made = gui.Current;
            Check(made.MatchesExisting() && made.Id == "garden-club", "form creates a valid project");
            Check(File.ReadAllText(Path.Combine(made.Folder, "workspace.json")).Contains("\"formatVersion\": 1"),
                "new workspaces declare map version 1");
            var shell = QuickStart.TerminalInfo(made);
            Check(shell.WorkingDirectory == made.Folder && !shell.UseShellExecute && File.Exists(shell.FileName) &&
                shell.Arguments == "-NoLogo -NoProfile -NoExit", "terminal starts in the project without interpreting user text");
            var files = Directory.GetFiles(made.Folder, "*", SearchOption.AllDirectories);
            int embedded = Assembly.GetExecutingAssembly().GetManifestResourceNames().Count(n => n.StartsWith("starter/"));
            Check(files.Length == embedded + 3 && files.All(f => !f.EndsWith(".exe")), "only the starter and three project files are written");
            Check(files.All(f => !File.ReadAllText(f).Contains(root)), "no machine-local path in the template");
            gui.Ui<TextBlock>("CreatedPath").Text = @"C:\Projects\garden-club";
            Render(gui, "ready", 976, 676);
            Click(gui, "Connect");
            if (gui.Ui<Button>("ToggleKey").IsEnabled)
            {
                Click(gui, "ToggleKey");
                gui.Ui<TextBlock>("CliPath").Text = @"C:\Programs\Codex\codex.exe";
                Render(gui, "key", 976, 676);
                gui.Ui<PasswordBox>("ApiKey").Password = "fictional";
                Click(gui, "SubmitKey");
                using (var contents = gui.Ui<PasswordBox>("ApiKey").SecurePassword)
                    Check(contents.Length == 0, "cancelling clears the pending key");
            }
            gui.SetBinary(null);
            Check(!gui.Ui<Button>("Launch").IsEnabled && !gui.Ui<Button>("Login").IsEnabled &&
                !gui.Ui<Button>("ToggleKey").IsEnabled, "missing CLI disables only the optional integration");
            Render(gui, "connect", 976, 676);
            Click(gui, "Back");
            Click(gui, "New");
            project.Text = "Garden Club";
            Click(gui, "Create");
            Check(gui.Current == null, "user can cancel a return to an existing workspace");
            gui.Confirm = message => true;
            Click(gui, "Create");
            Check(gui.Current != null && gui.Ui<TextBlock>("ReadyLabel").Text == "EXISTING WORKSPACE", "reopen keeps the original notes");
            gui.Window.Close();
            string moved = Path.Combine(root, "Garden after restart");
            Directory.Move(made.Folder, moved);
            var restart = new QuickStart();
            restart.Reopen(Path.Combine(moved, "workspace.json"));
            Check(restart.Current != null && restart.Current.Id == made.Id && restart.Current.Folder == moved &&
                restart.Ui<TextBox>("Prompt").Text == made.Prompt, "new window can reopen a moved project without the old path");
            restart.Window.Close();
        }

        [STAThread]
        public static int Main(string[] args)
        {
            preview = args.Contains("--preview");
            var parent = new DirectoryInfo(Path.GetTempPath());
            var temp = Directory.CreateDirectory(Path.Combine(parent.FullName, "bons-ai-test-" + Guid.NewGuid().ToString("N")));
            try
            {
                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                SharedCases(temp.FullName);
                WorkspaceTests(temp.FullName);
                ReopenTests(temp.FullName);
                CredentialTests(temp.FullName);
                WindowTests(temp.FullName);
                app.Shutdown();
                return 0;
            }
            catch (Exception error) { Console.Error.WriteLine(error); return 1; }
            finally
            {
                if (temp.Parent.FullName.TrimEnd('\\') == parent.FullName.TrimEnd('\\') &&
                    temp.Name.StartsWith("bons-ai-test-") && (temp.Attributes & FileAttributes.ReparsePoint) == 0)
                    temp.Delete(true);
            }
        }
    }
}
