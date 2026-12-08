// Ported in part: a Build room's files, runs, stages, drafts and language, and a Codebase room's half of the shared file calls. Missing: the
// board in a draft (no board on Windows yet).
using System.Text.RegularExpressions;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The Practice room for a converted Build question: files, stages, drafts. The rules are `BuildProgress` and `BuildFiles`; this keeps them in
/// step with the editor page.
public sealed partial class PracticeModel
{
    // Files

    /// Everything the page has, into the model: never the debounced feed, when the page can be asked.
    public async Task SyncFilesFromPage()
    {
        if (Build is not { } build || Closed || await ProjectSource() is not { } texts) return;
        // Only what changed: assigning the files tells every view watching them, and the Search view searches again on that.
        var changed = texts.Where(t => !build.Files.Project.Files.TryGetValue(t.Key, out var known) || known != t.Value).ToList();
        if (changed.Count == 0) return;
        var files = build.Files with { };
        foreach (var (path, text) in changed) files.SetText(text, path);
        build.Files = files;
    }

    /// The project the tree and tabs show: a Build room's, or a Codebase room's.
    public BuildFiles? ProjectFiles
    {
        get => Build?.Files ?? Codebase?.Files;
        set
        {
            if (value is null) return;
            if (Build is { } build) build.Files = value; else if (Codebase is { } room) room.Files = value;
        }
    }

    /// A copy of the files to change and give back (`BuildFiles` changes in place).
    private BuildFiles? EditableFiles => ProjectFiles is { } files ? files with { } : null;

    public void ShowFile(string path)
    {
        if (EditableFiles is not { } files) return;
        // Another file: a clicked error line's mark goes, as at an edit or a run.
        ClearErrorLine();
        // The file itself, not its diff: a click on the file whose diff is open shows its source.
        if (Finder.DiffPath is not null) CloseDiff();
        files.Open(path);
        ProjectFiles = files;
        if (Codebase is { } room)
        {
            room.ShowsTests = false;
            room.Session.Open(path);
        }
        Editor.ShowFile(path);
        HoldsTyping(path);
        Editor.Focus();
        NoteBuildEdit();
    }

    /// The editor takes typing in the file on screen unless the room is finished or the file is one of an app task's visible test files,
    /// which the candidate reads and never changes.
    public void HoldsTyping(string path) => Editor.SetReadOnly(IsFinished || Codebase?.Session.ReadOnly.Contains(path) == true);

    public void CloseTab(string path)
    {
        if (EditableFiles is not { } files || files.OpenFiles.Count <= 1) return;
        var wasActive = files.ActiveFile == path;
        files.Close(path);
        ProjectFiles = files;
        if (wasActive)
        {
            Editor.ShowFile(files.ActiveFile);
            HoldsTyping(files.ActiveFile);
            Editor.Focus();
        }
        NoteBuildEdit();
    }

    /// New file from the tree. Returns what the rules refused, for the tree to say; null when it was made.
    public string? CreateFile(string name, string? folder)
    {
        if (EditableFiles is not { } files) return null;
        try
        {
            var path = files.CreateFile(name, folder);
            ProjectFiles = files;
            var text = files.Project.Files.GetValueOrDefault(path) ?? "";
            if (Codebase is { } room)
            {
                room.ShowsTests = false;
                room.Session.Edit(path, text);
            }
            Editor.AddFile(path, text);
            Editor.ShowFile(path);
            HoldsTyping(path);
            Editor.Focus();
            NoteBuildEdit();
            return null;
        }
        catch (BuildFileProblem e) { return e.Message; }
    }

    public string? CreateFolder(string name, string? parent)
    {
        if (EditableFiles is not { } files) return null;
        try
        {
            files.CreateFolder(name, parent);
            ProjectFiles = files;
            NoteBuildEdit();
            return null;
        }
        catch (BuildFileProblem e) { return e.Message; }
    }

    public string? RenameItem(string path, string name)
    {
        if (EditableFiles is not { } files) return null;
        try
        {
            var moves = files.Rename(path, name);
            ProjectFiles = files;
            foreach (var (from, to) in moves)
            {
                Editor.RenameFile(from, to);
                MarkdownPreviews.Renamed(from, to);
                Codebase?.Session.Rename(from, to);
                Codebase?.ChangeContext(c => c.Moved(from, to));
                Navigation.Renamed(from, to);
            }
            NoteBuildEdit();
            return null;
        }
        catch (BuildFileProblem e) { return e.Message; }
    }

