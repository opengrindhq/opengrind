namespace OpenGrind.Core;

/// The engine's collaborators. Speech, the runner and the event sink are optional: text mode
/// runs with no speech at all, and tests leave out what they don't exercise.
public sealed record EngineDependencies
{
    public IChatModel Talker { get; set; }
    public IChatModel Thinker { get; set; }
    public ISpeechInput? SpeechInput { get; set; }
    public ISpeechOutput? SpeechOutput { get; set; }
    public ICodeRunner? CodeRunner { get; set; }
    public IInterviewClock Clock { get; set; }
    public ISessionEventSink? EventSink { get; set; }
    /// Records runs for the board: the learner's code after a failed run, and try's runs. Null records nothing, and
    /// the session then has no try (`CueRights.records`). The host passes one only when its `canRecord()` said yes.
    public IRunRecorder? RunRecorder { get; set; }
    /// The board's drawer, when it has a model of its own; null asks the thinker's.
    public IChatModel? Drawer { get; set; }

    public EngineDependencies(
        IChatModel talker, IChatModel thinker, ISpeechInput? speechInput = null,
        ISpeechOutput? speechOutput = null, ICodeRunner? codeRunner = null,
        IInterviewClock? clock = null, ISessionEventSink? eventSink = null, IRunRecorder? runRecorder = null,
        IChatModel? drawer = null)
    {
        Talker = talker; Thinker = thinker; SpeechInput = speechInput; SpeechOutput = speechOutput;
        CodeRunner = codeRunner; Clock = clock ?? new SystemClock(); EventSink = eventSink; RunRecorder = runRecorder;
        Drawer = drawer;
    }
}

/// Every tunable number the engine uses. The reasons
/// for each are in docs/mac/modules/core.md.
///
/// A class record: nested settings are shared by a `with` copy, so copy a nested one before changing it in a copy
/// (`settings.Silence = settings.Silence with { CodingNudgeAfter = 99 }`).
public sealed record EngineSettings
{
    // Models
    public string TalkerModel { get; set; } = "claude-haiku-5-5";
    public Effort? TalkerEffort { get; set; } = Effort.Low;
    public ThinkingMode TalkerThinking { get; set; } = ThinkingMode.Disabled;
    public int TalkerMaxTokens { get; set; } = 250;
    public string ThinkerModel { get; set; } = "claude-sonnet-5-5";
    public Effort? ThinkerEffort { get; set; } = Effort.Medium;
    public ThinkingMode ThinkerThinking { get; set; } = ThinkingMode.Adaptive;
    public int ThinkerMaxTokens { get; set; } = 8000;
    /// The board's drawer: null runs it on the thinker's model and effort.
    public string? DrawerModel { get; set; }
    public Effort? DrawerEffort { get; set; }

    /// The drawer's model and effort in use: its own, else the thinker's.
    public string DrawerModelInUse => DrawerModel ?? ThinkerModel;
    public Effort? DrawerEffortInUse => DrawerModel is null ? ThinkerEffort : DrawerEffort;
    /// How the drawer is asked: at most this many draws a session, one at a time, each given up after
    /// `deadline` seconds, its reply held to `maxTokens`. The 13 Nov measurements: 3.3 s median a figure, a few cents each.
    public DrawerSettings Drawer { get; set; } = new();
    /// The most a board repair may write. Null: the short cap of one tag. A talker that reasons anyway has its roomy cap here, since it
    /// is asked for thinking off and can't (`InterviewEngine.repairMaxTokens`).
    public int? RepairMaxTokens { get; set; }

    /// Where the interviewer's voice comes out; headphones allow quicker barge-in.
    public OutputRoute OutputRoute { get; set; } = OutputRoute.Unknown;

    /// How often the engine re-checks its timers.
    public double TickInterval { get; set; } = 0.25;
    /// The first line waits for the ears' room measurement (2 s after 0.25 s of settling) at
    /// most this long after the microphone starts, in case no measurement comes.
    public double RoomWaitLimit { get; set; } = 3;

