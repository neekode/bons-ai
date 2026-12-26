using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

[assembly: AssemblyTitle("bons-ai Quick Start")]
[assembly: AssemblyProduct("bons-ai")]
[assembly: AssemblyDescription("Create a local workspace for people and AI agents")]
[assembly: AssemblyVersion("0.1.0.0")]

namespace BonsAi
{
    internal sealed class QuickStart
    {
        internal readonly Window Window;
        internal Workspace Current { get; private set; }
        internal Func<string, bool> Confirm;
        string binary;
        bool signingIn;

        [STAThread]
        public static void Main()
        {
            try
            {
                var app = new Application();
                var ui = new QuickStart();
                app.Run(ui.Window);
            }
            catch (Exception)
            {
                MessageBox.Show("Quick Start could not open. Check that Windows includes .NET Framework 4.8. " +
                    "You can also start from the files in the bons-ai repository.",
                    "bons-ai", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        static object Load(string name)
        {
            using (var data = Workspace.Resource(name)) return XamlReader.Load(data);
        }

        internal T Ui<T>(string id) where T : FrameworkElement
        {
            return (T)Window.FindName(id);
        }
        TextBox Box(string id) { return Ui<TextBox>(id); }
        TextBlock Label(string id) { return Ui<TextBlock>(id); }
        Button Button(string id) { return Ui<Button>(id); }
        PasswordBox Key { get { return Ui<PasswordBox>("ApiKey"); } }
        bool Reduce { get { return Ui<CheckBox>("Reduce").IsChecked == true; } }

        internal QuickStart()
        {
            Window = (Window)Load("Window.xaml");
            var work = SystemParameters.WorkArea;
            Window.Height = Math.Min(Window.Height, work.Height);
            Window.Width = Math.Min(Window.Width, work.Width);
            ((Grid)Window.Content).SizeChanged += (o, e) => Resize(e.NewSize);
            Ui<ContentControl>("Symbol").Content = Load("Icon.xaml");
            Ui<ContentControl>("Landscape").Content = Load("Scene.xaml");
            Confirm = text => MessageBox.Show(Window, text, "bons-ai", MessageBoxButton.YesNo,
                MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var projects = Path.Combine(home, "Projects");
            Box("ParentFolder").Text = Directory.Exists(projects) ? projects : home;
            foreach (var name in new[] { "Project", "Description", "ParentFolder", "First", "Limits" })
                Box(name).TextChanged += (o, e) => Preview();

            Button("Browse").Click += (o, e) => Browse();
            Button("Reopen").Click += (o, e) =>
            {
                var chooser = new Microsoft.Win32.OpenFileDialog { Title = "Open your workspace map",
                    Filter = "Workspace map (workspace.json)|workspace.json", FileName = "workspace.json",
                    CheckFileExists = true, DereferenceLinks = false, RestoreDirectory = true };
                if (chooser.ShowDialog(Window) == true) Reopen(chooser.FileName);
            };
            Button("More").Click += (o, e) => Details();
            Button("Create").Click += (o, e) => Create();
            Button("OpenFolder").Click += (o, e) => OpenFile("");
            Button("OpenReadme").Click += (o, e) => OpenFile(Current.ProjectPath + "/README.md");
            Button("Guide").Click += (o, e) => OpenFile("docs/tools.md");
            Button("Copy").Click += (o, e) => Copy();
            Button("Terminal").Click += (o, e) => OpenTerminal();
            Button("Finish").Click += (o, e) => Window.Close();
            Button("New").Click += (o, e) => Reset();
            Button("Connect").Click += (o, e) => Connection();
            Button("Back").Click += (o, e) => Page("Ready");
            Button("Help").Click += (o, e) => OpenFile("docs/tools.md");
            Button("FindCodex").Click += (o, e) => FindCodex();
            Button("Launch").Click += (o, e) => Launch(false);
            Button("Login").Click += (o, e) => Launch(true);
            Button("ToggleKey").Click += (o, e) => ToggleKey();
            Button("SubmitKey").Click += (o, e) => SubmitKey();
            Key.PasswordChanged += (o, e) =>
            {
                using (var value = Key.SecurePassword)
                    Button("SubmitKey").IsEnabled = !signingIn && binary != null && value.Length > 0;
            };
            Window.Closing += (o, e) =>
            {
                if (signingIn) { e.Cancel = true; Status("Wait for Codex to finish sign-in."); }
                else Key.Clear();
            };
            Window.Loaded += (o, e) => Box("Project").Focus();
            Preview();
        }

        void Resize(Size size)
        {
            bool narrow = size.Width < 750;
            Ui<Border>("Art").Visibility = narrow ? Visibility.Collapsed : Visibility.Visible;
            ((Grid)Window.Content).ColumnDefinitions[0].Width = new GridLength(narrow ? 0 : 36, GridUnitType.Star);
            double x = size.Width < 540 ? 21 : 42;
            double y = size.Height < 625 ? 12 : 34;
            Ui<Grid>("Body").Margin = new Thickness(x, y, x, y);
            Label("Caption").Text = narrow ? "BONS-AI    /    LOCAL SETUP" : "QUICK START";
            Label("Intro").Visibility = size.Height < 580 ? Visibility.Collapsed : Visibility.Visible;
        }

        void Status(string text, bool error = true)
        {
            var status = Label("Status");
            status.Visibility = String.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
            status.Text = text;
            status.Foreground = error ? Brushes.LightSalmon : (Brush)Window.FindResource("Mint");
            if (!String.IsNullOrEmpty(text)) status.BringIntoView();
        }

        void Page(string id)
        {
            Key.Clear();
            Ui<StackPanel>("KeySection").Visibility = Visibility.Collapsed;
            Button("ToggleKey").Content = "＋  Use an OpenAI API key";
            foreach (var name in new[] { "Setup", "Ready", "Agent" })
                Ui<StackPanel>(name).Visibility = name == id ? Visibility.Visible : Visibility.Collapsed;
            Status("");
            Ui<ScrollViewer>("Scroll").ScrollToTop();
            if (id == "Ready") Button("OpenFolder").Focus();
            if (id == "Agent") Button("Back").Focus();
        }

        Workspace Input()
        {
            return new Workspace(Box("ParentFolder").Text, Box("Project").Text, Box("Description").Text,
                Box("First").Text, Box("Limits").Text);
        }

        void Preview()
        {
            Status("");
            Label("ProjectHint").Visibility = Box("Project").Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
            Label("DescriptionHint").Visibility = Box("Description").Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
            int count = Workspace.Words(Box("Description").Text);
            var counter = Label("WordCount");
            counter.Text = count + " / 100 words";
            counter.Foreground = count > 100 ? Brushes.LightSalmon : (Brush)Window.FindResource("Soft");
            Button("Create").IsEnabled = count <= 100;
            string summary = "Your project name becomes the new folder name.";
            try
            {
                if (Box("Project").Text.Trim().Length > 0)
                    summary = "Root folder   " + Input().Folder;
            }
            catch (ArgumentException e) { summary = e.Message; }
            catch (Exception) { summary = "Choose an existing local folder."; }
            Label("Preview").Text = summary;
            Label("Preview").ToolTip = summary;
        }

        void Browse()
        {
            using (var chooser = new System.Windows.Forms.FolderBrowserDialog())
            {
                chooser.Description = "Choose where to create the new workspace folder";
                chooser.SelectedPath = Box("ParentFolder").Text;
                chooser.ShowNewFolderButton = true;
                if (chooser.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    Box("ParentFolder").Text = chooser.SelectedPath;
            }
        }

        void Details()
        {
            var details = Ui<StackPanel>("Details");
            bool expand = details.Visibility != Visibility.Visible;
            details.Visibility = expand ? Visibility.Visible : Visibility.Collapsed;
            Button("More").Content = expand ? "−  First task and limits" : "＋  Add a first task and limits";
            if (expand) Box("First").Focus();
        }

        void Create()
        {
            try
            {
                var next = Input();
                next.CheckParent();
                bool exists = next.MatchesExisting();
                if (exists)
                {
                    if (!Confirm("Open this existing workspace?\n\n" + next.Folder +
                        "\n\nIts files will stay as they are. Details entered here will not be applied.")) return;
                }
                else
                {
                    if (next.InRepository() && !Confirm("This location is inside another Git repository. The new files may be shared " +
                        "if you publish that repository.\n\nCreate this workspace here anyway?\n" + next.Folder)) return;
                    next.Create();
                }
                Ready(next, exists);
            }
            catch (ArgumentException e) { Status(e.Message); }
            catch (UnauthorizedAccessException) { Status("Windows denied access. Choose a folder you can write to."); }
            catch (IOException e) { Status(e.Message); }
            catch (Exception) { Status("Could not prepare that location. Check the path and try a different folder."); }
        }

        internal void Reopen(string map)
        {
            try { Ready(Workspace.Reopen(map), true); }
            catch (ArgumentException e) { Status(e.Message); }
            catch (IOException e) { Status(e.Message); }
            catch (Exception) { Status("Could not open this workspace. Check the folder, permissions and workspace.json."); }
        }

        void Ready(Workspace next, bool exists)
        {
            Current = next;
            Label("ReadyLabel").Text = exists ? "EXISTING WORKSPACE" : "WORKSPACE READY";
            Label("ProjectTitle").Text = next.Name;
            Label("ProjectTitle").ToolTip = next.Name;
            Label("CreatedPath").Text = next.Folder;
            Box("Prompt").Text = next.Prompt;
            Page("Ready");
        }

        void Reset()
        {
            Page("Setup");
            Current = null;
            Box("Project").Focus();
        }

        void OpenFile(string relative)
        {
            try
            {
                if (!Current.MatchesExisting()) throw new IOException();
                var path = Path.GetFullPath(Path.Combine(Current.Folder, relative));
                if (relative.Length != 0) Workspace.CheckPath(Path.GetDirectoryName(path));
                if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new IOException();
                try
                {
                    using (Process.Start(new ProcessStartInfo(path) { UseShellExecute = true })) { }
                }
                catch (Win32Exception error)
                {
                    if (relative.Length == 0 || (error.NativeErrorCode != 1155 && error.NativeErrorCode != 31)) throw;
                    var editor = Path.Combine(Environment.SystemDirectory, "notepad.exe");
                    using (Process.Start(new ProcessStartInfo(editor, "\"" + path + "\"") { UseShellExecute = false })) { }
                }
            }
            catch (Exception) { Status("Could not open the selection. Check that the folder is still there and open Markdown with a text editor."); }
        }

        void Copy()
        {
            try
            {
                Clipboard.SetText(Current.Prompt);
                Status("Prompt copied. Paste it into your agent's chat in this folder.", false);
            }
            catch (Exception) { Status("Select the prompt and copy it with Ctrl+C."); }
        }

        internal static ProcessStartInfo TerminalInfo(Workspace workspace)
        {
            if (!workspace.MatchesExisting()) throw new IOException("Workspace changed.");
            string shell = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
            return new ProcessStartInfo(shell, "-NoLogo -NoProfile -NoExit")
            {
                WorkingDirectory = workspace.Folder, UseShellExecute = false, CreateNoWindow = false
            };
        }

        void OpenTerminal()
        {
            try
            {
                using (var shell = Process.Start(TerminalInfo(Current)))
                    Status("PowerShell opened here. Start your preferred agent before pasting the prompt.", false);
            }
            catch (Exception) { Status("Open PowerShell in the root folder shown above."); }
        }

        void Connection()
        {
            Page("Agent");
            try { SetBinary(Codex.Find()); }
            catch (Exception) { SetBinary(null); }
        }

        internal void SetBinary(string path)
        {
            Key.Clear();
            Ui<StackPanel>("KeySection").Visibility = Visibility.Collapsed;
            Button("ToggleKey").Content = "＋  Use an OpenAI API key";
            binary = path;
            Label("CliState").Text = path == null ? "Codex is optional" : "Codex detected  ·  Publisher verified";
            Label("CliPath").Text = path ?? "No verified Codex executable was found. Choose an installed copy or use any agent with the prompt on the previous page.";
            foreach (var id in new[] { "Launch", "Login", "ToggleKey" }) Button(id).IsEnabled = path != null;
            Button("SubmitKey").IsEnabled = false;
        }

        void FindCodex()
        {
            var chooser = new Microsoft.Win32.OpenFileDialog { Title = "Select OpenAI's Codex executable",
                Filter = "Codex executable (codex.exe)|codex.exe", CheckFileExists = true };
            if (chooser.ShowDialog(Window) != true) return;
            Key.Clear();
            try
            {
                if (!Codex.Verified(chooser.FileName)) throw new InvalidDataException();
                SetBinary(chooser.FileName);
                Status("");
            }
            catch (Exception)
            {
                SetBinary(null);
                Status("Couldn't verify an OpenAI signature on that program. Choose the official codex.exe.");
            }
        }

        void Launch(bool login)
        {
            Key.Clear();
            if (login && !Confirm("Continue in your browser? Codex will use this Windows user's sign-in, which may replace an existing login.")) return;
            try
            {
                Codex.Open(binary, Current, login, Reduce);
                Status(login ? "Finish in your browser, then open Codex here." :
                    "Codex started in your workspace. Review its permissions before sharing project context.", false);
            }
            catch (Exception) { Status("Codex couldn't start. Check the workspace and the selected signed executable."); }
        }

        void ToggleKey()
        {
            var section = Ui<StackPanel>("KeySection");
            bool open = section.Visibility != Visibility.Visible;
            Key.Clear();
            section.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            Button("ToggleKey").Content = open ? "−  Hide API key sign-in" : "＋  Use an OpenAI API key";
            if (open) Key.Focus();
        }

        async void SubmitKey()
        {
            if (signingIn || binary == null) return;
            if (!Confirm("Send this key to the signed Codex CLI for sign-in? Codex may save it for your Windows user and replace your current login. API usage is billed separately."))
            {
                Key.Clear();
                return;
            }
            using (var secret = Key.SecurePassword)
            {
                Key.Clear();
                signingIn = true;
                Ui<StackPanel>("Agent").IsEnabled = false;
                Status("Waiting for Codex…", false);
                try
                {
                    bool reduce = Reduce;
                    var cli = binary;
                    var ok = await Task.Run(() => Codex.SignIn(cli, secret, reduce));
                    if (ok)
                    {
                        ToggleKey();
                        Status("Codex accepted the sign-in. Open Codex when you're ready. No model request was made.", false);
                    }
                    else Status("Codex couldn't complete sign-in. Check your account in the CLI.");
                }
                catch (Exception) { Status("Could not sign in. Use a single API key and a verified Codex executable."); }
                finally
                {
                    signingIn = false;
                    Ui<StackPanel>("Agent").IsEnabled = true;
                }
            }
        }
    }
}
