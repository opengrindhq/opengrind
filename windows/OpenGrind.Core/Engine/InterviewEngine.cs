namespace OpenGrind.Core;

/// Conducts one interview: the clock, the phases, turn-taking, when the interviewer may
/// speak or cut in, and the talker and thinker calls (docs/mac/architecture.md § Engine).
///
/// Inputs arrive as events (speech, playback, editor, model streams, its own 250 ms tick);
/// outputs are calls on the ports plus an `EngineSnapshot` stream for the UI and an
/// append-only session log. All timing goes through the injected `IInterviewClock`, so a
/// `ManualClock` drives every rule in tests.
///
/// The engine is the only writer of interview state. Model calls and port calls run in
/// tasks it owns, so a barge-in or a speculative cancel is a `Task.Cancel()`.
///
/// Swift's `actor`: all of its code runs on `Actor` (Platform/EngineActor.cs). A public method that Swift calls with `await` from
/// outside returns a `Task` and runs its body inside `Actor.Run`; a call from inside the engine runs at once.
public sealed partial class InterviewEngine
{
    // MARK: Configuration

    /// Swift's `nonisolated let config`.
    public InterviewConfig Config { get; }
    /// The actor's scheduler: everything below runs on it.
    internal readonly EngineActor Actor = new();
    /// `var` only so a failed model can be swapped for another mid-interview (`replaceTalker`).
    internal EngineDependencies Deps;
    internal EngineSettings Settings;
    internal readonly TalkerPrompt TalkerPrompt;
    /// `var` only for help, whose locked words are freed when the solution is shown (`solutionShown`).
    internal OutputFilter OutputFilter;

    /// A Codebase interview's voice keeps its hands off (the output filter's rules); no other interview, Learn or Codebase help does.
    internal static bool HoldsHands(InterviewConfig config) => config.Dossier.IsCodebaseRound && !config.IsLearning;
    internal readonly SpokenTextNormalizer Normalizer = new();
    internal readonly TimePlan Plan;
    /// The hard limits, scaled to the configured length.
    internal readonly TimeLimitSettings TimeLimits;
    internal readonly PhaseGuards PhaseGuards;
    internal readonly int HintLevels;
    /// The editor's starting text in the current language, whose lines are not the candidate's
    /// words (`filterContext`); null when the caller didn't say, and then comment lines stand in
    /// for it. Replaced when the language changes (`languageChanged`).
    internal string StarterCode;
    internal double TotalSeconds => Config.DurationMinutes * 60;
    /// Learn: no time limits, phase budgets or strictness,
    /// hints on request, a cut-in only for a misread problem, and no words held back.
    internal bool Teaching => Config.IsLearning;

    // MARK: Snapshot stream

    private readonly AsyncStreamSource<EngineSnapshot> snapshotSource = AsyncStreamSource<EngineSnapshot>.Newest(1);

    /// Snapshots after every change. Buffers only the newest, so a slow consumer skips
    /// intermediate states rather than falling behind. Finishes when the interview ends.
    public IAsyncEnumerable<EngineSnapshot> Snapshots => snapshotSource.Stream;

    // MARK: Lifecycle

    internal bool Started;
    internal bool Ended;
    internal EndReason? EndedBecause;
    internal double StartClock = 0;
    internal double? PausedAt;
    internal double PausedTotal = 0;
    internal PausedWork PausedWork = new();
    internal Phase Phase = Phase.NotStarted;
    internal double PhaseStartedAt = 0;
    internal List<PhaseMark> PhaseTimeline = [];
    internal bool ProblemRevealed = false;
    /// Some of the opening was heard, or shown with no voice. The statement can be on screen (`problemRevealed`, from the
    /// opening's first audio) before this: a line cut before its first word leaves the opening owed (`introOwed`).
    internal bool OpeningHeard = false;
    internal LimitFlags Limits = new();

    internal EngineTask? TickTask;
    internal EngineTask? InputTask;
    internal EngineTask? OutputTask;
    internal EngineTask? InputCommandTask;
    internal AsyncStreamSource<InputCommand>? InputCommands;
    internal Dictionary<long, EngineTask> WakeTasks = [];
    /// Engine-clock time of the last tick (tests wait on it when they move a manual clock).
    internal double LastTickClock = 0;

    // MARK: Conversation

    internal TalkerConversation Conversation = new();
    internal List<TranscriptEntry> Transcript = [];
    internal CandidateTurn? Turn;
    internal TalkerRun? Run;
    internal int RunGeneration = 0;
    internal Utterance? Utterance;
    internal HashSet<Guid> BackchannelIDs = [];
    internal List<Directive> PendingDirectives = [];
    internal CutInCandidate? PendingCutIn;
    internal TurnLatency? LatestLatency;
    internal List<EngineNotice> Notices = [];
    internal UsageLedger Usage = new();
    internal double? LastTalkerRequestAt;
    /// The last reply was dropped as a repeat; the next request says so (`Directive.repeatedLine`).
    internal bool RepeatNoteDue = false;
    internal CandidateProgress Progress = new();
    internal float InputLevel = 0;
    internal double LastLevelPublishAt = double.NegativeInfinity;
    internal RoomMeasurement? Room;
    /// The ears are measuring the room, and the first line waits for it: the
    /// interviewer's voice would end the measurement before it had heard anything.
    internal bool RoomPending = false;
    /// When the first line stops waiting even without a measurement (set once the ears start).
    internal double? RoomWaitUntil;
    /// That line, held back from the mouth until then.
    internal (Guid Id, IAsyncEnumerable<string> Chunks)? HeldLine;
    internal List<DroppedFragment> DroppedFragments = [];
    /// A reply to their turn, cancelled because they seemed to keep talking (a false end of
    /// turn): when the speech after it is nothing, noise or a backchannel, it is still owed
    /// (`answerOwedReply`). Their words are back in the conversation's pending input.
    internal TurnLatency? ReplyOwed;
    /// Onsets of their speech and typed messages so far, to tell an opening their sound stopped from one
    /// that went unheard on its own (`askForOwedIntro`).
    internal int CandidateSounds = 0;
    /// `candidateSounds` when the opening was last asked of the model.
    internal int? IntroAskedAtSound;
    /// The engine is about to start a request itself (inside `startRun`, or a Retry resuming): the owed opening isn't asked meanwhile.
    internal bool StartingRun = false;
    /// A line of the opening ended unheard by itself: nobody talked over it, and the engine didn't stop, pause or replace it.
    /// The voice isn't playing (`finalizeUtterance`).
    internal bool OpeningUnplayed = false;
    /// They took the floor before the opening was finished: the next reply heard finishes it (`Directive.finishCutOpening`).
    internal bool OpeningCut = false;
    /// Silero's mean over the latest spoken turns of more than two words that counted: the
    /// microphone's own voice, for the noise filter (`FragmentContext.sessionVoices`).
    internal List<float> SessionVoices = [];
    /// Push-to-talk: the talk key is held (`setTalkHeld`).
    internal bool TalkHeld = false;

