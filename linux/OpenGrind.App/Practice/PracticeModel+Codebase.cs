using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The Practice room for a Codebase question. The rules are `CodebaseSession`'s; this keeps it in step with the editor
/// page, so the work log has every open, edit, paste and copy, and the files it runs are the ones on screen.
public sealed partial class PracticeModel
{
    // Files

    /// Every file the page has, into the session and the tree: never the debounced feed, when the page can be asked. A file that changed
    /// since the last edit line becomes one.
    public async Task SyncCodebaseFromPage()
    {
        if (Codebase is not { } codebase || Closed || await ProjectSource() is not { } texts) return;
        foreach (var (path, text) in texts)
            if (!codebase.Session.Project.Files.TryGetValue(path, out var known) || known != text) CodebaseEdited(path, text);
    }

    /// The page reported a file's text.
    public void CodebaseEdited(string path, string text)
    {
        if (Codebase is not { } codebase || IsFinished) return;
        var files = codebase.Files with { };
        files.SetText(text, path);
        codebase.Files = files;
        codebase.Session.Edit(path, text);
        codebase.Touch();
        ScheduleCodebaseKeep();
    }

    /// The page reported a paste: the session decides whether it was the assistant's.
    public void CodebasePasted(string pasted, string path, string code)
    {
        if (Codebase is not { } codebase || IsFinished) return;
        var files = codebase.Files with { };
        files.SetText(code, path);
        codebase.Files = files;
        codebase.Session.Paste(pasted, path, code);
        codebase.Touch();
        ScheduleCodebaseKeep();
    }

    /// The tests view in place of the editor, or the file it covered.
    public void ShowCodebaseTests(bool shown)
    {
        // An app task's tests are files in the tree: there is no tests view to show.
        if (Codebase is not { } codebase || (shown && codebase.Session.Question.IsApp)) return;
        codebase.ShowsTests = shown;
        if (!shown) Editor.Focus();
    }

    // Run and Submit

    /// While the session works (a run, a reply, a judge), the views are told a few times a second: the session is a plain class and tells no
    /// one itself, and a reply grows as it streams.
    private async Task Pulse(CodebaseRoom codebase, Func<bool> busy)
    {
        while (busy())
        {
            codebase.Touch();
            await Task.Delay(80);
        }
        codebase.Touch();
    }

    /// Run: the open phases' tests. A Ctrl+Enter from the page carries the exact text of the file on screen.
    public void StartCodebaseRun(string? path, string? code)
    {
        if (Codebase is not { } codebase || IsRunningCode || IsFinished || Closed) return;
        IsRunningCode = true;
        CodeTask = PerformCodebaseRun(codebase, path, code);
    }

    private async Task PerformCodebaseRun(CodebaseRoom codebase, string? path, string? code)
    {
        try
        {
            await SyncCodebaseFromPage();
            if (path is not null && code is not null) CodebaseEdited(path, code);
            Editor.ClearErrorHighlights();
            codebase.JustOpened = null;
            var running = codebase.Session.Run();
            var pulse = Pulse(codebase, () => !running.IsCompleted);
            var run = await running;
            await pulse;
            if (run is null) return;
            CodebaseInterview?.Ran(run);
            CodebaseHelp?.Ran(run);
            LastResult = (run.Result, AttemptTime);
            // Kept as the room showed it, for a help session's seed: a hidden or large test only as its phase.
            RunRecords.Add(new TestRunRecord(AttemptTime, BuildProjectText.Text(codebase.Session.Project), InterviewEngine.CodebaseAnonymous(run.Result, run.Dossier)));
            Runs += 1;
            codebase.JustOpened = run.Opened is { } opened ? codebase.Question.Phase(opened) : null;
            Log.Notice($"Codebase run ({RawEnum.Of(codebase.Format)}): {run.Result.Summary}");
        }
        catch (Exception error)
        {
            Log.Error($"Codebase run failed: {error}");
        }
        finally
        {
            IsRunningCode = false;
            codebase.Touch();
            ScheduleCodebaseKeep();
        }
    }