    public string? DeleteItem(string path)
    {
        if (EditableFiles is not { } files) return null;
        try
        {
            var gone = files.Delete(path);
            ProjectFiles = files;
            // The page refuses to drop the file it is showing, so it moves first.
            Editor.ShowFile(files.ActiveFile);
            HoldsTyping(files.ActiveFile);
            foreach (var file in gone)
            {
                Editor.RemoveFile(file);
                MarkdownPreviews.Removed(file);
                Codebase?.Session.Remove(file);
                Codebase?.ChangeContext(c => c.Deleted(file));
                Navigation.Forget(file);
            }
            NoteBuildEdit();
            return null;
        }
        catch (BuildFileProblem e) { return e.Message; }
    }

    /// An error in the results strip was clicked: its file, at its line.
    public void OpenLocation(BuildErrorLocation location)
    {
        if (EditableFiles is not { } files) return;
        files.Open(location.Path);
        ProjectFiles = files;
        if (Codebase is { } room)
        {
            room.ShowsTests = false;
            room.Session.Open(location.Path);
        }
        Panel.Shown = PanelPane.Code;
        ShowMarkdownSource(location.Path);
        Editor.RevealLine(location.Path, location.Line);
        MarksErrorLine = true;
        HoldsTyping(location.Path);
    }

    // Search and Go to file

    /// Ctrl+Shift+F: the tree's column on Search, with the keyboard in its field. The code pane shows the column if it was hidden.
    public void ShowProjectSearch()
    {
        if (ProjectFiles is null) return;
        Panel.Shown = PanelPane.Code;
        Finder.CloseUsages();
        Finder.ShowsSearch = true;
        Finder.FocusRequest += 1;
    }

    /// An assistant's search lookup was clicked: the Search view with its pattern as the query and regular expression on, the person's
    /// other toggles as they were. Its glob can't be said in the view, so every file is searched.
    public void ShowAssistantSearch(string pattern)
    {
        if (ProjectFiles is null) return;
        Finder.Query = pattern;
        Finder.Options = Finder.Options.ForAssistantPattern;
        Finder.QueryRequest += 1;
        ShowProjectSearch();
        _ = SearchProject();
    }

    /// Searches the files as they are now: the page's text first, never the debounced feed.
    public async Task SearchProject()
    {
        if (Finder.Query.Length == 0) { await Finder.Search([]); return; }
        if (Codebase is not null) await SyncCodebaseFromPage(); else await SyncFilesFromPage();
        if (ProjectFiles is not { } files) return;
        await Finder.Search(new Dictionary<string, string>(files.Project.Files));
    }

    /// A Search view hit was clicked: its file, with the hit selected. A jump Back returns from.
    public void OpenMatch(string path, ProjectSearch.Match match)
    {
        // A use Find usages listed is that name, which the editor finds again if edits have moved it.
        var to = new CodePlace(path, match.Line, match.Column, Finder.UsagesOf);
        if (ProjectFiles is not { } files || !files.Project.Files.ContainsKey(path)) return;
        if (CurrentPlace is { } here) Navigation.Jumped(here, to);
        OpenPlace(to, match.Length);
    }

    // Go to definition, Find usages, Back and Forward

    /// Where the cursor is in the file on screen, as the page last said.
    public CodePlace? CurrentPlace =>
        ProjectFiles is { } files ? new CodePlace(files.ActiveFile, Cursor?.Line ?? 1, Math.Max(0, (Cursor?.Column ?? 1) - 1)) : null;

    /// Go to definition chose a declaration (F12, Ctrl+click): its file with its name selected, and the jump kept for Back.
    public void GoToDefinition(CodePlace to, int length, CodePlace from)
    {
        if (ProjectFiles is not { } files || !files.Project.Files.ContainsKey(to.Path)) return;
        Navigation.Jumped(from, to);
        OpenPlace(to, length);
    }

    /// Find usages (Shift+F12, a count line): the Search view lists them under "Usages of name".
    public void ShowUsages(string name, List<ProjectSearch.Usage> found)
    {
        if (ProjectFiles is null) return;
        Finder.ShowUsages(name, ProjectSearch.Usages(found));
        Panel.Shown = PanelPane.Code;
        Finder.ShowsSearch = true;
    }