    // Activity anchors, in interview seconds.
    internal double LastCandidateSpokeAt = 0;
    internal double? LastTypedAt;
    /// The last stroke on the whiteboard (or settled picture): drawing counts as working.
    internal double? LastDrewAt;
    /// The last edit to an unsent reply in the reply box: writing a message is talking.
    internal double? LastDraftedAt;
    internal double LastInterviewerLineEnd = 0;
    /// What was heard of that line, for `EchoFilter`.
    internal string LastInterviewerLine = "";
    internal bool LastLineWasNudge = false;
    internal double LastNudgeAt = double.NegativeInfinity;
    internal double LastProactiveAt = double.NegativeInfinity;
    internal double ThinkingPauseUntil = 0;
    internal double LastBackchannelAt = double.NegativeInfinity;
    /// How many backchannels were said, to alternate `StockLines.backchannels`.
    internal int BackchannelsSaid = 0;
    internal double LastCutInAt = double.NegativeInfinity;
    /// When the interviewer last carried on after a sound that stopped its line wasn't speech.
    internal double LastFalseCutGoOn = double.NegativeInfinity;
    internal double LastStallAt = double.NegativeInfinity;
    /// How many holding lines the stall has said, so the next one is worded differently.
    internal int StallsSaid = 0;
    internal double LastErrorLineAt = double.NegativeInfinity;
    /// The talker failed after its retries; the interview is paused until `retryTalker()`.
    internal ModelFailure? TalkerFailure;
    /// What `retryTalker()` asks again: the failed request's trigger and directives, or null
    /// when nothing needs asking (the line was partly heard, or the engine started it itself).
    internal (RunTrigger Trigger, List<Directive> Directives)? TalkerRetry;
    /// The thinker failed after its retries; it isn't asked again until `retryThinker()`.
    internal ModelFailure? ThinkerFailure;
    internal StallState? Stall;

    // MARK: Code and tests

    internal string Code = "";
    /// The editor's language now: `config.language` until the candidate switches it. Runs,
    /// the talker's live state and the thinker's updates use this one; the frozen system
    /// prompts keep the starting language (`languageChanged`).
    internal CodeLanguage Language;
    internal List<LanguageSwitch> LanguageSwitches = [];
    /// Lines of the candidate's own code (`OwnCode`), kept current with `code`.
    internal int CodeLinesWritten = 0;
    internal List<CodeSnapshot> CodeTimeline = [];
    internal List<TestRunRecord> TestRuns = [];
    /// The last code run the models have been told of: what their states and the phase guards read.
    internal RunResult? LatestRun;
    /// The last code run's result, on the screen (the snapshot's `latestRun`) as soon as it returns. It is ahead of `latestRun`
    /// only while a lesson that records holds the run's news for the learner's run.
    internal RunResult? ShownRun;
    /// Counts code changes, test results and whiteboard pictures. A notebook is current only if
    /// the thinker took its input at the latest revision (`notebookIsCurrent`).
    internal int WorkRevision = 0;
    internal double LastVocabularyAt = double.NegativeInfinity;
    internal List<string> VocabularySent = [];

    // MARK: Quiet checks (`InterviewEngine+QuietCheck.swift`)

    internal List<QuietCheck> QuietChecks = [];
    /// The quiet run in flight. It stays set until the run returns, even after a cancel, so
    /// cancelled runs never pile up.
    internal EngineTask? QuietTask;
    /// Bumped by every cancel: a run that returns under an older generation is dropped.
    internal int QuietGeneration = 0;
    /// When the code will have settled long enough for a check; null when none is wanted.
    internal double? QuietDue;
    /// What the latest kept check ran, and what the candidate's own latest run ran.
    internal QuietKey? LastQuietKey;
    internal QuietKey? LastOwnRunKey;
    /// The result of the run `lastOwnRunKey` describes. Not `testRuns.last`, which may be a later
    /// run the runner failed.
    internal RunResult? LastOwnRunResult;
    /// The candidate's own runs not yet returned: a quiet run never starts beside one.
    internal int OwnRunsInFlight = 0;
    /// The latest result the thinker has been told about (its own run or a quiet check), for
    /// deciding whether a new quiet result is worth waking it for.
    internal RunBrief? ThinkerToldBrief;
    /// Interview seconds when the interview ended.
    internal double? EndedAt;

    // MARK: Whiteboard

    /// The latest settled picture of the board, and when it arrived (interview seconds).
    internal BoardSnapshot? Board;
    /// Help on a system design page: the page's picture, given before start (`setJoinBoard`).
    internal BoardSnapshot? JoinBoard;
    internal double BoardAt = 0;
    /// Counts board pictures; the talker's attachment and the thinker's log are tagged with it.
    internal int BoardRevision = 0;
    /// The board revision the thinker was last told about.
    internal int ThinkerBoardRevision = 0;
    /// A model that can't see pictures was told once that the candidate drew.
    internal bool TalkerToldBoardUnseen = false;
    internal bool ThinkerToldBoardUnseen = false;
    /// What the interviewer has drawn, in order (`InterviewEngine+Drawing.swift`).
    internal List<InterviewerDrawing> InterviewerDrawings = [];
    /// Learn: the teacher's heard replies in a row long enough to explain something that drew
    /// nothing (`EngineSettings.drawNudgeAfter` of them asks for a drawing).
    internal int RepliesWithoutDrawing = 0;
    /// Drawings that didn't reach the board, oldest first, until a reply has been told of them
    /// (`noteDrawingProblem`); `drawingProblemsTold` is how many the latest request carried.
    internal List<DrawingProblem> DrawingTrouble = [];
    internal int DrawingProblemsTold = 0;
    /// The same drawings for the thinker, which writes tags into its lines, in words true for it: told on each run until one comes
    /// back with a notebook; `thinkerDrawingProblemsTold` is how many the run in flight carried.
    internal List<DrawingProblem> ThinkerTrouble = [];
    internal int ThinkerDrawingProblemsTold = 0;
    /// What the board did beyond what a tag asked (a figure replaced, a mark taken off, a tag drawn as its fix or its repair), in
    /// words, told and dropped as `drawingProblems` are; the thinker's copy is told until its run comes back.
    internal List<string> BoardNews = [];
    internal int BoardNewsTold = 0;
    internal List<string> ThinkerBoardNews = [];
    internal int ThinkerBoardNewsTold = 0;
    /// The pre-flight of each tag kept, by its text, until its drawing goes (`InterviewEngine+Preflight.swift`).
    internal Dictionary<string, Preflight> Preflights = [];
    /// Repair calls asked in the reply being read and in the session.
    internal int RepairsInReply = 0;
    internal int RepairsInSession = 0;
    /// The drawer: the draw being asked, at most one; the draws asked this session;
    /// the last draw's number.
    internal List<PendingDraw> Draws = [];
    internal int DrawsAsked = 0;
    internal int DrawNumber = 0;
    /// The new board: the page's newest report, the report (`BoardReport.told`) the talker was last told (a reply
    /// carrying it was heard) and the one its latest request carries, and the one the thinker was last told.
    internal BoardReport? BoardReportLatest;
    /// What this build's board performs (`formats/client.json`): the reader and the rights read it. A test may give a session a
    /// verb the bundled copy does not list yet (`useBoardClient`).
    internal ClientInfo BoardClient = ClientInfo.Current;
    internal string? TalkerReportThrough;
    internal string? TalkerReportOffered;
    internal string? ThinkerReportThrough;
    /// Learn: the notes fallback's calls not landed yet, by the line they write for (`AskLessonNote`).
    internal Dictionary<Guid, NoteAsk> NoteAsks = [];
    /// Learn: the board's notes column, each line with the step it went up in (from 0; null outside a walkthrough), in order:
    /// the written summary's notes (`ReportInput.LessonNotes`).
    internal List<(int? Step, string Text)> LessonNoteLines = [];
    /// The teacher's replies heard so far: the room tells the page each one, and the page ages its marks (`formats/figure.json`
    /// marks.ageing).
    internal int TeacherRepliesHeard = 0;
    /// For each teacher's reply (by its number, the one being said counting as `teacherRepliesHeard + 1`): the addresses of its
    /// cues the reader or the host dropped after reading them, so the page still counts a mark they reach as touched (`formats/figure.json`
    /// marks.ageing, the reply call's aimed in `formats/board.schema.json`). A reply cut off before it counted carries over to the next.
    internal Dictionary<int, List<string>> TeacherAimed = [];
    /// The ids of published tags of cues the page never performed (its call failed or was refused): not waiting any more.
    internal HashSet<int> CueSeqsFailed = [];
    /// Figures whose show or put the page refused, with why, until a report has them on the board again: a cue on one of them is
    /// told as following that refusal, not as naming a figure that was never there.
    internal Dictionary<string, string> RefusedFigures = [];
    /// Every figure id a page report has named in this session: a show of one is a show of a figure made earlier.
    internal HashSet<string> FiguresReported = [];
    /// Whether the model was told once that a show of the figure in view changes nothing (`formats/cues.json` reading.idle).
    internal bool ToldShowIdle = false;
    /// Whether the model was told once that a put of what its figure already shows changes nothing (`formats/cues.json` reading.same).
    internal bool ToldSamePut = false;
    /// The last point kept, until a cue that is no point is kept (`formats/cues.json` reading.again): its targets, the reply it
    /// was in (`teacherRepliesHeard` then) and `workRevision` then, so a later reply or a change of the work forgets it.
    internal (List<string> Targets, int Reply, int Work)? LastPoint;

