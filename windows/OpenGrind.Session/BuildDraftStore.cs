using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

public abstract class BuildDraftError : Exception
{
    private BuildDraftError(string message) : base(message) { }

    public sealed class BadProject(string what) : BuildDraftError($"The project can't be saved: {what}.")
    {
        public string What { get; } = what;
    }

    public sealed class BadKey() : BuildDraftError("The draft's question, format or language isn't one the app writes.");
}

/// `state.json` of a draft: everything about it that isn't a file's text.
public sealed record BuildDraftState
{
    [JsonRequired] public string Entry { get; set; } = "";
    [JsonRequired] public List<string> Files { get; set; } = [];
    [JsonRequired] public List<string> OpenFiles { get; set; } = [];
    [JsonRequired] public string ActiveFile { get; set; } = "";
    /// The stage open now, or the live change once it is. Null when neither applies.
    public string? Stage { get; set; }
    [JsonRequired] public List<string> SkippedStages { get; set; } = [];
    [JsonRequired] public double Elapsed { get; set; }
    [JsonRequired, JsonConverter(typeof(Iso8601Date))] public DateTimeOffset UpdatedAt { get; set; }
    public List<string>? Folders { get; set; }
    /// Classic: how many requirements and twists have been shown.
    public int? Revealed { get; set; }
    /// How many hints have been shown, in order. Null for none.
    public int? Hints { get; set; }
    /// True once the solution has been shown: it can't be unseen, and Finish records it.
    public bool? SolutionShown { get; set; }

    public BuildDraftState(
        string entry, List<string> files, List<string> openFiles, string activeFile, string? stage, List<string> skippedStages, double elapsed,
        DateTimeOffset updatedAt, List<string>? folders = null, int? revealed = null, int? hints = null, bool? solutionShown = null)
    {
        Entry = entry; Files = files; OpenFiles = openFiles; ActiveFile = activeFile; Stage = stage;
        SkippedStages = skippedStages; Elapsed = elapsed; UpdatedAt = updatedAt; Folders = folders; Revealed = revealed;
        Hints = hints; SolutionShown = solutionShown;
    }

    [JsonConstructor] internal BuildDraftState() { }
}

/// A Build question's unfinished work, per question, format and language: files on disk, not rows in user.db (a project is many files
/// changing every few seconds, and a lost draft costs one attempt at most).
///
/// `<root>/build-drafts/<question>/<format>/<language>/` holds `files/<relative path>`, `state.json` and, once something is drawn,
/// `board.excalidraw`. Files are written first and `state.json` last, and loading reads only what `state.json` lists, so a crash
/// leaves something loadable.
public sealed class BuildDraftStore
{
    public string Root { get; }
    private readonly Lock gate = new();
    /// The newest save of each draft: a save that was overtaken does nothing.
    private readonly Dictionary<string, ulong> newest = [];
    private ulong counter;

    public BuildDraftStore(string root) { Root = root; }

    public BuildDraftStore(OpenGrindPaths paths) : this(paths.BuildDrafts) { }

    /// A number for a save about to be made, taken on the UI thread before the work moves to the background.
    public ulong NextGeneration()
    {
        lock (gate)
        {
            counter += 1;
            return counter;
        }
    }

    public bool Exists(string question, BuildFormat format, CodeLanguage language) =>
        Directory(question, format, language) is { } directory && File.Exists(Path.Combine(directory, "state.json"));

    /// The draft, or null when there is none or it can't be trusted: a listed file missing, a symbolic link, a path the rules refuse.
    /// A draft like that is ignored whole, and the starter opens.
    public (BuildFiles Files, BuildDraftState State)? Load(string question, BuildFormat format, CodeLanguage language, string entry)
    {
        if (Directory(question, format, language) is not { } directory) return null;
        var stateURL = Path.Combine(directory, "state.json");
        if (!IsPlainFile(stateURL, Root)) return null;
        BuildDraftState state;
        try
        {
            state = JsonSerializer.Deserialize(File.ReadAllBytes(stateURL), SessionJson.Default.BuildDraftState)!;
            if (state is null || state.Entry != entry) return null;
        }
        catch { return null; }
        var @base = Path.Combine(directory, "files");
        var texts = new Dictionary<string, string>();
        foreach (var path in state.Files)
        {
            // Refused paths must not reach the file system at all.
            if (BuildProject.PathProblem(path, language, entry) is not null) return null;
            var file = Path.Combine(@base, path);
            if (!IsPlainFile(file, Root)) return null;
            try
            {
                var bytes = File.ReadAllBytes(file);
                texts[path] = new System.Text.UTF8Encoding(false, true).GetString(bytes);
            }
            catch { return null; }
        }
        var project = new BuildProject(language, texts, entry);
        if (project.Problem() is not null) return null;
        var folders = (state.Folders ?? []).Where(f => IsFolderName(f, language, entry)).ToList();
        return (new BuildFiles(project, state.OpenFiles, state.ActiveFile, folders), state);
    }