    /// Ctrl+-: back to where the last jump left from.
    public void GoBack()
    {
        if (CurrentPlace is not { } here || Navigation.GoBack(here) is not { } place) return;
        OpenPlace(place, 0);
    }

    /// Ctrl+Shift+-: forward again to where Back came from.
    public void GoForward()
    {
        if (CurrentPlace is not { } here || Navigation.GoForward(here) is not { } place) return;
        OpenPlace(place, 0);
    }

    /// Opens a file at a place, as the candidate asked: the tree and tabs follow, and the work log sees the file opened.
    private void OpenPlace(CodePlace place, int length)
    {
        if (EditableFiles is not { } files || !files.Project.Files.ContainsKey(place.Path)) return;
        files.Open(place.Path);
        ProjectFiles = files;
        if (Codebase is { } room)
        {
            room.ShowsTests = false;
            room.Session.Open(place.Path);
        }
        Panel.Shown = PanelPane.Code;
        ShowMarkdownSource(place.Path);
        Editor.SelectMatch(place.Path, place.Line, place.Column, length, place.Name);
        HoldsTyping(place.Path);
    }

    /// Ctrl+P: Go to file over the code.
    public void ShowQuickOpen()
    {
        if (ProjectFiles is null || IsFlagSheetOpen) return;
        Panel.Shown = PanelPane.Code;
        Finder.QuickQuery = "";
        Finder.QuickSelection = 0;
        Finder.QuickOpenShown = true;
    }

    public void CloseQuickOpen()
    {
        Finder.QuickOpenShown = false;
        Editor.Focus();
    }

    /// The tab row's Find button: the editor's own find panel, as Ctrl+F in the editor opens it.
    public void OpenFind()
    {
        if (Codebase is { } room) room.ShowsTests = false;
        Panel.Shown = PanelPane.Code;
        if (ProjectFiles?.ActiveFile is { } active) ShowMarkdownSource(active);
        Editor.OpenFind();
    }

    // Changes

    /// The files as the room started: the format's starter in this language, or the Codebase question's start.
    public Dictionary<string, string>? ProjectStart => Build?.Starter.Project.Files ?? Codebase?.Start;

    /// Each file changed, added or deleted since the room started, the entry file first.
    public ProjectChanges? ProjectChanges =>
        ProjectStart is { } start && ProjectFiles is { } files ? new ProjectChanges(start, files.Project.Files, files.Entry) : null;

    /// The tree's column on Changes. The code pane shows the column if it was hidden.
    public void ShowChanges()
    {
        if (ProjectFiles is null) return;
        Panel.Shown = PanelPane.Code;
        Finder.Column = ProjectFinder.ColumnType.Changes;
    }

    /// A changed file was clicked in the Changes list or chosen in the tree: its changes over the editor. A file still in the project opens
    /// under it, so closing the diff leaves it on screen.
    public void OpenDiff(string path)
    {
        if (EditableFiles is not { } files || ProjectStart is not { } start) return;
        var exists = files.Project.Files.ContainsKey(path);
        if (!exists && !start.ContainsKey(path)) return;
        if (Codebase is { } room) room.ShowsTests = false;
        Panel.Shown = PanelPane.Code;
        if (exists && files.ActiveFile != path)
        {
            files.Open(path);
            ProjectFiles = files;
            Codebase?.Session.Open(path);
            Editor.ShowFile(path);
            HoldsTyping(path);
        }
        Finder.DiffPath = path;
        Editor.ShowDiff(path, start.GetValueOrDefault(path), deleted: !exists);
    }

    /// The diff's close button, or a click elsewhere in the tree.
    public void CloseDiff()
    {
        if (Finder.DiffPath is null) return;
        Finder.DiffPath = null;
        Editor.CloseDiff();
        Editor.Focus();
    }

    /// The page closed a diff on its own account (Esc, another file shown).
    public void DiffClosed(string path)
    {
        if (Finder.DiffPath == path) Finder.DiffPath = null;
    }

    /// Revert is on offer: the file differs from its start, isn't one of the task's read-only tests, and the room isn't finished. A new
    /// file reverts by going; the entry file never goes.
    public bool CanRevert(string path) => RevertPlan(path) is not null;