    // MARK: Live try

    /// The board page's engine, for the trace and args calls; the room sets it (`setBoardPage`). Null: nothing is recorded.
    internal BoardPageCall? BoardPage;
    /// Counts the code runs of a session that records: a recording that lands after a newer code run is dropped.
    internal int YoursGeneration = 0;
    /// The line about the learner's run (`formats/sheet.json` yours) and the code run it is of: in the voice's state while that
    /// code run is the last.
    internal (int Generation, string Line)? YoursLine;
    /// Lines about the learner's run not yet in the thinker's log, with when their code run was.
    internal List<(double At, string Line)> YoursForThinker = [];
    /// The run of theirs the page holds, as its trace call answered: what `run yours` puts up.
    internal BoardHeld.HeldType? YoursHeld;
    /// The code the run of theirs the page holds, or is being recorded, came from: an edit away from it lets the run go
    /// (`forgetYours`).
    internal string? YoursCode;
    /// The code run (`yoursGeneration`) whose run of theirs a page report has shown on the board.
    internal int YoursShownGeneration = 0;
    /// Learn: the code run the teacher hasn't answered yet (`InterviewEngine+AfterRun.swift`).
    internal RunReactionType? RunReaction;
    /// How many code runs have been given a reaction, for `RunReaction.id`.
    internal int RunReactionsMade = 0;
    /// The code runs whose news waits for the learner's run, told in run order: each waits for the one before it.
    internal EngineTask? RunNews;
    /// The one chain of page work about the learner's runs (a forget, a code run's record and trace, a try's record and trace),
    /// so it reaches the page in the order it began: an older recording never lands after a newer code run's forget.
    internal EngineTask? YoursChain;
    /// The code run whose news the models have had. A run of theirs that lands after its news wakes the thinker itself, and a
    /// try on their code is of this run's code.
    internal int YoursToldGeneration = 0;
    /// Each try cue's run, by the cue's text (`formats/cues.json` reading.notRun).
    internal Dictionary<string, TryRun> Tries = [];
    /// Drawings whose word came while a try in them had no run yet, in order, with when the first stops waiting.
    internal List<(BoardDrawing Drawing, double Until, double At)> HeldDrawings = [];

    // MARK: Thinker

    internal ThinkerSession ThinkerSession;
    internal EngineTask? ThinkerTask;
    internal int ThinkerGeneration = 0;
    internal ThinkerCadence ThinkerCadence;
    internal HashSet<Guid> ThinkerSentEntries = [];
    internal int ThinkerTestCursor = 0;
    internal string ThinkerCodeSent = "";
    internal Notebook? Notebook;
    internal double? NotebookAt;
    /// `workRevision` when the in-flight thinker run took its input, and when the current
    /// notebook's run did.
    internal int ThinkerInputRevision = 0;
    internal int NotebookRevision = 0;
    /// How many test runs the in-flight thinker run had seen, and the current notebook's run.
    internal int ThinkerInputRuns = 0;
    internal int NotebookRuns = 0;
    internal int NotebooksReceived = 0;
    internal int ThinkerFailures = 0;
    internal List<Notebook.EvidenceNote> Evidence = [];
    internal List<Notebook.NewClarification> Clarifications = [];
    internal int HintLevelGiven = 0;
    /// A staged Build round: the stage open now, which a Run covers with the ones before it. Null otherwise.
    internal string? BuildStage;
    /// The stage a passing run last covered (with the ones before it).
    internal string? BuildStagePassed;

    // MARK: Codebase

    /// A Codebase Interview: the phases open on their screen, in order. Empty otherwise.
    internal List<string> CodebaseOpen = [];
    /// The planted bugs whose tests a run has passed: their words are no longer held back.
    internal List<string> CodebaseFound = [];
    /// The work log as the room has told it, a line per id (an edit line grows in place).
    internal List<CodebaseWorkLogLine> CodebaseWorkLines = [];
    /// How many work lines the thinker has been told of.
    internal int CodebaseWorkToldThinker = 0;
    /// The prompts' words, by prompt line: what they asked the assistant counts as their own words for the held-back check.
    internal Dictionary<int, string> CodebasePrompts = [];
    /// Every phase this format runs has passed.
    internal bool CodebaseAllPassed = false;
    /// The watch items that have shown, by their signals or a run: only these reach the voice.
    internal HashSet<string> CodebaseShownTraps = [];
    /// Help in a Codebase room: each bug's step on the hint ladder, as it stands (`takeLadder`). A bug at the last step has had its words said by the teacher's ladder, so they are no longer held back.
    internal Dictionary<string, LadderStanding> CodebaseLadder = [];
    /// Help in a Codebase room: how far into the room's session the engine's clock started, so a work log line's time reads on it.
    internal double CodebaseOffset = 0;

    // MARK: Walkthrough (`InterviewEngine+Walkthrough.cs`)

    /// A walkthrough lesson as it runs; null in every other session, Socratic lessons included.
    internal WalkState? Walk;
    /// A Socratic lesson's or help's lost switch, silence hold, standing requests and backstop (`InterviewEngine+Lost.cs`).
    internal LostState Lost = new();

    // MARK: Help

    /// The solution has been shown, at the join or since: help holds nothing back from then on.
    internal bool SolutionIsShown = false;
    /// Told each hint level the teacher gives (`setHintObserver`).
    internal Action<int>? HintObserver;
    /// When the attempt's last run was, in session seconds (before the join, so at most 0); null without one.
    internal double? SeedRunAt;

    // MARK: - Init

