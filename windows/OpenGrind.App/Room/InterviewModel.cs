// Ported in part: everything but the piece that needs the whiteboard's web view (`showBoardForDrawing` takes no keyboard back, since no page has it).
using System.Threading.Channels;
using OpenGrind.Core;
using OpenGrind.Session;
using FormatText = OpenGrind.App.Format;

namespace OpenGrind.App;

/// The interview room's state for one running `InterviewSession`: the session state and engine snapshots as they arrive, the editor, test
/// runs, typed input, mute, the debug drawer, and the report once the interview is over.
///
/// Editor and board events go to the session through one ordered queue: a `run` must reach the engine after the `change` the page flushed just
/// before it, two board pictures must arrive in the order they were taken, and separate calls to the session actor don't promise an order.
public sealed partial class InterviewModel : Observable, IEditorPanelHost
{
    public InterviewSession Session { get; }
    /// How long the end of the interview waits to read the editor's code before it keeps the code last heard. Tests set a hang catcher instead.
    private TimeSpan codeReadTimeout = TimeSpan.FromSeconds(2);
    public TimeSpan CodeReadTimeout { get => codeReadTimeout; set { codeReadTimeout = value; ReadCodeOnEnd(); } }
    public InterviewSetup Setup { get; }
    public bool IsDemo { get; }
    public EditorController Editor { get; }
    /// The whiteboard, one per interview (docs/mac/modules/board.md).
    public BoardController Board { get; }
    /// Which of code and board is shown, or has focus in a split.
    public EditorPanelState Panel { get; } = new();

    private SessionState state;
    public SessionState State { get => state; private set => Set(ref state, value); }
    private EngineSnapshot snapshot = new();
    public EngineSnapshot Snapshot { get => snapshot; private set => Set(ref snapshot, value); }
    private bool isRunningCode;
    /// A run is requested or going: set the moment a request is accepted, before it has travelled through the queue, so a second Ctrl+Enter or a
    /// double click can't queue another.
    public bool IsRunningCode { get => isRunningCode; private set => Set(ref isRunningCode, value); }
    /// Run requests received (editor Ctrl+Enter, the button, the menu), including ones ignored because a run was already going. The demo's
    /// shortcut check uses it to spot a double-fired Ctrl+Enter.
    public int RunRequests { get; private set; }
    /// Runs actually handed to the session.
    public int RunsStarted { get; private set; }
    private (int Line, int Column)? cursor;
    public (int Line, int Column)? Cursor { get => cursor; private set { cursor = value; Changed(nameof(Cursor)); } }
    /// The editor's language and each language's draft (InterviewModel+Language.cs).
    private EditorDrafts drafts;
    public EditorDrafts Drafts { get => drafts; set { drafts = value; Changed(nameof(Drafts)); } }
    private bool isSwitchingLanguage;
    public bool IsSwitchingLanguage { get => isSwitchingLanguage; set => Set(ref isSwitchingLanguage, value); }
    private string draft = "";
    /// The reply box. Each edit is reported as activity (`DraftChanged`).
    public string Draft
    {
        get => draft;
        set
        {
            if (draft == value) return;
            draft = value;
            Changed(nameof(Draft));
            DraftChanged();
        }
    }
    private bool showCaptions;
    public bool ShowCaptions { get => showCaptions; set => Set(ref showCaptions, value); }
    private bool showDebugDrawer;
    public bool ShowDebugDrawer { get => showDebugDrawer; set => Set(ref showDebugDrawer, value); }
    private double lessonSpeed;
    /// A lesson's speed (`LessonSpeed`), from the room's control: 1× is the tuned lesson pace.
    public double LessonSpeed { get => lessonSpeed; private set => Set(ref lessonSpeed, value); }
    /// Keeps the lesson speed for the next lesson; set by the app.
    public Action<double>? RememberLessonSpeed { get; set; }
    /// A "Line N" in the results was clicked and its line is marked: the next run or edit takes the mark away.
    public bool MarksErrorLine { get; set; }
    private bool isConfirmingEnd;
    public bool IsConfirmingEnd { get => isConfirmingEnd; set => Set(ref isConfirmingEnd, value); }
    private bool isLeaving;
    /// Back is taking the room away: its end shows no report screen on the way out.
    public bool IsLeaving { get => isLeaving; set => Set(ref isLeaving, value); }
    private HashSet<Guid> dismissedNotices = [];
    public IReadOnlySet<Guid> DismissedNotices => dismissedNotices;
    private CostSummary costSummary = CostSummary.Empty;
    public CostSummary CostSummary { get => costSummary; private set => Set(ref costSummary, value); }
    private LatencySummary latencySummary = LatencySummary.Empty;
    public LatencySummary LatencySummary { get => latencySummary; private set => Set(ref latencySummary, value); }
    /// When each phase began, in interview seconds, as the room saw it: the transcript's phase dividers. The engine's own phase marks only
    /// reach the report.
    public List<(Phase Phase, double At)> PhaseStarts { get; } = [];
    private SavedSession? savedSession;
    /// The finished session read back from disk, for the report view.
    public SavedSession? SavedSession { get => savedSession; private set => Set(ref savedSession, value); }
    private ReportDocument? savedDocument;
    /// The report screen's document for `SavedSession`, built once off the UI thread when it is read back: it reads the session log and may
    /// compare a project's files, too much to redo on every redraw.
    public ReportDocument? SavedDocument { get => savedDocument; private set => Set(ref savedDocument, value); }
    private string? reportLoadProblem;
    /// Why the report couldn't be read back from disk; the in-memory result is shown instead.
    public string? ReportLoadProblem { get => reportLoadProblem; private set => Set(ref reportLoadProblem, value); }
    private string? reportRetryProblem;
    public string? ReportRetryProblem { get => reportRetryProblem; private set => Set(ref reportRetryProblem, value); }
    private bool isRetryingReport;
    public bool IsRetryingReport { get => isRetryingReport; private set => Set(ref isRetryingReport, value); }
    /// Writes the report or summary again from what was saved, with today's settings (`AppModel.WriteReport(sessionID)`).
    public Func<string, Task>? WriteReportAgain { get; set; }
    private bool reportWrittenAgain;
    /// The report was last written from the saved session, not this session's memory: what was saved is the latest word.
    public bool ReportWrittenAgain { get => reportWrittenAgain; private set => Set(ref reportWrittenAgain, value); }
    private RoomFailureState failures;
    /// Retry, Switch model and the models in use after a model failure (InterviewModel+Failures.cs).
    public RoomFailureState Failures { get => failures; set { failures = value; Changed(nameof(Failures)); } }
    /// Settings → Interview's "Report after each interview", as it was when the room opened.
    public ReportPolicy ReportPolicy { get; }
    private ReportChoice reportChoice = ReportChoice.Undecided;
    /// The end screen's report choice (InterviewModel+ReportChoice.cs).
    public ReportChoice ReportChoice { get => reportChoice; set => Set(ref reportChoice, value); }
    /// Demo only (the snapshot tour): push-to-talk and the debug drawer's Hearing tab as a voice interview would show them
    /// (InterviewModel+Hearing.cs).
    public (TalkKey Key, bool Held)? PreviewTalk { get; set; }
    public (RoomMeasurement? Room, List<DroppedFragment> Dropped)? PreviewHearing { get; set; }
    /// Talk key presses and releases, in order, to the session.
    private Channel<bool>? talkQueue;
    /// What Flag offers on this question, set when the room opens. Null hides it.
    public QuestionFlagSubject? FlagOffer { get; set; }
    /// The question's Overview (`CatalogEntry.Overview`), set when the room opens. Null shows none.
    public string? Overview { get; set; }
    /// When the room opened: a hidden question's earlier flags don't count (`FlagSubject`).
    public DateTimeOffset OpenedAt { get; } = DateTimeOffset.Now;
    /// What holds the session still: a sheet over the room (the interview waits and the talk key means nothing), or the learner's own Pause
    /// in a walkthrough. Closing a sheet doesn't end the learner's pause; only Go on does.
    private readonly HashSet<RoomCover> roomCovers = [];
    public bool IsRoomCovered => roomCovers.Any(c => c != RoomCover.Pause);
    /// The learner pressed Pause and hasn't pressed Go on.
    public bool IsPausedByLearner => roomCovers.Contains(RoomCover.Pause);

