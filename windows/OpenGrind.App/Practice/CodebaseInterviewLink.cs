using System.Threading.Channels;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Codebase Interview in the Codebase room: the room's `CodebaseSession` keeps the project, the phases,
/// the assistant and the work log, as in Practice; an `InterviewSession` on the question's `codebase` format runs the interviewer.
/// This keeps the two in step: every work log line and every Run goes to the interviewer, in order, and every line said goes
/// into the work log, so the report cites one record.
///
/// Help in an On your own room is the same link to a help session: the teacher hears the work and the runs the same
/// way, but what is said stays in the help session's own transcript, never the attempt's work log, and its end saves that session.
public sealed class CodebaseInterviewLink : Observable
{
    public InterviewSession Interview { get; }
    public CodebaseSession Codebase { get; }
    /// A help session, not an Interview.
    public bool IsHelp { get; }
    /// What was said, as the engine's newest snapshot has it.
    private List<TranscriptEntry> transcript = [];
    public List<TranscriptEntry> Transcript { get => transcript; private set => Set(ref transcript, value); }
    private double remaining = 60 * 60;
    public double Remaining { get => remaining; private set => Set(ref remaining, value); }
    private InterviewerState interviewer = InterviewerState.Idle;
    public InterviewerState Interviewer { get => interviewer; private set => Set(ref interviewer, value); }
    private Phase phase = Phase.NotStarted;
    public Phase Phase { get => phase; private set => Set(ref phase, value); }
    /// The voice's model failed: help is paused until it is tried again or turned off.
    private ModelFailure? talkerFailure;
    public ModelFailure? TalkerFailure { get => talkerFailure; private set => Set(ref talkerFailure, value); }
    private bool isRetrying;
    public bool IsRetrying { get => isRetrying; private set => Set(ref isRetrying, value); }
    private bool ended;
    public bool Ended { get => ended; private set => Set(ref ended, value); }
    /// What is typed to the interviewer and not sent yet.
    private string draft = "";
    public string Draft { get => draft; set => Set(ref draft, value); }
    /// The engine's newest snapshot, for the call: the caption, the levels, who is speaking, the time spent.
    private EngineSnapshot snapshot = new();
    public EngineSnapshot Snapshot { get => snapshot; private set => Set(ref snapshot, value); }
    /// The session's state, for the call's microphone: whether it is muted, the talk key and whether that is held.
    private SessionState? state;
    public SessionState? State { get => state; private set => Set(ref state, value); }
    /// The live caption, as the interview room's: Ctrl+Shift+C and the dock's button switch it (talk and read keeps it).
    private bool showCaptions;
    public bool ShowCaptions { get => showCaptions; set => Set(ref showCaptions, value); }
    /// The transcript under the call, folded with Ctrl+T. The Mac reads the remembered choice here; on Windows the room's views read and
    /// keep it in the app's defaults, which this file can't reach.
    private bool showTranscript = true;
    public bool ShowTranscript { get => showTranscript; set => Set(ref showTranscript, value); }
    /// Where an Interview With AI's right column is: the call open, both open, or the assistant open with the call as a bar.
    private CodebaseColumnState column = CodebaseColumnState.Call;
    public CodebaseColumnState Column { get => column; set => Set(ref column, value); }
    /// Tours only: draw the call as another mode would look. The session's own mode never changes, so nothing opens the microphone or
    /// plays audio.
    private IOMode? previewMode;
    public IOMode? PreviewMode { get => previewMode; set => Set(ref previewMode, value); }
    /// The round's steps from its dossier's minutes for this format (intro, each phase, wrap-up); empty for help, which has no clock.
    public List<CodebaseCallPlan.Step> Steps { get; }
    /// When each step of the plan was first reached, in interview seconds.
    private List<double> stepStarts = [];
    public List<double> StepStarts { get => stepStarts; private set => Set(ref stepStarts, value); }

    private Task chain = Task.CompletedTask;
    private readonly Task snapshots;
    private readonly CancellationTokenSource stopSnapshots = new();
    private readonly CancellationTokenSource stopStates = new();
    /// Hold to talk's presses, in order: a quick press and release can't overtake each other.
    private readonly Channel<bool> talkQueue = Channel.CreateUnbounded<bool>();
    /// How much of the transcript is already in the work log.
    private int said;