    private ProjectRevert? RevertPlan(string path)
    {
        if (IsFinished || ProjectStart is not { } start || ProjectFiles is not { } files) return null;
        return ProjectRevert.Plan(path, start, files.Project.Files, files.Entry, Codebase?.Session.ReadOnly);
    }

    /// Revert was asked for: the room asks first.
    public void AskRevert(string path)
    {
        if (!CanRevert(path)) return;
        Finder.RevertAsked = path;
    }

    /// The person said yes: the file as it started. A changed file takes its start as an edit (Ctrl+Z in it brings the work back), a deleted
    /// one comes back, and a new one is deleted. Each goes through the room's own path, so the draft, Run and the work log see it as any edit.
    /// What the project's rules refused is kept in `Finder.RevertProblem`, for the room to say.
    public void RevertFile(string path)
    {
        Finder.RevertAsked = null;
        if (RevertPlan(path) is not { } plan || EditableFiles is not { } files) return;
        if (Finder.DiffPath == path) CloseDiff();
        string text;
        switch (plan)
        {
            case ProjectRevert.Delete:
                Finder.RevertProblem = DeleteItem(path);
                return;
            case ProjectRevert.SetText set:
                text = set.Text;
                files.SetText(text, path);
                ProjectFiles = files;
                Editor.SetFileText(path, text);
                // A file read as formatted text shows what it now holds.
                RenderMarkdownPreviewNow(path);
                break;
            case ProjectRevert.Restore restore:
                text = restore.Text;
                try { files.Restore(path, text); }
                catch (BuildFileProblem problem)
                {
                    Finder.RevertProblem = problem.Message;
                    return;
                }
                ProjectFiles = files;
                Editor.AddFile(path, text);
                Editor.ShowFile(path);
                HoldsTyping(path);
                break;
            default:
                return;
        }
        Codebase?.Session.Edit(path, text);
        NoteBuildEdit();
    }

    /// Where the last run's error points, if it does.
    public BuildErrorLocation? BuildErrorLocation
    {
        get
        {
            if (Build is not { } build || LastResult is not { } last || last.Result.Status == RunResult.StatusType.Passed) return null;
            return OpenGrind.App.BuildErrorLocation.Find(last.Result, build.Files.Project);
        }
    }

    // Running

    public void StartBuildRun(string? path, string? code)
    {
        if (IsRunningCode || IsFinished || Closed || IsSwitchingLanguage || Build is null) return;
        IsRunningCode = true;
        ClearErrorLine();
        CodeTask = PerformBuildRun(path, code);
    }

    private async Task PerformBuildRun(string? path, string? code)
    {
        if (Build is not { } build) return;
        await SyncFilesFromPage();
        // A Ctrl+Enter from the page carries the exact text of the file on screen.
        if (path is not null && code is not null)
        {
            var files = build.Files with { };
            files.SetText(code, path);
            build.Files = files;
        }
        if (build.Format == BuildFormat.Classic && AddClassIfMissing(build))
        {
            IsRunningCode = false;
            return;
        }
        build.Notice = null;
        Editor.ClearErrorHighlights();
        var narrowed = Problem.ForBuildStage(build.Progress.Scope);
        RunResult result;
        try { result = await Runner.Run(build.Files.Project, narrowed, narrowed.Tests); }
        catch (Exception e)
        {
            Log.Error($"Build run failed: {e.Message}");
            result = new RunResult(RunResult.StatusType.InternalError, Language, [], wallTimeMs: 0, message: e.Message);
        }
        RunRecords.Add(new TestRunRecord(AttemptTime, BuildProjectText.Text(build.Files.Project), result));
        ApplyBuildRun(result, narrowed);
        IsRunningCode = false;
        SaveDraftInBackground();
        Log.Notice($"Build run ({RawEnum.Of(build.Format)}): {result.Summary}");
    }

    /// Takes in a finished run: results by stage, the gate, the tally History reads. Public so tests can stand in for the runner.
    public void ApplyBuildRun(RunResult result, ProblemDossier dossier)
    {
        if (Build is not { } build) return;
        var at = AttemptTime;
        build.RunDossier = dossier;
        RunLog.Add(new PracticeRunTally(result, at));
        var progress = build.Progress with { };
        build.LastChange = progress.Record(result, dossier, at);
        build.Progress = progress;
        build.LastRunPassed = result.Status == RunResult.StatusType.Passed;
        // Only a run of every main stage says anything about the whole attempt.
        LastRun = build.Progress.LatestFullRun;
        LastResult = (result, at);
        Runs += 1;
        NoteSolve();
    }