    /// Saves in the order that survives a crash: changed files, then `state.json`, then files it no longer lists. `generation` comes
    /// from `NextGeneration()`; a save older than one already made does nothing.
    public void Save(
        BuildFiles files, string question, BuildFormat format, string? stage, List<string> skippedStages, double elapsed,
        int? revealed = null, int? hints = null, bool? solutionShown = null, string? board = null, ulong? generation = null, DateTimeOffset? now = null)
    {
        var language = files.Language;
        if (Directory(question, format, language) is not { } directory) throw new BuildDraftError.BadKey();
        if (files.Project.Problem() is { } problem) throw new BuildDraftError.BadProject(problem);
        var key = directory;
        lock (gate)
        {
            if (generation is { } g)
            {
                if (newest.TryGetValue(key, out var seen) && seen > g) return;
                newest[key] = g;
            }
            var @base = Path.Combine(directory, "files");
            // A link planted on the way down is replaced, not followed: the same rule `Load` holds to.
            RemoveLinks(@base, Root);
            System.IO.Directory.CreateDirectory(@base);
            foreach (var (path, text) in files.Project.Files)
            {
                var file = Path.Combine(@base, path);
                var bytes = System.Text.Encoding.UTF8.GetBytes(text);
                RemoveLinks(Path.GetDirectoryName(file)!, Root);
                // On a volume that ignores case, the old spelling of a renamed file reads back the same bytes and would be kept.
                Respell(path, @base);
                if (IsPlainFile(file, Root) && SameBytes(file, bytes)) continue;
                System.IO.Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                RemoveIfLink(file);
                AtomicFile.Write(file, bytes);
            }
            // The board, when one is given: null leaves the one saved before.
            if (board is not null)
            {
                var file = Path.Combine(directory, BoardName);
                RemoveIfLink(file);
                AtomicFile.Write(file, System.Text.Encoding.UTF8.GetBytes(board));
            }
            var listed = files.Project.Files.Keys.Order(StringComparer.Ordinal).ToList();
            var state = new BuildDraftState(
                files.Entry, listed, files.OpenFiles.ToList(), files.ActiveFile, stage, skippedStages, elapsed,
                now ?? DateTimeOffset.UtcNow, files.Folders.Count == 0 ? null : files.Folders.ToList(), revealed, hints, solutionShown);
            var json = SwiftJSON.PrettySorted(JsonSerializer.SerializeToUtf8Bytes(state, SessionJson.Default.BuildDraftState), escapeSlashes: true);
            AtomicFile.Write(Path.Combine(directory, "state.json"), json);
            RemoveEverything(@base, listed.ToHashSet());
        }
    }

    /// The drawing kept with the draft (`.excalidraw` JSON), if one was saved and can be trusted.
    public string? Board(string question, BuildFormat format, CodeLanguage language)
    {
        if (!Exists(question, format, language) || Directory(question, format, language) is not { } directory) return null;
        var file = Path.Combine(directory, BoardName);
        if (!IsPlainFile(file, Root)) return null;
        try { return new System.Text.UTF8Encoding(false, true).GetString(File.ReadAllBytes(file)); }
        catch { return null; }
    }

    private const string BoardName = "board.excalidraw";

    /// "Start over": this draft only. Other formats and languages keep theirs.
    public void Clear(string question, BuildFormat format, CodeLanguage language)
    {
        if (Directory(question, format, language) is not { } directory) return;
        lock (gate)
        {
            // Any save still on its way belongs to the draft being cleared.
            counter += 1;
            newest[directory] = counter;
            try { System.IO.Directory.Delete(directory, recursive: true); } catch { }
        }
    }

    // MARK: Paths

    private string? Directory(string question, BuildFormat format, CodeLanguage language)
    {
        if (!IsSlug(question) || language == CodeLanguage.Sql) return null;
        return Path.Combine(Root, question, RawEnum.Of(format), RawEnum.Of(language));
    }