    public CodebaseInterviewLink(InterviewSession interview, CodebaseSession codebase, bool isHelp = false)
    {
        Interview = interview;
        Codebase = codebase;
        IsHelp = isHelp;
        showCaptions = interview.Settings.ShowCaptions;
        Steps = !isHelp && interview.Setup.Problem.CodebaseRound is { } round ? CodebaseCallPlan.StepsOf(round.Phases, round.Minutes) : [];
        codebase.OnLine = Tell;
        var updates = interview.SnapshotUpdates();
        snapshots = Pump(updates);
        _ = PumpStates(interview.StateUpdates());
        var presses = talkQueue.Reader;
        _ = Task.Run(async () =>
        {
            await foreach (var held in presses.ReadAllAsync()) await interview.SetTalkHeld(held);
        });
    }

    private async Task Pump(IAsyncEnumerable<EngineSnapshot> updates)
    {
        try
        {
            await foreach (var snapshot in updates.WithCancellation(stopSnapshots.Token)) Take(snapshot);
        }
        catch (OperationCanceledException) { }
        Ended = true;
    }

    private async Task PumpStates(IAsyncEnumerable<SessionState> updates)
    {
        try
        {
            await foreach (var update in updates.WithCancellation(stopStates.Token)) State = update;
        }
        catch (OperationCanceledException) { }
    }

    /// The interviewer's lines, and the candidate's typed ones, as the pane shows them.
    public List<TranscriptEntry> Lines => Transcript.Where(e => e.Speaker != Speaker.Event && e.Text.Length > 0).ToList();

    // MARK: - The call

    /// The interviewer's name from settings (the teacher's in help).
    public string Name => Interview.Setup.InterviewerName;
    public IOMode PresentedMode => PreviewMode ?? Interview.Setup.Mode;
    public bool UsesMicrophone => PresentedMode.HearsSpeech;
    public bool UsesTypedInput => !PresentedMode.HearsSpeech;
    public bool InterviewerSpeaks => PresentedMode.SpeaksAloud;
    /// Talk and read: the replies are only text, so the caption is how they arrive and the captions switch doesn't hide it.
    public bool ReadsReplies => PresentedMode == IOMode.VoiceInTextOut;
    public bool CaptionsShown => ShowCaptions || ReadsReplies;

    public bool IsLive => !Ended && State?.Status is SessionStatus.Running;

    public bool IsMuted => State?.IsMicrophoneMuted ?? false;
    /// The key held to talk, when this round listens only while it is held.
    public TalkKey? TalkKey => UsesMicrophone ? State?.TalkKey : null;
    public bool IsTalkHeld => State?.IsTalkHeld ?? false;

    /// The dock's meter: the microphone's level as the engine last reported it, nought when muted or when the microphone isn't the input.
    public double MicrophoneLevel => !UsesMicrophone || IsMuted ? 0 : Math.Min(1, Math.Max(0, Snapshot.InputLevel));

    /// The interviewer line to caption now, as the interview room's.
    public TranscriptEntry? Caption => CaptionsShown ? Captions.Current(Transcript, Interviewer, Snapshot.Elapsed, lingers: !ReadsReplies) : null;

    /// The interviewer's last line, for the bar's one line.
    public TranscriptEntry? LastSaid => Lines.LastOrDefault(l => l.Speaker == Speaker.Interviewer);

    /// The clock's plan; null for help, which has no clock.
    public CodebaseCallPlan? Plan => Steps.Count == 0 ? null : new CodebaseCallPlan(Steps, StepStarts, Snapshot.Elapsed);

    /// Ctrl+M and the dock's microphone button.
    public void ToggleMute()
    {
        if (!IsLive || !UsesMicrophone) return;
        var muted = !IsMuted;
        var interview = Interview;
        _ = Task.Run(() => interview.SetMicrophoneMuted(muted));
    }

    /// The talk key or the dock's hold button went down or up. Ignored without push-to-talk; while muted the session ignores it too.
    public void SetTalkHeld(bool held)
    {
        if (!IsLive || TalkKey is null) return;
        talkQueue.Writer.TryWrite(held);
    }

    /// The transcript's own fold (its header).
    public void ToggleTranscript() => ShowTranscript = !ShowTranscript;

    /// Ctrl+T: on the bar it opens the call; with both open the assistant folds, so the transcript has the room; with the call open the
    /// transcript folds or opens.
    public void TranscriptKey()
    {
        switch (Column)
        {
            case CodebaseColumnState.Call:
                ToggleTranscript();
                break;
            case CodebaseColumnState.Both:
                Column = Column.OnTranscriptKey;
                if (!ShowTranscript) ToggleTranscript();
                break;
            case CodebaseColumnState.Assistant:
                Column = Column.OnTranscriptKey;
                break;
        }
    }