    /// Reads the editor's current text. The editor page by default; tests replace it.
    public Func<Task<string?>> CodeSource { get; set; }
    private readonly SessionStore store;
    private readonly List<Task> tasks = [];
    private readonly CancellationTokenSource cancellation = new();
    private readonly Channel<QueueItem> editorQueue = Channel.CreateUnbounded<QueueItem>(new UnboundedChannelOptions { SingleReader = true });
    private bool closed;
    /// The id of the last interviewer drawing put on the board (`EngineSnapshot.BoardDrawings`).
    private int drawingsApplied;
    private int repliesTold;
    /// When the editor last reported an edit, and its text then: whether the candidate is typing when the interviewer draws
    /// (`BoardSwitchPolicy`).
    public DateTimeOffset? LastEditAt { get; set; }
    /// When the reply box's last edit was told to the session (`DraftChanged`).
    private DateTimeOffset? draftToldAt;
    /// How many reply-box edits were told to the session; tests read it.
    public int DraftEditsTold { get; private set; }
    public string? LastEditedCode { get; set; }
    private BuildFiles? buildFiles;
    /// A Build round's project: the files, their tabs and the one on screen. Null in every other session.
    public BuildFiles? BuildFiles { get => buildFiles; set { buildFiles = value; Changed(nameof(BuildFiles)); } }
    private CodeLanguage? solutionShown;
    /// A walkthrough's code step: the language the solution is shown in, read only, while it is on screen. The editor's text is then the
    /// teacher's, not theirs (InterviewModel+Walkthrough.cs).
    public CodeLanguage? SolutionShown { get => solutionShown; set { solutionShown = value; Changed(nameof(SolutionShown)); } }
    /// The solution (or reference project) has been put on screen at least once, so Your turn has the editor to give back.
    public bool SolutionPut { get; private set; }
    /// What they had typed when the solution first went up: their code per language, or a Build lesson's project. Given back at Your turn; it
    /// counts as work for Back meanwhile.
    public Dictionary<CodeLanguage, string> KeptCode { get; private set; } = [];
    public BuildFiles? KeptProject { get; private set; }
    private bool handedOver;
    /// The lesson was handed over (Your turn): the starter code is back and Run is on.
    public bool HandedOver { get => handedOver; set => Set(ref handedOver, value); }
    /// The editor work of the code step and Your turn, one after another, so a hand-over can't land under a solution still being put on
    /// screen.
    private Task? solutionWork;
    /// The board shown at the candidate's next pause, while a drawing waits for it.
    private CancellationTokenSource? boardSwitchWait;
    /// The time, for the board's switch; tests replace it.
    public Func<DateTimeOffset> Now { get; set; } = () => DateTimeOffset.Now;
    /// Help: the attempt this room joined (`IHelpedAttempt`), and what the room took over from it: its editor, drafts, Build
    /// project, problem panel and drawing are this room's while help is on, and it waits under the room. Null in every other session.
    public IHelpedAttempt? Joined { get; }
    public HelpHandover? HelpHandover { get; }
    /// Help's ways out, set by the app: Turn off help (and Back), and Finish, which ends the practice.
    public HelpRoomActions? HelpActions { get; set; }
    /// The editor has gone back to the practice room: nothing here touches it again.
    public bool EditorHandedBack { get; private set; }

    /// What travels through the ordered editor queue.
    public abstract record QueueItem
    {
        private QueueItem() { }
        public sealed record Change(string Code) : QueueItem;
        public sealed record Run(string Code) : QueueItem;
        public sealed record Language(CodeLanguage Target, string Code, string? Leaving) : QueueItem;
        public sealed record Board(BoardSnapshot Picture, string Scene) : QueueItem;
        public sealed record BoardActivity : QueueItem;
        public sealed record DraftActivity : QueueItem;
        public sealed record Paused(bool IsPaused) : QueueItem;
        public sealed record GoOn : QueueItem;
        public sealed record LessonSpeed(double Speed) : QueueItem;
        public sealed record PickStep(int Number) : QueueItem;
        public sealed record ShowSolution(CodeLanguage Shown) : QueueItem;
        public sealed record YourTurn : QueueItem;
        public sealed record Send(string Text) : QueueItem;
    }