    /// Loads and renders the talker and thinker prompts; throws if they're missing from the bundle.
    /// `starterCode` is what the editor opens with (`LocalCodeRunner.starterCode` for the
    /// dossier and language), which Core can't generate itself. It has no default: the candidate's
    /// own lines are the code less this, so a session that left it out would count the starter's
    /// notes and names as theirs. An editor that opens empty passes "".
    public InterviewEngine(InterviewConfig config, EngineDependencies dependencies, string starterCode, EngineSettings? settings = null)
    {
        // With no recorder nothing is recorded, so the sheet lists no try and no run of theirs.
        config = config with { };
        if (dependencies.RunRecorder is null) config.RecordsRuns = null;
        Config = config;
        Language = config.Language;
        StarterCode = starterCode;
        Deps = dependencies;
        // A copy, with the nested settings it changes copied too: the caller's value stays as it was (Swift's `var settings`).
        var s = (settings ?? new EngineSettings()) with { };
        if (config.Dossier.IsDesign)
        {
            // They think aloud while they draw the first picture; the deep dive is a conversation.
            s.TurnPolicy = s.TurnPolicy with { ThinkingAloudPhases = [Phase.Coding] };
            s.DirectQuestions = s.DirectQuestions with { ThinkingAloudPhases = [Phase.Coding] };
            s.Lines = s.Lines with { CodingNudge = "Talk me through what you're drawing.", TestingNudge = "What are you weighing up?" };
            // An interview's reply ends on its question: cut at the cap, a design interview on the voice's model lost the question
            // in 20 of 53 replies and the candidate had nothing to answer (13 Dec).
            if (config.Purpose == SessionPurpose.Interview) s.OutputFilter = s.OutputFilter with { KeepsClosingQuestion = true };
        }
        if (config.Dossier.Format == SessionFormat.Story)
        {
            // They write their story in its fields while help is on: a quiet stretch there is writing, not being stuck.
            s.Lines = s.Lines with { CodingNudge = "How is the story coming along?" };
        }
        if (HoldsHands(config))
        {
            s.ThinkerSchedule = s.ThinkerSchedule with { };
            s.ThinkerSchedule.CodebaseInterview();
        }
        var outline = WalkOutline(config);
        var asks = outline is not null && !config.TeachesAlone;
        if (outline is not null) { if (asks) s.AdaptForSteps(); else s.AdaptForWalkthrough(); }
        else if (config.Purpose == SessionPurpose.Learn) s.AdaptForSocratic();
        // Without a mouth no sound reaches the ears: the echo rules and the speakers' caution are off from the start.
        if (dependencies.SpeechOutput is null) s.OutputRoute = OutputRoute.Headphones;
        Settings = s;
        TalkerPrompt = new TalkerPrompt(config);
        ThinkerSession = new ThinkerSession(config);
        ThinkerCadence = new ThinkerCadence(s.ThinkerSchedule);
        // The teacher names the technique once the learner has found it (or asks for the
        // answer), so nothing is locked; the rest of the filter (praise, narration, length) stays.
        var filterSettings = s.OutputFilter with { };
        filterSettings.OwnName = config.InterviewerName;
        // A Build round's prompts say plainly that they're an AI when sincerely asked.
        filterSettings.HonestAboutAI = config.Dossier.IsBuildRound || config.Dossier.IsCodebaseRound;
        filterSettings.HoldsDesignVerdict = (config.Dossier.IsBuildRound || config.Dossier.IsCodebaseRound) && !config.IsLearning;
        filterSettings.HoldsHands = HoldsHands(config);
        filterSettings.DropsEchoes = config.Dossier.IsCodebaseRound;
        var solutionShown = config.Help?.SolutionShown ?? false;
        SolutionIsShown = solutionShown;
        OutputFilter = OutputFilterFor(config, solutionShown, filterSettings);
        Plan = config.TimePlan;
        var limits = s.TimeLimits.Scaled(toMinutes: config.DurationMinutes);
        // A Codebase round closes on the dossier's wrap-up minutes, not on the coding rounds' reference.
        if (config.Dossier.IsCodebaseRound) limits.ForceFollowUpsAt = (config.TimePlan.FollowUps + config.TimePlan.WrapUp) * 60;
        TimeLimits = limits;
        PhaseGuards = new PhaseGuards(
            s.PhaseGuards, names: new[] { config.InterviewerName }.Concat(config.CandidateName is { } n ? [n] : []));
        HintLevels = config.Dossier.Hints.Select(h => h.Level).DefaultIfEmpty(0).Max();
        // Help's one hint ladder starts from the hints the learner already opened.
        HintLevelGiven = Math.Min(config.Help?.HintLevel ?? 0, config.Dossier.Hints.Select(h => h.Level).DefaultIfEmpty(0).Max());
        BuildStage = config.OpeningBuildStage;
        CodebaseOpen = config.Dossier.CodebaseRound?.Phases.FirstOrDefault() is { } first ? [first.Id] : [];
        Walk = outline is null ? null : new WalkState(outline, asks);
    }

    // MARK: - Public API

    /// Starts the clock, the ears and the mouth, and has the interviewer open the interview.
    public Task Start() => Actor.Run(async () =>
    {
        if (Started) return;
        Started = true;
        StartClock = Now;
        LastTickClock = StartClock;
        Log(new SessionEvent.KindType.Started(Config.Dossier.Id, Config.Language, Config.DurationMinutes, Config.Mode, Config.Strictness,
                                              Settings.TalkerModel, Settings.ThinkerModel));
        if (Config.Mode == IOMode.Voice) Log(new SessionEvent.KindType.OutputRoute(Settings.OutputRoute));
        SetPhase(Phase.Intro, reason: "start");
        var joinRun = Config.IsHelp ? JoinAttempt() : null;

        if (Deps.SpeechOutput is { } output)
        {
            var events = output.Events;
            OutputTask = Actor.Spawn(async ct =>
            {
                await foreach (var @event in events.WithCancellation(ct)) HandlePlayback(@event);
            });
            var phrases = StockPhrases(Config, Settings);
            Actor.Spawn(async () => await output.Prepare(phrases));
        }
        if (Deps.SpeechInput is { } input)
        {
            var commands = AsyncStreamSource<InputCommand>.Unbounded();
            InputCommands = commands;
            InputCommandTask = Actor.Spawn(async ct =>
            {
                await foreach (var command in commands.Stream.WithCancellation(ct))
                {
                    switch (command)
                    {
                        case InputCommand.CommitTurn: await input.CommitTurn(); break;
                        case InputCommand.InterviewerSpeaking s: await input.SetInterviewerSpeaking(s.Value); break;
                        case InputCommand.Vocabulary v: await input.SetVocabulary(v.Value); break;
                    }
                }
            });
            var events = input.Events;
            InputTask = Actor.Spawn(async ct =>
            {
                await foreach (var @event in events.WithCancellation(ct)) HandleInput(@event);
            });
            VocabularySent = SpeechVocabulary_();
            SendInput(new InputCommand.Vocabulary(VocabularySent));
        }
        StartTicking();

        RoomPending = Deps.SpeechOutput is not null && Deps.SpeechInput?.MeasuresRoom == true;
        if (!Config.IsHelp) Conversation.Add("[the candidate joins the call]");
        if (joinRun is { } join)
        {
            // Their failing run is recorded first, so the first line can put their own code up, held up to the
            // recording's 1.5 seconds as a code run's news is.
            Publish();
            Actor.Spawn(async () =>
            {
                await RecordYours(join.Result, join.Code, join.Result.Language, at: 0);
                OpenJoin();
            });
        }
        else
        {
            StartRun(RunTrigger.Intro, directives: [IntroDirective]);
        }
        Publish();

        if (Deps.SpeechInput is { } ears)
        {
            try
            {
                await ears.Start();
                if (RoomPending)
                {
                    var until = Now + Settings.RoomWaitLimit;
                    RoomWaitUntil = until;
                    ScheduleWake(until);
                }
            }
            catch (Exception error)
            {
                Notice(EngineNotice.KindType.SpeechProblem, $"The microphone didn't start: {error.Message}. You can type instead.");
                RoomSettled();
            }
        }
    });

    /// The intro hasn't been heard yet. A candidate who speaks before it arrives cancels the
    /// intro request, so the reply that replaces it must still present the problem: otherwise
    /// the statement stays hidden all interview (seen 30 Oct). Here, not in `startRun`, so a
    /// speculative request and its commit agree on the directives.
    ///
    /// The opening counts as done only once some of it was heard (or shown, with no voice). One dropped
    /// before a word was audible is still owed, and is asked for again when nothing else is going on
    /// (`askForOwedIntro`).
    internal bool IntroOwed => Phase == Phase.Intro && !OpeningHeard && !Config.IsHelp;

