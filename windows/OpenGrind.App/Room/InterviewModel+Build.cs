using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Build Interview or Learn session's project. The editor holds one document per file, as in a Build practice room; the
/// session, the engine and the voices read the whole project as one text, each file under its `=== path ===` line.
public sealed partial class InterviewModel
{
    public void OpenBuildProject(string starter)
    {
        var project = BuildProjectText.Project(starter, Setup.Language, Setup.Problem.Signature);
        var files = new BuildFiles(project);
        BuildFiles = files;
        var editor = Editor;
        // The round's first files are its starter: the caret goes where the code does.
        _ = editor.OpenProject(project.Files, project.Entry, caret: new EditorCaret.Start());
        CodeSource = () => BuildProjectOnScreen();
    }

    /// The project as the page has it now, as one text; null before the page is ready.
    public async Task<string?> BuildProjectOnScreen()
    {
        if (BuildFiles is not { } current || await Editor.CurrentFiles() is not { } onPage)
            return BuildFiles is { } known ? BuildProjectText.Text(known.Project) : null;
        var files = current with { };
        foreach (var (path, text) in onPage) files.SetText(text, path);
        BuildFiles = files;
        return BuildProjectText.Text(files.Project);
    }

    /// One file changed on the page. Returns the whole project as one text, or null when the file isn't in the project.
    public string? BuildFileChanged(string path, string code)
    {
        if (BuildFiles is not { } current || !current.Project.Files.ContainsKey(path)) return null;
        var files = current with { };
        files.SetText(code, path);
        BuildFiles = files;
        return BuildProjectText.Text(files.Project);
    }

    public void ShowBuildFile(string path)
    {
        if (BuildFiles is not { } current) return;
        // Another file: a clicked error line's mark goes, as at an edit or a run.
        ClearErrorLine();
        var files = current with { };
        files.Open(path);
        BuildFiles = files;
        Editor.ShowFile(path);
        Editor.Focus();
    }

    /// A new file from the tab row. Returns what the rules refused, for the row to say; null when it was made.
    public string? CreateBuildFile(string name)
    {
        // The reference project of a walkthrough's code step is read only.
        if (BuildFiles is not { } current || SolutionShown is not null) return null;
        try
        {
            var files = current with { };
            var path = files.CreateFile(name);
            BuildFiles = files;
            Editor.AddFile(path, files.Project.Files.GetValueOrDefault(path) ?? "");
            Editor.ShowFile(path);
            Editor.Focus();
            ProjectChanged();
            return null;
        }
        catch (BuildFileProblem error)
        {
            return error.Message;
        }
    }

    /// A file renamed from its tab's menu. Returns what the rules refused (the entry file keeps its name), for the row to say; null when it was
    /// renamed.
    public string? RenameBuildFile(string path, string name)
    {
        if (BuildFiles is not { } current || SolutionShown is not null) return null;
        try
        {
            var files = current with { };
            var moves = files.Rename(path, name);
            BuildFiles = files;
            foreach (var move in moves) Editor.RenameFile(move.From, move.To);
            if (moves.Count > 0) ProjectChanged();
            return null;
        }
        catch (BuildFileProblem error)
        {
            return error.Message;
        }
    }

    public string? DeleteBuildFile(string path)
    {
        if (BuildFiles is not { } current || SolutionShown is not null) return null;
        try
        {
            var files = current with { };
            var gone = files.Delete(path);
            BuildFiles = files;
            Editor.ShowFile(files.ActiveFile);
            foreach (var file in gone) Editor.RemoveFile(file);
            ProjectChanged();
            return null;
        }
        catch (BuildFileProblem error)
        {
            return error.Message;
        }
    }

    /// A file came or went: the session hears about it as it hears about typing.
    private void ProjectChanged()
    {
        if (BuildFiles is not { } files) return;
        var bundle = BuildProjectText.Text(files.Project);
        LastEditAt = Now();
        LastEditedCode = bundle;
        editorQueue.Writer.TryWrite(new QueueItem.Change(bundle));
    }
}