    /// Classic has no class in its file until someone wants to run: the first Run adds it, and runs nothing yet. Returns whether it did.
    private bool AddClassIfMissing(BuildRoom build)
    {
        if (Problem.Signature is not Signature.Design design) return false;
        var entry = build.Files.Entry;
        var text = build.Files.Project.Files.GetValueOrDefault(entry) ?? "";
        if (Regex.IsMatch(text, $@"\b{Regex.Escape(design.Value.ClassName)}\b")) return false;
        var isOnlyTheNote = text.Trim() == BuildRoom.ClassicNote(Language).Trim();
        var code = build.ClassicClassCode(Language);
        var combined = isOnlyTheNote ? code : text.Trim('\n', '\r') + "\n\n" + code;
        var files = build.Files with { };
        files.SetText(combined, entry);
        files.Open(entry);
        build.Files = files;
        Editor.SetFileText(entry, combined);
        Editor.ShowFile(entry);
        build.Notice = $"Added the class the tests call to {entry}. Fill it in, then run.";
        return true;
    }

    // Stages

    /// "Skip this stage": the next one opens, and the attempt can no longer count as solved.
    public void SkipStage()
    {
        if (Build is not { } build || !build.Progress.CanSkip || IsFinished) return;
        var progress = build.Progress with { };
        progress.Skip();
        build.Progress = progress;
        build.LastChange = new BuildProgress.Change.None();
        SaveDraftInBackground();
    }

    /// Classic: the next thing an interviewer would say, once asked.
    public void RevealNext()
    {
        if (Build is not { } build || build.Format != BuildFormat.Classic || build.Revealed >= build.Reveals.Count || IsFinished) return;
        build.Revealed += 1;
        SaveDraftInBackground();
    }

    // Drafts

    /// The editor changed. Saved when it has been still for 2 s, and within 10 s of the first unsaved change.
    public void NoteBuildEdit()
    {
        if (Build is not { Store: not null } build) return;
        var now = Clock.Now;
        var first = build.FirstUnsavedAt ?? now;
        build.FirstUnsavedAt = first;
        build.SaveCancel?.Cancel();
        var wait = Math.Min(2, Math.Max(0, first + 10 - now));
        var cancel = new CancellationTokenSource();
        build.SaveCancel = cancel;
        _ = SaveAfter(wait, cancel.Token);
    }

    private async Task SaveAfter(double seconds, CancellationToken token)
    {
        try { await Task.Delay(TimeSpan.FromSeconds(seconds), token); } catch (OperationCanceledException) { return; }
        if (token.IsCancellationRequested) return;
        SaveDraftInBackground();
    }

    /// Everything a draft keeps beside its files.
    private DraftArguments MakeDraftArguments(BuildRoom build) => new(
        build.Progress.Stage, [.. build.Progress.Skipped], TimerElapsed, build.Format == BuildFormat.Classic ? build.Revealed : null,
        HintsShown.Count == 0 ? null : HintsShown.Count, SolutionStage == SolutionStageType.Shown ? true : null);

    public sealed record DraftArguments(string? Stage, List<string> Skipped, double Elapsed, int? Revealed, int? Hints, bool? SolutionShown);

    public void SaveDraftInBackground()
    {
        if (Build is not { Store: { } store } build || IsFinished) return;
        build.FirstUnsavedAt = null;
        var files = build.Files;
        var generation = store.NextGeneration();
        var arguments = MakeDraftArguments(build);
        var (question, format) = (Problem.Id, build.Format);
        var ui = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
        _ = Task.Run(() =>
        {
            string? reason = null;
            try
            {
                store.Save(files, question, format, arguments.Stage, arguments.Skipped, arguments.Elapsed, arguments.Revealed, arguments.Hints,
                    arguments.SolutionShown, null, generation);
            }
            catch (Exception e)
            {
                Log.Error($"Build draft not saved: {e.Message}");
                reason = e.Message;
            }
            if (ui is null) NoteDraftSave(reason); else ui.TryEnqueue(() => NoteDraftSave(reason));
        });
    }

