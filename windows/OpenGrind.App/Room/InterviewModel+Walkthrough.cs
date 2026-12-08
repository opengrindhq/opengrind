using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A DSA, SQL or Build walkthrough's code step and Your turn (docs/mac/ui.md § Learn). As the reply that opens the code step starts to
/// play, the solution goes into the editor, read only, and Run is off: it is the teacher's code, so it never reaches their code, their drafts,
/// their project or the code the session reads at the end. A Build lesson's is the reference project, every file in a tab. Code they had typed
/// before the code step is kept when the solution goes up (it counts as work for Back). Your turn, the button or the teacher's tag, brings back
/// what they had kept, else the starter code (a Build lesson's starter files), editable, with Run on. Before the code step it only hands the
/// lesson over: their editor is left as it is.
public sealed partial class InterviewModel
{
    /// Your turn is offered from the code step on, until it is taken.
    public bool OffersYourTurn =>
        IsLive && !HandedOver && Lesson is { YourTurn: false, CodeStep: { } step, Current: { } current } && current >= step;

    /// Run is on: not while the solution is on screen.
    public bool CanRunCode => IsLive && !IsRunningCode && SolutionShown is null;

    /// While a Build lesson's reference project is on screen in another language than theirs: "No C++ version; shown in Python", the reading
    /// pages' words. Null otherwise, and from Your turn on.
    public string? CodeStepNote => CodeStepNoteFor(SolutionShown, BuildFiles?.Project.Language);

    public static string? CodeStepNoteFor(CodeLanguage? reader, CodeLanguage? shown) =>
        reader is { } r && shown is { } s ? BuildSolution.LacksNote(RawEnum.Of(r), RawEnum.Of(s)) : null;

    /// The lesson as the snapshot has it: the code step's reply has started to play, or the lesson was handed over.
    public void Follow(LessonProgress lesson)
    {
        if (Joined is not null) return;
        if (lesson.YourTurn)
        {
            HandOver();
            return;
        }
        if (!IsLive || HandedOver || SolutionShown is not null || lesson.CodeStep is not { } step || lesson.Current is not { } current || current < step)
            return;
        // Set now, so no edit or run slips through while the editor is being filled.
        var language = Drafts.Language;
        SolutionShown = language;
        InOrder(() => PutSolution(language));
    }

    /// A language switch while the solution is on screen: the solution in the new language, at once.
    public Task ShowSolution(CodeLanguage language)
    {
        InOrder(() => PutSolution(language));
        return solutionWork ?? Task.CompletedTask;
    }

    /// The teacher's `[CODE …]` tag reached its word: while the code step's code is on screen, the file it names comes forward in the editor
    /// with the lines in view and marked, in place of the last lines marked. The pane on screen stays as the learner left it. Elsewhere, and
    /// for a file the project hasn't, nothing happens. Your turn takes the mark away with the code.
    public void PointAtCode(CodeLines lines)
    {
        if (SolutionShown is null || HandedOver) return;
        InOrder(() =>
        {
            if (SolutionShown is null || HandedOver) return Task.CompletedTask;
            string? path = null;
            if (BuildFiles is { } current)
            {
                if ((lines.Path is null ? current.ActiveFile : lines.File(current.Project.Files.Keys)) is not { } file)
                {
                    Log.Notice($"The teacher pointed at {lines.Text}, a file the project hasn't");
                    return Task.CompletedTask;
                }
                var files = current with { };
                files.Open(file);
                BuildFiles = files;
                path = file;
            }
            Editor.PointAt(path, lines.First, lines.Last);
            return Task.CompletedTask;
        });
    }

    /// The Your turn button.
    public void TakeYourTurn()
    {
        if (!OffersYourTurn) return;
        // A paused lesson resumes first: Your turn is a move on, not a pause.
        if (IsPausedByLearner) RoomCoverChanged(RoomCover.Pause, open: false);
        editorQueue.Writer.TryWrite(new QueueItem.YourTurn());
        HandOver();
    }

    /// Their own code back (else the starter code), the editor editable and Run on. Once. Before the code step there is nothing to take
    /// back: the editor and the drafts are theirs and stay as they are.
    public void HandOver()
    {
        if (HandedOver) return;
        HandedOver = true;
        InOrder(async () =>
        {
            if (!SolutionPut)
            {
                SolutionShown = null;
                Editor.SetReadOnly(false);
                if (!Panel.BoardOnly) this.ShowPane(PanelPane.Code);
                Log.Notice("Your turn before the code step: their code stays as it is");
                return;
            }
            if (BuildFiles is not null)
            {
                await HandOverProject();
                return;
            }
            await HandOverCode();
        });
    }