    /// `initialState` is `session.State` read just after `Start()`, so the room opens with the problem presentation and starter code already
    /// known.
    public InterviewModel(
        InterviewSession session, SessionState initialState, OpenGrindSettings settings, bool isDemo, SessionStore store,
        (IHelpedAttempt Attempt, HelpHandover Handover)? joining = null, bool? appIsDark = null)
    {
        Session = session;
        Joined = joining?.Attempt;
        HelpHandover = joining?.Handover;
        var handover = joining?.Handover;
        Setup = session.Setup;
        IsDemo = isDemo;
        this.store = store;
        showCaptions = settings.ShowCaptions;
        showDebugDrawer = settings.Debug.ShowDrawer;
        lessonSpeed = OpenGrind.Session.LessonSpeed.Nearest(settings.LessonSpeed);
        // The models the session runs with, which on the plan are the plan's (`RunsOnPlan`), not Settings' own.
        failures = new RoomFailureState(session.Settings.Models with { });
        // Learn's summary follows the same setting as the report.
        ReportPolicy = settings.ReportAfterInterview;
        state = initialState;
        // Learn starts at the board, where the teacher explains; Ctrl+1 or the tab goes to the code. Help starts where the person was.
        if (session.Setup.IsLearn) Panel.Shown = joining is null ? PanelPane.Board : handover?.Pane ?? PanelPane.Code;
        // System design has only the board, which is why it opens there.
        if (session.Setup.Problem.IsDesign)
        {
            Panel.Shown = PanelPane.Board;
            Panel.BoardOnly = true;
        }
        drafts = handover?.Drafts ?? new EditorDrafts(session.Setup.Language, EditorDrafts.StartersFor(session.Setup.Problem, settings.Editor.ClampedIndentSize));
        if (initialState.TalkKey is not null)
        {
            talkQueue = Channel.CreateUnbounded<bool>();
            var presses = talkQueue.Reader;
            tasks.Add(Task.Run(async () =>
            {
                await foreach (var held in presses.ReadAllAsync()) await session.SetTalkHeld(held);
            }));
        }
        var dark = appIsDark ?? Palette.IsDark;
        // Help takes the attempt's editor whole (its web view, with the undo history and the cursor), not a copy of its text.
        // A Build round's project text is the session's own; any other room opens on the language's starter, indented as Settings say, with
        // the caret where the code goes.
        var buildRound = session.Setup.Problem.IsBuildRound;
        var editor = handover?.Editor ?? new EditorController(new EditorConfiguration(
            buildRound ? initialState.Problem.StarterCode : drafts.Starter(session.Setup.Language), session.Setup.Language, settings.Editor)
        {
            AppIsDark = dark,
            Accent = ColorTheme.Current.EditorAccent,
            Caret = buildRound ? null : new EditorCaret.Start(),
        }) { Settings = settings.Editor };
        Editor = editor;
        if (handover?.Code is { } handedCode) LastEditedCode = handedCode;
        CodeSource = () => editor.CurrentCode();
        // The demo opens on a sample drawing, so the tour has something to photograph; it is the baseline, so it sends no picture (and the
        // demo's models are scripted anyway).
        Board = new BoardController(new BoardConfiguration
        {
            Scene = handover?.BoardScene ?? (isDemo && !session.Setup.Problem.IsDesign && joining is null ? DemoBoard.Scene : null),
            AppIsDark = dark,
            BottomInset = PanelArrangement.DockInset,
            Hint = session.Setup.Problem.IsDesign ? BoardHint.DesignRoom(session.Setup.InterviewerName, session.Setup.IsLearn)
                : session.Setup.Problem.IsBuildRound ? BoardHint.BuildRoom(session.Setup.InterviewerName, session.Setup.IsLearn)
                : session.Setup.IsLearn ? BoardHint.Learn(session.Setup.InterviewerName)
                : BoardHint.Interview(session.Setup.InterviewerName),
        });

        editor.OnEvent = e => HandleEditorEvent(e);
        Board.OnEvent = e => HandleBoardEvent(e);
        StartObserving();
        // However the interview ends (End, quit, time up, the interviewer's close), the session reads the code on screen: the page's change
        // feed can be 2 s behind it.
        ReadCodeOnEnd();
        if (handover?.BuildFiles is { } files)
        {
            // Help on a Build attempt: its project as it is, already open in the editor it handed across.
            buildFiles = files;
            CodeSource = () => BuildProjectOnScreen();
        }
        else if (session.Setup.Problem.IsBuildRound)
        {
            OpenBuildProject(initialState.Problem.StarterCode);
        }
        if (handover?.Talk is TalkPlace.Story story)
        {
            // A story's fields are its work: each change goes to the session as an edit does, and the end reads them.
            story.Help.Fed = text => editorQueue.Writer.TryWrite(new QueueItem.Change(text));
            CodeSource = () => Task.FromResult<string?>(story.Help.Text);
        }
        OpenBoardEngine();
        // A spoken interview's code is the person's to type from the start; a typed one keeps the keyboard in the reply box, and a lesson
        // starts at the board.
        if (joining is null && Panel.Shown == PanelPane.Code && !UsesTypedInput) editor.FocusWhenReady();
        // The drawing help came with is the models' to see from the start, as a board change would be.
        if (handover?.BoardPicture is { } picture && handover.BoardScene is { } scene) editorQueue.Writer.TryWrite(new QueueItem.Board(picture, scene));
    }

    // MARK: - The new board

    /// A session with board data opens the page's board engine once the page is ready, and hands its first report to the session. Without
    /// board data nothing is called and the board is today's. The open starts the page: with board data the interviewer draws, and each drawing
    /// is tried on the page first with a quarter of a second to answer after its word, which a page still loading (a second or more on a slow
    /// PC) misses, so the first drawing went as read, its refused cues never repaired. A room with no board data starts it only when shown.
    private void OpenBoardEngine()
    {
        if (Setup.Board is not { } data) return;
        var room = CueRights.Room(Setup.Purpose);
        var session = Session;
        // The trace and args calls of live try go through the same chain of calls as the cues, in order.
        session.SetBoardPage(op => Board.EngineCall(op));
        tasks.Add(Task.Run(async () =>
        {
            var response = await Board.OpenEngine(room, data);
            // The room closed before the page was ready: the open was let go, not refused.
            if (closed) return;
            // A failed or refused open: every cue after it is refused by the page (or its call fails) and told as such.
            if (await BoardPageAnswer.Opened(response, session) is { } reason)
                Log.Error($"Board: the new board did not open ({reason}); its cues will be refused");
        }));
    }

    /// A tag of cues reached its word: the page performs it, each cue it refuses is told the way a refused drawing is, and its report goes to
    /// the session (`BoardPageAnswer`, shared with the simulator). The drawing's id is the seq the report counts through.
    private void ApplyCues(InterviewerDrawing drawing, CueTag tag)
    {
        var session = Session;
        var heading = NoteHeading;
        tasks.Add(Task.Run(async () =>
        {
            var response = await Board.EngineCall(new BoardRequest.OpType.CueCase(drawing.Id, tag, heading));
            switch (await BoardPageAnswer.Applied(response, drawing.Id, tag, session))
            {
                case BoardPageAnswer.AppliedType.Whole whole:
                    Log.Notice($"Board: the cues {tag.Text} were not drawn ({whole.Reason})");
                    break;
                case BoardPageAnswer.AppliedType.Performed performed:
                    foreach (var r in performed.Refused) Log.Notice($"Board: the cue {r.Cue} was refused ({r.Reason})");
                    break;
            }
        }));
    }

    // MARK: - Derived state

    /// The heading a note goes under in a lesson's notes column (`formats/figure.json` engine.column): the step being heard in a
    /// walkthrough, else the stage the room's track shows. Null outside Learn.
    public string? NoteHeading
    {
        get
        {
            if (!IsLearn) return null;
            return BoardRequest.NoteHeading(Snapshot.Lesson, Setup.Problem.LearnStage(Snapshot.Phase));
        }
    }

    /// A system design session: the board is the work, and there is no code to run.
    public bool IsDesign => Setup.Problem.IsDesign;
    /// Help on a card or a story: talk only, with the card or the story's fields where the editor is.
    public TalkPlace? Talk => HelpHandover?.Talk;
    /// Help on a card: the card is the whole problem, so the room has no problem panel beside it.
    public bool IsCardHelp => Talk is TalkPlace.Card;
    public SessionFormat Format => Setup.Problem.Format;
    /// The kind of system design round, for its stage names.
    public DesignRound DesignRound => Setup.Problem.DesignRound;

