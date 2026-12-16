namespace OpenGrind.Core;

/// The candidate's current spoken turn, as the ears report it.
internal sealed record CandidateTurn
{
    /// Engine-clock time the voice started.
    public double StartedAt { get; set; }
    public bool Speaking { get; set; } = true;
    /// Engine-clock time the current silence began (null while speaking).
    public double? PauseAt { get; set; }
    /// When the engine heard about that pause.
    public double? PauseDetectedAt { get; set; }
    /// Turn score for the current pause.
    public double? Score { get; set; }
    /// Streaming transcript (UI and barge-in only; never sent to a model).
    public string Partial { get; set; } = "";
    /// Re-decoded transcript of the whole turn, and the engine-clock time it covers up to.
    public string? Decoded { get; set; }
    public double DecodedEnd { get; set; } = double.NegativeInfinity;
    /// True while the interviewer is speaking over this turn (a possible barge-in).
    public bool Overlap { get; set; }
    /// The turn began while the interviewer was speaking.
    public bool BeganDuringInterviewer { get; init; }
    /// This turn stopped the interviewer's line (a take-over). If it turns out not to be speech,
    /// the interviewer carries on (`goOnAfterFalseCut`).
    public bool CutTheLine { get; set; } = false;
    /// The pause at which a backchannel was already played.
    public double? BackchannelledAt { get; set; }
    /// How voice-like the audio was, from the ears, for the transcript that follows it.
    public SpeechEvidence? Evidence { get; set; }
    /// Push-to-talk: the key was released, so this turn ends as soon as its text is in.
    public bool Released { get; set; } = false;

    public CandidateTurn(double startedAt, bool overlap)
    {
        StartedAt = startedAt;
        Overlap = overlap;
        BeganDuringInterviewer = overlap;
    }

    /// The re-decoded text covers the current pause.
    public bool HasFreshTranscript(double tolerance)
    {
        if (!(PauseAt is { } pauseAt && Decoded is not null)) return false;
        return DecodedEnd >= pauseAt - tolerance;
    }

    /// The best text for the models: the fresh re-decode, else the partial, else a stale re-decode.
    public string BestText(double tolerance)
    {
        if (HasFreshTranscript(tolerance) && Decoded is { } decoded) return decoded.Trimmed;
        if (Partial.Trimmed.Length > 0) return Partial.Trimmed;
        return Decoded?.Trimmed ?? "";
    }

    /// Text for barge-in and backchannel decisions: whatever is freshest.
    public string LiveText => Partial.Length == 0 ? (Decoded ?? "") : Partial;

    /// The same turn after the interview was paused: its clock times move on by the pause, so
    /// `elapsed(at:)` still reads the interview second they happened at. Something heard during
    /// the pause happened, as far as the interview goes, as it began.
    public void MovePast(double pauseAt, double lasting)
    {
        double Moved(double time) => Math.Min(time, pauseAt) + lasting;
        StartedAt = Moved(StartedAt);
        PauseAt = PauseAt is { } p ? Moved(p) : null;
        PauseDetectedAt = PauseDetectedAt is { } d ? Moved(d) : null;
        DecodedEnd = Moved(DecodedEnd);
        BackchannelledAt = BackchannelledAt is { } b ? Moved(b) : null;
    }
}

/// A sentence as written (for the transcript and history) and as spoken (for TTS).
internal sealed record Chunk
{
    public string Display { get; set; }
    public string Spoken { get; set; }
    /// What the interviewer draws as this sentence plays, and how many
    /// of them are on the board already.
    public List<PlacedDrawing> Drawings { get; set; } = [];
    public int DrawingsShown { get; set; } = 0;

    public Chunk(string display, string spoken, List<PlacedDrawing>? drawings = null, int drawingsShown = 0)
    {
        Display = display; Spoken = spoken; Drawings = drawings ?? []; DrawingsShown = drawingsShown;
    }
}

/// A tag that reached the board, and where it sat in the line: after `at` words of sentence `chunk`.
internal sealed record DrawnTag
{
    public string Tag { get; set; }
    public int Chunk { get; set; }
    public int At { get; set; }

    public DrawnTag(string tag, int chunk, int at)
    {
        Tag = tag; Chunk = chunk; At = at;
    }
}