    /// Assessment's Submit: every hidden test. Shown as a count, with no test's values.
    public void SubmitCodebase()
    {
        if (Codebase is not { } codebase || !codebase.Format.Submits || codebase.IsSubmitting || IsRunningCode || IsFinished) return;
        codebase.IsSubmitting = true;
        IsRunningCode = true;
        CodeTask = PerformCodebaseSubmit(codebase);
    }

    private async Task PerformCodebaseSubmit(CodebaseRoom codebase)
    {
        try
        {
            await SyncCodebaseFromPage();
            codebase.SubmitProblem = null;
            try
            {
                var submitting = codebase.Session.Submit();
                var pulse = Pulse(codebase, () => !submitting.IsCompleted);
                var run = await submitting;
                await pulse;
                Log.Notice($"Codebase submit: {run.Result.Summary}");
            }
            catch (Exception error)
            {
                codebase.SubmitProblem = error.Message;
            }
        }
        finally
        {
            codebase.IsSubmitting = false;
            IsRunningCode = false;
            codebase.Touch();
        }
    }

    /// Where the last run's error points, in a Codebase project.
    public BuildErrorLocation? CodebaseErrorLocation
    {
        get
        {
            if (Codebase is not { } codebase || codebase.Session.LastRun is not { } run || run.Result.Status == RunResult.StatusType.Passed) return null;
            // Only the compiler's or the loader's own message: a hidden test's error could say what it held.
            if (run.Result.Message is not { } message) return null;
            return BuildErrorLocation.Find(message, codebase.Session.Project);
        }
    }

    // The assistant

    /// Sends what is typed with what its chips attach: Ctrl+K's lines (the prompt says which) or the open file, @ files and a failing
    /// test. The files go as they are on the page now.
    public void AskAssistant()
    {
        if (Codebase is not { } codebase || codebase.Session.IsAsking || IsFinished) return;
        var text = codebase.Prompt.Trim();
        if (text.Length == 0) return;
        var sent = CodebaseExplain.Prompt(text, codebase.PromptLines);
        var around = codebase.ActiveFile is null ? null : Cursor?.Line;
        var attaching = codebase.Context.Attachments(codebase.ActiveFile, around, codebase.Session.Project);
        codebase.Prompt = "";
        codebase.ChangeContext(c => c.Sent());
        codebase.AskProblem = null;
        _ = PerformAsk(codebase, sent, attaching);
    }

    private async Task PerformAsk(CodebaseRoom codebase, string text, List<CodebaseAttachment> attaching)
    {
        await SyncCodebaseFromPage();
        try
        {
            var asking = codebase.Session.Ask(text, attaching);
            var pulse = Pulse(codebase, () => !asking.IsCompleted);
            try { await asking; }
            finally { await pulse; }
        }
        catch (Exception error)
        {
            codebase.AskProblem = error.Message;
            Log.Error($"Codebase assistant: {error.Message}");
        }
        codebase.Touch();
        ScheduleCodebaseKeep();
    }

    /// Continue, under a reply that was cut short: the assistant carries on from where it stopped, into the same reply.
    public void ContinueAssistant()
    {
        if (Codebase is not { } codebase || codebase.Session.IsAsking || codebase.IsContinuing || IsFinished) return;
        codebase.AskProblem = null;
        codebase.IsContinuing = true;
        _ = PerformContinue(codebase);
    }

    private async Task PerformContinue(CodebaseRoom codebase)
    {
        try
        {
            await SyncCodebaseFromPage();
            try
            {
                var asking = codebase.Session.ContinueReply();
                var pulse = Pulse(codebase, () => !asking.IsCompleted);
                try { await asking; }
                finally { await pulse; }
            }
            catch (Exception error)
            {
                codebase.AskProblem = error.Message;
                Log.Error($"Codebase assistant, continuing: {error.Message}");
            }
        }
        finally
        {
            codebase.IsContinuing = false;
            codebase.Touch();
            ScheduleCodebaseKeep();
        }
    }