    /// The opening is owed and nothing is happening: no request, no line, nobody talking, the room
    /// settled. A sound that cancelled the opening request and came to nothing left the room silent with
    /// the statement hidden (26 Nov). One fallback chain: ask the model; if it was already asked with no
    /// new sound of theirs since, say the stock opening (no model call, so no paid loop); and if a line of
    /// the opening ended unheard by itself (`openingUnplayed`), show the problem without it.
    internal void AskForOwedIntro()
    {
        if (!(Started && !Ended && IntroOwed && !StartingRun && PausedAt is null && TalkerFailure is null && TalkerRetry is null
              && !RoomPending && Run is null && Utterance is null && Turn is null && Stall is null)) return;
        if (OpeningUnplayed)
        {
            OpeningUnplayed = false;
            LogGuard("a line of the opening ended unheard with nobody talking over it; the problem is shown without it");
            FinishIntro();
            Publish();
            return;
        }
        if (IntroAskedAtSound == CandidateSounds)
        {
            LogGuard("the opening was still owed, asked already: said the stock opening");
            var prepared = Conversation.Prepare(state: TurnState(directives: [IntroDirective]).Render());
            SpeakStockLine(Settings.Lines.IntroFallback, prepared, [new FinishAction.IntroDone()]);
            Publish();
            return;
        }
        LogGuard("the opening was still owed with nothing going on: asked for it again");
        StartRun(RunTrigger.Intro, directives: [IntroDirective]);
    }

    /// The first line of a help session that waited for the learner's run to be recorded.
    internal void OpenJoin()
    {
        if (!(Started && !Ended && Run is null && Utterance is null && Transcript.All(e => e.Speaker != Speaker.Interviewer))) return;
        StartRun(RunTrigger.Intro, directives: [IntroDirective]);
        Publish();
    }

    /// What opens the interview: greet, say how it goes, present the problem. Help opens on the learner's work.
    internal Directive IntroDirective =>
        Config.IsHelp ? new Directive.HelpJoin()
        : Walking ? new Directive.WalkIntro(Config.InterviewerName)
        : Stepping ? new Directive.StepsIntro(Config.InterviewerName)
        : Teaching ? new Directive.LearnIntro(Config.InterviewerName)
        : new Directive.Intro(Config.InterviewerName, (int)Math.Round(Config.DurationMinutes, MidpointRounding.AwayFromZero));

    /// Ends the interview now. Stops speech, cancels model calls and finishes the snapshot stream.
    public Task End(EndReason reason = Core.EndReason.UserEnded) => Actor.Run(async () =>
    {
        if (!(Started && !Ended)) return;
        Ended = true;
        EndedBecause = reason;
        EndedAt = Elapsed;
        CancelQuietCheck("the interview ended");
        if (Run is { } r) CancelRun(r, restore: false);
        if (Utterance is { } u)
        {
            if (Deps.SpeechOutput is { } output) Actor.Spawn(async () => await output.Stop(u.Id));
            FinalizeUtterance(u.HeardSpoken, completed: u.FeedDone && Deps.SpeechOutput is null);
        }
        ThinkerTask?.Cancel();
        ThinkerTask = null;
        TickTask?.Cancel();
        foreach (var task in WakeTasks.Values) task.Cancel();
        WakeTasks.Clear();
        if (Code.Length > 0 && CodeTimeline.LastOrDefault()?.Code != Code) SnapshotCode();
        var from = Phase;
        Phase = Phase.Ended;
        PhaseTimeline.Add(new PhaseMark(Phase.Ended, Elapsed));
        Log(new SessionEvent.KindType.PhaseChanged(from, Phase.Ended, RawEnum.Of(reason)));
        Log(new SessionEvent.KindType.Ended(reason));
        Publish();
        snapshotSource.Finish();
        if (Deps.SpeechInput is { } input) await input.Stop();
        InputCommands?.Finish();
        InputTask?.Cancel();
        OutputTask?.Cancel();
    });

    /// Freezes the clock and silences the interviewer until `resume()`, which goes on from what
    /// this stopped. A turn being spoken stays: its words were for the interviewer, so it may
    /// still finish (`finishPausedTurn`).
    public Task Pause() => Actor.Run(() =>
    {
        if (!(Started && !Ended && PausedAt is null)) return;
        PausedAt = Now;
        var stopped = new PausedWork();
        if (Run is { } r)
        {
            if (r.UtteranceID is null && !r.Speculative && r.Trigger.IsOwed) stopped.Ask = (r.Trigger, r.Directives);
            CancelRun(r, restore: r.UtteranceID is null && !r.Speculative);
        }
        if (Utterance is { } u)
        {
            var heard = u.DisplayPrefix(u.HeardSpoken);
            if (heard.Length == 0)
            {
                if (u.Trigger is { } trigger && (trigger.IsOwed || u.Prepared?.Extra is not null)) stopped.Ask = (trigger, u.Directives);
            }
            else if (heard != u.DisplayText || !u.FeedDone)
            {
                stopped.LineCut = true;
            }
            if (Deps.SpeechOutput is { } output) Actor.Spawn(async () => await output.Stop(u.Id));
            FinalizeUtterance(u.HeardSpoken, completed: false);
        }
        PausedWork = stopped;
        Log(new SessionEvent.KindType.Paused());
        Publish();
    });

    public Task Resume() => Actor.Run(() =>
    {
        // A pause for a failed talker ends only through `retryTalker()` (after a switch, too):
        // resuming without asking again would leave the candidate waiting on a silent room.
        if (PausedAt is not { } pausedAt || TalkerFailure is not null) return;
        var seconds = Now - pausedAt;
        PausedTotal += seconds;
        PausedAt = null;
        Log(new SessionEvent.KindType.Resumed());
        GoOnAfterPause(frozenAt: pausedAt, seconds);
        Publish();
    });

    /// Their turn ends, or goes on if they are still talking, and then whatever the pause stopped
    /// is asked for again. With nothing stopped, the room just carries on. A stall follows up by
    /// itself once the thinker has answered (`checkStall`).
    private void GoOnAfterPause(double frozenAt, double seconds)
    {
        var stopped = PausedWork;
        PausedWork = new PausedWork();
        if (Turn is { } t)
        {
            t.MovePast(pauseAt: frozenAt, lasting: seconds);
            if (t.Speaking && !stopped.TurnSealed) return;
            DeclareEndOfTurn(t);
        }
        else
        {
            // The ears would carry what was said during the pause into the next turn.
            SendInput(new InputCommand.CommitTurn());
        }
        if (!(Run is null && Utterance is null && Stall is null)) return;
        if (stopped.Ask is { } ask)
        {
            StartRun(ask.Trigger, directives: ask.Directives);
        }
        else if (stopped.LineCut)
        {
            StartRun(RunTrigger.AfterPause, events: ["[back after a pause]"], directives: [new Directive.FinishCutLine()]);
        }
        else
        {
            AnswerOwedReply();
        }
    }

    /// A typed message from the candidate (text modes). It is a complete turn: the
    /// interviewer answers immediately, cutting its own line short if it was mid-sentence.
    public Task CandidateTyped(string text) => Actor.Run(() =>
    {
        var message = text.Trimmed;
        if (!(Started && !Ended && PausedAt is null && message.Length > 0)) return;
        Walk?.AddingTyped = true;
        if (Utterance is { } u && !u.StopRequested) TakeOver();
        if (Run is { } r) CancelRun(r, restore: r.UtteranceID is null && !r.Speculative);
        Walk?.AddingTyped = false;
        LastCandidateSpokeAt = Elapsed;
        CandidateSounds += 1;
        AppendTranscript(new TranscriptEntry(Speaker.Candidate, message, start: Elapsed, end: Elapsed));
        NoteThinkingTimeRequest(message);
        Walk?.PickedPending = null;
        StepAnswerHeard(message);
        StartRun(RunTrigger.Typed, extra: message);
        RequestThinker(ThinkerUpdate.Reason.CandidateTurn, delay: Settings.ThinkerSchedule.TurnDebounce);
        Publish();
    });