    private void Take(EngineSnapshot snapshot)
    {
        Snapshot = snapshot;
        if (Steps.Count > 0)
        {
            var step = CodebaseCallPlan.StepOf(snapshot.Phase, Codebase.Progress.OpenCount, Steps.Count - 2);
            var starts = CodebaseCallPlan.Noting(StepStarts, step, snapshot.Elapsed);
            if (!starts.SequenceEqual(StepStarts)) StepStarts = starts;
        }
        Transcript = snapshot.Transcript;
        Remaining = snapshot.Remaining;
        Interviewer = snapshot.Interviewer;
        Phase = snapshot.Phase;
        if (!Equals(snapshot.TalkerFailure, TalkerFailure)) IsRetrying = false;
        TalkerFailure = snapshot.TalkerFailure;
        if (snapshot.Phase == Phase.Ended) Ended = true;
        // Each finished line once, into the work log as a say line. Help's lines are its own session's.
        while (!IsHelp && said < Transcript.Count)
        {
            var e = Transcript[said];
            if (e.Speaker == Speaker.Interviewer && e.End is null) break;
            if (e.Speaker != Speaker.Event && e.Text.Length > 0)
                Codebase.Say(e.Speaker == Speaker.Candidate ? CodebaseAction.Speaker.Candidate : CodebaseAction.Speaker.Interviewer, e.Text);
            said += 1;
        }
    }

    /// One more step for the interviewer, after every step before it.
    private void Then(Func<InterviewSession, Task> step)
    {
        var before = chain;
        var interview = Interview;
        chain = Task.Run(async () =>
        {
            try { await before; } catch { }
            await step(interview);
        });
    }

    /// A work log line: to the interviewer, with the prompt's words for a prompt and the project as it is now. A run line waits
    /// for its result (`Ran`), and a say line is the interviewer's own news.
    private void Tell(CodebaseWorkLogLine line)
    {
        if (line.Action is CodebaseAction.Say or CodebaseAction.Run) return;
        string? prompt = null;
        if (line.Action is CodebaseAction.Prompt) prompt = Codebase.Chat.FirstOrDefault(t => t.Id == line.Id)?.Prompt;
        var project = BuildProjectText.Text(Codebase.Project);
        Then(async session =>
        {
            await session.CodebaseWork(line, prompt);
            await session.CodeChanged(project);
        });
    }

    /// The room's Run, once it has its result.
    public void Ran(CodebaseRun run)
    {
        var passed = Codebase.Progress.Passed;
        var project = BuildProjectText.Text(Codebase.Project);
        var line = Codebase.Log.Lines.LastOrDefault(l => l.Action is CodebaseAction.Run);
        Then(async session =>
        {
            if (line is not null) await session.CodebaseWork(line);
            await session.CodebaseRan(run.Result, run.Dossier, passed, project);
        });
    }

    /// Sends what is typed.
    public void Send()
    {
        var text = Draft.Trim();
        if (text.Length == 0 || Ended) return;
        Draft = "";
        Then(session => session.Send(text));
    }

    public void DraftChanged() => Then(session => session.DraftActivity());

    /// Finish: the interview ends with no report of its own; the room writes the Codebase report from the work log.
    public async Task End() => await FinishInterview();

    /// Help's end: the session ends with no summary and is saved as kind help. Returns its History id, null if it wasn't saved.
    public Task<string?> EndHelp() => FinishInterview();

    private async Task<string?> FinishInterview()
    {
        try { await chain; } catch { }
        string? saved = null;
        try
        {
            saved = (await Interview.End(generateReport: false)).Directory?.Id;
        }
        catch (Exception error)
        {
            Log.Error($"Ending the {(IsHelp ? "help session" : "interview")} failed: {error.Message}");
        }
        // As the other rooms do: a session that ended badly is still where it was saving to.
        if (saved is null && Interview.State.Directory is { } directory)
            saved = System.IO.Path.GetFileName(directory.TrimEnd(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar));
        // The last lines land before the record is taken: the snapshot stream finishes once the interview has ended. A stream that
        // doesn't is given up on after a few seconds.
        var timeout = Task.Delay(TimeSpan.FromSeconds(3));
        if (await Task.WhenAny(snapshots, timeout) != snapshots) stopSnapshots.Cancel();
        Ended = true;
        Codebase.OnLine = null;
        talkQueue.Writer.TryComplete();
        stopStates.Cancel();
        return saved;
    }