    public TurnPolicy TurnPolicy { get; set; } = new();
    public BargeInPolicy BargeIn { get; set; } = new();
    /// Start the talker at a confident pause, before end of turn is declared.
    public bool SpeculativeStart { get; set; } = true;
    /// How long end of turn waits for the re-decoded transcript before using the partial.
    public double TranscriptWait { get; set; } = 0.5;
    /// How close a transcript's end must be to the pause to count as covering it.
    public double TranscriptTolerance { get; set; } = 0.15;
    /// Short turns that are probably noise turned into words are dropped.
    public NoiseFilter NoiseFilter { get; set; } = new();
    /// On speakers, the interviewer's own voice that came back as a turn is dropped.
    public EchoFilter EchoFilter { get; set; } = new();
    /// Push-to-talk: the candidate holds a key while speaking (`InterviewEngine.setTalkHeld`).
    /// A turn then ends when the key is released, not at a pause.
    public bool PushToTalk { get; set; } = false;

    public SilenceSettings Silence { get; set; } = new();
    public BackchannelSettings Backchannel { get; set; } = new();
    public CutInSettings CutIn { get; set; } = new();
    public ThinkerSchedule ThinkerSchedule { get; set; } = new();
    /// Interviews run the candidate's settled code on every test without showing it.
    public QuietCheckSettings QuietChecks { get; set; } = new();
    public TimeLimitSettings TimeLimits { get; set; } = new();
    public StallSettings Stall { get; set; } = new();
    public OutputFilter.Settings OutputFilter { get; set; } = new();
    /// When the talker's phase requests are refused.
    public PhaseGuardSettings PhaseGuards { get; set; } = new();
    /// A reply that repeats a recent line is treated as `[WAIT]`.
    public RepetitionSettings Repetition { get; set; } = new();
    /// A `[WAIT]` to a turn that asks the interviewer something is asked again, once
    ///.
    public DirectQuestionSettings DirectQuestions { get; set; } = new();
    /// A Socratic lesson's or help's lost switch, silence hold, standing requests and question backstop
    /// (`InterviewEngine+Lost.cs`). The engine applies it to Learn and help, never to a walkthrough before Your turn or an
    /// interview.
    public LostSettings Lost { get; set; } = new();

    /// Learn: after this many heard replies in a row that explained something (at least
    /// `drawNudgeWords` words) without drawing, the next turn asks the teacher to draw or mark.
    public int DrawNudgeAfter { get; set; } = 2;
    public int DrawNudgeWords { get; set; } = 12;
    /// Learn: a teaching reply that wrote no note gets one written for it (`InterviewEngine.AskLessonNote`).
    public LessonNoteSettings LessonNotes { get; set; } = new();

    /// The microphone level reaches the snapshot at most this often (the ears already throttle
    /// it; this caps a faster source so the UI isn't flooded with full snapshots).
    public double InputLevelInterval { get; set; } = 0.05;

    /// Lines the engine says without the talker.
    public StockLines Lines { get; set; } = new();

    public EngineSettings() { }

    /// The same settings for a Learn session: longer
    /// spoken turns (a teacher explains a step in up to six sentences, and the full solution when
    /// asked in more), silence left longer before a nudge (thinking is the point), a backchannel
    /// while they explain an approach or code aloud, and a teacher's stock lines. The talker's
    /// model comes from the teacher's role in Settings; the engine's own rules for Learn
    /// (no clock, cut-ins, hints) follow `InterviewConfig.purpose`.
    /// `sql`: a SQL lesson marks one step per sentence, and a reply told to stop at five sentences still ran to six, whose
    /// cut lost the question at its end. So the cap sits above what the prompt asks. The other
    /// lessons ask for up to six sentences when explaining what the learner asked for, and cap at
    /// eight: at five, a design lesson of 12 Nov had 15 of its 21 replies cut, 38 sentences in all,
    /// with a learner who had asked the teacher to explain and drive.
    public void AdaptForLearning(bool sql = false)
    {
        // A long explanation (220 words) with a reply's board tags: up to eight cues, and a laser point on each part it
        // names.
        TalkerMaxTokens = Math.Max(TalkerMaxTokens, 1000);
        OutputFilter = OutputFilter with
        {
            MaxSentences = sql ? 7 : 8,
            MaxWords = sql ? 110 : 160,
            LongFormMaxSentences = 10,
            LongFormMaxWords = 220,
        };
        Silence = Silence with
        {
            DiscussionNudgeAfter = 120,
            RepeatNudgeAfter = 150,
            CodingNudgeAfter = 240,
            TestingNudgeAfter = 90,
            ThinkingTimePause = 150,
        };
        Backchannel = Backchannel with { Phases = [Phase.Clarify, Phase.Approach, Phase.FollowUps] };
        Lines = StockLines.Learn;
    }