    /// Copy on a reply's code block: onto the pasteboard, and into the work log.
    public void CopyFromAssistant(int turn, int block)
    {
        if (Codebase is not { } codebase || codebase.Session.Copy(turn, block) is not { } text) return;
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } win }
            && TopLevel.GetTopLevel(win)?.Clipboard is { } clipboard)
        {
            _ = CopyTextSafe(clipboard, text);
        }
        codebase.Copied = (turn, block);
        ScheduleCodebaseKeep();
    }

    private static async Task CopyTextSafe(Avalonia.Input.Platform.IClipboard clipboard, string text)
    {
        try { await clipboard.SetTextAsync(text); }
        catch (Exception ex) { Log.Error($"Copy to clipboard failed: {ex.Message}"); }
    }

    public void ChooseAssistantModel(CodebaseAssistantModel model)
    {
        if (Codebase is not { } codebase) return;
        try { codebase.Session.Choose(model); } catch (Exception error) { codebase.AskProblem = error.Message; }
        codebase.Touch();
        ScheduleCodebaseKeep();
    }

    // Help

    /// Help's teacher joined: it sits at the right while help is on, and hears every work log line and run from now.
    public void JoinCodebaseHelp(CodebaseInterviewLink link)
    {
        FirstHelpAt ??= AttemptTime;
        CodebaseHelp = link;
        IsHelpOn = true;
    }

    /// Turn off help, and Finish and Back with help on: the teacher leaves, the help session is saved as kind help, and the attempt lists it.
    /// The project, the work log and the phases were the room's all along, so nothing comes back. The ending is a task kept on the room
    /// (`CodebaseHelpEnding`) until the session is saved and listed: a Finish, Back or quit while it runs waits for it, so the attempt never
    /// saves without its help session.
    public async Task EndCodebaseHelp()
    {
        if (CodebaseHelpEnding is { } ending)
        {
            await ending;
            return;
        }
        if (CodebaseHelp is not { } link) return;
        var problemID = Problem.Id;
        var task = Ending(link, problemID);
        CodebaseHelpEnding = task;
        CodebaseHelp = null;
        IsHelpOn = false;
        await task;
        Editor.Focus();
    }

    private async Task<string?> Ending(CodebaseInterviewLink link, string problemID)
    {
        var saved = await link.EndHelp();
        HelpSessionSaved(saved);
        CodebaseHelpEnding = null;
        if (saved is null) Log.Error($"The help session wasn't saved on {problemID}");
        return saved;
    }

    /// Help is on, or still ending: either way the attempt is with help.
    public bool CodebaseHelpLive => CodebaseHelp is not null || CodebaseHelpEnding is not null;

    /// Ctrl+K with lines selected (With AI): the assistant opens with its field ready and the lines as a chip in it. The prompt says
    /// which lines, and the lines go with it, in place of the open file. The room's screen shows the column, out of the strip, when the
    /// room asks for the field (`PracticeScreen.AssistantAsked`).
    public void AskAboutSelection()
    {
        if (Codebase is not { } codebase || !codebase.Format.WithAI || IsFinished || codebase.Selection is not { } lines) return;
        // Their text now: lines typed above them before the prompt goes don't move what is sent.
        codebase.ChangeContext(c => c.Pick(lines, codebase.Session.Project));
        OpenAssistantForPrompt();
    }

    /// A failing test's Ask (With AI): the failure as a chip in the assistant's field and a short question in it, for the person
    /// to change before sending. The assistant sees no run by itself; this is how one reaches it.
    public void AskAboutFailure(CodebaseFailureNote note)
    {
        if (Codebase is not { } codebase || !codebase.Format.WithAI || IsFinished) return;
        codebase.ChangeContext(c => c.Failure = note);
        // A half-typed prompt stays; the question goes in only an empty field.
        codebase.Prompt = CodebasePromptContext.AskPrompt(codebase.Prompt, note);
        OpenAssistantForPrompt();
    }

    /// A file picked in the @ picker: a chip in the field, and the @ and its letters out of the words.
    public void AttachMention(string path)
    {
        if (Codebase is not { } codebase) return;
        codebase.ChangeContext(c => c.Add(path));
        codebase.Prompt = CodebasePromptContext.DroppingMention(codebase.Prompt);
        codebase.MentionPick = 0;
        codebase.WantsPromptFocus = true;
    }

    /// The assistant opens with its field ready.
    private void OpenAssistantForPrompt()
    {
        if (Codebase is not { } codebase) return;
        codebase.WantsPromptFocus = true;
    }

    // Explain

    /// Submit under the questions: every answer saved at once, in order (each as `SaveExplainAnswer` saves one), which opens the next
    /// phase. Off until each question has text.
    public void SubmitExplainAnswers()
    {
        if (Codebase is not { } codebase || IsFinished || !codebase.AnswersDue || codebase.AnsweredCount != codebase.QuestionCount) return;
        codebase.KeyProblem = null;
        try { codebase.SubmitAnswers(); } catch (Exception error) { codebase.KeyProblem = error.Message; }
        codebase.Touch();
        ScheduleCodebaseKeep();
    }

    /// Saves a typed answer, after Submit. On your own may then show the key.
    public void SaveExplainAnswer(string id)
    {
        if (Codebase is not { } codebase || IsFinished) return;
        var text = codebase.AnswerDrafts.GetValueOrDefault(id) ?? codebase.Session.Progress.Answers.GetValueOrDefault(id) ?? "";
        try { codebase.Session.Answer(id, text); } catch (Exception error) { codebase.KeyProblem = error.Message; }
        codebase.Touch();
        ScheduleCodebaseKeep();
    }

    /// Ctrl+Enter in an answer: while the answers are due, on to the next question with no text, or Submit once each has one; after Submit,
    /// it saves this answer.
    public void ExplainCommandReturn(string id)
    {
        if (Codebase is not { } codebase || IsFinished) return;
        if (!codebase.AnswersDue)
        {
            SaveExplainAnswer(id);
            return;
        }
        if (codebase.AnsweredCount == codebase.QuestionCount)
        {
            SubmitExplainAnswers();
            return;
        }
        if (CodebaseExplain.NextUnanswered(id, codebase.QuestionIDs, [.. codebase.AnsweredIDs]) is { } next) codebase.OpenCard(next);
    }

    /// Typed answers a Finish would lose: each one with text that isn't saved as it reads, saved, so the attempt keeps it.
    public void KeepExplainDrafts()
    {
        if (Codebase is not { } codebase) return;
        foreach (var id in codebase.AnsweredIDs)
        {
            if (codebase.AnswerDrafts.GetValueOrDefault(id) is not { } draft || draft == codebase.Session.Progress.Answers.GetValueOrDefault(id)) continue;
            try { codebase.Session.Answer(id, draft); } catch { }
        }
    }

    /// Ctrl+L: the selected lines cited at the end of the open answer (`zone.py 40–43`), with the questions on screen.
    public void CiteSelection()
    {
        if (Codebase is not { } codebase || IsFinished || codebase.Selection is not { } lines || codebase.OpenQuestion is not { } id) return;
        codebase.SetDraft(id, CodebaseExplain.Cite(lines, codebase.AnswerTexts.GetValueOrDefault(id) ?? ""));
        codebase.OpenCard(id);
        codebase.ChooseTab(CodebaseTaskTab.Questions);
    }

    /// A citation's chip: its file, with the cited lines selected.
    public void OpenCitation(CodebaseLines lines)
    {
        if (Codebase is not { } codebase || !codebase.Session.Project.Files.ContainsKey(lines.Path) || EditableFiles is not { } files) return;
        files.Open(lines.Path);
        ProjectFiles = files;
        codebase.ShowsTests = false;
        codebase.Session.Open(lines.Path);
        Panel.Shown = PanelPane.Code;
        ShowMarkdownSource(lines.Path);
        Editor.SelectLines(lines.Path, lines.First, lines.Last);
        HoldsTyping(lines.Path);
    }

    /// A citation in an assistant reply, or a lookup's line: its file, with the cited lines in view and tinted.
    public void OpenAssistantCitation(CodebaseCitation citation)
    {
        if (Codebase is not { } codebase || !codebase.Session.Project.Files.ContainsKey(citation.Path) || EditableFiles is not { } files) return;
        files.Open(citation.Path);
        ProjectFiles = files;
        codebase.ShowsTests = false;
        codebase.Session.Open(citation.Path);
        Panel.Shown = PanelPane.Code;
        ShowMarkdownSource(citation.Path);
        Editor.RevealRange(citation.Path, citation.First, citation.Last);
        HoldsTyping(citation.Path);
    }

    /// Reveal, after an answer (On your own only): the key from what the room holds back, loaded now.
    public async void RevealExplainKey(string id)
    {
        if (Codebase is not { } codebase) return;
        codebase.KeyProblem = null;
        try
        {
            if (await codebase.Session.RevealKey(id) is null) codebase.KeyProblem = "This question has no key to show.";
        }
        catch (Exception error)
        {
            codebase.KeyProblem = $"The key couldn't be loaded: {error.Message}";
        }
        codebase.Touch();
        ScheduleCodebaseKeep();
    }

    // Finishing

    /// A Codebase attempt's Finish: the page's files into the session, the judge's run of every test of the open phases (hidden ones too,
    /// which no run of the round judged), then the attempt with its work log and that verdict, saved as History keeps every practice
    /// (`SessionStore.SaveCodebasePractice`). An assessment's verdict is its Submit: Finish submits first if it wasn't, and nothing more
    /// runs after it.
    private async Task<string?> FinishCodebase()
    {
        if (Codebase is not { } codebase) return null;
        await SyncCodebaseFromPage();
        if (IsFinished) return SavedSessionID;
        KeepExplainDrafts();
        IsFinished = true;
        Editor.SetReadOnly(true);
        // An Interview ends here with no report of its own: the attempt's page writes the Codebase report from the work log.
        if (CodebaseInterview is { } link) await link.End();
        // Help leaves first and is saved as its own session, so the attempt counts as with help.
        await EndCodebaseHelp();
        if (!HasWork || Store is not { } store) return null;
        if (codebase.Format.Submits ? codebase.Session.Submission is null : codebase.Session.Verdict is null)
        {
            codebase.IsJudging = true;
            IsRunningCode = true;
            try
            {
                var judging = codebase.Session.Finish();
                var pulse = Pulse(codebase, () => !judging.IsCompleted);
                try { await judging; }
                finally { await pulse; }
            }
            finally
            {
                codebase.IsJudging = false;
                IsRunningCode = false;
            }
        }
        // The card shows only for a Finish that passed every task and was saved: a failed save or a later Finish not all done clears it.
        var judgedDone = CodebaseInterview is null && Assessment is null && codebase.Session.IsJudgedDone;
        var solvedAt = new SolvedAt(Runs, AttemptTime);
        var attempt = codebase.Session.Attempt();
        var question = codebase.Question;
        var (started, name, interview, settings) = (StartedAt, Settings.Interview.CandidateName, CodebaseInterview is not null, Settings);
        var helped = HelpSessions.ToList();
        var run = Assessment?.Mark(2);
        // A practice kept to resume is finished where it was kept, and no keep still waiting comes after it.
        KeepTask?.Cancel();
        var kept = KeptDirectory;
        try
        {
            var directory = await Task.Run(() => store.SaveCodebasePractice(attempt, question, started, null, name, settings, interview, helped, run, kept));
            SavedSessionID = directory.Id;
            SaveProblem = null;
            Solved = judgedDone ? Solved ?? solvedAt : null;
            Log.Notice($"Codebase practice saved: {directory.Id}");
        }
        catch (Exception error)
        {
            Solved = null;
            SaveProblem = $"The attempt couldn't be saved: {error.Message}";
            Log.Error($"Codebase practice save failed: {error.Message}");
            IsFinished = false;
            HoldsTyping(ProjectFiles?.ActiveFile ?? "");
        }
        Changed(nameof(SavedSessionID));
        return SavedSessionID;
    }
}
