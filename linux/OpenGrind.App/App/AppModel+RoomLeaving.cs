using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What Back asks before it leaves a room where something was done: the sheet's words.
public sealed record RoomLeaveWords(string Title, string Message, string Stay, string Leave = "Leave")
{
    /// Practice: the attempt is saved as Finish would save it, and counts as `status` says.
    public static RoomLeaveWords ForPractice(QuestionStatus status) =>
        new("Leave this practice?", $"The practice ends. What you wrote is saved to History, and this attempt counts as {status.Title}.", "Keep practising");

    /// An online assessment: what was done is saved, and the part not reached is never started.
    public static readonly RoomLeaveWords Assessment = new("Leave the online assessment?", "What you've done is saved; the rest isn't started.", "Keep going");

    /// A Codebase practice: it is kept as it stands, unfinished, as quitting keeps it, and Resume practice opens it again.
    public static readonly RoomLeaveWords CodebaseKept = new("Leave this practice?",
        "Your practice is kept as it is: Resume practice on the question opens it again where you left it. It counts once you finish.", "Keep practising");

    /// A Build question: the project is kept as a draft, as quitting keeps it.
    public static readonly RoomLeaveWords Build = new("Leave this question?",
        "Your files are kept as a draft, and Continue opens them again. Nothing goes to History until you finish.", "Keep working");

    /// An interview or a Learn session: it ends early, as End would end it, without its report or summary for now. A reply still in the field
    /// was never sent, so it isn't saved: the sheet says so, and Keep going lets it be sent.
    public static RoomLeaveWords ForInterview(bool learn, QuestionStatus counting, bool unsentReply = false)
    {
        var session = learn ? "session" : "interview";
        var writeUp = learn ? "summary" : "report";
        return new RoomLeaveWords(
            learn ? "End the session and leave?" : "End the interview and leave?",
            $"The {session} ends. What you said and wrote is saved to History, and this {session} counts as {counting.Title}. "
                + (unsentReply ? "The reply you haven't sent isn't kept. " : "")
                + $"You can write the {writeUp} later from History.",
            "Keep going", "End and leave");
    }
}

/// What Back does in a room: leave at once, or ask first.
public abstract record RoomLeaveRequest
{
    private RoomLeaveRequest() { }
    public sealed record Now : RoomLeaveRequest;
    public sealed record Ask(RoomLeaveWords Words) : RoomLeaveRequest;
}

/// A room Back can leave. Each says whether leaving needs asking and how it is marked, by the rules its Finish already has; a
/// room that comes back later (Debug) conforms the same way.
public interface ILeavableRoom
{
    /// Whether anything was done here, and if so what leaving keeps and how it counts.
    Task<RoomLeaveRequest> LeaveRequest();
    /// Ends the room as leaving does, and takes it off screen. False when it stays open (a save that failed says why).
    Task<bool> Leave(AppModel app, bool asked);
}

public sealed partial class AppModel
{
    /// A sheet is up over the window that the model can see: the library's commands rest under it.
    public bool IsSheetUp =>
        IsOnboardingPresented || ListSheet is not null || IsSignInPresented || PlanSheet is not null || IsKeySheetPresented || AsksToClearGoal
        || RoomLeave is not null || HelpStart is not null || Setup is not null;

    /// The room on screen, if any.
    public ILeavableRoom? LeavableRoom => (ILeavableRoom?)Interview ?? (ILeavableRoom?)Practice ?? SystemDesignPractice;

    /// Go → Back (Ctrl+[) in a room: nothing waits on the room (a report being written, a question being loaded) and no sheet is up.
    public bool CanGoBackFromRoom
    {
        get
        {
            if (LeavableRoom is null || IsLeavingRoom || IsSheetUp) return false;
            // Leaving the practice under a help turn-off would save the attempt before the help session is noted on it.
            if (IsTurningOffHelp && Interview is null) return false;
            if (Interview is { } interview) return !interview.IsFinishing && !interview.IsRoomCovered && !interview.IsConfirmingEnd;
            // A run still going would change the mark the question states, so Back waits for it as Finish's mark does.
            if (Practice is { } practice)
            {
                return !practice.IsFlagSheetOpen && !practice.IsRunningCode && PracticeOpening is null && practice.Assessment?.IsHandingIn != true;
            }
            return true;
        }
    }

    /// Back's question is up, or the room is being left: nothing else in the room may start (Run code, Finish, End), so what the sheet said is
    /// what happens. So are the help start sheet, which Finish must not end the practice beneath, and a help turn-off still ending its session.
    public bool HoldsRoomActions => RoomLeave is not null || IsLeavingRoom || HelpStart is not null || IsTurningOffHelp || Practice?.CodebaseHelpEnding is not null;