/// A drawing from the reply and where its tag sat: after `at` words of the sentence that carries
/// it. It goes on the board as the voice reaches the next word.
internal sealed record PlacedDrawing
{
    public BoardDrawing Drawing { get; set; }
    public int At { get; set; }

    public PlacedDrawing(BoardDrawing drawing, int at)
    {
        Drawing = drawing; At = at;
    }
}

/// What happens when a line finishes.
internal abstract record FinishAction
{
    private FinishAction() { }

    /// The intro is over: reveal the problem (if not yet) and move to clarify.
    public sealed record IntroDone : FinishAction;
    /// End the interview, but only if the line was heard to the end.
    public sealed record EndInterview(EndReason Value) : FinishAction;
    /// A `[NEED_THINKER]` holding line: ask the talker again once the thinker answers.
    public sealed record StallFollowUp : FinishAction;
}

/// One interviewer line being spoken.
internal sealed record Utterance
{
    public Guid Id { get; init; }
    public Guid TranscriptID { get; init; }
    /// The talker turn this line answers; committed to history with what was heard.
    public TalkerConversation.PreparedTurn? Prepared { get; init; }
    public List<Directive> Directives { get; init; }
    public bool IsIntro { get; init; }
    public bool IsNudge { get; init; }
    /// The request this line is the reply to; null for a line the engine says without a model.
    public RunTrigger? Trigger { get; set; }
    /// A walkthrough: the lesson step this line opens (its reply's step tag), set when the line opens. A line cut mid-stream
    /// has no finish actions, so the step rides on the line, and the cursor moves from it only if some of it was heard.
    public int? Step { get; set; }
    /// A walkthrough: the step tag out of range its request told the teacher about (`TalkerRun.ToldOutOfRange`).
    public int? ToldOutOfRange { get; set; }
    public List<Chunk> Chunks { get; set; } = [];
    /// The sentence feed to the speech output: Swift's `AsyncStream<String>.Continuation`.
    public AsyncStreamSource<string>? Continuation { get; set; }
    /// Engine-clock time of the first audio.
    public double? AudibleAt { get; set; }
    /// Spoken text heard so far (from playback progress; everything, without audio output).
    public string HeardSpoken { get; set; } = "";
    /// No more chunks will be added.
    public bool FeedDone { get; set; } = false;
    public bool StopRequested { get; set; } = false;
    public List<FinishAction> FinishActions { get; set; } = [];
    public TurnLatency? Latency { get; set; }
    /// The drawings put on the board during this line, as tags and where they sat, for the talker's
    /// history.
    public List<DrawnTag> Drawn { get; set; } = [];
    /// A drawing of this line put a figure up (`InterviewEngine.PutsFigureUp`): a walkthrough's beat after it is longer.
    public bool PutFigure { get; set; } = false;

    public Utterance(
        Guid id, Guid transcriptID, TalkerConversation.PreparedTurn? prepared, List<Directive> directives, bool isIntro, bool isNudge,
        RunTrigger? trigger = null, List<Chunk>? chunks = null, AsyncStreamSource<string>? continuation = null, double? audibleAt = null,
        string heardSpoken = "", bool feedDone = false, bool stopRequested = false, List<FinishAction>? finishActions = null,
        TurnLatency? latency = null, List<DrawnTag>? drawn = null)
    {
        Id = id; TranscriptID = transcriptID; Prepared = prepared; Directives = directives; IsIntro = isIntro; IsNudge = isNudge;
        Trigger = trigger; Chunks = chunks ?? []; Continuation = continuation; AudibleAt = audibleAt; HeardSpoken = heardSpoken;
        FeedDone = feedDone; StopRequested = stopRequested; FinishActions = finishActions ?? []; Latency = latency; Drawn = drawn ?? [];
    }

    public string DisplayText => string.Join(" ", Chunks.Select(c => c.Display));
    public string SpokenText => string.Join(" ", Chunks.Select(c => c.Spoken));

    /// The written text corresponding to `heardSpoken`, cut at the same word position.
    public string DisplayPrefix(string heardSpoken)
    {
        var remaining = heardSpoken.SpokenWords.Count;
        var parts = new List<string>();
        foreach (var chunk in Chunks)
        {
            var spokenCount = chunk.Spoken.SpokenWords.Count;
            if (remaining >= spokenCount)
            {
                parts.Add(chunk.Display);
                remaining -= spokenCount;
                continue;
            }
            if (remaining > 0)
            {
                var words = chunk.Display.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var take = (int)((double)remaining / Math.Max(spokenCount, 1) * words.Length);
                if (take > 0) parts.Add(string.Join(" ", words.Take(take)));
            }
            break;
        }
        return string.Join(" ", parts);
    }
}