    /// Saves now, on this thread, from the model's copy: for when there is no time to ask the page (the app is closing). False when the save
    /// failed; `SaveProblem` then says why.
    public bool SaveDraftNow()
    {
        if (Build is not { Store: { } store } build || IsFinished) return true;
        build.SaveCancel?.Cancel();
        build.FirstUnsavedAt = null;
        // Anything Back's question promises to keep: files, stages, reveals, runs, hints, the solution, the timer.
        if (!(HasWork || build.HasProgress || store.Exists(Problem.Id, build.Format, Language))) return true;
        var arguments = MakeDraftArguments(build);
        try
        {
            store.Save(build.Files, Problem.Id, build.Format, arguments.Stage, arguments.Skipped, arguments.Elapsed, arguments.Revealed, arguments.Hints,
                arguments.SolutionShown, null, store.NextGeneration());
            NoteDraftSave(null);
            return true;
        }
        catch (Exception e)
        {
            Log.Error($"Build draft not saved: {e.Message}");
            NoteDraftSave(e.Message);
            return false;
        }
    }

    /// Reads the page, then saves: leaving the room. False when the draft couldn't be saved, so Back keeps the room open and says why.
    public async Task<bool> FlushBuildDraft()
    {
        if (Build is null) return true;
        await SyncFilesFromPage();
        return SaveDraftNow();
    }

    /// "Start over": this format and language back to the start. Other drafts stay.
    public async Task StartOverBuild()
    {
        if (Build is not { } build || IsFinished) return;
        build.SaveCancel?.Cancel();
        build.FirstUnsavedAt = null;
        build.Store?.Clear(Problem.Id, build.Format, Language);
        build.Progress = new BuildProgress(build.Blueprint, build.Format, build.Progress.TestsMissing);
        build.Starter = BuildRoom.StarterFiles(Problem, build.Format, Language, build.Progress.Scope);
        build.Files = build.Starter with { };
        build.Revealed = 0;
        build.RunDossier = null;
        build.LastChange = new BuildProgress.Change.None();
        build.Notice = null;
        LastResult = null;
        LastRun = null;
        ResetTimer();
        await OpenProjectInEditor(build);
    }

    /// Where the project's file on screen opens: where its code goes while it is the starter's own, else the end.
    public static EditorCaret BuildCaret(BuildRoom build)
    {
        var active = build.Files.ActiveFile;
        return EditorDrafts.ProjectCaret(build.Files.Project.Files.GetValueOrDefault(active) ?? "", build.Starter.Project.Files.GetValueOrDefault(active));
    }

    public async Task OpenProjectInEditor(BuildRoom build)
    {
        await Editor.OpenProject(build.Files.Project.Files, build.Files.ActiveFile, build.Starter.Project.Files, BuildCaret(build));
        StartMarkdownPreviews();
        LatestCode = build.Files.Project.Files.GetValueOrDefault(build.Files.Entry) ?? "";
    }

    // Language

    /// `Drafts` decides about asking first by comparing code with a starter. A project is more than one text, so it is told the answer: the
    /// starter when nothing is the candidate's own, and anything else when something is.
    public string BuildCodeForSwitchDecision(BuildRoom build) => build.IsProjectEdited ? "\u0001edited" : Drafts.Starter(Language);

    public async Task PerformBuildLanguageSwitch(CodeLanguage target)
    {
        if (Build is not { } build || !CanSwitchLanguage || target == Drafts.Language) return;
        IsSwitchingLanguage = true;
        try
        {
            await SyncFilesFromPage();
            SaveDraftNow();
            var leaving = build.Files.Project.Files.GetValueOrDefault(build.Files.Entry) ?? "";
            _ = Drafts.SwitchTo(target, leaving, AttemptTime);
            Changed(nameof(Drafts));
            var entry = BuildProject.EntryFile(target, Problem.Signature);
            build.Starter = BuildRoom.StarterFiles(Problem, build.Format, target, build.Progress.Scope);
            // A draft in one language never fills another: no translating.
            build.Files = build.Store?.Load(Problem.Id, build.Format, target, entry)?.Files ?? build.Starter with { };
            build.RunDossier = null;
            await OpenProjectInEditor(build);
            Log.Notice($"Build language switched to {target.DisplayName}");
        }
        finally { IsSwitchingLanguage = false; }
    }
}
