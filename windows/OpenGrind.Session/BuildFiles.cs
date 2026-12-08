using OpenGrind.Core;

namespace OpenGrind.Session;

/// A file operation the path rules refused, in plain words for the file tree.
public sealed class BuildFileProblem(string message) : Exception(message);

/// One row of the file tree.
public sealed record BuildTreeNode(string Path, string Name, bool IsFolder, List<BuildTreeNode> Children)
{
    public string Id => Path;
}

/// One language's working files: the project, the tabs, the file on screen and any folder that has nothing in it yet. Plain values and
/// the path rules, so every file operation is tested without an editor.
///
/// A value, as Swift's struct is: every change replaces the project and the lists rather than changing them, so a copy made with
/// `with { }` never changes with the original.
public sealed record BuildFiles
{
    public BuildProject Project { get; private set; }
    public List<string> OpenFiles { get; private set; }
    public string ActiveFile { get; private set; }
    /// Folders the person made that hold no file yet. A project is only files, so these live here.
    public List<string> Folders { get; private set; }

    public BuildFiles(BuildProject project, List<string>? openFiles = null, string? activeFile = null, List<string>? folders = null)
    {
        Project = project;
        var known = (openFiles ?? [project.Entry]).Where(project.Files.ContainsKey).ToList();
        OpenFiles = known.Count == 0 ? [project.Entry] : known;
        var active = activeFile is not null && project.Files.ContainsKey(activeFile) ? activeFile : OpenFiles[0];
        ActiveFile = active;
        if (!OpenFiles.Contains(active)) OpenFiles = [.. OpenFiles, active];
        Folders = (folders ?? []).Order(StringComparer.Ordinal).ToList();
    }

    public string Entry => Project.Entry;
    public CodeLanguage Language => Project.Language;
    /// Java files all sit directly in the folder, so a Java project has no folders.
    public bool AllowsFolders => Language != CodeLanguage.Java;

    private BuildProject WithFiles(Action<Dictionary<string, string>> change)
    {
        var files = new Dictionary<string, string>(Project.Files);
        change(files);
        return Project with { Files = files };
    }

    public void SetText(string text, string path)
    {
        if (!Project.Files.ContainsKey(path)) return;
        Project = WithFiles(files => files[path] = text);
    }

    /// Shows a file, opening a tab for it if it has none.
    public void Open(string path)
    {
        if (!Project.Files.ContainsKey(path)) return;
        if (!OpenFiles.Contains(path)) OpenFiles = [.. OpenFiles, path];
        ActiveFile = path;
    }

    /// Closes a tab. The last tab stays: the editor always shows a file.
    public void Close(string path)
    {
        var index = OpenFiles.IndexOf(path);
        if (OpenFiles.Count <= 1 || index < 0) return;
        var open = OpenFiles.ToList();
        open.RemoveAt(index);
        OpenFiles = open;
        if (ActiveFile == path) ActiveFile = open[Math.Min(index, open.Count - 1)];
    }

    /// The path a name typed into the tree means: inside `folder`, with the language's extension if it has none.
    public string NewPath(string name, string? folder)
    {
        var trimmed = name.Trim();
        var parts = trimmed.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var last = parts.Length > 0 ? parts[^1] : trimmed;
        var file = last.Contains('.') ? trimmed : trimmed + DefaultExtension(Language);
        return Join(folder, file);
    }

    /// Makes an empty file with a sensible first line and shows it. Returns its path.
    public string CreateFile(string name, string? folder = null)
    {
        if (name.Trim().Length == 0) throw new BuildFileProblem("Type a name.");
        var path = NewPath(name, folder);
        if (BuildProject.Problem(path, Project) is { } problem) throw new BuildFileProblem(Sentence(problem));
        Project = WithFiles(files => files[path] = FirstLines(path, Language));
        Open(path);
        ForgetFilledFolders();
        return path;
    }

    public string CreateFolder(string name, string? parent = null)
    {
        if (!AllowsFolders) throw new BuildFileProblem("Java files sit directly in the folder.");
        var trimmed = name.Trim();
        if (trimmed.Length == 0) throw new BuildFileProblem("Type a name.");
        var path = Join(parent, trimmed);
        if (AllFolders.Contains(path)) throw new BuildFileProblem($"{path} already exists.");
        // A folder is fine when a file could live in it.
        var probe = path + "/probe" + DefaultExtension(Language);
        if (BuildProject.Problem(probe, Project) is { } problem) throw new BuildFileProblem(Sentence(problem.Replace(probe, path)));
        Folders = Folders.Append(path).Order(StringComparer.Ordinal).ToList();
        return path;
    }