/// Why a talker request was made.
internal enum RunTrigger
{
    Intro, CandidateTurn, Typed, Nudge, CutIn, TimeCheck, StallFollowUp, AfterPause, AfterFalseCut, AfterRun,
    /// A walkthrough: the teacher's next stretch, after a heard line and the beat of silence (`CheckCarryOn`).
    CarryOn,
    /// A walkthrough: the learner picked a step in the lesson's list (`PickStep`).
    PickedStep,
    /// A walkthrough: the learner pressed Your turn (`YourTurn`): the teacher hands the code over.
    YourTurn,
}

internal static class RunTriggerExtensions
{
    extension(RunTrigger trigger)
    {
        /// Someone is owed this reply: the opening, or an answer to their words or their pick. The engine starts
        /// the others again by itself when they are due.
        public bool IsOwed => trigger is RunTrigger.Intro or RunTrigger.CandidateTurn or RunTrigger.Typed or RunTrigger.PickedStep
            or RunTrigger.YourTurn;

        /// A walkthrough's own request: the lesson going on, by itself or where the learner picked.
        public bool WalksOn => trigger is RunTrigger.CarryOn or RunTrigger.PickedStep;
    }
}

/// What a pause stopped, for `resume()` to go on from. Left alone, the candidate's turn waits on a
/// silent room until the silence nudge, which is 75 s to 240 s away.
internal sealed record PausedWork
{
    /// A reply nobody heard a word of: asked for again, as `retryTalker()` does.
    public (RunTrigger Trigger, List<Directive> Directives)? Ask { get; set; }
    /// A line stopped partway through: the interviewer says what was missed.
    public bool LineCut { get; set; } = false;
    /// The turn the pause caught has had its last words. What's said after them, with the
    /// interview paused, wasn't said to the interviewer.
    public bool TurnSealed { get; set; } = false;

    public PausedWork() { }
}

