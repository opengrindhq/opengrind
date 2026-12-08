// The flags' state (`questionFlagStore`, `questionFlags`, `isSendingFlags`, `flagOnTheWire`, `flagSending`, which the Mac keeps in AppModel.swift) lives
// here, beside what uses it, so OpenGrind.App.Tests can compile this file with OG_PURE against a small stand-in for the rest of the model.
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What a flush needs to remember between flags and between flushes.
public sealed class FlagSending
{
    /// The flush under way: one at a time.
    public Task? Flush { get; set; }
    /// Something changed while a flush was going, so it goes round once more.
    public bool Again { get; set; }
    /// A 429 said to wait until then.
    public DateTimeOffset? WaitUntil { get; set; }
    /// The flags a sheet has open: a flush leaves them alone.
    public HashSet<string> HeldBySheet { get; } = [];
    /// The one loop that tries again while anything is unsent.
    public Task? Loop { get; set; }
    /// Stops `Loop`.
    public CancellationTokenSource? LoopCancel { get; set; }
    /// Sign-in is asked for at most once per app run.
    public bool AskedSignIn { get; set; }
    /// The demo stores and never sends. Tests of sending turn this on, against a stub.
    public bool SendsInDemo { get; set; }

    /// Stops the loop, as cancelling the Mac's task does.
    public void CancelLoop() => LoopCancel?.Cancel();
}

public sealed partial class AppModel
{
    /// How long the one loop sleeps between tries. There is no retry schedule: a schedule nothing fires is worse than none.
    public static readonly TimeSpan FlagRetryInterval = TimeSpan.FromMinutes(15);

    internal UserFlagStore? QuestionFlagStore { get; set; }

    private List<LocalQuestionFlag> questionFlags = [];
    /// The questions you flagged, with the notes not sent yet: saved on every change. A value: change it with `ChangeFlags`, or give a new list.
    public List<LocalQuestionFlag> QuestionFlags
    {
        get => questionFlags;
        set
        {
            if (questionFlags.SequenceEqual(value)) return;
            questionFlags = value;
            Changed(nameof(QuestionFlags));
            SaveQuestionFlags();
        }
    }

    /// Changes a copy of the flags and gives it back: the Mac's in-place changes to `questionFlags`, each of which its `didSet` saves.
    public void ChangeFlags(Action<List<LocalQuestionFlag>> change)
    {
        var copy = new List<LocalQuestionFlag>(questionFlags);
        change(copy);
        QuestionFlags = copy;
    }

    private bool isSendingFlags;
    /// A flush of the outbox is going, so a flag not sent yet may be on its way.
    public bool IsSendingFlags
    {
        get => isSendingFlags;
        set => Set(ref isSendingFlags, value);
    }

    private string? flagOnTheWire;
    /// The flag a request carries right now: it can't change until the reply is in.
    public string? FlagOnTheWire
    {
        get => flagOnTheWire;
        set => Set(ref flagOnTheWire, value);
    }

    /// Whether a change to this property can change what a page shows for a flag: SwiftUI draws again by itself.
    public static bool FlagStateMayHaveChanged(string? property) =>
        property is nameof(QuestionFlags) or nameof(IsSendingFlags) or nameof(FlagOnTheWire) or nameof(Account);

    /// What this part keeps between flushes.
    internal FlagSending FlagSendingState { get; } = new();

    /// Reads the flags back from user.db at launch.
    internal void LoadQuestionFlags(UserStore? user)
    {
        QuestionFlagStore = user is null ? null : new UserFlagStore(user);
        questionFlags = QuestionFlagStore?.Load() ?? [];
    }

#if !OG_PURE
    /// A question's flagging as screens need it. Null hides Flag: a Reported question and your own have nothing to correct.
    public QuestionFlagSubject? FlagSubject(string id)
    {
        if (SystemDesign.Listing(id) is { } listing) return QuestionFlagSubject.Of(listing);
        return Entry(id) is { } entry ? QuestionFlagSubject.Of(entry) : null;
    }
#endif

    public QuestionFlagState FlagState(QuestionFlagSubject subject) => questionFlags.State(subject.Id, Account, since: subject.FlagsSince);

    /// The flag not sent yet on this question, which the sheet opens with.
    public LocalQuestionFlag? FlagWaiting(QuestionFlagSubject subject) => questionFlags.Waiting(subject.Id, subject.FlagsSince);

    /// What the sheet can do now, with `reopening` the flag it opened with.
    public QuestionFlagSheetStage FlagSheetStage(QuestionFlagSubject subject, string? reopening)
    {
        if (reopening is not null && reopening == FlagOnTheWire) return QuestionFlagSheetStage.Sending;
        if (reopening is not null && questionFlags.FirstOrDefault(f => f.ClientID == reopening)?.ChangedAfterItWent == true) return QuestionFlagSheetStage.KeptHere;
        return FlagState(subject) is QuestionFlagState.Open ? QuestionFlagSheetStage.AlreadyThere : QuestionFlagSheetStage.Editing;
    }

    /// The sheet has this flag open, so its words may be about to change: no flush sends it.
    public void HoldFlag(string clientID) => FlagSendingState.HeldBySheet.Add(clientID);