    /// The failure card's Try again.
    public void RetryTalker()
    {
        if (TalkerFailure is null || IsRetrying) return;
        IsRetrying = true;
        var interview = Interview;
        _ = Task.Run(() => interview.RetryTalker());
    }
}

// MARK: - The call's rules

/// Where an Interview With AI's right column is (the call's designs, 2 Dec). The call never goes away:
/// - `Call`: the call open, the assistant folded to its header at the foot (the default);
/// - `Both`: both open, the call above without its transcript, a grip sharing the height;
/// - `Assistant`: the assistant open, the call folded to a bar at the top.
public enum CodebaseColumnState
{
    Call, Both, Assistant,
}

public static class CodebaseColumnStateExtensions
{
    public const double DefaultCallShare = 0.42;

    extension(CodebaseColumnState state)
    {
        /// The call is drawn as its bar.
        public bool CallIsBar => state == CodebaseColumnState.Assistant;
        /// The assistant is only its header.
        public bool AssistantFolded => state == CodebaseColumnState.Call;

        /// The assistant's chevron, its field asked for, or the strip's Ask: the assistant takes the column and the call folds to its bar.
        public CodebaseColumnState OpeningAssistant => state == CodebaseColumnState.Call ? CodebaseColumnState.Assistant : state;
        /// The assistant folds to its header: the call has the column again.
        public CodebaseColumnState FoldingAssistant => CodebaseColumnState.Call;
        /// The bar's chevron: the call opens above the assistant.
        public CodebaseColumnState OpeningCall => state == CodebaseColumnState.Assistant ? CodebaseColumnState.Both : state;
        /// The call's chevron while both are open: it folds to its bar.
        public CodebaseColumnState FoldingCall => state == CodebaseColumnState.Both ? CodebaseColumnState.Assistant : state;
        /// Ctrl+T: the bar opens the call; with both open the assistant folds, so the transcript has the room; with the call open it stays (the
        /// transcript folds instead).
        public CodebaseColumnState OnTranscriptKey => state == CodebaseColumnState.Assistant ? CodebaseColumnState.Both : CodebaseColumnState.Call;
    }

    extension(CodebaseColumnState)
    {
        /// Both open: the call's share of the column's height, as the grip leaves it, kept between a quarter and two thirds.
        public static double CallShare(double share) => Math.Min(Math.Max(share, 0.25), 0.66);
    }
}

/// The call's clock with the round's plan (2 Dec): the minutes of this format's round as steps (intro, each phase, wrap-up), a thin bar of them
/// under the time, and the line for the step the round is on. A step past its plan gets a pale amber end and its line says so; never red, never
/// blinking.
public sealed record CodebaseCallPlan(List<CodebaseCallPlan.Step> Steps, List<double> Starts, double Elapsed)
{
    public sealed record Step(string Title, double Minutes);

    /// `Weight`: the step's planned minutes, its share of the bar's width. `Filled`: how much of it is used, 0 to 1, drawn in the brand gradient.
    /// `Over`: the share at its end drawn pale amber, for the time past its plan; nought while on plan.
    public sealed record Segment(double Weight, double Filled, double Over);

    /// The round's steps in its format: the intro, each phase it runs and the wrap-up, with the minutes the dossier gives them (the engine's time
    /// plan reads the same numbers, with the same floors).
    public static List<Step> StepsOf(List<CodebasePhase> phases, Dictionary<string, double> minutes)
    {
        var intro = new Step("Intro", Math.Max(minutes.GetValueOrDefault("intro", 5), 2));
        var wrap = new Step("Wrap-up", Math.Max(minutes.GetValueOrDefault("wrap-up", 5), 3));
        return [intro, .. phases.Select(p => new Step(TitleOf(p.Kind), minutes.GetValueOrDefault(p.Id, 10))), wrap];
    }

    /// A phase's word on the call's line: what kind of step it is, short enough for the narrow column.
    public static string TitleOf(CodebasePhaseKind kind) => kind switch
    {
        CodebasePhaseKind.Explain => "Explain",
        CodebasePhaseKind.Fix => "Fix",
        CodebasePhaseKind.Build => "Build",
        CodebasePhaseKind.Scale => "Scale",
        _ => "Speed up",
    };