    /// A question id as the catalog writes them: lower-case words and digits, joined by single hyphens.
    public static bool IsSlug(string text) => Regex.IsMatch(text, "^[a-z0-9]+(-[a-z0-9]+)*$");

    private static bool IsFolderName(string path, CodeLanguage language, string entry) =>
        BuildProject.PathProblem(path + "/probe" + BuildFiles.DefaultExtension(language), language, entry) is null;

    private static bool IsLink(string path)
    {
        try { return new FileInfo(path).LinkTarget is not null; }
        catch { return false; }
    }

    private static bool SameBytes(string file, byte[] bytes)
    {
        try { return File.ReadAllBytes(file).AsSpan().SequenceEqual(bytes); }
        catch { return false; }
    }

    /// A regular file, with no symbolic link anywhere on the way down from `root`.
    private static bool IsPlainFile(string file, string root)
    {
        if (!File.Exists(file) || IsLink(file)) return false;
        var stop = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
        var parent = Path.GetDirectoryName(Path.GetFullPath(file));
        while (parent is not null && parent.Length > stop.Length)
        {
            if (IsLink(parent)) return false;
            parent = Path.GetDirectoryName(parent);
        }
        return true;
    }

    /// Gives each entry on the way down `path` the spelling `path` wants (`spot.java` when `Spot.java` is wanted, or a folder that only
    /// changed case), so the name on disk is the name `state.json` lists. A rename and not a removal, so a crash before `state.json` is
    /// written still leaves the files the old `state.json` lists.
    private static void Respell(string path, string @base)
    {
        var directory = @base;
        foreach (var part in path.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] names;
            try { names = System.IO.Directory.GetFileSystemEntries(directory).Select(Path.GetFileName).OfType<string>().ToArray(); }
            catch { return; }
            if (!names.Contains(part))
            {
                var other = names.FirstOrDefault(n => string.Equals(n, part, StringComparison.OrdinalIgnoreCase));
                if (other is null) return;
                MoveCaseOnly(Path.Combine(directory, other), Path.Combine(directory, part));
            }
            directory = Path.Combine(directory, part);
        }
    }

    /// A rename that may change only the case, through a name of its own on the way, since a volume that ignores case may refuse the
    /// direct one.
    private static void MoveCaseOnly(string from, string to)
    {
        try
        {
            var step = from + "." + Guid.NewGuid().ToString("N") + ".move";
            if (System.IO.Directory.Exists(from))
            {
                System.IO.Directory.Move(from, step);
                System.IO.Directory.Move(step, to);
            }
            else
            {
                File.Move(from, step);
                File.Move(step, to);
            }
        }
        catch { }
    }

    /// A symbolic link at `directory` or in any folder above it, down from `root`, is removed (the link only, never what it points at).
    private static void RemoveLinks(string directory, string root)
    {
        var stop = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
        var chain = new List<string>();
        var current = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar);
        while (current.Length > stop.Length)
        {
            chain.Add(current);
            current = Path.GetDirectoryName(current) ?? "";
        }
        chain.Reverse();
        foreach (var url in chain) RemoveIfLink(url);
    }

    private static void RemoveIfLink(string file)
    {
        var info = new FileInfo(file);
        if (info.LinkTarget is null) return;
        // A link to a folder is removed as a directory entry; neither call follows it.
        if (System.IO.Directory.Exists(file)) System.IO.Directory.Delete(file);
        else File.Delete(file);
    }

    /// Takes away what a save left behind: files no longer listed, and folders left empty.
    private static void RemoveEverything(string @base, HashSet<string> kept)
    {
        var folders = new List<string>();
        void Walk(string folder, string prefix)
        {
            string[] entries;
            try { entries = System.IO.Directory.GetFileSystemEntries(folder); }
            catch { return; }
            foreach (var item in entries)
            {
                var name = Path.GetFileName(item);
                if (System.IO.Directory.Exists(item) && !IsLink(item))
                {
                    folders.Add(item);
                    Walk(item, prefix + name + "/");
                    continue;
                }
                if (!kept.Contains(prefix + name))
                {
                    try
                    {
                        if (System.IO.Directory.Exists(item)) System.IO.Directory.Delete(item);
                        else File.Delete(item);
                    }
                    catch { }
                }
            }
        }
        Walk(@base, "");
        foreach (var folder in folders.OrderByDescending(f => f.Length))
        {
            try
            {
                if (!System.IO.Directory.EnumerateFileSystemEntries(folder).Any()) System.IO.Directory.Delete(folder);
            }
            catch { }
        }
    }
}