    /// The candidate is writing a reply in the reply box and hasn't sent it (the room reports an edit at most every 5 s).
    /// A message being written is the candidate talking, so it holds off the silence nudges, as speech does, and starts
    /// nothing: the nudge's quiet is counted from the last edit.
    public Task DraftActivity() => Actor.Run(() =>
    {
        if (!(Started && !Ended)) return;
        LastDraftedAt = Elapsed;
    });

    /// The editor contents changed (the UI debounces keystrokes). Line breaks are read as `\n` only: a paste or an
    /// imported file may bring `\r\n`, which would reach the models and the report.
    public Task CodeChanged(string edited) => Actor.Run(() =>
    {
        var newCode = CodebaseReply.Normalized(edited);
        if (!(Started && !Ended && newCode != Code)) return;
        // A walkthrough's solution on screen is the teacher's code: not theirs, not snapshotted, not counted.
        if (ShowsSolution) return;
        Code = newCode;
        CodeLinesWritten = OwnCode.Count(newCode, StarterCode);
        LastTypedAt = Elapsed;
        WorkRevision += 1;
        DropStaleCutIn(because: "the code changed");
        CancelQuietCheck("the code changed");
        ScheduleQuietCheck();
        if (YoursCode is { } ran && ran != newCode) ForgetYours(because: "their code changed since the run");
        if (CodeTimeline.LastOrDefault() is { } last)
        {
            if (Elapsed - last.At >= 10) SnapshotCode();
        }
        else
        {
            SnapshotCode();
        }
        ScheduleWakeAtElapsed(ThinkerCadence.CodeChanged(at: Elapsed));
        UpdateVocabulary();
        Publish();
    });

    /// The candidate switched the editor to another language. `code` is that language's draft
    /// (its starter the first time), `starterCode` its starter, and `leaving` the code the old
    /// language was left with, if the change feed may not have delivered it yet.
    ///
    /// The departing draft is snapshotted, the new language's code replaces the mirror (so code
    /// written counts in the current language only), and the models get one event line. The
    /// cached system prompts are not re-rendered: the live state and the thinker's update name
    /// the language now in use (docs/mac/modules/core.md § Changing language).
    public Task LanguageChanged(CodeLanguage newLanguage, string code, string starterCode, string? leaving = null) => Actor.Run(() =>
    {
        if (!(Started && !Ended && newLanguage != Language)) return;
        if (ShowsSolution) { SolutionLanguageChanged(newLanguage, starterCode); return; }
        var newCode = CodebaseReply.Normalized(code);
        if (leaving is not null && CodebaseReply.Normalized(leaving) is var left && left != Code)
        {
            Code = left;
            LastTypedAt = Elapsed;
        }
        if (Code.Length > 0 && (CodeTimeline.LastOrDefault() is not { } l || l.Code != Code || l.Language != SnapshotLanguage))
        {
            SnapshotCode();
        }
        var change = new LanguageSwitch(at: Elapsed, from: Language, to: newLanguage);
        Language = newLanguage;
        LanguageSwitches.Add(change);
        StarterCode = starterCode;
        Code = newCode;
        CodeLinesWritten = OwnCode.Count(newCode, starterCode);
        LastTypedAt = Elapsed;
        WorkRevision += 1;
        DropStaleCutIn(because: "the language changed");
        CancelQuietCheck("the language changed");
        ScheduleQuietCheck();
        if (YoursCode is not null) ForgetYours(because: "they changed language since the run");
        Log(new SessionEvent.KindType.LanguageChanged(change.From, change.To));
        if (Code.Length > 0) SnapshotCode();
        AddEvent(change.EventLine);
        ScheduleWakeAtElapsed(ThinkerCadence.CodeChanged(at: Elapsed));
        UpdateVocabulary();
        Publish();
    });

    /// Runs the candidate's code against the dossier tests and tells the models about it.
    ///
    /// Their run always has the runner first: a quiet check in flight is cancelled, and none
    /// starts until the models have been told of this one. Returns once the result is on the screen.
    public Task<RunResult?> RunTests() => Actor.Run(async () =>
    {
        if (!(Started && !Ended)) return null;
        // The solution on screen is the teacher's: a run of it would be recorded as theirs. The room keeps Run off.
        if (ShowsSolution)
        {
            LogGuard("refused a run: the solution on screen is the teacher's code");
            return null;
        }
        if (Deps.CodeRunner is not { } runner)
        {
            Notice(EngineNotice.KindType.Runner, "No code runner is available.");
            return null;
        }
        CancelQuietCheck("their own run started");
        if (Teaching) SupersedeRunReaction();
        // Counted till the models are told of it, so no quiet check starts beside it.
        OwnRunsInFlight += 1;
        var runCode = Code;
        var runLanguage = Language;
        var runStage = BuildStage;
        var at = Elapsed;
        if (CodeTimeline.LastOrDefault()?.Code != runCode) SnapshotCode();
        var runDossier = RunDossier(through: runStage);
        var result = await Execute(runner, runCode, runLanguage, runDossier, build: Config.Dossier.IsBuildRound, signature: Config.Dossier.Signature);
        if (Ended)
        {
            OwnRunsInFlight -= 1;
            return result;
        }
        // The screen has the result at once. In a lesson that records, what the models are told of it waits for the learner's
        // run, up to 1.5 s, behind any earlier run's news; the caller does not wait for it.
        ShownRun = result;
        if (!(RecordsRuns && BoardPage is not null))
        {
            TellRun(result, runCode, runLanguage, runStage, runDossier, at);
            return result;
        }
        Publish();
        var earlier = RunNews;
        RunNews = Actor.Spawn(async () =>
        {
            if (earlier is not null) await earlier.Value;
            await RecordThenTell(result, runCode, runLanguage, runStage, runDossier, at);
        });
        return result;
    });

    /// The learner's run is recorded first, holding the code run's news up to 1.5 s, then the models are told of the code run.
    private async Task RecordThenTell(RunResult result, string runCode, CodeLanguage runLanguage, string? runStage, ProblemDossier runDossier,
                                      double at)
    {
        await RecordYours(result, runCode, runLanguage, at);
        if (Ended)
        {
            OwnRunsInFlight -= 1;
            return;
        }
        TellRun(result, runCode, runLanguage, runStage, runDossier, at);
    }

    /// Waits until every code run's news has been told (tests, and a caller that needs the models' view).
    internal async Task RunNewsTold()
    {
        while (RunNews is { } news)
        {
            await news.Value;
            if (ReferenceEquals(RunNews, news)) RunNews = null;
        }
    }

    /// The models are told of a code run: its record, the event line and the thinker's turn. Ends the run's count in flight.
    private void TellRun(RunResult result, string runCode, CodeLanguage runLanguage, string? runStage, ProblemDossier runDossier, double at)
    {
        OwnRunsInFlight -= 1;
        LatestRun = result;
        TestRuns.Add(new TestRunRecord(at, runCode, result));
        if (!result.IsRunnerFailure)
        {
            LastOwnRunKey = new QuietKey(runCode, runLanguage, runStage);
            LastOwnRunResult = result;
        }
        WorkRevision += 1;
        DropStaleCutIn(because: "a test run finished");
        Log(new SessionEvent.KindType.TestRun(result));
        var stages = BuildSpec.TallyLine(result, runDossier) is { } tally ? $" (by stage: {tally})" : "";
        AddEvent($"[ran the tests: {ShortSummary(result)}{stages}]");
        var stageBefore = BuildStage;
        OpenNextBuildStage(after: result);
        AwaitReaction(result, openedStage: BuildStage != stageBefore);
        RequestThinker(ThinkerUpdate.Reason.TestRun, delay: 0);
        // An edit made while it ran still gets its check (its edit asked for one, unless that went).
        if (Code != runCode && QuietDue is null) ScheduleQuietCheck();
        Publish();
    }