    /// Renames a file, or a folder and everything in it. Returns each file that moved. The entry file can't be renamed.
    public List<(string From, string To)> Rename(string path, string name)
    {
        var trimmed = name.Trim();
        if (trimmed.Length == 0) throw new BuildFileProblem("Type a name.");
        if (path == Entry) throw new BuildFileProblem($"The tests load {Entry}, so it keeps its name.");
        var parent = Parent(path);
        if (Project.Files.ContainsKey(path))
        {
            var target = NewPath(trimmed, parent);
            if (target == path) return [];
            return Apply([(path, target)], null);
        }
        if (!AllFolders.Contains(path)) throw new BuildFileProblem($"{path} doesn't exist.");
        var folderTarget = Join(parent, trimmed);
        if (folderTarget == path) return [];
        if (AllFolders.Contains(folderTarget)) throw new BuildFileProblem($"{folderTarget} already exists.");
        if (Project.Entry.StartsWith(path + "/", StringComparison.Ordinal)) throw new BuildFileProblem($"The tests load {Entry}, so its folder keeps its name.");
        var moves = Project.Files.Keys.Where(k => k.StartsWith(path + "/", StringComparison.Ordinal)).Order(StringComparer.Ordinal)
            .Select(k => (k, folderTarget + k[path.Length..])).ToList();
        return Apply(moves, (path, folderTarget));
    }

    /// Deletes a file, or a folder and everything in it. Returns the files that went. The entry file stays.
    public List<string> Delete(string path)
    {
        if (path == Entry) throw new BuildFileProblem($"The tests load {Entry}, so it can't be deleted.");
        List<string> gone;
        if (Project.Files.ContainsKey(path))
        {
            gone = [path];
        }
        else
        {
            if (!AllFolders.Contains(path)) throw new BuildFileProblem($"{path} doesn't exist.");
            if (Entry.StartsWith(path + "/", StringComparison.Ordinal)) throw new BuildFileProblem($"The tests load {Entry}, so its folder can't be deleted.");
            gone = Project.Files.Keys.Where(k => k.StartsWith(path + "/", StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToList();
            Folders = Folders.Where(f => f != path && !f.StartsWith(path + "/", StringComparison.Ordinal)).ToList();
        }
        Project = WithFiles(files => { foreach (var file in gone) files.Remove(file); });
        var open = OpenFiles.ToList();
        foreach (var file in gone)
        {
            var tab = open.IndexOf(file);
            if (tab < 0) continue;
            open.RemoveAt(tab);
            if (ActiveFile == file) ActiveFile = open.Count == 0 ? Entry : open[Math.Min(tab, open.Count - 1)];
        }
        OpenFiles = open.Count == 0 ? [Entry] : open;
        return gone;
    }

    /// Puts a deleted file back as it started, and shows it: Revert on a deleted file. The project's rules still hold: a file made since
    /// may take its place in another spelling (`Utils/` and `utils/`), or the project may be full.
    public void Restore(string path, string text)
    {
        if (Project.Files.ContainsKey(path)) throw new BuildFileProblem($"{path} already exists.");
        var changed = WithFiles(files => files[path] = text);
        if (changed.Problem() is { } problem) throw new BuildFileProblem(Sentence(problem));
        Project = changed;
        Open(path);
        ForgetFilledFolders();
    }

    /// Every folder: the ones files sit in and the empty ones.
    public HashSet<string> AllFolders
    {
        get
        {
            var output = new HashSet<string>(Folders);
            foreach (var path in Project.Files.Keys) foreach (var folder in FoldersAbove(path)) output.Add(folder);
            return output;
        }
    }

    /// The tree: folders first, the entry file first among the top-level files, the rest by name.
    public List<BuildTreeNode> Tree => Children(null);

    private List<BuildTreeNode> Children(string? parent)
    {
        var prefix = parent is null ? "" : parent + "/";
        bool IsDirectChild(string path) => path.StartsWith(prefix, StringComparison.Ordinal) && !path[prefix.Length..].Contains('/');
        var folderRows = AllFolders.Where(IsDirectChild).Order(StringComparer.Ordinal)
            .Select(f => new BuildTreeNode(f, f[prefix.Length..], true, Children(f)));
        var fileRows = Project.Files.Keys.Where(IsDirectChild)
            .Order(Comparer<string>.Create((a, b) => a == b ? 0 : a == Entry ? -1 : b == Entry ? 1 : string.CompareOrdinal(a, b)))
            .Select(f => new BuildTreeNode(f, f[prefix.Length..], false, []));
        return [.. folderRows, .. fileRows];
    }

    private List<(string From, string To)> Apply(List<(string, string)> moves, (string From, string To)? folderMove)
    {
        var files = new Dictionary<string, string>(Project.Files);
        foreach (var (from, _) in moves) files.Remove(from);
        foreach (var (from, to) in moves) files[to] = Project.Files[from];
        var changed = Project with { Files = files };
        // Named by what the person typed, not the whole list of moves.
        var moving = moves.Select(m => m.Item1).ToHashSet();
        foreach (var (_, to) in moves)
        {
            if (Project.Files.ContainsKey(to) && !moving.Contains(to)) throw new BuildFileProblem($"{to} already exists.");
        }
        if (changed.Problem() is { } problem) throw new BuildFileProblem(Sentence(problem));
        Project = changed;
        var open = OpenFiles.ToList();
        foreach (var (from, to) in moves)
        {
            var tab = open.IndexOf(from);
            if (tab >= 0) open[tab] = to;
            if (ActiveFile == from) ActiveFile = to;
        }
        OpenFiles = open;
        if (folderMove is { } move)
        {
            Folders = Folders.Select(f => f == move.From ? move.To
                : f.StartsWith(move.From + "/", StringComparison.Ordinal) ? move.To + f[move.From.Length..] : f)
                .Order(StringComparer.Ordinal).ToList();
        }
        ForgetFilledFolders();
        return moves.Select(m => (m.Item1, m.Item2)).ToList();
    }

    private void ForgetFilledFolders()
    {
        var filled = Project.Files.Keys.SelectMany(FoldersAbove).ToHashSet();
        Folders = Folders.Where(f => !filled.Contains(f)).ToList();
    }

    private static IEnumerable<string> FoldersAbove(string path)
    {
        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries).SkipLast(1).ToList();
        while (parts.Count > 0)
        {
            yield return string.Join("/", parts);
            parts.RemoveAt(parts.Count - 1);
        }
    }

    private static string? Parent(string path)
    {
        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries).SkipLast(1).ToList();
        return parts.Count == 0 ? null : string.Join("/", parts);
    }

