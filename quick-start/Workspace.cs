using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace BonsAi
{
    // No shell or agent is involved in creating a workspace.
    internal sealed class Workspace
    {
        internal readonly string Parent, Folder, Id, Name, Description, First, Limits;
        readonly string workspaceId, workspaceName;
        static readonly Dictionary<string, object> Text = HandoffText();

        static Dictionary<string, object> HandoffText()
        {
            using (var reader = new StreamReader(Resource("starter.json"), Encoding.UTF8))
            {
                var data = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(reader.ReadToEnd());
                return (Dictionary<string, object>)data["en"];
            }
        }

        static string Copy(string key) { return (string)Text[key]; }

        internal string ProjectPath { get { return "projects/" + Id; } }
        internal string Prompt
        {
            get { return Copy("prompt").Replace("{node}", Id).Replace("{workspace}", workspaceId); }
        }

        internal static int Words(string value)
        {
            return Regex.Matches(value ?? "", @"\S+").Count;
        }

        internal static string Slug(string name)
        {
            var text = new StringBuilder();
            foreach (char c in name.Normalize(NormalizationForm.FormD).ToLowerInvariant())
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')) text.Append(c);
                else if (text.Length > 0 && text[text.Length - 1] != '-') text.Append('-');
                if (text.Length >= 48) break;
            }
            var slug = text.ToString().Trim('-');
            if (slug.Length == 0) slug = "project-" + String.Concat(name.Take(6).Select(c => ((int)c).ToString("x4")));
            if (Regex.IsMatch(slug, @"^(con|prn|aux|nul|com[0-9]|lpt[0-9])$")) slug = "project-" + slug;
            return slug;
        }

        static string Field(string value, int max)
        {
            var clean = (value ?? "").Trim();
            if (clean.Length > max) throw new ArgumentException("Shorten the text in this field.");
            if (Regex.IsMatch(clean, @"(?i)\bsk-[a-z0-9_-]{16,}"))
                throw new ArgumentException("This looks like an API key. Remove it from the project details.");
            return Regex.Replace(clean, @"\s+", " ");
        }

        internal Workspace(string parent, string name, string description, string first, string limits)
        {
            Name = Field(name, 80);
            if (Name.Length == 0) throw new ArgumentException("Give your project a name.");
            Description = Field(description, 4000);
            if (Words(Description) > 100) throw new ArgumentException("Keep the description to 100 words or fewer.");
            First = Field(first, 240);
            Limits = Field(limits, 240);
            Id = Slug(Name);
            workspaceId = Id;
            workspaceName = Name;
            Parent = FullPath(parent);
            Folder = Path.Combine(Parent, Id);
            // Both the temporary sibling and the final location need room for their deepest file.
            int longest = Math.Max(1 + "examples/automation/AGENTS.md".Length, ProjectPath.Length + 11);
            if (Math.Max(Folder.Length, Parent.Length + 1 + ".bons-ai-".Length + 32) + longest >= 259)
                throw new ArgumentException("Choose a shorter location for this project.");
        }

        static string FullPath(string path)
        {
            path = (path ?? "").Trim();
            if (!Regex.IsMatch(path, @"^[a-zA-Z]:[\\/]") || path.Substring(2).Contains(":"))
                throw new ArgumentException("Choose a local folder using its full path.");
            return Path.GetFullPath(path);
        }

        internal static void CheckPath(string path)
        {
            for (var info = new DirectoryInfo(path); info != null; info = info.Parent)
            {
                if (info.Name.Equals(".git", StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Choose a project location outside Git's internal files.");
                if (!info.Exists) throw new IOException("Choose an existing folder you can access.");
                if ((info.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("Choose a direct local folder outside shortcuts and linked directories.");
            }
        }

        internal void CheckParent()
        {
            if (new DriveInfo(Path.GetPathRoot(Parent)).DriveType == DriveType.Network)
                throw new IOException("Choose a folder on a local drive.");
            CheckPath(Parent);
        }

        internal bool InRepository()
        {
            for (var p = new DirectoryInfo(Parent); p != null; p = p.Parent)
            {
                var path = Path.Combine(p.FullName, ".git");
                if (Directory.Exists(path) || File.Exists(path)) return true;
            }
            return false;
        }

        // Reload the map from disk without deriving an ID from a display name or new folder.
        Workspace(string folder, Dictionary<string, object> data, Dictionary<string, object> node)
        {
            Folder = folder;
            Parent = Path.GetDirectoryName(folder);
            workspaceId = Field(Get(data, "id"), 80);
            workspaceName = Field(Get(data, "name"), 80);
            Id = Field(Get(node, "id"), 48);
            Name = Field(Get(node, "name"), 80);
            Description = First = Limits = "";
        }

        internal static Workspace Reopen(string mapPath)
        {
            var file = FullPath(mapPath);
            if (!String.Equals(Path.GetFileName(file), "workspace.json", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Select the workspace.json file at the top of your workspace.");
            if (new DriveInfo(Path.GetPathRoot(file)).DriveType == DriveType.Network)
                throw new IOException("Choose a folder on a local drive.");
            var existing = ReadRoute(Path.GetDirectoryName(file));
            if (existing == null)
                throw new IOException("Quick Start needs a single local starter project with its rules and README. " +
                    "For custom or multi-project maps, ask your agent for 'init reopen' at the root.");
            return existing;
        }

        internal bool MatchesExisting()
        {
            CheckParent();
            return Matches(Folder);
        }

        bool Matches(string directory)
        {
            var other = ReadRoute(directory);
            return other != null && other.Id == Id && other.Name == Name &&
                other.workspaceId == workspaceId && other.workspaceName == workspaceName;
        }

        static Workspace ReadRoute(string directory)
        {
            if (String.IsNullOrEmpty(Path.GetDirectoryName(directory)) || !Directory.Exists(directory)) return null;
            CheckPath(directory);
            var file = new FileInfo(Path.Combine(directory, "workspace.json"));
            if (!file.Exists || file.Length > 65536 || (file.Attributes & FileAttributes.ReparsePoint) != 0 ||
                !ExactName(file.FullName)) return null;
            try
            {
                var serializer = new JavaScriptSerializer { MaxJsonLength = 65536, RecursionLimit = 16 };
                var json = new UTF8Encoding(false, true).GetString(File.ReadAllBytes(file.FullName));
                if (json.StartsWith("\uFEFF", StringComparison.Ordinal)) json = json.Substring(1);
                var data = serializer.Deserialize<Dictionary<string, object>>(json);
                if (data == null) return null;
                object version;
                if (data.TryGetValue("formatVersion", out version) &&
                    !(Object.Equals(version, 1) || Object.Equals(version, 1m) || Object.Equals(version, 1d)))
                    throw new IOException("This map needs a different version of Quick Start. Its files are unchanged.");
                var root = Single(data, "roots");
                var node = Single(data, "places");
                if (root == null || Get(root, "id") != "main" || Get(root, "path") != "." ||
                    node == null || Get(node, "kind") != "node" || Get(node, "root") != "main" ||
                    node.ContainsKey("parent") || node.ContainsKey("guide") || Get(node, "work") != "README.md") return null;
                var found = new Workspace(directory, data, node);
                if (found.workspaceId != Get(data, "id") || found.Id != Get(node, "id") ||
                    !Regex.IsMatch(found.workspaceId, @"\A[a-z0-9]+(-[a-z0-9]+)*\z") ||
                    found.Id.Length == 0 || found.Id != Slug(found.Id) ||
                    found.workspaceName.Length == 0 || found.Name.Length == 0 ||
                    Get(node, "path") != found.ProjectPath) return null;
                return found.FilesIntact() ? found : null;
            }
            catch (ArgumentException) { return null; }
            catch (InvalidOperationException) { return null; }
        }

        // Windows may find a file whose spelling would break on a case-sensitive volume.
        static bool ExactName(string path)
        {
            var name = Path.GetFileName(path);
            return Directory.EnumerateFileSystemEntries(Path.GetDirectoryName(path), name)
                .Any(entry => String.Equals(Path.GetFileName(entry), name, StringComparison.Ordinal));
        }

        bool FilesIntact()
        {
            var project = Path.Combine(Folder, ProjectPath);
            if (!Directory.Exists(project)) return false;
            CheckPath(project);
            foreach (var part in new[] { "projects", ProjectPath })
            {
                if (!ExactName(Path.Combine(Folder, part))) return false;
                var git = Path.Combine(Folder, part, ".git");
                if (File.Exists(git) || Directory.Exists(git)) return false;
            }
            foreach (var part in new[] { "AGENTS.md", ProjectPath + "/AGENTS.md", ProjectPath + "/README.md" })
            {
                var item = new FileInfo(Path.Combine(Folder, part));
                if (!item.Exists || (item.Attributes & FileAttributes.ReparsePoint) != 0 || !ExactName(item.FullName)) return false;
            }
            return true;
        }

        static string Get(Dictionary<string, object> row, string key)
        {
            object value;
            return row.TryGetValue(key, out value) ? value as string : null;
        }

        static Dictionary<string, object> Single(Dictionary<string, object> data, string key)
        {
            object rows;
            var items = data.TryGetValue(key, out rows) ? rows as System.Collections.IList : null;
            return items != null && items.Count == 1 ? items[0] as Dictionary<string, object> : null;
        }

        static string Markdown(string text)
        {
            return Regex.Replace(text, @"[\\`*_\[\]<>#~|]", m => @"\" + m.Value);
        }

        string Map()
        {
            var json = new JavaScriptSerializer();
            return "{\n  \"formatVersion\": 1,\n  \"id\": \"" + Id + "\",\n  \"name\": " + json.Serialize(Name) +
                ",\n  \"roots\": [{ \"id\": \"main\", \"path\": \".\" }],\n  \"places\": [\n    {\n" +
                "      \"id\": \"" + Id + "\",\n      \"kind\": \"node\",\n      \"name\": " + json.Serialize(Name) +
                ",\n      \"root\": \"main\",\n      \"path\": \"" + ProjectPath + "\",\n" +
                "      \"work\": \"README.md\"\n    }\n  ]\n}\n";
        }

        string Readme()
        {
            var values = new Dictionary<string, string> {
                { "name", Name }, { "description", Description }, { "first", First }, { "limits", Limits }
            };
            // Substitute once. A project name containing "{first}" is just text.
            return Regex.Replace(Copy("notes"), @"\{([a-z]+)\}", match =>
            {
                string key = match.Groups[1].Value;
                return values[key].Length == 0 ? Copy(key) : Markdown(values[key]);
            });
        }

        internal static Stream Resource(string key)
        {
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(key);
            if (stream == null) throw new InvalidDataException("This copy of Quick Start is missing a required file.");
            return stream;
        }

        internal void Create()
        {
            CheckParent();
            if (File.Exists(Folder) || Directory.Exists(Folder))
                throw new IOException("This folder is already in use. Pick another name or location.");
            var stage = Path.Combine(Parent, ".bons-ai-" + Guid.NewGuid().ToString("N"));
            var made = new List<string>();
            bool published = false;
            Directory.CreateDirectory(stage);
            try
            {
                CheckPath(stage);
                var files = Assembly.GetExecutingAssembly().GetManifestResourceNames()
                    .Where(s => s.StartsWith("starter/", StringComparison.Ordinal)).ToList();
                if (!files.Contains("starter/AGENTS.md") || !files.Contains("starter/docs/workspace.md") ||
                    !files.Contains("starter/LICENSE")) throw new InvalidDataException("Incomplete starter.");
                foreach (var key in files)
                {
                    var name = key.Substring("starter/".Length);
                    using (var stream = Resource(key))
                    using (var reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        var content = reader.ReadToEnd();
                        if (name == "README.md")
                            content = Copy("links").Replace("{project}", ProjectPath) + content;
                        Save(stage, name, content, made);
                    }
                }
                Save(stage, "workspace.json", Map(), made);
                Save(stage, ProjectPath + "/AGENTS.md", Copy("rules"), made);
                Save(stage, ProjectPath + "/README.md", Readme(), made);
                if (!Matches(stage) || File.ReadAllText(Path.Combine(stage, ProjectPath, "README.md")) != Readme())
                    throw new IOException("The files could not be verified.");
                Directory.Move(stage, Folder);
                published = true;
            }
            finally
            {
                // Only our fresh staging paths are eligible. Never recursively remove a user's folder.
                if (!published && Directory.Exists(stage))
                {
                    CheckPath(stage);
                    foreach (var path in made) { CheckPath(Path.GetDirectoryName(path)); File.Delete(path); }
                    foreach (var dir in made.Select(Path.GetDirectoryName).Distinct().OrderByDescending(x => x.Length))
                    {
                        for (var p = new DirectoryInfo(dir); p != null && p.FullName != stage && p.Exists; p = p.Parent)
                        {
                            if (p.EnumerateFileSystemInfos().Any()) break;
                            p.Delete(false);
                        }
                    }
                    if (!Directory.EnumerateFileSystemEntries(stage).Any()) Directory.Delete(stage, false);
                }
            }
        }

        static void Save(string stage, string relative, string content, List<string> made)
        {
            var path = Path.GetFullPath(Path.Combine(stage, relative));
            if (!path.StartsWith(stage + "\\", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Unexpected starter filename.");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            CheckPath(Path.GetDirectoryName(path));
            using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                made.Add(path);
                using (var writer = new StreamWriter(file, new UTF8Encoding(false, true))) writer.Write(content);
            }
        }
    }
}