    public bool IsLive => State.Status is SessionStatus.Running;

    public bool IsFinishing => State.Status is SessionStatus.Finishing;

    public SessionResult? Result => State.Status is SessionStatus.Finished finished ? finished.Result : null;

    public string? SessionDirectoryID => State.Directory is { } directory ? System.IO.Path.GetFileName(directory) : Result?.Directory?.Id;

    private IOMode? previewMode;
    /// Demo and tours only: draw the room as another mode would look. The session's own mode never changes, so nothing opens the
    /// microphone or plays audio. Only those scripts set it.
    public IOMode? PreviewMode { get => previewMode; set { previewMode = value; Changed(nameof(PreviewMode)); } }
    public IOMode PresentedMode => PreviewMode ?? Setup.Mode;

    public bool UsesTypedInput => !PresentedMode.HearsSpeech;
    public bool UsesMicrophone => PresentedMode.HearsSpeech;
    public bool InterviewerSpeaks => PresentedMode.SpeaksAloud;
    /// Voice mode on speakers: the mic can hear the interviewer. Nothing plays when the replies are
    /// read, so there is nothing for the microphone to hear (talk and read).
    public bool ShowsSpeakersHint => !IsDemo && IsLive && UsesMicrophone && InterviewerSpeaks && Route.Route != OutputRoute.Headphones;
    /// Where the interviewer's voice goes, watched while the room is on screen.
    public OutputRouteWatcher Route { get; } = new();

    public ClockTone ClockTone => IsLearn ? ClockTone.Normal : ClockTone.Of(Snapshot.Remaining);

    /// A Learn session: the same room without the interview's pressure.
    public bool IsLearn => Setup.IsLearn;

    /// The room's time: time left in an interview; in Learn the time spent, shown only when the learner turns the timer on
    /// (`ShowsLearnTimer`), never coloured.
    public string? ClockText
    {
        get
        {
            if (!IsLearn) return FormatText.Clock(Snapshot.Remaining);
            return ShowsLearnTimer ? FormatText.Clock(Snapshot.Elapsed) : null;
        }
    }

    /// Where the room's remembered choices live; a test's room gets a file of its own.
    public LocalDefaults Defaults { get; set; } = new() { Persist = false };

    /// Learn's optional timer, off by default and remembered.
    public bool ShowsLearnTimer
    {
        get => Defaults.Get(RoomDefaults.LearnTimerKey) == "true";
        set
        {
            Defaults.Set(RoomDefaults.LearnTimerKey, value ? "true" : "false");
            Changed(nameof(ShowsLearnTimer));
        }
    }

    /// The dock meter: the microphone's level as the engine last reported it (0…1, at most 20 times a second), 0 when muted or when the
    /// microphone isn't the input.
    public double MicrophoneLevel => !UsesMicrophone || State.IsMicrophoneMuted ? 0 : Math.Min(1, Math.Max(0, (double)Snapshot.InputLevel));

    /// The interviewer's voice level as it plays, for the orb. Read by the orb every frame; never observed.
    public VoiceLevelMeter? VoiceLevel => Session.VoiceLevel;

    /// The time plan the engine runs on, scaled to this interview's length.
    public TimePlan TimePlan => Setup.EngineConfig.TimePlan;

    /// "6 of 15": whole minutes spent in the current phase, and its planned minutes.
    public (int Spent, int Planned)? PhaseProgress
    {
        get
        {
            var planned = TimePlan.Minutes(Snapshot.Phase);
            if (planned <= 0) return null;
            var spent = Math.Max(0, planned * 60 - Snapshot.PhaseRemaining) / 60;
            return ((int)Math.Floor(spent), (int)Math.Round(planned, MidpointRounding.AwayFromZero));
        }
    }

    /// Talk and read: the replies are only text, so the caption is how they arrive. It stays until the person answers, and the captions switch
    /// doesn't hide it.
    public bool ReadsReplies => PresentedMode == IOMode.VoiceInTextOut;
    public bool CaptionsShown => ShowCaptions || ReadsReplies;

    public TranscriptEntry? Caption
    {
        get
        {
            if (!CaptionsShown) return null;
            return Captions.Current(Snapshot.Transcript, Snapshot.Interviewer, Snapshot.Elapsed, lingers: !ReadsReplies);
        }
    }

    /// Lines for the transcript: spoken lines with text, and test-run events.
    public List<TranscriptEntry> Transcript => Captions.Transcript(Snapshot.Transcript, Caption);

    /// The transcript with a divider wherever a phase began.
    public List<TranscriptItem> TranscriptItems =>
        // Learn's first stage covers intro and clarifying: no divider between them.
        TranscriptItem.Merge(Transcript, IsLearn ? PhaseStarts.Where(p => p.Phase != Phase.Clarify).ToList() : PhaseStarts);

    /// The newest engine notice not yet dismissed (a failed model call, a microphone problem).
    public EngineNotice? Notice => Snapshot.Notices.LastOrDefault(n => !dismissedNotices.Contains(n.Id));

    public RunSummary? RunSummary => Snapshot.LatestRun is { } run ? new RunSummary(run, Setup.Problem.Signature) : null;

    /// What the report screen shows: what was saved, or (when nothing could be saved or read back) the result the session kept in memory.
    public ReportDocument? ReportDocument
    {
        get
        {
            if (SavedDocument is { } saved) return saved;
            if (Result is not { } result || ReportLoadProblem is null) return null;
            return new ReportDocument(result, Setup, PhaseStarts.Select(p => new PhaseMark(p.Phase, p.At)).ToList());
        }
    }

    // MARK: - Observing

    private void StartObserving()
    {
        var states = Session.StateUpdates();
        var snapshots = Session.SnapshotUpdates();
        var token = cancellation.Token;
        tasks.Add(Pump(states, Received, token));
        tasks.Add(Pump(snapshots, Received, token));
        tasks.Add(ProcessQueue(token));
        // The debug drawer's cost and latency come from the session (they include cache priming, which the engine's snapshot doesn't); polled
        // while the drawer is open.
        tasks.Add(PollSummaries(token));
    }

    /// Takes each item of a stream on the thread the room was made on (the UI's), as it arrives.
    private static async Task Pump<T>(IAsyncEnumerable<T> stream, Action<T> received, CancellationToken token)
    {
        try
        {
            await foreach (var item in stream.WithCancellation(token)) received(item);
        }
        catch (OperationCanceledException) { }
    }

    /// Takes each queued item on the thread the room was made on (the UI's), as `Pump` does, so what `Process` sets reaches the views there.
    private async Task ProcessQueue(CancellationToken token)
    {
        try
        {
            await foreach (var item in editorQueue.Reader.ReadAllAsync(token)) await Process(item);
        }
        catch (OperationCanceledException) { }
    }