    /// Where Back in a room goes, for its link: the page the room was opened from.
    public string RoomBackTitle
    {
        get
        {
            var id = Interview is { } room ? (room.Setup.IsRandom ? null : room.Setup.Problem.Id)
                : Practice is { } practice && !practice.IsRandom ? practice.Problem.Id : null;
            return id is not null && Entry(id) is { } entry ? entry.Title : BackTitle;
        }
    }

    /// After a room has gone: back to the page it was started from, with its scroll and choices, when the question's page was only put there to
    /// start it. A room that left elsewhere (a finished interview's report) stays where it went.
    private void ReturnFromRoom(LibraryPlace? origin, LibraryPlace under)
    {
        var started = RoomStartedFrom;
        RoomStartedFrom = null;
        if (started is null || origin is null || LeavableRoom is not null || !Place.IsSame(under)) return;
        Back();
    }

    /// The menu's Back: in a room it leaves the room, elsewhere it is the library's Back.
    public bool CanGoBackCommand => FullSolution is not null || (LeavableRoom is not null ? CanGoBackFromRoom : !IsSheetUp && CanGoBack);

    public void GoBackCommand()
    {
        // Back from a solution read across the window is the page it was opened from.
        if (FullSolution is not null) FullSolution = null;
        else if (LeavableRoom is not null) BackFromRoom();
        else if (!IsSheetUp) Back();
    }

    /// Back in a room: with nothing done it leaves at once; otherwise it asks, and an interview waits while it does.
    public async void BackFromRoom()
    {
        if (!CanGoBackFromRoom || LeavableRoom is not { } room) return;
        IsLeavingRoom = true;
        try
        {
            var origin = RoomStartedFrom;
            var under = Place;
            var request = await room.LeaveRequest();
            if (!ReferenceEquals(LeavableRoom, room)) return;
            switch (request)
            {
                case RoomLeaveRequest.Now:
                    if (await room.Leave(this, asked: false)) ReturnFromRoom(origin, under);
                    break;
                case RoomLeaveRequest.Ask ask:
                    IsLeavingRoom = false;
                    Interview?.RoomCoverChanged(RoomCover.Leave, open: true);
                    RoomLeave = ask.Words;
                    break;
            }
        }
        catch (Exception e)
        {
            Log.Error($"BackFromRoom failed: {e.Message}");
        }
        finally
        {
            IsLeavingRoom = false;
        }
    }

    /// The sheet's Leave.
    public async void ConfirmRoomLeave()
    {
        if (RoomLeave is null || LeavableRoom is not { } room) return;
        RoomLeave = null;
        IsLeavingRoom = true;
        try
        {
            var origin = RoomStartedFrom;
            var under = Place;
            var gone = await room.Leave(this, asked: true);
            if (gone) ReturnFromRoom(origin, under); else Interview?.RoomCoverChanged(RoomCover.Leave, open: false);
        }
        catch (Exception e)
        {
            Log.Error($"ConfirmRoomLeave failed: {e.Message}");
            Interview?.RoomCoverChanged(RoomCover.Leave, open: false);
        }
        finally
        {
            IsLeavingRoom = false;
        }
    }

    /// The sheet's Keep going: nothing changes, and an interview carries on.
    public void CancelRoomLeave()
    {
        if (RoomLeave is null) return;
        RoomLeave = null;
        Interview?.RoomCoverChanged(RoomCover.Leave, open: false);
    }

    /// The sheet went away without a button (Escape): the same as Keep going, once a button's own action has had its turn.
    public void RoomLeaveDismissed() => Avalonia.Threading.Dispatcher.UIThread.Post(CancelRoomLeave);
}

// The rooms