    /// The step the round is on: the intro until the engine leaves it (or a second phase opens), the newest open phase through the work, and
    /// the wrap-up once the engine is there.
    public static int StepOf(Phase enginePhase, int openPhases, int phaseCount)
    {
        if (enginePhase >= Phase.FollowUps) return phaseCount + 1;
        if (enginePhase <= Phase.Clarify && openPhases <= 1) return 0;
        return Math.Max(1, Math.Min(openPhases, phaseCount));
    }

    /// The starts with `step` reached at `elapsed`: a step is noted once, when it is first seen, and a jump notes each step it passed.
    public static List<double> Noting(List<double> starts, int step, double elapsed)
    {
        var @out = new List<double>(starts);
        while (@out.Count <= step) @out.Add(elapsed);
        return @out;
    }

    /// The step the round is on.
    public int Current => Math.Max(0, Math.Min(Starts.Count, Steps.Count) - 1);

    /// Seconds spent in a step: up to the next one's start, or to now for the current one; nought for one not reached.
    public double Spent(int index)
    {
        if (index < 0 || index >= Starts.Count || index >= Steps.Count) return 0;
        var end = index + 1 < Starts.Count ? Starts[index + 1] : Elapsed;
        return Math.Max(0, end - Starts[index]);
    }

    /// Whole minutes spent in a step, and its planned minutes.
    private (int Spent, int Planned) MinutesOf(int index) => ((int)Math.Floor(Spent(index) / 60), (int)Math.Round(Steps[index].Minutes, MidpointRounding.AwayFromZero));

    /// A step is past its plan once a whole minute more than planned is spent in it.
    public bool IsOverAt(int index)
    {
        if (index < 0 || index >= Steps.Count || index >= Starts.Count) return false;
        var m = MinutesOf(index);
        return m.Spent > m.Planned;
    }

    public List<Segment> Segments => Steps.Select((step, index) =>
    {
        var planned = step.Minutes * 60;
        var used = Spent(index);
        var reached = index < Starts.Count;
        var filled = !reached ? 0 : index < Current || planned <= 0 ? 1 : Math.Min(1, used / planned);
        var over = IsOverAt(index) ? Math.Min(0.5, (used - planned) / used) : 0;
        return new Segment(step.Minutes, filled, over);
    }).ToList();

    /// The current step is past its plan.
    public bool IsOver => IsOverAt(Current);

    /// "Explain · 4 of 10 min", or past its plan "Explain · 3 min past its 10".
    public string? StepLine
    {
        get
        {
            if (Current >= Steps.Count) return null;
            var m = MinutesOf(Current);
            var title = Steps[Current].Title;
            return IsOver ? $"{title} · {m.Spent - m.Planned} min past its {m.Planned}" : $"{title} · {m.Spent} of {m.Planned} min";
        }
    }

    /// The bar's shorter line: "Explain · 4/10", or past its plan "Explain · +3".
    public string? ShortStepLine
    {
        get
        {
            if (Current >= Steps.Count) return null;
            var m = MinutesOf(Current);
            var title = Steps[Current].Title;
            return IsOver ? $"{title} · +{m.Spent - m.Planned}" : $"{title} · {m.Spent}/{m.Planned}";
        }
    }
}

/// What the call says about who is doing what (2 Dec).
public static class CodebaseCallWords
{
    /// Under the interviewer's name: "speaking", "thinking", "listening", "hears you", or "can't hear you" while muted (speaking and thinking
    /// still say so: they are true whatever the microphone does).
    public static string State(InterviewerState interviewer, bool candidateSpeaking, bool muted, bool ended)
    {
        if (ended) return "ended";
        if (interviewer == InterviewerState.Speaking) return "speaking";
        if (interviewer == InterviewerState.Thinking) return "thinking";
        if (muted) return "can't hear you";
        return candidateSpeaking ? "hears you" : "listening";
    }

    /// The dock's line beside the microphone: "Sam is listening", "Sam hears you", "Sam is speaking"; "Muted" while muted.
    public static string DockLine(string name, InterviewerState interviewer, bool candidateSpeaking, bool muted)
    {
        if (muted) return "Muted";
        if (candidateSpeaking) return $"{name} hears you";
        return interviewer switch
        {
            InterviewerState.Speaking => $"{name} is speaking",
            InterviewerState.Thinking => $"{name} is thinking",
            _ => $"{name} is listening",
        };
    }

    /// The red status line over the dock while the microphone is muted.
    public static string MutedLine(string name) => $"You're muted. {name} can't hear you.";
}