    /// A walkthrough on top of `adaptForLearning`: the engine calls it itself when the lesson walks (the session can't tell
    /// whether the question has an outline). The second mentor is off until the learner codes, and the stock lines don't ask.
    ///
    /// A stretch is short: one idea in two or three short sentences, about 40 words. The owner's lessons of 3 Dec averaged
    /// 65 words a reply with three or four new ideas in it, too much to take in at once. The cap drops whole sentences, so a
    /// capped stretch ends where a sentence did, and the next carry-on goes on from what was heard. The opening and the recap
    /// get a little more; a short turn of theirs keeps the short answer's caps, three sentences: at two, eight answers to a
    /// curious learner's questions lost the sentence with their point and its board move (13 Dec).
    public void AdaptForWalkthrough()
    {
        ThinkerSchedule = ThinkerSchedule with { Enabled = false };
        OutputFilter = OutputFilter with
        {
            MaxSentences = 4,
            MaxWords = 60,
            LongFormMaxSentences = 5,
            LongFormMaxWords = 85,
            ShortAnswerMaxSentences = 3,
            ShortAnswerMaxWords = 55,
        };
        Lines = StockLines.Walkthrough;
    }

    /// A Socratic lesson on top of `AdaptForLearning`, which the engine applies itself (help keeps the learning caps): a
    /// reply that explains is cut as a walkthrough's stretch is, at 4 sentences or 60 words, and its closing question is still
    /// said past the cut. Judged Socratic lessons of 3 Dec averaged 4.1 sentences a reply, up to 6, against a walkthrough's 3.
    /// A reply that only asks is short and is never cut.
    public void AdaptForSocratic()
    {
        OutputFilter = OutputFilter with { MaxSentences = 4, MaxWords = 60, KeepsClosingQuestion = true };
    }

    /// A stepped Socratic lesson on top of `AdaptForLearning`, which the engine applies itself as it does the others: a
    /// Socratic lesson's caps, and a walkthrough's for the recap, which says the lesson again (the learning caps would let it run
    /// to ten sentences). The second mentor stays on: it writes each step's deciding question.
    ///
    /// The long caps also hold a step's opening, from its tag on (`OutputFilter.Session.StartStretch`). An answer to a short
    /// question of theirs gets three sentences: at two, "Wait, so the sketch is never exact?" lost the counter-example that
    /// answered it (13 Dec, eight answers in one lesson cut to two sentences). The opening greets and states the whole question,
    /// its numbers each with a note, in about a minute: ten sentences or 170 words.
    public void AdaptForSteps()
    {
        AdaptForSocratic();
        OutputFilter = OutputFilter with { LongFormMaxSentences = 5, LongFormMaxWords = 85, ShortAnswerMaxSentences = 3, ShortAnswerMaxWords = 55,
            OpeningMaxSentences = 10, OpeningMaxWords = 170 };
    }
}

/// The notes fallback writer: a lesson's teaching reply that left no line on the board gets one, from a small call to the
/// talker's model at low effort.
public sealed record LessonNoteSettings
{
    public bool Enabled { get; set; } = true;
    /// A reply explains when its sentences that aren't questions hold at least this many words ("Yes." or "Any questions so
    /// far?" writes nothing).
    public int MinWords { get; set; } = 12;
    /// The most words the line is asked for (a term and its meaning, or a sum with its working, fits in eight).
    public int MostWords { get; set; } = 8;
    /// A line of a few words in its note tag: a few tokens, with room for a sum's symbols.
    public int MaxTokens { get; set; } = 60;
    public Effort Effort { get; set; } = Effort.Low;

    public LessonNoteSettings() { }
}

/// The drawer's budget.
public sealed record DrawerSettings
{
    /// Draws asked in a session, at most.
    public int PerSession { get; set; } = 6;
    /// Seconds from the draw cue's reading until its figure is given up, and cues waiting for it with it.
    public double Deadline { get; set; } = 15;
    /// 1,600 on 13 Nov; a nine-box network on 20 Nov took 1,564, so a bigger figure would have been cut.
    public int MaxTokens { get; set; } = 2400;