public sealed partial class PracticeModel : ILeavableRoom
{
    public async Task<RoomLeaveRequest> LeaveRequest()
    {
        // A run asks once, wherever it is: a part handed in is saved already, the one under way is saved as it stands.
        if (Assessment is { } run && run.Stage != AssessmentRun.StageType.Ended) return new RoomLeaveRequest.Ask(RoomLeaveWords.Assessment);
        if (IsFinished) return new RoomLeaveRequest.Now();
        if (Codebase is { } codebase)
        {
            await SyncCodebaseFromPage();
            if (!HasWork) return new RoomLeaveRequest.Now();
            // A practice is kept to resume; an Interview ends here and counts as History will mark it.
            if (KeepsToResume) return new RoomLeaveRequest.Ask(RoomLeaveWords.CodebaseKept);
            // The mark History will give it: the same outcome, so an assessment counts only by its Submit.
            var marked = SessionStore.Outcome(codebase.Session.Attempt(), codebase.Question, DateTimeOffset.UtcNow);
            // Help on now is saved with the attempt, so the mark is "with help" as History will give it.
            if (HelpSessions.Count > 0 || CodebaseHelpLive) marked.HelpSessions = HelpSessions.Count == 0 ? ["help"] : [.. HelpSessions];
            return new RoomLeaveRequest.Ask(RoomLeaveWords.ForPractice(QuestionStatus.Of(marked)));
        }
        string code;
        if (Build is { } build)
        {
            await SyncFilesFromPage();
            code = build.Files.Project.Files.GetValueOrDefault(build.Files.Entry) ?? "";
        }
        else
        {
            code = await CurrentCode();
        }
        if (!HasWorkThisSitting) return new RoomLeaveRequest.Now();
        if (Build is not null) return new RoomLeaveRequest.Ask(RoomLeaveWords.Build);
        return new RoomLeaveRequest.Ask(RoomLeaveWords.ForPractice(QuestionStatus.Of(Outcome(code))));
    }

    public async Task<bool> Leave(AppModel app, bool asked)
    {
        if (!ReferenceEquals(app.Practice, this)) return true;
        if (KeepsToResume && !IsFinished)
        {
            // Never finished: the practice is kept to resume, as quitting keeps it. One that can't be kept keeps the room open with its reason,
            // once the question said it is kept.
            if (!await FlushCodebaseKeep() && asked) return false;
        }
        else if (Build is not null && !IsFinished)
        {
            // Never finished: the project stays a draft, as quitting keeps it. Saved only when there is something to keep. A draft that can't be
            // saved keeps the room open with its reason: the question said it is kept. With nothing done this sitting there was no question, and
            // the draft on disk is as it was, so a failed save never holds the room.
            if (!await FlushBuildDraft() && asked) return false;
        }
        else if (asked)
        {
            // The same save Finish makes, with the same mark. A failed one keeps the room open with its reason.
            var id = await Finish();
            if (!ReferenceEquals(app.Practice, this)) return true;
            if (id is null && !IsFinished) return false;
        }
        if (!ReferenceEquals(app.Practice, this)) return true;
        Assessment?.Stop();
        Close();
        app.ClearPractice();
        app.ReloadHistory();
        return true;
    }
}

public sealed partial class InterviewModel : ILeavableRoom
{
    public async Task<RoomLeaveRequest> LeaveRequest()
    {
        // Back from help is Turn off help: the practice goes on, and nothing ends that needs asking.
        if (IsHelp) return new RoomLeaveRequest.Now();
        if (!IsLive || !await HasCandidateWork()) return new RoomLeaveRequest.Now();
        var status = QuestionStatus.Of(Setup.Kind, Snapshot.LatestRun is { } run ? new TestTally(run) : null, Snapshot.Phase);
        return new RoomLeaveRequest.Ask(RoomLeaveWords.ForInterview(IsLearn, status, HasUnsentReply));
    }

    public async Task<bool> Leave(AppModel app, bool asked)
    {
        if (!ReferenceEquals(app.Interview, this)) return true;
        if (IsHelp)
        {
            await app.TurnOffHelp();
            return true;
        }
        if (Result is not null)
        {
            // Already over, its report on screen: Back is the report's own way out.
            app.LeaveRoom();
            return true;
        }
        IsLeaving = true;
        if (asked || IsFinishing)
        {
            // Ended early, as End ends it, and saved with everything a report needs. Back never writes the report itself: that would hold the
            // person here for up to a minute, and spend money on a session they walked away from. Once the question was asked, or the session is
            // already ending by itself, it is never thrown away: it may have ended on its own since Back looked (time up, the interviewer's
            // close), and its work is kept the same way, the report skipped.
            await Session.Cancel();
        }
        else
        {
            // Nothing happened: no interview in History, no mark.
            await Session.Discard();
        }
        if (!ReferenceEquals(app.Interview, this)) return true;
        Close();
        app.ClearInterview();
        app.ReloadHistory();
        return true;
    }
}

public sealed partial class SystemDesignPractice : ILeavableRoom
{
    /// Nothing here is graded, timed or marked, and the drawing is kept as it is drawn: Back never needs to ask.
    public Task<RoomLeaveRequest> LeaveRequest() => Task.FromResult<RoomLeaveRequest>(new RoomLeaveRequest.Now());

    public async Task<bool> Leave(AppModel app, bool asked)
    {
        await app.CloseSystemDesign();
        return true;
    }
}
