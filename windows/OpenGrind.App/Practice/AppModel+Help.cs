using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Help when stuck, for any place that is an `IHelpedAttempt` (the coding and Build practice rooms, the system design page, a card, a story): Ask Sam
/// opens the start sheet, its Start puts Learn's room over the place with help on, and Turn off help, Back or Finish puts it back.
/// The place itself never reaches a model: only the sheet's Start does, through the same `SetupModel` Learn starts with.
public sealed partial class AppModel
{
    /// Whether Ask Sam is offered on this attempt now: it accepts help (not finished, help not already on, a round to teach) and
    /// is in the catalog.
    public bool OffersHelp(IHelpedAttempt attempt) => attempt.AcceptsHelp && HelpEntry(attempt) is not null;

    /// The catalog's entry for the question help joins. A system design question's is made from its listing, as Learn's setup
    /// makes it (`StartSystemDesignSession`): the catalog database may not list it.
    public CatalogEntry? HelpEntry(IHelpedAttempt attempt) => attempt.HelpDesign?.CatalogEntry ?? Entry(attempt.HelpQuestionID);

    /// Ask Sam: the start sheet, every time, with the last way of talking picked. Asked from the place on screen only.
    public void AskForHelp(IHelpedAttempt attempt)
    {
        if (Interview is not null || (Practice is not null && !ReferenceEquals(Practice, attempt)) || HelpStart is not null || HoldsRoomActions
            || !OffersHelp(attempt)) return;
        if (HelpEntry(attempt) is not { } entry) return;
        HelpStart = new SetupModel(this, entry, isRandom: attempt.HelpIsRandom, designLevel: attempt.HelpDesign?.Difficulty, help: attempt);
    }

    /// The sheet closed without starting: a start under way is given up, and nothing was spent.
    public async Task CloseHelpStart()
    {
        if (HelpStart is not { } sheet) return;
        HelpStart = null;
        sheet.MarkDiscarded();
        await sheet.Discard();
    }

    /// The attempt as it stands, with what History has of the question: earlier help on it (this attempt's too) to continue from,
    /// and each earlier attempt.
    public async Task<HelpSeed> HelpSeed(IHelpedAttempt attempt)
    {
        var question = attempt.HelpQuestionID;
        var ids = HelpHistory.EarlierSessions(History, question).Select(e => e.Id).ToList();
        ids.AddRange(attempt.HelpSessions.Where(id => !ids.Contains(id)));
        var store = Store;
        var earlier = await Task.Run(() => ids
            .Select(id =>
            {
                try { return store.Load(id).Transcript; }
                catch { return null; }
            })
            .OfType<List<TranscriptEntry>>()
            .Where(transcript => transcript.Count > 0)
            .Select(transcript => new OpenGrind.Core.HelpSeed.EarlierHelp(transcript))
            .ToList());
        return await attempt.HelpSeed(earlier, HelpHistory.Past(History, question));
    }

    /// Whether a started help session may still go over `attempt`: it is still the place on screen, still taking help, and no room
    /// has come over it since Start was pressed.
    public bool CanEnterHelp(IHelpedAttempt attempt) =>
        Interview is null && AttemptUnderHelp is null && attempt.AcceptsHelp && (attempt is not PracticeModel || ReferenceEquals(Practice, attempt));

    /// The sheet's Start went through: the help room goes over the attempt, which waits under it. The hints and the solution are
    /// one ladder both ways from here.
    public void EnterHelp(InterviewModel room, IHelpedAttempt attempt)
    {
        var session = room.Session;
        HelpJoinMark = attempt is PracticeModel practice ? (practice.Runs, practice.Drafts.Language) : null;
        attempt.HelpJoined(new HelpLink(
            HintShown: level => _ = session.HintShown(level),
            SolutionShown: () => _ = session.SolutionShown()));
        var weak = new WeakReference<IHelpedAttempt>(attempt);
        var window = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
        session.SetHintObserver(level =>
        {
            if (!weak.TryGetTarget(out var target)) return;
            // Told from the session's own thread: the place hears it on the window's.
            if (window is null || window.HasThreadAccess) target.HintGiven(level);
            else window.TryEnqueue(() => target.HintGiven(level));
        });
        room.HelpActions = new HelpRoomActions(
            TurnOff: () => _ = TurnOffHelp(),
            Finish: () => _ = FinishPracticeWithHelp());
        Log.Notice($"Help joined {attempt.HelpQuestionID} ({Format.Mode(room.Setup.Mode)})");
        ShowHelpRoom(room, attempt);
    }