    public DrawerSettings() { }
}

/// When the interviewer breaks a silence.
public sealed record SilenceSettings
{
    /// Clarify, approach and follow-ups: first nudge after this much silence.
    public double DiscussionNudgeAfter { get; set; } = 75;
    /// After a nudge, the next one waits this long.
    public double RepeatNudgeAfter { get; set; } = 90;
    /// Coding: no typing and no talking for this long.
    public double CodingNudgeAfter { get; set; } = 150;
    /// Testing: silence after being asked to trace.
    public double TestingNudgeAfter { get; set; } = 60;
    /// Wrap-up: silence after "any questions for me?".
    public double WrapUpNudgeAfter { get; set; } = 30;
    /// "Let me think" pauses the silence timers for this long.
    public double ThinkingTimePause { get; set; } = 90;
    /// A reply that is read, not heard (the person talks and reads), counts as still being taken in after its last word is on
    /// screen: its words at this rate, at most `readingCap` seconds. Spoken replies need none: the line ends when it is heard.
    public double ReadingWordsPerSecond { get; set; } = 3.5;
    public double ReadingCap { get; set; } = 12;
    /// A walkthrough: the beat of silence after a heard line before the teacher carries on by itself. At 1.5 s (3 Dec) the
    /// lesson never paused: a learner hearing a new idea needs a moment with it before the next one.
    public double CarryOnAfter { get; set; } = 3;
    /// Added to that beat after a line that put a figure up (made one, or showed more of one), so they can look at it.
    public double CarryOnAfterFigure { get; set; } = 1.5;
    /// The longer beat after a line whose last sentence is a question ("Any questions so far?"): silence means go on.
    public double CarryOnAfterQuestion { get; set; } = 5;
    /// A lesson's speed (the room's control, 1× the tuned pace): the beats after a stretch and after a figure are divided by it,
    /// down to `CarryOnFloor`. The beat after a question isn't: that is the learner's time to think.
    public double LessonSpeed { get; set; } = 1;
    public double CarryOnFloor { get; set; } = 1;
    /// Carry-ons are asked at most this often, so one that keeps coming back empty can't spin.
    public double CarryOnRetry { get; set; } = 1;
    /// A walkthrough's pace: about this long a step, and the opening on the whole `WalkOpeningShare` times it. A stretch is about
    /// 24 s (40 words at 150 words a minute, the pauses between sentences, the beat), a step four to six of them, and a
    /// first-time learner stops it with a question or two: judged lessons of 3 Dec ran 1.7 to 3.2 minutes a step after their
    /// opening (median 2.3), and their openings 3.4 to 7 minutes. A step past its share while the lesson as a whole is behind,
    /// or past twice it, is told to leave out a side point. Fourteen steps at this pace come to about forty-five minutes.
    /// At 120 s a step, with the opening no longer than the rest, the order came 2 minutes into every opening and, from the
    /// opening alone, on the three steps after it.
    public double WalkStepTarget { get; set; } = 180;
    public double WalkOpeningShare { get; set; } = 2;
    /// A design lesson's question step is about a minute, two to four stretches: half a step's share.
    public double WalkQuestionShare { get; set; } = 0.5;
    /// A written step's time for each of its stretches (`InterviewEngine.StepShares`): about a stretch said and taken in.
    public double WalkStoryStretch { get; set; } = 45;
    /// A written lesson's steps share at most this much time: their beats' shares are scaled down to fit. Top K's eleven steps of
    /// four to nine beats came to 78 minutes, so no step was ever twice its share and a lesson reached seven of them (13 Dec).
    public double WalkStoryLesson { get; set; } = 2400;
    /// A walkthrough is well behind once the steps already done took more than this many times their share: from then on
    /// a step leaves out its side points. Steps vary by about this much on their own, so it takes the learner's questions as
    /// well to get here. Never an explanation cut short: the learner can still ask anything.
    public double WalkLessonBehind { get; set; } = 1.75;
    /// A walkthrough's "Any questions so far?" is allowed at most once in this many steps, and never on the first.
    public int WalkCheckInEvery { get; set; } = 3;
    /// A reply being written in the reply box holds the lesson until this long after its last edit (the room reports one at
    /// most every 5 s).
    public double DraftHold { get; set; } = 6;
    public SilenceSettings() { }
}