/// One talker request and what has come back so far.
internal sealed record TalkerRun
{
    public int Generation { get; init; }
    public EngineTask? Task { get; set; }
    public RunTrigger Trigger { get; init; }
    /// Opens the interview: the intro request, or one that replaced it before the intro was
    /// heard (the candidate spoke first). Its line presents the problem and ends the intro.
    public bool CarriesIntro { get; set; } = false;
    /// Sent before end of turn: output is buffered, nothing is spoken until committed.
    public bool Speculative { get; set; }
    /// The candidate text this request answers (speculative requests are matched on it).
    public string? TurnText { get; init; }
    public TalkerConversation.PreparedTurn Prepared { get; init; }
    public List<Directive> Directives { get; init; }
    /// The state's "Not yet:" line this request carried (`PhaseGuards.note`).
    public string? MoveNote { get; set; }
    public OutputFilter.Session Filter { get; set; }
    public List<TalkerReplyParser.Output> Buffered { get; set; } = [];
    public List<ControlTag> Tags { get; set; } = [];
    public string Raw { get; set; } = "";
    public ChatCompletion? Completion { get; set; }
    public bool Waited { get; set; } = false;
    public bool Stalled { get; set; } = false;
    public bool EndRequested { get; set; } = false;
    public Guid? UtteranceID { get; set; }
    public TurnLatency Latency { get; set; }
    /// Sentences from the model that passed the filter.
    public int Delivered { get; set; } = 0;
    /// Spoken without a model: the cut-in opener.
    public string? Opener { get; set; }
    public bool IsNudge { get; set; } = false;
    /// Tag-like brackets the parser removed from the reply (never spoken, never acted on).
    public List<string> StrayTags { get; set; } = [];
    /// This run asks again after the previous reply started with this tag: a move the phase
    /// guards refused, or `[WAIT]` to a question for the interviewer. A run is asked again once.
    public ControlTag? RetryOf { get; set; }
    /// A `[TO_*]` tag opening this reply moved the interview.
    public bool Moved { get; set; } = false;
    /// The reply was replaced by a stock line (a second refusal): the stream is no longer read.
    public bool ClosedEarly { get; set; } = false;
    /// Compares the reply with recent lines while it streams; null once it can't be a repeat.
    public RepetitionGuard? Repetition { get; set; }
    /// Sentences held back while the reply might still be a repeat, the drawings tagged in each
    /// (they go, or are dropped, with their own sentence), and their key words.
    public List<string> Held { get; set; } = [];
    public List<List<PlacedDrawing>> HeldTags { get; set; } = [];
    public List<string> HeldWords { get; set; } = [];
    /// Drawings accepted from the reply and waiting for the next sentence to carry them, and how
    /// many the reply has made (`BoardDrawing.Limits.perReply`).
    public List<PlacedDrawing> Drawings { get; set; } = [];
    /// Drawings that stood between the last sentence heard and the first one the length cap cut: they follow the reply's last
    /// sentence, as tags after it do (round four).
    public List<PlacedDrawing> BeforeCut { get; set; } = [];
    /// The reply's last sentence so far was cut for length: in a lesson, a tag after it goes with it (`TrailingDrawings`).
    public bool LastCut { get; set; }
    public int DrawingCount { get; set; } = 0;
    /// The step's part of the map this reply lights, waiting for the reply's first tag or sentence (`ReleaseMapLight`).
    public string? MapLight { get; set; }
    /// Laser points this reply has made; they don't count as drawings (`BoardDrawing.Limits.points`).
    public int PointCount { get; set; } = 0;
    /// Plain steps this reply has kept: one step a reply (`formats/cues.json` tag.checks too-many).
    public int StepCount { get; set; } = 0;
    /// Board tags read but not yet taken, each with its place: they wait for the sentence they sit in, whose numbers a cue's
    /// words may hold (`formats/cues.json` tag.checks typed-number).
    public List<(string Raw, int At)> WaitingBoards { get; set; } = [];
    /// The figures this reply's cues cleared and have not shown again (`formats/cues.json` reading.shown).
    public HashSet<string> ClearedFigures { get; set; } = [];
    /// Cues on a figure that was not on the board when they were read, waiting for a cue of this reply that shows it, each with
    /// the tag it came from.
    public List<(string Figure, Cue Cue, string Tag)> WaitingForFigure { get; set; } = [];
    /// The inputs and menu figures this reply put up just before a cue on them (`formats/cues.json` reading.shown): a later plain
    /// see or show of one in the reply changes nothing and is dropped quietly.
    public HashSet<string> PutUpFirst { get; set; } = [];
    /// A walkthrough: the step this reply opens, from its step tag (in range only), and the tag's number as written.
    public int? Step { get; set; }
    public int? StepWritten { get; set; }
    /// A walkthrough: the out-of-range step tag this request's lesson line told the teacher about. Once a line of its reply
    /// is heard, the teacher has been told.
    public int? ToldOutOfRange { get; set; }
    /// `workRevision` and `boardRevision` when the request was made: an early carry-on is played only if neither moved
    /// while it waited for the beat.
    public int AskedAtWork { get; set; } = 0;
    public int AskedAtBoard { get; set; } = 0;
    /// A walkthrough's carry-on: a question is held until a sentence follows it, and the one the reply ended on, with its
    /// drawings, is said only where a stretch may end on one (`InterviewEngine.SettleClosingQuestion`).
    public bool HoldsClosingQuestion { get; set; } = false;
    /// A Socratic lesson while they're lost: the question the reply ends on isn't said (`InterviewEngine+Lost.cs`).
    public bool CutsClosingQuestion { get; set; } = false;
    public (string Line, List<PlacedDrawing> Tags)? ClosingQuestion { get; set; }

    /// A walkthrough's next stretch, asked at a heard line's end and held until the beat passes (`CheckCarryOn`). Unlike
    /// a speculative answer to a turn, it survives a sound that turns out not to be words.
    public bool IsEarlyCarryOn => Speculative && Trigger == RunTrigger.CarryOn;

    public TalkerRun(
        int generation, RunTrigger trigger, bool speculative, string? turnText, TalkerConversation.PreparedTurn prepared,
        List<Directive> directives, OutputFilter.Session filter, TurnLatency latency)
    {
        Generation = generation; Trigger = trigger; Speculative = speculative; TurnText = turnText; Prepared = prepared;
        Directives = directives; Filter = filter; Latency = latency;
    }
}