    /// The sheet has closed. A flush may have passed it by meanwhile, so it's tried now.
    public void ReleaseFlag(string clientID)
    {
        if (!FlagSendingState.HeldBySheet.Remove(clientID)) return;
        SendFlags();
    }

    /// The sheet's Send. The flag is stored first, then tried; `replacing` is the flag being changed. Signed out on a page, sign-in is asked for
    /// once the sheet has gone. Never in a room: it would take someone out of a live session, and the page's line asks later. Nor with no
    /// network, when it can only fail.
    ///
    /// False stores nothing: the sheet's stage says why, and what was typed stays in the sheet.
    public bool Flag(QuestionFlagSubject subject, QuestionFlagKind kind, string note, string? replacing = null, bool inRoom = false)
    {
        if (FlagSheetStage(subject, replacing) != QuestionFlagSheetStage.Editing) return false;
        if (replacing is not null) FlagSendingState.HeldBySheet.Remove(replacing);
        ChangeFlags(flags => flags.Save(subject.Id, kind, note, subject.LastFailedTest, replacing));
        if (Account is null && !inRoom && HasNetwork && !FlagSendingState.AskedSignIn)
        {
            FlagSendingState.AskedSignIn = true;
            _ = AskSignInForFlag();
        }
        SendFlags();
        return true;
    }

    /// After the sheet has gone: one sheet at a time.
    private async Task AskSignInForFlag()
    {
        await Task.Delay(350);
        RequestSignIn("to send your flag");
    }

    /// What the person typed goes only when they say so.
    public void DiscardFlag(string clientID)
    {
        FlagSendingState.HeldBySheet.Remove(clientID);
        ChangeFlags(flags => flags.RemoveAll(f => f.ClientID == clientID));
    }

    public void SaveQuestionFlags()
    {
        try
        {
            QuestionFlagStore?.Save(questionFlags);
        }
        catch (UserProgressError.SavingPaused)
        {
            // Saving waits for the next launch (a newer app made user.db, or an upgrade failed): the flag is in memory, and says so.
            if (UserNotice is null) UserNotice = UserStore?.NoticeText() ?? new UserProgressError.SavingPaused().Message;
        }
        catch (Exception error)
        {
            AppProblem = $"Your flag couldn't be saved: {error.Message}";
        }
    }

    /// Tries the outbox now, without waiting for it.
    public void SendFlags() => _ = FlushFlags();

    /// Sends what's unsent, one flush at a time. The demo stores and never sends.
    public async Task FlushFlags()
    {
        var state = FlagSendingState;
        if (Options.Demo && !state.SendsInDemo) return;
        if (state.Flush is { } running)
        {
            state.Again = true;
            await running;
            return;
        }
        // Set before the first await, so a flush asked for meanwhile finds this one.
        var done = new TaskCompletionSource();
        state.Flush = done.Task;
        IsSendingFlags = true;
        try
        {
            do
            {
                state.Again = false;
                await FlushOnce();
            } while (state.Again);
            KeepTryingFlags();
        }
        finally
        {
            state.Flush = null;
            IsSendingFlags = false;
            done.SetResult();
        }
    }

    private async Task FlushOnce()
    {
        ChangeFlags(flags => flags.DropExpired());
        var state = FlagSendingState;
        if (Account is not { } account || (state.WaitUntil is { } until && until > DateTimeOffset.UtcNow)) return;
        var client = Community;
        var stopped = await QuestionFlagOutbox.Flush(
            account.CanPost,
            () => [.. questionFlags.Where(f => !state.HeldBySheet.Contains(f.ClientID))],
            async flag =>
            {
                FlagOnTheWire = flag.ClientID;
                try { return await QuestionFlagOutbox.Send(flag, client, account.Session); }
                finally { FlagOnTheWire = null; }
            },
            (flag, outcome) => ChangeFlags(flags => flags.Apply(outcome, flag)));
        switch (stopped)
        {
            case FlagOutcome.SignIn:
                // As `RefreshAccount` does. The line then says to sign in, and sign-in sends it.
                SignOut();
                break;
            case FlagOutcome.Wait wait:
                state.WaitUntil = wait.Seconds is { } seconds ? DateTimeOffset.UtcNow.AddSeconds(seconds) : null;
                Log.Notice($"Flags: the server asked to wait {(wait.Seconds is { } s ? $"{s} s" : "a while")}");
                break;
            case FlagOutcome.UpdateRequired:
                Log.Notice("Flags: the server wants a newer version of the app");
                break;
        }
    }

    /// While anything is unsent, one loop sleeps and tries again.
    private void KeepTryingFlags()
    {
        var state = FlagSendingState;
        if (state.Loop is not null || !questionFlags.HasUnsent) return;
        var cancel = new CancellationTokenSource();
        state.LoopCancel = cancel;
        state.Loop = TryFlagsAgain(cancel.Token);
    }

    private async Task TryFlagsAgain(CancellationToken cancellation)
    {
        var state = FlagSendingState;
        while (true)
        {
            try { await Task.Delay(FlagRetryInterval, cancellation); } catch (OperationCanceledException) { }
            if (cancellation.IsCancellationRequested || !questionFlags.HasUnsent)
            {
                state.Loop = null;
                state.LoopCancel = null;
                return;
            }
            await FlushFlags();
        }
    }
}