/// A sparse "Okay." or "I see." during long explanations.
public sealed record BackchannelSettings
{
    public bool Enabled { get; set; } = true;
    public HashSet<Phase> Phases { get; set; } = [Phase.Clarify, Phase.Approach];
    public double MinInterval { get; set; } = 20;
    /// The candidate must have been talking at least this long in the current turn.
    public double MinTurnLength { get; set; } = 8;
    /// Only at pauses where the turn score is below this (they're mid-thought).
    public double MaxScore { get; set; } = 0.5;
    /// A beat after the pause starts, so it lands in the gap rather than on top of them.
    public double DelayAfterPause { get; set; } = 0.4;
    public BackchannelSettings() { }

    /// Swift's synthesized `==`: the phases by content.
    public bool Equals(BackchannelSettings? other) =>
        other is not null && Enabled == other.Enabled && Phases.SetEquals(other.Phases) && MinInterval == other.MinInterval
        && MinTurnLength == other.MinTurnLength && MaxScore == other.MaxScore && DelayAfterPause == other.DelayAfterPause;

    public override int GetHashCode() => HashCode.Combine(Enabled, Phases.Count, MinInterval, MinTurnLength, MaxScore, DelayAfterPause);
}

/// Interrupting the candidate.
public sealed record CutInSettings
{
    /// Silence inside a turn that counts as a breath pause.
    public double BreathPause { get; set; } = 0.3;
    /// Minimum thinker confidence to act on a flag.
    public double MinConfidence { get; set; } = 0.7;
    /// During coding a misunderstanding cut-in interrupts someone who is writing code, so it
    /// needs more certainty than the 0.7 elsewhere (the thinker prompt calls 0.8 "would bet on it").
    public double CodingMisunderstandingConfidence { get; set; } = 0.85;
    public double MinInterval { get; set; } = 120;
    /// The current turn must be at least this long before cutting in (except rambling, below).
    public double MinTurnLength { get; set; } = 3;
    /// Rambling means talking this long in one turn.
    public double RamblingTurnLength { get; set; } = 90;
    /// A time-limit cut-in only interrupts turns at least this long.
    public double TimeLimitTurnLength { get; set; } = 20;
    /// Silence on both sides that counts as an opening for an unprompted line.
    public double OpeningSilence { get; set; } = 2;
    /// If the talker lets a time directive pass with [WAIT], how long before asking again.
    public double ProactiveRetry { get; set; } = 15;
    public CutInSettings() { }
}

/// When the thinker runs.
public sealed record ThinkerSchedule
{
    public bool Enabled { get; set; } = true;
    /// After a candidate turn, wait this long for more before running.
    public double TurnDebounce { get; set; } = 1;
    /// A run for candidate turns alone waits until this long after the previous run. Replaying the
    /// first recorded interview, 20 s cut the thinker's runs from 66 to 41 and its estimated cost
    /// for 45 minutes from about $7.13 to $3.52 (docs/mac/modules/core.md § The thinker's cadence).
    public double MinTurnInterval { get; set; } = 20;
    /// After the last code edit, wait this long before running.
    public double CodeChangeDebounce { get; set; } = 20;
    /// During coding, run at least this often.
    public double CodingPeriod { get; set; } = 60;
    /// No run but a stall comes sooner than this after the previous one; 0 is no floor. A Codebase interview sets it
    /// (`codebaseInterview`).
    public double MinRunInterval { get; set; } = 0;
    /// A Codebase interview's schedule: a floor of 90 s and a periodic run every 3 minutes. Every
    /// prompt, paste and run asked for a run, 1.7 a minute; the voice's probes and the walkthrough after a paste come from
    /// the engine, not from the notes, so the notes can be a minute or so behind.
    public void CodebaseInterview()
    {
        MinRunInterval = 90;
        CodingPeriod = 180;
    }
    public ThinkerSchedule() { }
}