/// A walkthrough as it runs: the lesson plan, the step the learner has heard, and whether the teacher waits for them.
internal sealed record WalkState
{
    public LessonOutline Outline { get; init; }
    /// The step heard last, from 0; null before the first step tag was heard.
    public int? Current { get; set; }
    /// The teacher waits: after a `[WAIT]`, after its okay to "hold on", or after carry-ons that said nothing. Until the
    /// learner speaks, types, picks a step or presses Go on.
    public bool Held { get; set; } = false;
    /// Go on was pressed: the next stretch is asked now, without the beat, in any mode.
    public bool GoOnNow { get; set; } = false;
    /// Carry-ons in a row that ended with nothing heard (a repeat, a bare tag, a reply filtered to nothing).
    public int EmptyCarryOns { get; set; } = 0;
    /// When the last carry-on was asked, in interview seconds (its own throttle).
    public double LastAskAt { get; set; } = double.NegativeInfinity;
    /// A note for the next carry-on (the last reply was only a step tag), until a reply carrying it is heard.
    public Directive? Note { get; set; }
    /// A step tag that named no step, until a request has told the teacher and its reply was heard.
    public int? OutOfRange { get; set; }
    /// A written lesson's step tag that skipped ahead or went back, until a step opens in order.
    public int? OutOfOrder { get; set; }
    /// The step they picked (from 1), until a reply to the pick, or one that opens that step, is heard. A sound that cancels
    /// the pick's request before it is heard doesn't lose it (`ReissuePickedStep`); words of theirs replace it.
    public int? PickedPending { get; set; }
    /// The step last logged as begun (`LogLessonStep`), from 0.
    public int? LoggedStep { get; set; }
    /// A typed turn is being added: its own run follows, so nothing is carried on meanwhile.
    public bool AddingTyped { get; set; } = false;
    /// The code step's solution is in the editor, read only, in this language (`ShowSolution`): shown code, not theirs.
    public CodeLanguage? CodeShown { get; set; }
    /// The learner took over and writes the code (`YourTurn`): from here on the lesson is a Socratic one's coding stage.
    public bool YourTurn { get; set; } = false;
    /// When the first step began to sound, and when the step heard last became current, in interview seconds: the pace.
    public double? LessonStartedAt { get; set; }
    public double StepStartedAt { get; set; } = 0;
    /// The step (from 0) whose line last ended on a question ("Any questions so far?"), heard whole.
    public int? CheckedInAt { get; set; }
    /// At the recap: a line asking whether to go over anything again was heard whole, so silence or a no closes the lesson.
    public bool RecapAsked { get; set; } = false;
    /// The line heard last put a figure up: the beat after it is longer (`CarryOnBeat`).
    public bool LastLineShowedFigure { get; set; } = false;
    /// At the recap: a line of it was heard. From then on a carry-on only asks whether to go over anything (`AskGoOver`): a
    /// recap whose closing question was cut had been said a second time.
    public bool RecapHeard { get; set; } = false;
    /// Recap lines heard whole. A map recap walks the map in three or four stretches, so it is heard only after
    /// `InterviewEngine.MapRecapStretches` of them, or once one asks: a walk cut to its first sentence was taken for the whole
    /// recap, and the lesson went straight to asking what to go over (13 Dec).
    public int RecapLines { get; set; } = 0;
    /// The goodbye asked for after that question was heard: the lesson carries on no further by itself.
    public bool Closed { get; set; } = false;
    /// A stepped Socratic lesson: the teacher asks one deciding question a step and waits for the learner, carries on through
    /// the rest of the step once it is answered or told, and the code step is the learner's own (`InterviewEngine+Steps.cs`).
    public bool Asks { get; }
    /// A stepped lesson: the step (from 0) whose deciding question was asked, a line of it heard ending on a question; and the
    /// step whose question the learner then answered, by their next words, or the teacher told, by a silence nudge's answer.
    public int? AskedIn { get; set; }
    public int? AnsweredIn { get; set; }
    /// The question waiting in `AskedIn` is the follow-up to a partly right answer, not the deciding question: a silence
    /// nudge's answer to it doesn't count as told, so a second silence still holds.
    public bool FollowUpWaits { get; set; } = false;
    /// Their answer to the step's question was heard, and the teacher's reply to it not yet: a question that reply ends on is
    /// the one follow-up.
    public bool AnswerReplyDue { get; set; } = false;
    /// A written step (a story question's): the step (from 0) whose exit check was asked, a line of it heard ending on a question
    /// after its question was answered and replied to, and the step whose exit check the learner then answered or a silence
    /// nudge told. While it waits, the step doesn't carry on by itself.
    public int? ExitAskedIn { get; set; }
    public int? ExitAnsweredIn { get; set; }
    /// A written step (from 0) whose exit check was answered and whose next line was heard ending on a question: the step doesn't carry on by itself until they say something or a silence
    /// nudge is heard. Carried on 16 s after such a question, a judged lesson left it unanswered (13 Dec).
    public int? QuestionWaitsIn { get; set; }
    /// The figure parts whose show or add reached the board (`diagram:cache`), so a written step's part is lit once
    /// (`InterviewEngine.MapPartHeld`).
    public HashSet<string> ShownParts { get; set; } = [];