    /// The tests a run covers: a Build round's through the stage open now (classic: every main
    /// stage), otherwise the dossier's, hidden ones included.
    internal ProblemDossier RunDossier(string? through) =>
        Config.Dossier.IsBuildRound ? Config.Dossier.ForBuildStage(through) : Config.Dossier;

    /// One run on the runner, as the candidate's Run makes it: one result per test it was given,
    /// whatever the runner returned.
    internal static async Task<RunResult> Execute(ICodeRunner runner, string code, CodeLanguage language, ProblemDossier dossier, bool build,
                                                  Signature signature, CancellationToken cancellationToken = default)
    {
        if (build)
        {
            var project = BuildProjectText.Project(code, language, signature);
            return (await runner.Run(project, dossier, dossier.Tests, cancellationToken)).Covering(dossier.Tests);
        }
        return (await runner.Run(code, language, dossier, dossier.Tests, cancellationToken)).Covering(dossier.Tests);
    }

    /// The audio route changed (headphones plugged in or out).
    public Task SetOutputRoute(OutputRoute route) => Actor.Run(() =>
    {
        // Nothing plays without a mouth (typed, or talk and read), so the route is no echo risk and doesn't matter.
        if (Deps.SpeechOutput is null) return;
        var changed = route != Settings.OutputRoute;
        Settings.OutputRoute = route;
        if (Started && changed && Config.Mode == IOMode.Voice) Log(new SessionEvent.KindType.OutputRoute(route));
        // A line already playing: the ears' thresholds follow the new route now, not at the next line.
        if (changed && Deps.SpeechOutput is not null && HeldLine is null && Utterance is { } u && !u.StopRequested)
        {
            SendInput(new InputCommand.InterviewerSpeaking(EchoCanReachEars));
        }
    });

    public Task<EngineSnapshot> CurrentSnapshot() => Actor.Run(() => MakeSnapshot());

    /// Everything the report is written from. Its time is when the interview ended, however
    /// long after that it is asked for. Its quiet checks are those made so far: the session adds
    /// the final one (`finalQuietCheck`).
    public Task<ReportInput> ReportInput() => Actor.Run(() =>
    {
        var end = EndedAt ?? Elapsed;
        var timeline = CodeTimeline.ToList();
        if (Code.Length > 0 && timeline.LastOrDefault()?.Code != Code)
        {
            timeline.Add(new CodeSnapshot(end, Code, SnapshotLanguage));
        }
        return new ReportInput(
            config: Config, transcript: Transcript.ToList(), codeTimeline: timeline, testRuns: TestRuns.ToList(), evidence: Evidence.ToList(),
            finalNotebook: Notebook, phaseTimeline: PhaseTimeline.ToList(), hintLevelGiven: HintLevelGiven, endReason: EndedBecause,
            elapsed: end, languageSwitches: LanguageSwitches.ToList(),
            board: Board is { IsEmpty: false } b ? new BoardPicture(b, BoardAt) : null,
            quietChecks: QuietChecksCanRun ? QuietChecks.ToList() : null, lessonNotes: LessonNotesForReport);
    });

    // MARK: - Time

    internal double Now => Deps.Clock.Now;

    /// Interview seconds: pauses excluded, frozen while paused.
    internal double Elapsed
    {
        get
        {
            if (!Started) return 0;
            return (PausedAt ?? Now) - StartClock - PausedTotal;
        }
    }

    /// Interview seconds at an engine-clock time. Swift's `elapsed(at:)`: C# can't overload a property.
    internal double ElapsedAt(double clockTime) => Math.Max(0, clockTime - StartClock - PausedTotal);

    internal double Remaining => TotalSeconds - Elapsed;
    internal double PhaseElapsed => Elapsed - PhaseStartedAt;

    internal double Budget(Phase phase) => Plan.Minutes(phase) * 60;

    /// The current phase's budget as the engine applies it (`PhaseGuards.effectiveBudget`).
    internal double PhaseBudget => PhaseGuards.EffectiveBudget(PhaseFacts());

    // MARK: - Phases

    internal void SetPhase(Phase target, string reason)
    {
        if (!(target > Phase) || Ended) return;
        var from = Phase;
        Phase = target;
        PhaseStartedAt = Elapsed;
        PhaseTimeline.Add(new PhaseMark(target, Elapsed));
        Log(new SessionEvent.KindType.PhaseChanged(from, target, reason));
        LostScopeMoved();
        if (target is Phase.Coding or Phase.Testing or Phase.FollowUps)
        {
            RequestThinker(ThinkerUpdate.Reason.PhaseChange, delay: Settings.ThinkerSchedule.TurnDebounce);
        }
    }

    /// What the phase guards judge a request by, from facts only.
    ///
    /// - Parameter pendingTurn: a candidate turn not yet in the transcript, counted as if it
    ///   were: a speculative request answers a turn before end of turn adds it, and its "Not
    ///   yet:" line and budget must already reflect what that turn says.
    internal PhaseFacts PhaseFacts(string? pendingTurn = null)
    {
        var p = Progress with { };
        if (pendingTurn is not null) NoteProgress(pendingTurn, ref p);
        return new PhaseFacts(
            phase: Phase, elapsed: Elapsed, total: TotalSeconds, phaseStartedAt: PhaseStartedAt, plan: Plan,
            timeLimits: TimeLimits, approachWords: p.ApproachWords, codeLinesWritten: CodeLinesWritten,
            lastRun: LatestRun, lastRunIsOfCurrentCode: LastRunRecord?.Code == Code,
            saidDone: p.DoneWithCode == Code, testingTurns: p.TestingTurns, askedToStop: p.AskedToStop, saidGoodbye: p.SaidGoodbye,
            timeUp: Limits.TimeUpAt is not null, untimed: Teaching, talkOnly: Config.Dossier.IsTalk, helping: Config.IsHelp,
            designing: Config.Dossier.IsDesign, hasDrawn: LastDrewAt is not null,
            walking: Stepping,
            atRecap: Walk?.AtRecap == true || (Run?.Step is { } runStep && Walk?.Outline.Steps[runStep].IsRecap == true));
    }

    // MARK: - Transcript, events, log

    internal void AppendTranscript(TranscriptEntry entry)
    {
        Transcript.Add(entry);
        Log(new SessionEvent.KindType.Transcript(entry));
        if (entry.Speaker == Speaker.Candidate)
        {
            NoteProgress(entry.Text);
            // Their words lift a hold: the teacher answers, then the lesson goes on.
            if (Walk is { } walk)
            {
                walk.Held = false;
                walk.EmptyCarryOns = 0;
            }
            LostHeard(entry.Text);
        }
    }

    /// What the candidate's words say about their progress (`PhaseFacts`).
    internal void NoteProgress(string text) => NoteProgress(text, ref Progress);

    internal void NoteProgress(string text, ref CandidateProgress p) =>
        p.Note(text, Phase, ProblemRevealed, Code, PhaseGuards);

    /// A bracketed event the models should see, also shown in the transcript.
    internal void AddEvent(string text)
    {
        Conversation.Add(text);
        AppendTranscript(new TranscriptEntry(Speaker.Event, text, start: Elapsed, end: Elapsed));
    }

    internal void Log(SessionEvent.KindType kind) => Deps.EventSink?.Record(new SessionEvent(Elapsed, Now, kind));