    /// Your turn after the solution was shown: the code they had kept, in the language they had it in, else the current language's draft or
    /// starter. The session is told the code now in the editor.
    private async Task HandOverCode()
    {
        KeyValuePair<CodeLanguage, string>? kept = KeptCode.Count > 0 ? KeptCode.First() : null;
        KeptCode = [];
        var language = kept?.Key ?? Drafts.Language;
        var moved = language != Drafts.Language;
        if (moved)
        {
            Drafts.ShowSolution(language, Snapshot.Elapsed);
            Changed(nameof(Drafts));
            Editor.SetLanguage(language);
        }
        var code = kept?.Value ?? Drafts.Code(language);
        await Editor.SetCode(code, Drafts.CaretFor(language, code));
        Editor.SetReadOnly(false);
        SolutionShown = null;
        LastEditedCode = code;
        // After the engine's own Your turn: the code it takes from here on is theirs.
        if (moved) QueueLanguageSwitch(language, code, null);
        else editorQueue.Writer.TryWrite(new QueueItem.Change(code));
        if (!Panel.BoardOnly) this.ShowPane(PanelPane.Code);
        Log.Notice(kept is null ? "Your turn: the starter code is back" : "Your turn: their code is back");
    }

    /// The code on screen, if it is theirs and not the starter, kept before the solution replaces it.
    private async Task KeepTypedCode()
    {
        var code = await CodeSource() ?? LastEditedCode ?? Drafts.Starter(Drafts.Language);
        if (Drafts.IsEdited(code)) KeptCode[Drafts.Language] = code;
    }

    /// A Build lesson's project, if it differs from the starter files, kept before the reference replaces it.
    private async Task KeepTypedProject()
    {
        await BuildProjectOnScreen();
        if (BuildFiles is not { } files) return;
        var starter = StarterFiles().Project.Files;
        var same = files.Project.Files.Count == starter.Count && files.Project.Files.All(f => starter.TryGetValue(f.Key, out var text) && text == f.Value);
        if (!same) KeptProject = files with { };
    }

    /// The starter files the room opened with, every stage's methods in them.
    private BuildFiles StarterFiles() => new(BuildProjectText.Project(State.Problem.StarterCode, Setup.Language, Setup.Problem.Signature));

    private async Task PutSolution(CodeLanguage language)
    {
        if (!IsLive || HandedOver) return;
        if (BuildFiles is not null)
        {
            await PutReference(language);
            return;
        }
        if (!SolutionPut)
        {
            SolutionPut = true;
            await KeepTypedCode();
        }
        var first = SolutionShown == language && language == Drafts.Language;
        if (language != Drafts.Language)
        {
            Drafts.ShowSolution(language, Snapshot.Elapsed);
            Changed(nameof(Drafts));
            Editor.SetLanguage(language);
        }
        SolutionShown = language;
        Editor.SetReadOnly(true);
        await Editor.SetCode(LessonOutline.Solution(Setup.Problem, language) ?? Drafts.Starter(language));
        if (first)
        {
            editorQueue.Writer.TryWrite(new QueueItem.ShowSolution(language));
            // The teacher talks about the code on screen: the code pane comes forward, without taking the keyboard.
            if (!Panel.BoardOnly) Panel.Shown = PanelPane.Code;
            Log.Notice($"The code step: the solution is on screen in {language.DisplayName}, read only");
        }
        else
        {
            // Their code in the new language is its starter until Your turn; the engine knows the solution moved.
            QueueLanguageSwitch(language, Drafts.Starter(language), null);
        }
    }

    /// A Build lesson's code step: the reference project in their editor, read only, every file in a tab. The project on screen
    /// is the teacher's until Your turn, which replaces it with the starter files; nothing of it reaches the session as theirs.
    private async Task PutReference(CodeLanguage language)
    {
        if (LessonOutline.SolutionProject(Setup.Problem, language) is not { } project) return;
        if (!SolutionPut)
        {
            SolutionPut = true;
            await KeepTypedProject();
        }
        SolutionShown = language;
        BuildFiles = new BuildFiles(project);
        Editor.SetReadOnly(true);
        await Editor.OpenProject(project.Files, project.Entry);
        editorQueue.Writer.TryWrite(new QueueItem.ShowSolution(language));
        if (!Panel.BoardOnly) Panel.Shown = PanelPane.Code;
        Log.Notice($"The code step: the reference project is on screen in {project.Language.DisplayName}, read only");
    }

    /// Your turn in a Build lesson: the project they had kept, else the starter files the room opened with, every stage's methods in them
    /// (the session's starter, `ProblemCatalog.BuildRoundStarter` through the last stage), editable.
    private async Task HandOverProject()
    {
        var kept = KeptProject;
        KeptProject = null;
        var starter = StarterFiles();
        var files = kept ?? starter;
        BuildFiles = files;
        await Editor.OpenProject(files.Project.Files, files.ActiveFile,
            caret: EditorDrafts.ProjectCaret(files.Project.Files.GetValueOrDefault(files.ActiveFile) ?? "", starter.Project.Files.GetValueOrDefault(files.ActiveFile)));
        Editor.SetReadOnly(false);
        SolutionShown = null;
        var bundle = BuildProjectText.Text(files.Project);
        LastEditedCode = bundle;
        // After the engine's own Your turn: the project it takes from here on is theirs.
        editorQueue.Writer.TryWrite(new QueueItem.Change(bundle));
        if (!Panel.BoardOnly) this.ShowPane(PanelPane.Code);
        Log.Notice(kept is null ? "Your turn: the starter files are back" : "Your turn: their files are back");
    }

    private void InOrder(Func<Task> work)
    {
        var previous = solutionWork;
        solutionWork = Run();

        async Task Run()
        {
            if (previous is not null) await previous;
            await work();
        }
    }
}