    public WalkState(LessonOutline outline, bool asks = false) { Outline = outline; Asks = asks; }

    /// The recap is the step heard last.
    public bool AtRecap => Current is { } current && Outline.Steps[current].IsRecap;

    /// The lesson carries on no further by itself: the goodbye after the recap's question has been heard.
    public bool Finished => Closed;
}

/// A cut-in the thinker (or the clock) asked for.
internal sealed record CutInCandidate
{
    public CutInReason Reason { get; set; }
    public string? Line { get; set; }
    public double Confidence { get; set; }

    public CutInCandidate(CutInReason reason, string? line, double confidence)
    {
        Reason = reason; Line = line; Confidence = confidence;
    }
}

/// A `[NEED_THINKER]` holding line in progress.
internal sealed record StallState
{
    public double StartedAt { get; set; }
    public int NotebooksAtStart { get; set; }
    public int FailuresAtStart { get; set; }
    public bool LineFinished { get; set; } = false;

    public StallState(double startedAt, int notebooksAtStart, int failuresAtStart, bool lineFinished = false)
    {
        StartedAt = startedAt; NotebooksAtStart = notebooksAtStart; FailuresAtStart = failuresAtStart; LineFinished = lineFinished;
    }
}

/// What the candidate has done so far, from their own words: the facts the phase guards read.
internal sealed record CandidateProgress
{
    /// Words of their own account of an approach since the problem was presented, before
    /// coding (`PhaseGuards.statementWords`).
    public int ApproachWords { get; set; } = 0;
    /// The editor's contents when they last said the code is finished (from coding on). The
    /// claim stands while the code is unchanged; an edit means they're working on it again.
    public string? DoneWithCode { get; set; }
    /// Their turns during testing.
    public int TestingTurns { get; set; } = 0;
    /// Their latest turn asks to end the interview ("can we end the interview?").
    public bool AskedToStop { get; set; } = false;
    /// Their latest turn says goodbye or that they're stopping (a lesson's `[END]` goes through).
    public bool SaidGoodbye { get; set; } = false;

    public CandidateProgress() { }

    /// Takes in one candidate turn, said in `phase` with `code` in the editor.
    public void Note(string text, Phase phase, bool problemRevealed, string code, PhaseGuards guards)
    {
        AskedToStop = guards.AsksToStop(text);
        SaidGoodbye = SaidGoodbye || guards.SaysGoodbye(text);
        if (problemRevealed && phase < Phase.Coding) ApproachWords += guards.StatementWordsWithNames(text);
        if (phase == Phase.Testing) TestingTurns += 1;
        if (phase >= Phase.Coding && guards.SaysDone(text)) DoneWithCode = code;
    }
}

/// Which hard time limits have fired.
internal sealed record LimitFlags
{
    public bool Warned { get; set; } = false;
    public bool ForcedFollowUps { get; set; } = false;
    public bool ForcedWrapUp { get; set; } = false;
    public double? TimeUpAt { get; set; }
    public bool EndScheduled { get; set; } = false;

    public LimitFlags() { }
}

/// Calls on `SpeechInput`, kept in order through one queue.
internal abstract record InputCommand
{
    private InputCommand() { }

    public sealed record CommitTurn : InputCommand;
    public sealed record InterviewerSpeaking(bool Value) : InputCommand;
    public sealed record Vocabulary(List<string> Value) : InputCommand;
}