    private static string Join(string? folder, string name) => folder is null ? name : $"{folder}/{name}";

    /// The path rules speak in fragments; the tree shows a sentence.
    private static string Sentence(string text)
    {
        if (text.Length == 0) return text;
        var capitalised = char.IsLower(text[0]) && !text.Contains(':') ? char.ToUpperInvariant(text[0]) + text[1..] : text;
        return capitalised.EndsWith('.') ? capitalised : capitalised + ".";
    }

    public static string DefaultExtension(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => ".py",
        CodeLanguage.Java => ".java",
        CodeLanguage.JavaScript => ".js",
        _ => ".hpp",
    };

    /// An empty file's first lines, so what is on screen already compiles and says how the file is used.
    public static string FirstLines(string path, CodeLanguage language)
    {
        var name = path.Split('/', StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } parts ? parts[^1] : path;
        var stem = name.Split('.', StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } pieces ? pieces[0] : name;
        return language switch
        {
            CodeLanguage.Python => "from typing import Dict, List, Optional\n\n",
            CodeLanguage.Java => $"class {stem} {{\n\n}}\n",
            CodeLanguage.JavaScript => "\n\nmodule.exports = {};\n",
            CodeLanguage.Cpp => name.EndsWith(".cpp", StringComparison.Ordinal) ? "" : "#pragma once\n\n",
            _ => "",
        };
    }
}

/// What Revert does to one file of a project: back to its text at the start, back from being deleted, or gone when it is new.
public abstract record ProjectRevert
{
    public sealed record SetText(string Text) : ProjectRevert;
    public sealed record Restore(string Text) : ProjectRevert;
    public sealed record Delete : ProjectRevert;

    /// The plan for `path`, null when there is nothing to revert or it may not be: a file as it started, one of an app task's read-only
    /// tests, or a new file that is the entry file the tests load.
    public static ProjectRevert? Plan(
        string path, Dictionary<string, string> start, Dictionary<string, string> now, string entry, HashSet<string>? readOnly = null)
    {
        var before = start.GetValueOrDefault(path);
        var after = now.GetValueOrDefault(path);
        if (readOnly?.Contains(path) == true || before == after) return null;
        if (before is null) return path == entry ? null : new Delete();
        return after is null ? new Restore(before) : new SetText(before);
    }
}