    /// The sheet's Start went through on a Codebase room: the teacher joins the room itself, at the right, as the Codebase Interview's
    /// interviewer does. The room runs the tests and keeps the work log; the teacher hears both.
    public void EnterCodebaseHelp(InterviewSession session, PracticeModel practice)
    {
        if (practice.Codebase is not { } codebase) return;
        HelpStart = null;
        var link = new CodebaseInterviewLink(session, codebase.Session, isHelp: true);
        practice.JoinCodebaseHelp(link);
        Log.Notice($"Help joined {practice.Problem.Id} in its Codebase room");
    }

    /// Turn off help in a Codebase room: the teacher leaves the right panel and its session is saved.
    public async Task TurnOffCodebaseHelp(PracticeModel practice)
    {
        await practice.EndCodebaseHelp();
        Log.Notice($"Help turned off on {practice.Problem.Id}");
        _ = ReloadHistory();
    }

    /// Turn off help (and Back, and the failure card's Back to practice): the place again, with the code, every language's draft,
    /// a Build project's files and the drawing as they are now. The help session is ended and saved as kind help, with no summary.
    /// The turn-off is a task kept in `HelpTurnOff`, which Finish and quit await; a second call while it runs waits and returns null.
    /// `steppingOn` lets a pass made in the help room step a list's question on, once the practice is back; Finish and quit don't.
    /// Returns the attempt.
    public async Task<IHelpedAttempt?> TurnOffHelp(bool steppingOn = true)
    {
        if (HelpTurnOff is { } running)
        {
            await running;
            return null;
        }
        if (Interview is not { IsHelp: true } room || AttemptUnderHelp is not { } attempt) return null;
        var task = EndHelp(room, attempt, steppingOn);
        HelpTurnOff = task;
        try { return await task; }
        finally
        {
            if (HelpTurnOff == task) HelpTurnOff = null;
        }
    }

    private async Task<IHelpedAttempt?> EndHelp(InterviewModel room, IHelpedAttempt attempt, bool steppingOn)
    {
        var code = await room.CodeSource();
        var files = room.BuildFiles;
        var scene = room.Board.HasDrawn ? await room.Board.CurrentScene() : null;
        room.IsLeaving = true;
        room.HandBackEditor();
        room.HelpActions = null;
        room.Session.SetHintObserver(null);
        ClearHelpRoom();
        await attempt.HelpEnded(new HelpHandback(room.Drafts, code, files, scene));
        // The session reads the code on screen as it ends: the same editor, now the attempt's.
        string? saved = null;
        try
        {
            saved = (await room.Session.End(generateReport: false)).Directory?.Id;
        }
        catch (Exception error)
        {
            Log.Error($"Ending the help session failed: {error.Message}");
        }
        saved ??= room.SessionDirectoryID;
        attempt.HelpSessionSaved(saved);
        if (saved is null)
        {
            // The attempt can't list it, and so can't count as with help: said, not silent.
            Log.Error($"The help session wasn't saved on {attempt.HelpQuestionID}");
            AppProblem = "The help session couldn't be saved, so this attempt won't show it.";
        }
        room.Close();
        Log.Notice($"Help turned off on {attempt.HelpQuestionID}");
        _ = ReloadHistory();
        if (attempt is PracticeModel practice && HelpJoinMark is { } mark)
        {
            HelpJoinMark = null;
            await CatchUp(practice, mark, steppingOn);
        }
        return attempt;
    }

    /// What the practice's screen does as it happens (a pass steps a list on, the language is remembered) didn't see what was done
    /// in the help room, where that screen wasn't showing: it is applied once, as help leaves.
    private async Task CatchUp(PracticeModel practice, (int Runs, CodeLanguage Language) since, bool steppingOn)
    {
        if (practice.Drafts.Language != since.Language && practice.Drafts.Language != CodeLanguage.Sql)
        {
            UpdateSettings(s => s.Interview.Language = practice.Drafts.Language);
        }
        if (!steppingOn || practice.Runs == since.Runs) return;
        if (practice.LastRunSolves) await PracticePassed(practice);
    }

    /// Finish in the help room: help off, then the practice's own Finish. A place with no attempt has nothing
    /// more to finish.
    public async Task FinishPracticeWithHelp()
    {
        if (await TurnOffHelp(steppingOn: false) is not PracticeModel) return;
        await FinishPractice();
    }
}
