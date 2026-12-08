using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Codebase practice kept to resume. Back, quitting and a crash leave it unfinished rather than ending it: the session directory holds
/// the attempt as it stands (`SessionStore.KeepCodebasePractice`), kept again a moment after each change, and Resume practice opens the room
/// on it again. Finish saves into the same directory, so the report, the review and the work log read the whole practice.
public sealed partial class PracticeModel
{
    /// Leaving keeps this room to resume rather than ending it: a Codebase practice only (`CodebaseResume.Keeps` says why).
    public bool KeepsToResume => Codebase is not null && OpenGrind.Session.CodebaseResume.Keeps(CodebaseInterview is not null, Assessment is not null);

    /// What `resume.json` keeps now (Swift's `codebaseResume()`: the type has that name here).
    public CodebaseResume? CodebaseResumeNow()
    {
        if (Codebase is not { } codebase) return null;
        var session = codebase.Session;
        return new CodebaseResume(
            session.Progress.OpenCount, session.Phases.Count, AttemptTime, [.. session.Progress.Passed], [.. codebase.Files.OpenFiles],
            codebase.Files.ActiveFile, new Dictionary<string, string>(codebase.AnswerDrafts), new Dictionary<string, string>(session.RevealedKeys),
            [.. MarkdownPreviews.Shown.Order(StringComparer.Ordinal)], [.. HelpSessions], codebase.KickoffClosed || codebase.HasStarted);
    }

    /// Keeps the practice as it is now, when it keeps at all and has anything in it. False when the keep failed (`SaveProblem` says why);
    /// true otherwise, a keep with nothing to keep included.
    public bool KeepCodebaseNow()
    {
        KeepTask?.Cancel();
        KeepTask = null;
        if (!KeepsToResume || Codebase is not { } codebase || Store is not { } store || IsFinished || Closed || !HasWork || CodebaseResumeNow() is not { } resume)
            return true;
        try
        {
            KeptDirectory = store.KeepCodebasePractice(
                codebase.Session.Attempt(), resume, codebase.Question, StartedAt, Settings.Interview.CandidateName, Settings, KeptDirectory);
            NoteDraftSave(null);
            return true;
        }
        catch (Exception error)
        {
            Log.Error($"Codebase practice not kept: {error.Message}");
            NoteDraftSave(error.Message);
            return false;
        }
    }

    /// Keeps the practice again once the work pauses: after an edit, a run, an answer or a reply.
    public void ScheduleCodebaseKeep()
    {
        if (!KeepsToResume || Store is null || IsFinished || Closed || KeepPause is not { } pause) return;
        KeepTask?.Cancel();
        var cancel = new CancellationTokenSource();
        KeepTask = cancel;
        _ = KeepAfter(pause, cancel.Token);
    }

    private async Task KeepAfter(TimeSpan pause, CancellationToken token)
    {
        try { await Task.Delay(pause, token); } catch (OperationCanceledException) { return; }
        if (token.IsCancellationRequested) return;
        KeepCodebaseNow();
    }

    /// Reads the page, then keeps: Back and quitting. Help on is ended first and saved as its own session, so the kept practice lists it.
    /// False when the keep failed.
    public async Task<bool> FlushCodebaseKeep()
    {
        if (!KeepsToResume || IsFinished) return true;
        await SyncCodebaseFromPage();
        await EndCodebaseHelp();
        return KeepCodebaseNow();
    }

    /// The Markdown files a kept practice read as text, read as text again; the rest show their source.
    public void RestoreReading(List<string> reading)
    {
        if (ProjectFiles is not { } files) return;
        var wanted = reading.Where(files.Project.Files.ContainsKey).ToHashSet();
        foreach (var path in MarkdownPreviews.Shown.Where(p => !wanted.Contains(p)).ToList())
        {
            MarkdownPreviews.ShowSource(path);
            Editor.SetPreview(path, null);
        }
        foreach (var path in wanted.Order(StringComparer.Ordinal))
            if (!MarkdownPreviews.IsShown(path) && MarkdownPreviews.Toggle(path))
                Editor.SetPreview(path, MarkdownHTML.Render(files.Project.Files.GetValueOrDefault(path) ?? ""));
        Changed(nameof(MarkdownPreviews));
    }
}