    private async Task PollSummaries(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(1), token);
                if (!ShowDebugDrawer) continue;
                await RefreshSummaries();
            }
        }
        catch (OperationCanceledException) { }
    }

    private void Received(EngineSnapshot newSnapshot)
    {
        var phase = newSnapshot.Phase;
        if (phase > Phase.NotStarted && phase < Phase.Ended && (PhaseStarts.Count == 0 || PhaseStarts[^1].Phase != phase))
            PhaseStarts.Add((phase, newSnapshot.Elapsed));
        Snapshot = newSnapshot;
        if (newSnapshot.Lesson is { } lesson) Follow(lesson);
        ApplyDrawings(newSnapshot.BoardDrawings);
        ApplyReplies(newSnapshot);
    }

    /// The teacher's replies heard so far: each new one is told to the page after the cues published before it, and the page takes off the
    /// marks no cue has touched for a while (`formats/figure.json` marks.ageing); its report goes to the session.
    private void ApplyReplies(EngineSnapshot snapshot)
    {
        var heard = snapshot.TeacherReplies;
        if (Setup.Board is null || heard <= repliesTold) return;
        var aimed = snapshot.Aimed(repliesTold);
        repliesTold = heard;
        var session = Session;
        tasks.Add(Task.Run(async () =>
        {
            // Heard, drawn or not: told to the page in order once it starts, and no reason to start it.
            var response = await Board.EngineCall(new BoardRequest.OpType.Reply(heard, aimed), startsPage: false);
            await BoardPageAnswer.Replied(response, session);
        }));
    }

    /// Puts the interviewer's new drawings on the board, each once, as their sentences start (the engine publishes them then). A board not on
    /// screen gets a dot on its tab and a line under the caption, and is shown now or at the candidate's next pause.
    public void ApplyDrawings(List<InterviewerDrawing> drawings)
    {
        var fresh = drawings.Where(d => d.Id > drawingsApplied).ToList();
        if (fresh.Count == 0) return;
        drawingsApplied = fresh[^1].Id;
        foreach (var drawing in fresh)
        {
            switch (drawing.Drawing)
            {
                case BoardDrawing.CuesCase cues: ApplyCues(drawing, cues.Tag); break;
                case BoardDrawing.CodeCase code: PointAtCode(code.Lines); break;
            }
        }
        // The laser leaves nothing that lasts past the line, so it is no news for a board that isn't on screen; nor is a lesson's note, which
        // goes to the notes column to be read when the learner looks.
        if (fresh.Any(d => IsNews(d.Drawing, IsLearn)))
        {
            Panel.InterviewerDrew();
            ConsiderShowingBoard();
        }
    }

    /// Whether a tag of cues puts something on the board that the candidate should look at: any cue but the laser, a clear
    /// and, in a room whose board keeps a notes column, a note with no name (it goes to the column).
    public static bool IsNews(BoardDrawing drawing, bool notesColumn) =>
        drawing.Cues.Any(c => c.Verb != "point" && c.Verb != "clear" && !(notesColumn && c.Verb == "note" && !c.Args.ContainsKey("named")));

    /// Shows the board for a drawing that is still news, now or when the candidate's typing pauses (`BoardSwitchPolicy`). Public so tests can call
    /// it again after moving `Now`.
    public void ConsiderShowingBoard()
    {
        boardSwitchWait?.Cancel();
        boardSwitchWait = null;
        if (!Panel.BoardNews || closed) return;
        var code = LastEditedCode ?? Drafts.Starter(Drafts.Language);
        var decision = BoardSwitchPolicy.Decide(Panel.BoardVisible, SolutionShown is not null, LastEditAt, !Drafts.IsEdited(code), Now());
        switch (decision)
        {
            case BoardSwitchPolicy.Decision.Stay:
            case BoardSwitchPolicy.Decision.Mention:
                break;
            case BoardSwitchPolicy.Decision.ShowBoard:
                ShowBoardForDrawing();
                break;
            case BoardSwitchPolicy.Decision.WaitUntil wait:
                Panel.BoardNewsWaits = true;
                var seconds = Math.Max(0.05, (wait.Date - Now()).TotalSeconds);
                var source = new CancellationTokenSource();
                boardSwitchWait = source;
                _ = Wait(seconds, source.Token);
                break;
        }
    }

    private async Task Wait(double seconds, CancellationToken token)
    {
        try { await Task.Delay(TimeSpan.FromSeconds(seconds), token); }
        catch (OperationCanceledException) { return; }
        ConsiderShowingBoard();
    }

    /// The board shown, not focused: Ctrl+1 or "Back to code" gives the editor the keyboard again.
    private void ShowBoardForDrawing()
    {
        Panel.ShowBoardForDrawing();
        Log.Notice("Board shown for the interviewer's drawing");
    }

    /// "Sam drew on the board", while the interviewer's drawing waits on a board not on screen.
    public string? DrawingMention => Panel.BoardNews ? $"{Setup.InterviewerName} drew on the board" : null;

    private void Received(SessionState newState)
    {
        var wasLive = IsLive;
        State = newState;
        switch (newState.Status)
        {
            case SessionStatus.Finishing when wasLive:
                Log.Notice("Interview finishing; writing the report");
                if (Joined is null) Editor.SetReadOnly(true);
                break;
            case SessionStatus.Finished finished:
                if (Joined is not null)
                {
                    // Help that ended by itself (the teacher's close) goes back to the practice, which is where the person is.
                    if (!EditorHandedBack)
                    {
                        IsLeaving = true;
                        HelpActions?.TurnOff();
                    }
                    return;
                }
                Editor.SetReadOnly(true);
                if (SavedSession is null)
                {
                    var result = finished.Result;
                    Log.Notice($"Interview finished: {FormatText.EndReason(result.Outcome.EndReason)}; report {(result.Report is null ? $"missing ({result.Outcome.ReportError ?? "skipped"})" : "written")}");
                    // Leaving through Back may have discarded the session already: its folder is gone, and nobody is left to read the report.
                    if (!IsLeaving) _ = LoadSavedSession();
                }
                break;
        }
    }

    private async Task RefreshSummaries()
    {
        CostSummary = await Session.CostSummary();
        LatencySummary = await Session.LatencySummary();
    }

    // MARK: - Editor

    /// An event from the editor page. Public so tests can stand in for the page.
    public void HandleEditorEvent(EditorController.Event e)
    {
        switch (e)
        {
            case EditorController.Event.Cursor cursor:
                Cursor = (cursor.Line, cursor.Column);
                break;
            case EditorController.Event.Run run:
                if (!AcceptRun()) return;
                editorQueue.Writer.TryWrite(new QueueItem.Run(run.Code));
                break;
            case EditorController.Event.Change change:
                // The solution on screen is the teacher's: no edit of theirs to tell.
                if (SolutionShown is not null) return;
                ClearErrorLine();
                LastEditAt = Now();
                LastEditedCode = change.Code;
                editorQueue.Writer.TryWrite(new QueueItem.Change(change.Code));
                break;
            case EditorController.Event.FileChange fileChange:
                FileChanged(fileChange.Path, fileChange.Code);
                break;
            case EditorController.Event.FilePaste paste:
                FileChanged(paste.Path, paste.Code);
                break;
            case EditorController.Event.FileRun fileRun:
                if (SolutionShown is not null || BuildFileChanged(fileRun.Path, fileRun.Code) is not { } bundle || !AcceptRun()) return;
                editorQueue.Writer.TryWrite(new QueueItem.Run(bundle));
                break;
            case EditorController.Event.FileSelection:
            case EditorController.Event.FileSource:
            case EditorController.Event.FileDefinition:
            case EditorController.Event.FileUsages:
            case EditorController.Event.FileHistory:
            case EditorController.Event.FileRevert:
            case EditorController.Event.DiffClosed:
                // Only a Codebase room cites or asks about selected lines; no interview reads a file as text, moves by names or shows a diff.
                break;
        }
    }

    private void FileChanged(string path, string code)
    {
        // The reference project on screen is the teacher's: no edit of theirs to tell.
        if (SolutionShown is not null || BuildFileChanged(path, code) is not { } bundle) return;
        ClearErrorLine();
        LastEditAt = Now();
        LastEditedCode = bundle;
        editorQueue.Writer.TryWrite(new QueueItem.Change(bundle));
    }

    /// An event from the board page. Public so tests can stand in for the page.
    public void HandleBoardEvent(BoardController.Event e)
    {
        if (!IsLive) return;
        switch (e)
        {
            case BoardController.Event.Snapshot snapshot:
                editorQueue.Writer.TryWrite(new QueueItem.Board(snapshot.Picture, snapshot.Scene));
                break;
            case BoardController.Event.Activity:
                editorQueue.Writer.TryWrite(new QueueItem.BoardActivity());
                break;
        }
    }

    /// Run (Ctrl+Enter or the button) from outside the editor: the page's current text is the authority; the debounced change feed may be
    /// behind.
    public async void RunCode()
    {
        if (!AcceptRun()) return;
        var code = await CodeSource();
        if (code is null)
        {
            IsRunningCode = false;
            return;
        }
        editorQueue.Writer.TryWrite(new QueueItem.Run(code));
    }

    /// Counts the request and claims the single run slot; false when a run is already requested or going (the extra request is dropped, not
    /// queued).
    private bool AcceptRun()
    {
        RunRequests += 1;
        if (!IsLive || IsRunningCode || IsSwitchingLanguage || Talk is not null || SolutionShown is not null) return false;
        IsRunningCode = true;
        ClearErrorLine();
        return true;
    }

    /// Whether a "Line N" in the results can move the caret: the code's one document, or a file of a Build project.
    public bool LinksErrorLine(ErrorLineLink link) =>
        BuildFiles is { } files ? BuildErrorLocation.At(link, files.Project) is not null : link.Path is null;

    /// A "Line N" in the results was clicked: the caret goes there and the line is marked until the next run or edit.
    public void RevealErrorLine(ErrorLineLink link)
    {
        if (!LinksErrorLine(link)) return;
        var path = BuildFiles is { } current ? BuildErrorLocation.At(link, current.Project)?.Path : null;
        if (path is not null && BuildFiles is { } project)
        {
            var files = project with { };
            files.Open(path);
            BuildFiles = files;
        }
        Panel.Shown = PanelPane.Code;
        Editor.RevealLine(path, link.Line);
        MarksErrorLine = true;
    }

    /// Takes the mark of a clicked error line away, if there is one.
    public void ClearErrorLine()
    {
        if (!MarksErrorLine) return;
        MarksErrorLine = false;
        Editor.ClearErrorHighlights();
    }

    /// Hands a language switch to the session after every edit queued before it.
    public void QueueLanguageSwitch(CodeLanguage target, string code, string? leaving) =>
        editorQueue.Writer.TryWrite(new QueueItem.Language(target, code, leaving));

    private async Task Process(QueueItem item)
    {
        switch (item)
        {
            case QueueItem.Language language:
                await Session.SwitchLanguage(language.Target, language.Code, language.Leaving);
                break;
            case QueueItem.Change change:
                await Session.CodeChanged(change.Code);
                break;
            case QueueItem.Board board:
                await Session.BoardChanged(board.Picture, board.Scene);
                break;
            case QueueItem.BoardActivity:
                await Session.BoardActivity();
                break;
            case QueueItem.DraftActivity:
                await Session.DraftActivity();
                break;
            case QueueItem.Paused paused:
                if (paused.IsPaused) await Session.Pause(); else await Session.Resume();
                break;
            case QueueItem.GoOn:
                await Session.GoOn();
                break;
            case QueueItem.LessonSpeed speed:
                await Session.SetLessonSpeed(speed.Speed);
                break;
            case QueueItem.PickStep pick:
                await Session.PickStep(pick.Number);
                break;
            case QueueItem.ShowSolution show:
                await Session.ShowSolution(show.Shown);
                break;
            case QueueItem.YourTurn:
                await Session.YourTurn();
                break;
            case QueueItem.Send send:
                await Session.Send(send.Text);
                break;
            case QueueItem.Run run:
                // Every change queued before the run has reached the session. The run itself goes on in its own task so later edits aren't held
                // behind it.
                RunsStarted += 1;
                _ = RunTests(Session, run.Code);
                break;
        }
    }

    /// The run's task. It is started from the queue, on the window's thread, and its result comes back there too, as the Mac's `Task { }` does
    /// on the main actor: the room's views and the attempt help joined listen to what it sets, and a view touched from another thread throws.
    private async Task RunTests(InterviewSession session, string code)
    {
        try
        {
            var result = await session.RunTests(code);
            if (result is not null)
            {
                Log.Notice($"Run: {result.Summary}");
                // Help's runs are the attempt's runs.
                Joined?.HelpRun(code, result);
            }
        }
        finally { IsRunningCode = false; }
    }

    /// The window's thread, which the editor's web view belongs to: the session reads the code from its own scheduler, and a web view may only be
    /// touched on the thread that made it. Null where the room is made without a window (tests).
    private readonly Microsoft.UI.Dispatching.DispatcherQueue? ui = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();

    private Task<T> OnWindowThread<T>(Func<Task<T>> work)
    {
        if (ui is null || ui.HasThreadAccess) return work();
        var done = new TaskCompletionSource<T>();
        var queued = ui.TryEnqueue(async () =>
        {
            try { done.SetResult(await work()); }
            catch (Exception error) { done.SetException(error); }
        });
        if (!queued) done.SetException(new InvalidOperationException("The window is closed."));
        return done.Task;
    }

    /// The editor's text, for the session's code source; null once the room is closed.
    private async Task<string?> CodeOnScreen()
    {
        // The solution on screen is the teacher's code, not the code they end with.
        if (closed || SolutionShown is not null) return null;
        return await OnWindowThread(() => CodeSource());
    }

    // MARK: - Candidate input

    /// A reply in the field that `Send` would send.
    public bool HasUnsentReply => Draft.Trim().Length > 0;

    /// The reply box changed. Writing a reply is talking, so the session hears of it (at most every 5 s) and holds its silence nudge: the
    /// interviewer no longer speaks up over a message being written. An emptied box isn't news.
    public void DraftChanged()
    {
        if (!IsLive || !HasUnsentReply) return;
        var time = Now();
        if (draftToldAt is { } told && (time - told).TotalSeconds < DraftActivityEvery) return;
        draftToldAt = time;
        DraftEditsTold += 1;
        editorQueue.Writer.TryWrite(new QueueItem.DraftActivity());
    }

    public const double DraftActivityEvery = 5;

    public void Send()
    {
        var text = Draft.Trim();
        if (!IsLive || text.Length == 0) return;
        Draft = "";
        // A paused session drops what is typed, so a message ends the learner's own pause first, through the queue that carries the pause,
        // so it can't arrive before it.
        if (IsPausedByLearner)
        {
            RoomCoverChanged(RoomCover.Pause, open: false);
            editorQueue.Writer.TryWrite(new QueueItem.Send(text));
            return;
        }
        _ = Session.Send(text);
    }

    /// Return in the reply box: sends what is written, or, with nothing written, is Go on when the lesson waits for it.
    public void SubmitReply()
    {
        if (HasUnsentReply) Send(); else if (CanGoOn) GoOn();
    }

    // MARK: - A walkthrough

    /// A walkthrough's lesson: its steps, the one heard last, and whether it waits for Go on. Null in any other session.
    public LessonProgress? Lesson => Snapshot.Lesson;

    /// The dock shows Go on in place of Pause: the learner paused, or the teacher waits (after a hold, or after each stretch when the words
    /// are read).
    public bool CanGoOn => IsLive && WalksNow && (IsPausedByLearner || Lesson!.WaitingForGoOn);

    /// The teacher runs the lesson and carries on by itself: a walkthrough, until Your turn hands it over. Pause and Go on are
    /// its own.
    public bool WalksNow => StepsNow && Lesson is { Asks: false };

    /// The lesson is on its steps: a walkthrough, or a stepped Socratic lesson, until the code is theirs. The step list takes
    /// a click.
    public bool StepsNow => Lesson is { YourTurn: false };

    /// Pause: the teacher stops mid-sentence and the clock stops until Go on. A sheet opened and closed meanwhile leaves it paused.
    public void PauseLesson()
    {
        if (!IsLive || !WalksNow || IsPausedByLearner) return;
        RoomCoverChanged(RoomCover.Pause, open: true);
    }

    /// Go on: the cut sentence is finished, then the lesson carries on; after a hold or a read stretch, the next stretch now.
    public void GoOn()
    {
        if (!IsLive || !WalksNow || IsRoomCovered) return;
        // The engine's Go on ends the pause itself, so only the room's record of it goes here.
        roomCovers.Remove(RoomCover.Pause);
        Changed(nameof(IsPausedByLearner));
        editorQueue.Writer.TryWrite(new QueueItem.GoOn());
    }

    /// A lesson has the speed control (walkthrough and Socratic); help and interviews don't.
    public bool HasLessonSpeed => Setup.Purpose == SessionPurpose.Learn;

    /// The room's speed control: the voice within a fraction of a second, mid-sentence, and the teacher's beats from the next one, and
    /// kept for the next lesson.
    public void SetLessonSpeed(double speed)
    {
        if (!HasLessonSpeed) return;
        speed = OpenGrind.Session.LessonSpeed.Nearest(speed);
        if (speed == LessonSpeed) return;
        LessonSpeed = speed;
        RememberLessonSpeed?.Invoke(speed);
        editorQueue.Writer.TryWrite(new QueueItem.LessonSpeed(speed));
    }

    public void SpeedUp() => SetLessonSpeed(OpenGrind.Session.LessonSpeed.Faster(LessonSpeed));
    public void SlowDown() => SetLessonSpeed(OpenGrind.Session.LessonSpeed.Slower(LessonSpeed));

    /// A step clicked in the list, from 0: the teacher stops and goes there, out of a pause too.
    public void PickStep(int index)
    {
        if (!IsLive || !StepsNow || IsRoomCovered || Lesson is not { } lesson || index < 0 || index >= lesson.Titles.Count) return;
        roomCovers.Remove(RoomCover.Pause);
        Changed(nameof(IsPausedByLearner));
        editorQueue.Writer.TryWrite(new QueueItem.PickStep(index + 1));
    }

    public void ToggleMute()
    {
        if (!IsLive || !UsesMicrophone) return;
        var muted = !State.IsMicrophoneMuted;
        _ = Session.SetMicrophoneMuted(muted);
    }

    public void Dismiss(EngineNotice notice)
    {
        dismissedNotices = [.. dismissedNotices, notice.Id];
        Changed(nameof(DismissedNotices));
    }

    // MARK: - A sheet over the room

    /// A sheet over the live room (flagging a question, Keys from the analysis banner, or Back's question) stops the clock and silences the
    /// interviewer until it closes. Through the queue, so a close right after an open can't overtake it. A pause for a failed model outlasts
    /// this: only its retry ends that one (`InterviewEngine.Resume`).
    public void RoomCoverChanged(RoomCover cover, bool open)
    {
        var wasHeld = roomCovers.Count > 0;
        var wasCovered = IsRoomCovered;
        if (open) roomCovers.Add(cover); else roomCovers.Remove(cover);
        if (cover == RoomCover.Pause) Changed(nameof(IsPausedByLearner));
        if (IsRoomCovered != wasCovered) Changed(nameof(IsRoomCovered));
        // Only the first cover holds the session, and only the last one off lets it go.
        if ((roomCovers.Count > 0) == wasHeld) return;
        if (open) SetTalkHeld(false);
        editorQueue.Writer.TryWrite(new QueueItem.Paused(open));
    }

    // MARK: - Ending

    private void ReadCodeOnEnd() => Session.SetCodeSource(() => CodeOnScreen(), CodeReadTimeout);

    /// Whether the candidate has done anything yet: a run, a line said or sent, a reply typed and not yet sent, code of their own in any
    /// language, or a drawing. A typed reply counts so that Back asks, and Keep going lets it be sent.
    public async Task<bool> HasCandidateWork()
    {
        if (RunsStarted > 0 || Board.HasDrawn || HasUnsentReply) return true;
        if (Snapshot.Transcript.Any(t => t.Speaker == Speaker.Candidate)) return true;
        if (Drafts.Available.Any(Drafts.HasDraft)) return true;
        // What they typed before the solution went up is theirs; the solution on screen is not.
        if (KeptCode.Count > 0 || KeptProject is not null) return true;
        if (SolutionShown is not null) return false;
        var code = await CodeSource() ?? Drafts.Code(Drafts.Language);
        return Drafts.IsEdited(code);
    }

    public void End()
    {
        // Help's Finish (and Ctrl+.) ends the practice, not only the help.
        if (HelpActions is { } actions && Joined is not null)
        {
            IsConfirmingEnd = false;
            actions.Finish();
            return;
        }
        if (!IsLive) return;
        IsConfirmingEnd = false;
        _ = Ending();
    }

    private async Task Ending()
    {
        try { await Session.End(); }
        catch (Exception error) { Log.Error($"Ending failed: {error.Message}"); }
    }

    /// Quitting: a live interview is ended without a report (a minute of Opus). A report already being written gets `grace` to finish, then is
    /// abandoned: the session cancels the call and saves the outcome as skipped at quit (it saved one marked pending before the call, so even a
    /// forced quit leaves a finished session). History can write it later.
    public async Task EndForQuit(TimeSpan grace)
    {
        var session = Session;
        if (IsLive)
        {
            try { await session.End(generateReport: false, quitting: true); } catch { }
            return;
        }
        if (!IsFinishing) return;
        using var abandonSource = new CancellationTokenSource();
        var abandon = Task.Run(async () =>
        {
            try { await Task.Delay(grace, abandonSource.Token); } catch (OperationCanceledException) { return; }
            Log.Notice("Quit while the report was being written; abandoning it");
            try { await session.End(generateReport: false, quitting: true); } catch { }
        });
        // Returns when the report is written, or as soon as it has been abandoned.
        try { await session.End(); } catch { }
        abandonSource.Cancel();
        await abandon;
    }

    /// The report failed (offline at the end, say): try again. A session that ran on the plan writes it the way History does, with today's
    /// settings (`WriteReportAgain`): after "Use my own key" it goes on the person's key, not the plan's client that said 402.
    public async Task RetryReport()
    {
        if (IsRetryingReport) return;
        IsRetryingReport = true;
        ReportRetryProblem = null;
        try
        {
            if (RunsOnPlan && WriteReportAgain is { } again && Result?.Directory?.Id is { } id)
            {
                try { await again(id); }
                catch (Exception error) { Log.Error($"The report couldn't be written: {error}"); ReportRetryProblem = error.Message; }
                ReportWrittenAgain = true;
                await LoadSavedSession();
                // A failed call is saved on the outcome, which the card shows; only a refusal before any call needs words here.
                if (SavedSession?.Entry.Outcome?.ReportFailure is not null) ReportRetryProblem = null;
                return;
            }
            try
            {
                if (Setup.IsLearn) await Session.RetrySummary(); else await Session.RetryReport();
                await LoadSavedSession();
            }
            catch (Exception error) { Log.Error($"The report couldn't be written: {error}"); ReportRetryProblem = error.Message; }
        }
        finally { IsRetryingReport = false; }
    }

    private async Task LoadSavedSession()
    {
        if (Result?.Directory?.Id is not { } id)
        {
            ReportLoadProblem = State.SaveProblems.FirstOrDefault() ?? "The session wasn't saved to disk.";
            return;
        }
        var store = this.store;
        try
        {
            var (saved, document) = await Task.Run(() =>
            {
                var loaded = store.Load(id);
                return (loaded, new ReportDocument(loaded));
            });
            SavedSession = saved;
            SavedDocument = document;
            ReportLoadProblem = null;
        }
        catch (Exception error)
        {
            Log.Error($"The finished session couldn't be read back: {error.Message}");
            ReportLoadProblem = $"The saved session couldn't be read back: {error.Message}";
        }
    }

    /// The room is going away.
    public void Close()
    {
        if (closed) return;
        closed = true;
        cancellation.Cancel();
        boardSwitchWait?.Cancel();
        editorQueue.Writer.TryComplete();
        talkQueue?.Writer.TryComplete();
        // A borrowed editor stays the attempt's.
        if (HelpHandover?.Editor is null) Editor.TearDown();
        Board.TearDown();
        if (IsLive || IsFinishing) _ = Session.Cancel();
    }
}

