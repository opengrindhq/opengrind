using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Resume practice: a Codebase practice left unfinished (PracticeModel+Resume.cs) opened again from its question's start sheet or from
/// History, and Start fresh over it, which asks first and throws it away.
public sealed partial class AppModel
{
    /// The newest practice kept on a Codebase question, read from the sessions folder now (a Back a moment ago may not be in History as loaded
    /// yet); null when there is none.
    public async Task<CodebaseKept?> KeptCodebase(string id)
    {
        var store = Store;
        return await Task.Run(() => store.KeptCodebasePractice(id));
    }

    /// Resume practice: the kept practice's room as it was left, in its own format and language, its clock carrying on and its assistant
    /// keeping its chat. A With AI format's assistant is built again now, as Start builds one.
    public async void ResumeCodebase(CodebaseKept kept, CodebaseStartModel? sheet = null)
    {
        if (PracticeOpening is not null || !CanStartSomethingNew) return;
        var id = kept.Attempt.Question;
        PracticeOpening = id;
        if (sheet is not null)
        {
            sheet.IsStarting = true;
            sheet.Failure = null;
        }
        try
        {
            var question = await LoadCodebaseQuestion(id);
            await EnterCodebase(question, kept.Format, CodebaseAssistantModel.Fast, sheet, kept);
        }
        catch (Exception error)
        {
            Log.Error($"Codebase practice on {id} didn't resume: {error.Message}");
            if (sheet is not null && ReferenceEquals(CodebaseStart, sheet))
            {
                sheet.Failure = error.Message;
                sheet.IsStarting = false;
            }
            else
            {
                AppProblem = $"The practice couldn't be resumed: {error.Message}";
            }
        }
        finally { PracticeOpening = null; }
    }

    /// History's Resume: the start sheet isn't needed, the kept practice already says how it runs.
    public void ResumeCodebase(SessionHistoryEntry entry)
    {
        if (SessionStore.Kept(entry) is not { } kept)
        {
            AppProblem = "This practice can't be resumed: its files are missing or damaged.";
            return;
        }
        ResumeCodebase(kept);
    }

    /// Start fresh over a kept practice, once the sheet has asked: every practice kept on the question is thrown away (a language's Start over
    /// keeps one per language), then the sheet starts as Start does.
    public async Task DiscardKeptCodebase(CodebaseStartModel sheet)
    {
        if (sheet.Kept is not { } kept) return;
        var store = Store;
        var question = kept.Attempt.Question;
        try
        {
            foreach (var each in await Task.Run(() => store.KeptCodebasePractices(question))) store.Delete(each.Entry.Id);
            if (Directory.Exists(kept.Entry.Directory)) store.Delete(kept.Entry.Id);
        }
        catch (Exception error)
        {
            sheet.Failure = $"The unfinished practice couldn't be thrown away: {error.Message}";
            return;
        }
        Log.Notice($"Kept Codebase practice on {kept.Attempt.Question} thrown away for a fresh start");
        sheet.Kept = null;
        sheet.AsksToDiscard = false;
        _ = ReloadHistory();
    }
}