/// Quiet checks.
public sealed record QuietCheckSettings
{
    public bool Enabled { get; set; } = true;
    /// Code counts as settled after this long without an edit. The editor sends a change at least
    /// every 2 s while they type, and the thinker's code run comes 20 s after the last edit, so a
    /// check that starts here has finished before the thinker looks at the same code.
    public double SettleAfter { get; set; } = 6;
    /// The check at the end gives up after this long of real time: it holds up the report.
    public double FinalTimeout { get; set; } = 15;
    public QuietCheckSettings() { }
}

/// Hard time limits, in seconds left.
///
/// `warnAt` and `forceFollowUpsAt` are written for an interview of `referenceMinutes` and scale
/// in proportion to the configured length (`scaled(toMinutes:)`), so a 15-minute interview
/// warns at 3:20 left rather than hearing "ten minutes left" a few minutes in.
public sealed record TimeLimitSettings
{
    /// The interview length the two limits below are written for.
    public double ReferenceMinutes { get; set; } = 45;
    /// Mention the time if they aren't coding yet.
    public double WarnAt { get; set; } = 600;
    /// Move to follow-ups regardless.
    public double ForceFollowUpsAt { get; set; } = 300;
    /// After time is up, end anyway if the closing line hasn't happened within this long. Not
    /// scaled: one closing exchange takes the same time in any interview.
    public double TimeUpGrace { get; set; } = 30;
    public TimeLimitSettings() { }

    /// The limits for an interview of `minutes`.
    public TimeLimitSettings Scaled(double toMinutes)
    {
        if (!(ReferenceMinutes > 0 && toMinutes > 0)) return this;
        var f = toMinutes / ReferenceMinutes;
        return this with { WarnAt = WarnAt * f, ForceFollowUpsAt = ForceFollowUpsAt * f, ReferenceMinutes = toMinutes };
    }
}

/// The repetition guard (`RepetitionGuard`).
public sealed record RepetitionSettings
{
    public bool Enabled { get; set; } = true;
    /// How many of the interviewer's latest lines a reply is compared with.
    public int Window { get; set; } = 3;
    /// Lines with fewer key words than this are never treated as repeats ("Yes, it can.").
    public int MinWords { get; set; } = 4;
    /// A candidate turn with one of these asks the interviewer to say it again, and a repeat is
    /// then the right answer: the guard is off for the reply. Broad on purpose: a false match
    /// lets one repeat through, a miss answers "could you repeat the question?" with silence.
    public List<string> RepeatRequestPhrases { get; set; } =
    [
        "repeat", "say that again", "say it again", "say again", "come again", "pardon", "didn't catch",
        "didn't quite catch", "did not catch", "didn't hear", "couldn't hear", "could not hear", "didn't get that",
        "did not get that", "didn't get the question", "didn't understand the question", "missed that",
        "missed the question", "missed what you said", "what was the question", "what was that", "what did you say",
        "one more time", "rephrase",
    ];
    /// A whole turn of only one of these ("Sorry?", "What?") asks for a repeat too.
    public HashSet<string> RepeatRequestTurns { get; set; } = ["sorry", "what", "huh", "pardon", "sorry what", "pardon me", "excuse me"];
    public RepetitionSettings() { }

    /// The candidate asks the interviewer to say it again.
    public bool AsksForRepeat(string text)
    {
        var key = string.Join(" ", text.ToLowerInvariant().Replace("’", "'").SpokenWords);
        return RepeatRequestTurns.Contains(key) || RepeatRequestPhrases.Any(p => global::OpenGrind.Core.OutputFilter.ContainsPhrase(key, p));
    }

    /// Swift's synthesized `==`: the phrase lists by content.
    public bool Equals(RepetitionSettings? other) =>
        other is not null && Enabled == other.Enabled && Window == other.Window && MinWords == other.MinWords
        && RepeatRequestPhrases.SequenceEqual(other.RepeatRequestPhrases) && RepeatRequestTurns.SetEquals(other.RepeatRequestTurns);

    public override int GetHashCode() => HashCode.Combine(Enabled, Window, MinWords);
}

/// `[NEED_THINKER]`.
public sealed record StallSettings
{
    public double MinInterval { get; set; } = 120;
    /// Ask the talker again after this long even if the thinker hasn't answered.
    public double Timeout { get; set; } = 15;
    public StallSettings() { }
}