/// One row of the room's transcript: a line, or the start of a phase.
public abstract record TranscriptItem
{
    private TranscriptItem() { }

    public sealed record Line(TranscriptEntry Entry) : TranscriptItem;
    public sealed record PhaseStart(Phase Phase, double At) : TranscriptItem;

    public string Id => this switch
    {
        Line line => line.Entry.Id.ToString().ToUpperInvariant(),
        PhaseStart phase => $"phase-{RawEnum.Of(phase.Phase)}",
        _ => "",
    };

    /// Lines and phase starts in time order; a divider goes before the first line at or after its phase began. The first phase (the intro) gets
    /// no divider: it is where the transcript starts.
    public static List<TranscriptItem> Merge(List<TranscriptEntry> lines, List<(Phase Phase, double At)> phaseStarts)
    {
        // A divider divides lines. With none yet, as while the first line is on the caption, it would stand alone in an empty panel.
        if (lines.Count == 0) return [];
        List<TranscriptItem> items = [];
        var pending = phaseStarts.Skip(1).GetEnumerator();
        (Phase Phase, double At)? next = pending.MoveNext() ? pending.Current : null;
        foreach (var line in lines)
        {
            while (next is { } phase && phase.At <= line.Start)
            {
                items.Add(new PhaseStart(phase.Phase, phase.At));
                next = pending.MoveNext() ? pending.Current : null;
            }
            items.Add(new Line(line));
        }
        while (next is { } rest)
        {
            items.Add(new PhaseStart(rest.Phase, rest.At));
            next = pending.MoveNext() ? pending.Current : null;
        }
        return items;
    }
}