    /// A guard acted on a model's output (a refused move, stray tags, a repeat, a stale cut-in).
    /// Logged only: the person in the interview never sees these. `SessionEvent` has no kind for
    /// them yet, so they go in the log as notices whose message starts with "Guard:".
    internal void LogGuard(string message) =>
        Log(new SessionEvent.KindType.Notice(new EngineNotice(Elapsed, EngineNotice.KindType.ModelError, "Guard: " + message)));

    internal void Notice(EngineNotice.KindType kind, string message)
    {
        var n = new EngineNotice(Elapsed, kind, message);
        Notices.Add(n);
        if (Notices.Count > 20) Notices.RemoveRange(0, Notices.Count - 20);
        Log(new SessionEvent.KindType.Notice(n));
        Publish();
    }

    internal void SendInput(InputCommand command) => InputCommands?.Yield(command);

    internal void SnapshotCode()
    {
        CodeTimeline.Add(new CodeSnapshot(Elapsed, Code, SnapshotLanguage));
        Log(new SessionEvent.KindType.Code(Code));
    }

    /// What a code snapshot records as its language: null for the interview's own.
    internal CodeLanguage? SnapshotLanguage => Language == Config.Language ? null : Language;

    /// The current language, for the editor and the report; the switches so far.
    public Task<(CodeLanguage Language, List<LanguageSwitch> Switches)> CurrentLanguage() =>
        Actor.Run(() => (Language, LanguageSwitches.ToList()));

    internal static string ShortSummary(RunResult r) => r.Status switch
    {
        RunResult.StatusType.Passed or RunResult.StatusType.Failed => $"{r.PassedCount}/{r.Cases.Count} passed",
        RunResult.StatusType.CompileError => new RunWording(r).Noun,
        RunResult.StatusType.RuntimeError => $"runtime error, {r.PassedCount}/{r.Cases.Count} passed",
        RunResult.StatusType.Timeout => $"timed out, {r.PassedCount}/{r.Cases.Count} passed",
        RunResult.StatusType.MemoryLimit => "ran out of memory",
        RunResult.StatusType.Unavailable or RunResult.StatusType.InternalError => "the runner failed",
        _ => throw new InvalidOperationException(),
    };

    // MARK: - Snapshot

    internal InterviewerState InterviewerState
    {
        get
        {
            if (!Started || Ended || PausedAt is not null) return InterviewerState.Idle;
            if (Utterance is not null) return InterviewerState.Speaking;
            if (Run is { } r && !r.Speculative) return InterviewerState.Thinking;
            return InterviewerState.Listening;
        }
    }

    internal EngineSnapshot MakeSnapshot()
    {
        var snapshot = new EngineSnapshot(
            phase: Phase, isPaused: PausedAt is not null, elapsed: Elapsed, remaining: Math.Max(0, Remaining),
            phaseRemaining: PhaseBudget - PhaseElapsed, transcript: Transcript.ToList(), interviewer: InterviewerState,
            candidateSpeaking: Turn?.Speaking ?? false, candidatePartial: Turn?.Partial ?? "",
            problemRevealed: ProblemRevealed, latestRun: ShownRun, hintLevelGiven: HintLevelGiven,
            latestLatency: LatestLatency, notebook: Notebook, notices: Notices.ToList(), usage: Usage, endReason: EndedBecause,
            lastTalkerRequestAt: LastTalkerRequestAt, inputLevel: InputLevel, talkerFailure: TalkerFailure,
            thinkerFailure: ThinkerFailure, room: Room, droppedFragments: DroppedFragments.ToList());
        snapshot.HeardOfLine = Utterance is { } u ? u.DisplayPrefix(u.HeardSpoken) : null;
        snapshot.BoardDrawings = InterviewerDrawings.ToList();
        snapshot.TeacherReplies = TeacherRepliesHeard;
        snapshot.TeacherAimed = TeacherAimed.ToDictionary(p => p.Key, p => p.Value.ToList());
        snapshot.BuildStage = BuildStage;
        snapshot.Lesson = LessonProgress;
        return snapshot;
    }

    internal void Publish() => snapshotSource.Yield(MakeSnapshot());

    // MARK: - Helpers

    /// Every line worth rendering into the phrase cache before an interview, exactly as
    /// `start()` hands it to `SpeechOutput.prepare`: the stock lines (backchannel, cut-in opener,
    /// holding line, nudges, error and fallback lines, closing), the per-phase neutral lines the
    /// output filter and the phase guards fall back to, and the dossier's clarification answers
    /// and hints, each through the TTS normaliser (cache keys are the spoken text), de-duplicated
    /// in order. Public so a session can render the cache before `start()` without mirroring it.
    public static List<string> StockPhrases(InterviewConfig config, EngineSettings settings)
    {
        var phrases = settings.Lines.All.ToList();
        phrases.AddRange(Enum.GetValues<Phase>().SelectMany(OutputFilter.FallbackLines));
        if (config.TeachesAlone && WalkOutline(config) is not null) phrases.AddRange([.. StockLines.Walkthrough.All, .. OutputFilter.WalkFallbackLines]);
        phrases.AddRange(config.Dossier.Clarifications.Select(c => c.Answer));
        phrases.AddRange(config.Dossier.Hints.Select(h => h.Text));
        var normalizer = new SpokenTextNormalizer();
        var seen = new HashSet<string>();
        return phrases.Select(normalizer.Normalize).Where(seen.Add).ToList();
    }

    internal void UpdateVocabulary()
    {
        if (!(Deps.SpeechInput is not null && Elapsed - LastVocabularyAt >= 15)) return;
        LastVocabularyAt = Elapsed;
        var terms = SpeechVocabulary_();
        if (terms.SequenceEqual(VocabularySent)) return;
        VocabularySent = terms;
        SendInput(new InputCommand.Vocabulary(terms));
    }

    /// The user's dictionary, the dossier's vocabulary, the general interview terms and the
    /// identifiers in the code (the starter code until the editor reports any), in that order
    /// (`SpeechVocabulary.terms`). Swift's `speechVocabulary()`: the name is the type's in C#.
    internal List<string> SpeechVocabulary_() =>
        Core.SpeechVocabulary.Terms(
            dictionary: Config.SpeechDictionary, dossier: Config.Dossier.Vocabulary,
            identifiers: Identifiers(Code.Length == 0 ? StarterCode : Code, limit: 60));

    private static readonly HashSet<string> Keywords =
    [
        "def", "return", "for", "while", "if", "else", "elif", "and", "or", "not", "in", "is", "None", "True", "False",
        "int", "long", "void", "public", "private", "static", "class", "new", "const", "let", "var", "function",
        "auto", "vector", "string", "bool", "boolean", "std", "include", "using", "namespace", "self", "this",
        "import", "from", "range", "len", "break", "continue", "pass", "null", "undefined", "true", "false", "List",
    ];

    /// Distinct identifiers of three or more characters, in order of first use.
    public static List<string> Identifiers(string code, int limit)
    {
        var seen = new HashSet<string>();
        var @out = new List<string>();
        var current = new System.Text.StringBuilder();
        void Flush()
        {
            var word = current.ToString();
            if (Characters.Count(word) >= 3 && !Characters.IsNumber(Characters.Prefix(word, 1)) && !Keywords.Contains(word) && seen.Add(word))
            {
                @out.Add(word);
            }
            current.Clear();
        }
        foreach (var ch in Characters.Of(code))
        {
            if (Characters.IsLetter(ch) || Characters.IsNumber(ch) || ch == "_") current.Append(ch); else Flush();
            if (@out.Count >= limit) break;
        }
        Flush();
        return @out.Take(limit).ToList();
    }
}