/// Lines the engine speaks itself, so they can come from the phrase cache instantly.
public sealed record StockLines
{
    /// Said in turn while the candidate explains. Plain words, not "Mm-hm.": the TTS voices
    /// hum it in a quarter of takes at best and say "men men" or "Amen" otherwise
    ///. Not "Right.", which agrees.
    public List<string> Backchannels { get; set; } = ["Okay.", "I see."];
    public string CutInOpener { get; set; } = "Sorry, let me stop you there.";
    public string Stall { get; set; } = "Hm, let me look at that for a second.";
    /// What the stall says its second and third time, so two within a few minutes don't repeat each other (a help session said the
    /// first four times running, 20 Nov 2026).
    public List<string> StallAgain { get; set; } = ["Hm, give me a moment to think about that.", "Hm, one second while I check something."];
    public string DiscussionNudge { get; set; } = "Take your time. What are you thinking?";
    public string CodingNudge { get; set; } = "Talk me through where you are.";
    public string TestingNudge { get; set; } = "Want to try it on the first example?";
    public string ModelError { get; set; } = "Sorry, I missed that. Could you say it again?";
    public string Refusal { get; set; } = "Let's get back to the problem. Where were you?";
    public string IntroFallback { get; set; } = "Hi, thanks for joining. The problem is on your screen. Take a minute to read it, and ask me anything before you start.";
    public string TimeUpFallback { get; set; } = "We're out of time. Thanks for working through this with me.";
    /// Help's opening when the model's reply came to nothing sayable: it has joined their attempt.
    public string HelpFallback { get; set; } = "I'm here. Tell me where you're stuck, and we'll start from what you have.";
    /// Offered to the talker as the closing line when wrap-up goes quiet (spoken after `[END]`).
    public string Closing { get; set; } = "Thanks for your time today, it was good talking with you.";
    public StockLines() { }

    /// A mentor's versions of the lines that are an interviewer's (the rest stay).
    public static StockLines Learn => new()
    {
        DiscussionNudge = "Take your time. What are you thinking so far?",
        CodingNudge = "Where are you with it? Happy to help if you're stuck.",
        TestingNudge = "Want to try it on the first example together?",
        Refusal = "Let's get back to the problem. Where were you?",
        IntroFallback = "Hi, I'm here to work through this one with you, no clock and no pressure. The problem's on your "
            + "screen. Have a read, and tell me in your own words what it's asking.",
        TimeUpFallback = "Let's stop there. Good work today; your summary is on its way.",
        Closing = "Good work today. Your summary is on its way.",
    };

    /// A walkthrough's lines: the teacher explains, so its own lines ask nothing of the learner.
    public static StockLines Walkthrough
    {
        get
        {
            var lines = Learn;
            lines.Refusal = "Let's get back to the lesson.";
            lines.IntroFallback = "Hi, I'm here to walk you through this one, step by step. The problem's on your screen. "
                + "Stop me any time with a question.";
            return lines;
        }
    }

    /// The stall's wording the `number`th time it is said, from zero: the first, then each other in turn.
    public string StallLine(int number)
    {
        List<string> all = [Stall, .. StallAgain];
        return all[number % all.Count];
    }

    public List<string> All =>
    [
        .. Backchannels, CutInOpener, Stall, .. StallAgain, DiscussionNudge, CodingNudge, TestingNudge, ModelError, Refusal,
        IntroFallback, HelpFallback, TimeUpFallback, Closing,
    ];

    /// Swift's synthesized `==`: the lists by content.
    public bool Equals(StockLines? other) =>
        other is not null && Backchannels.SequenceEqual(other.Backchannels) && StallAgain.SequenceEqual(other.StallAgain)
        && CutInOpener == other.CutInOpener && Stall == other.Stall && DiscussionNudge == other.DiscussionNudge
        && CodingNudge == other.CodingNudge && TestingNudge == other.TestingNudge && ModelError == other.ModelError
        && Refusal == other.Refusal && IntroFallback == other.IntroFallback && TimeUpFallback == other.TimeUpFallback
        && HelpFallback == other.HelpFallback && Closing == other.Closing;

    public override int GetHashCode() => HashCode.Combine(Stall, Closing, Backchannels.Count);
}