/// Help's ways out of its room, which the app sets as it puts the room on screen.
public sealed record HelpRoomActions(Action TurnOff, Action Finish);

public sealed partial class InterviewModel
{
    /// A help room: Learn's room joined to a practice attempt.
    public bool IsHelp => Setup.IsHelp;

    /// What a help room says about the place it joined: a practice room (code, a real Finish) or a page with nothing to finish (a design page,
    /// a card, a story), where Finish only turns help off.
    public bool HelpIsOnPage => Talk is not null || IsDesign;
    public string HelpFinishLabel => HelpIsOnPage ? "Done" : "Finish practice";
    public string HelpFinishTip => HelpIsOnPage
        ? "Turn off help and go back to the page (Ctrl+.)"
        : "Turn off help, then finish and save this attempt to History (Ctrl+.)";
    public string HelpBackLabel => HelpIsOnPage ? "Back to the page" : "Back to practice";
    public string HelpBackTip => (Talk, IsDesign) switch
    {
        (TalkPlace.Card, _) => "Turn off help and go back to the card",
        (TalkPlace.Story, _) => "Turn off help and go back to your story, as you wrote it",
        (null, true) => "Turn off help and go back to the page, with your drawing as it is now",
        _ => "Turn off help and carry on in the practice room, with your code as it is now",
    };

    /// The editor goes back to the practice room now: no read-only, no tear-down and no events from here on.
    public void HandBackEditor() => EditorHandedBack = true;
}

/// What holds a live room still: a sheet over it (flag, keys, leave), or a walkthrough learner's own Pause. Each answers only for itself: one
/// going away leaves the room held by the other.
public enum RoomCover { Flag, Keys, Leave, Pause }
