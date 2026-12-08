using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Why an interview ended.
[JsonConverter(typeof(RawEnum<EndReason>))]
public enum EndReason
{
    /// The interviewer closed it (`[END]`) after wrap-up.
    Completed,
    /// The clock ran out.
    TimeUp,
    /// The user pressed End.
    UserEnded,
    /// Something failed that the interview can't continue without.
    Error,
}

/// A message for the person using the app: a model call failed, the mic stopped, etc.
public sealed record EngineNotice
{
    [JsonConverter(typeof(RawEnum<KindType>))]
    public enum KindType { ModelError, SpeechProblem, Runner }

    [JsonRequired, JsonConverter(typeof(SwiftUUID))] public Guid Id { get; set; }
    /// Seconds since the interview started.
    [JsonRequired] public double At { get; set; }
    [JsonRequired] public KindType Kind { get; set; }
    [JsonRequired] public string Message { get; set; } = "";

    public EngineNotice(double at, KindType kind, string message, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid(); At = at; Kind = kind; Message = message;
    }

    [JsonConstructor] internal EngineNotice() { }
}

/// Timing of one interviewer turn, from the candidate going quiet to the first audio. Every value is a reading of the engine's
/// clock (`IInterviewClock.Now`) when the engine observed the stage, which is what the candidate experiences.
public sealed record TurnLatency
{
    [JsonRequired, JsonConverter(typeof(SwiftUUID))] public Guid Id { get; set; }
    /// What started the turn: "candidateTurn", "typed", "intro", "nudge", "cutIn", ...
    [JsonRequired] public string Trigger { get; set; } = "";
    /// The talker request went out before end of turn was declared.
    [JsonRequired] public bool Speculative { get; set; }
    /// The candidate stopped speaking (start of the silence, from the ears).
    public double? SpeechEndedAt { get; set; }
    /// The engine heard about the pause.
    public double? PauseDetectedAt { get; set; }
    public double? EndOfTurnAt { get; set; }
    public double? RequestSentAt { get; set; }
    public double? FirstByteAt { get; set; }
    public double? FirstTokenAt { get; set; }
    public double? FirstSentenceAt { get; set; }
    /// The first sentence was handed to text-to-speech (or shown, in text mode).
    public double? SpeechRequestedAt { get; set; }
    /// The first audio sample of the reply reached the speaker.
    public double? FirstAudioAt { get; set; }

    public TurnLatency(string trigger, bool speculative = false, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid(); Trigger = trigger; Speculative = speculative;
    }

    [JsonConstructor] internal TurnLatency() { }

    /// When the wait started from the candidate's point of view.
    [JsonIgnore] public double? Origin => SpeechEndedAt ?? EndOfTurnAt ?? RequestSentAt;

    /// Candidate silence to first audio (or to the first sentence being shown, without audio).
    [JsonIgnore]
    public double? Total => Origin is { } origin && (FirstAudioAt ?? SpeechRequestedAt) is { } end ? end - origin : null;

    /// Stage-by-stage durations in seconds, for logs and the debug panel.
    [JsonIgnore]
    public List<(string Name, double Seconds)> Stages
    {
        get
        {
            (string, double?)[] points =
            [
                ("speech ended", SpeechEndedAt), ("pause detected", PauseDetectedAt), ("end of turn", EndOfTurnAt),
                ("request sent", RequestSentAt), ("first byte", FirstByteAt), ("first token", FirstTokenAt),
                ("first sentence", FirstSentenceAt), ("to speech", SpeechRequestedAt), ("first audio", FirstAudioAt),
            ];
            var result = new List<(string, double)>();
            double? previous = null;
            foreach (var (name, value) in points)
            {
                if (value is not { } v) continue;
                if (previous is { } p) result.Add((name, v - p));
                previous = v;
            }
            return result;
        }
    }
}

/// What the talker said on one turn, for the session log.
public sealed record TalkerReplyRecord
{
    [JsonRequired] public string Trigger { get; set; } = null!;
    [JsonRequired] public List<ControlTag> Tags { get; set; } = null!;
    /// The raw reply text as streamed (before filtering).
    [JsonRequired] public string Raw { get; set; } = null!;
    /// What was spoken (after filtering), null for `[WAIT]`.
    public string? Spoken { get; set; }
    [JsonRequired] public List<OutputFilter.DropReason> Dropped { get; set; } = null!;
    [JsonRequired] public List<string> Directives { get; set; } = null!;
    public ChatCompletion.StopReasonType? StopReason { get; set; }
    /// A walkthrough: the step the reply's step tag opened, in range or not. Left out of the log when there was none.
    public int? Step { get; set; }

    public TalkerReplyRecord(
        string trigger, List<ControlTag> tags, string raw, string? spoken, List<OutputFilter.DropReason> dropped,
        List<string> directives, ChatCompletion.StopReasonType? stopReason, int? step = null)
    {
        Trigger = trigger; Tags = tags; Raw = raw; Spoken = spoken; Dropped = dropped;
        Directives = directives; StopReason = stopReason; Step = step;
    }

    [JsonConstructor] internal TalkerReplyRecord() { }
}

/// One line of the session log (`events.jsonl`). Appended as the interview happens; the report, the debugger and the turn bench
/// (which replays the speech events through the turn policy) read it back.
public sealed record SessionEvent
{
    /// Seconds since the interview started (pauses excluded).
    [JsonRequired] public double T { get; set; }
    /// The engine clock's raw reading, for replay.
    [JsonRequired] public double Clock { get; set; }
    [JsonRequired] public KindType Kind { get; set; }

    public SessionEvent(double t, double clock, KindType kind)
    {
        T = t; Clock = clock; Kind = kind;
    }

    [JsonConverter(typeof(Coding))]
    public abstract record KindType
    {
        public sealed record Started(string ProblemID, CodeLanguage Language, double DurationMinutes, IOMode Mode,
                                     Strictness Strictness, string TalkerModel, string ThinkerModel) : KindType;
        /// Where the interviewer's voice plays, at the start (voice mode) and on every change (`EchoFilter`).
        public sealed record OutputRoute(global::OpenGrind.Core.OutputRoute Route) : KindType;
        public sealed record SpeechInput(SpeechInputEvent Event) : KindType;
        public sealed record Playback(PlaybackEvent Event) : KindType;
        public sealed record Transcript(TranscriptEntry Entry) : KindType;
        public sealed record PhaseChanged(Phase From, Phase To, string Reason) : KindType;
        public sealed record Code(string Text) : KindType;
        /// The editor switched language; the `Code` event after it is the new language's draft.
        public sealed record LanguageChanged(CodeLanguage From, CodeLanguage To) : KindType;
        public sealed record TestRun(RunResult Result) : KindType;
        /// A quiet check of the candidate's code, which they never saw. Older builds skip these lines.
        public sealed record QuietCheck(global::OpenGrind.Core.QuietCheck Check) : KindType;
        /// A settled whiteboard picture reached the engine: its size, what is drawn and a short hash of the PNG. `ByCandidate`
        /// is false when the only change was the interviewer's own drawing; older lines have none.
        public sealed record BoardChanged(int Width, int Height, int ElementCount, string Hash, bool? ByCandidate = null) : KindType;
        /// The interviewer drew on the whiteboard as a sentence started playing: the drawing as a canonical tag.
        public sealed record InterviewerDrew(string Tag) : KindType;
        /// The cue reader read a `[BOARD …]` tag on the new board: the tag, the cues it kept and those it dropped.
        public sealed record CuesRead(string Tag, List<string> Kept, List<Drop> Drops) : KindType;
        /// The page's trial of a kept tag before its sentence was spoken.
        public sealed record BoardTrial(string Tag, string Verdict, double? Ms, List<string> Refused, string? Into = null) : KindType;
        /// A refused cue swapped for the page's sure fix before its word: the tag drawn in place of the first is `Into`.
        public sealed record BoardSwap(string Tag, string Cue, string Fix, string Into) : KindType;
        /// The repair call for a tag with a figure refused and no sure fix.
        public sealed record BoardRepair(string Tag, string Result, string? Answer, string? Into, double Ms, int InputTokens,
                                         int OutputTokens) : KindType;
        /// One draw cue's call to the drawer. Older builds skip these lines.
        public sealed record BoardDraw(string Asked, string Result, double Ms, int InputTokens, int OutputTokens, double? CostUSD,
                                       bool Retried, string? Figure) : KindType;
        /// The page refused a cue after its word was said: what the pre-flight is there to make rare.
        public sealed record BoardRefused(string Cue, string Reason) : KindType;
        public sealed record Notebook(global::OpenGrind.Core.Notebook Value) : KindType;
        public sealed record TalkerReply(TalkerReplyRecord Record) : KindType;
        public sealed record Latency(TurnLatency Turn) : KindType;
        public sealed record CutIn(CutInReason Reason, string? Line) : KindType;
        public sealed record BargeIn(string Outcome, string Heard) : KindType;
        /// A spoken turn dropped as noise (`NoiseFilter`).
        public sealed record FragmentDropped(string Text, string Reason) : KindType;
        public sealed record Backchannel() : KindType;
        public sealed record Nudge(string Situation) : KindType;
        public sealed record ModelCall(ChatRequest.PurposeType Purpose, string Model, Usage Usage, ChatCompletion.StopReasonType StopReason,
                                       double? TimeToFirstToken, double TotalTime) : KindType;
        public sealed record Notice(EngineNotice Value) : KindType;
        public sealed record Paused() : KindType;
        public sealed record Resumed() : KindType;
        /// A walkthrough's lesson moved to a step: its number, from 1, and its title. The log, the summary and its page
        /// show the steps from these.
        public sealed record LessonStep(int Number, string Title) : KindType;
        /// Learn: a teaching reply's line for the board's notes column. `Step` is the lesson's step it went up in, from 1 (null
        /// outside a walkthrough); `By` is teacher (the reply wrote it), fallback (the notes fallback wrote it), none (the
        /// fallback found nothing worth a line), repeat (its line was one the column already held), failed (its call failed or the board's reader refused the line) or unheard
        /// (the reply was cut before a word of it was heard); `Text` the line. One per teaching reply. Older builds skip these
        /// lines.
        public sealed record LessonNote(int? Step, string By, string? Text) : KindType;
        /// A Socratic lesson or help: the lost switch turned on (the teacher explains and asks nothing) or off, and why
        /// (`InterviewEngine+Lost.cs`). Older builds skip these lines.
        public sealed record LostSwitch(bool On, string Why) : KindType;
        public sealed record Ended(EndReason Reason) : KindType;

        public sealed class Coding : JsonConverter<KindType>
        {
            public override KindType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions o)
            {
                var (name, p) = SwiftEnum.ReadCase(ref reader, "SessionEvent.Kind");
                string S(string key) => SwiftEnum.Get<string>(p, key, o);
                string? OS(string key) => SwiftEnum.Optional<string>(p, key, o);
                int I(string key) => SwiftEnum.Get<int>(p, key, o);
                double D(string key) => SwiftEnum.Get<double>(p, key, o);
                T G<T>(string key) => SwiftEnum.Get<T>(p, key, o);
                return name switch
                {
                    "started" => new Started(S("problemID"), G<CodeLanguage>("language"), D("durationMinutes"), G<IOMode>("mode"),
                                             G<Strictness>("strictness"), S("talkerModel"), S("thinkerModel")),
                    "outputRoute" => new OutputRoute(G<global::OpenGrind.Core.OutputRoute>("route")),
                    "speechInput" => new SpeechInput(G<SpeechInputEvent>("event")),
                    "playback" => new Playback(G<PlaybackEvent>("event")),
                    "transcript" => new Transcript(G<TranscriptEntry>("entry")),
                    "phaseChanged" => new PhaseChanged(G<Phase>("from"), G<Phase>("to"), S("reason")),
                    "code" => new Code(S("text")),
                    "languageChanged" => new LanguageChanged(G<CodeLanguage>("from"), G<CodeLanguage>("to")),
                    "testRun" => new TestRun(G<RunResult>("result")),
                    "quietCheck" => new QuietCheck(G<global::OpenGrind.Core.QuietCheck>("check")),
                    "boardChanged" => new BoardChanged(I("width"), I("height"), I("elementCount"), S("hash"),
                                                       SwiftEnum.OptionalValue<bool>(p, "byCandidate", o)),
                    "interviewerDrew" => new InterviewerDrew(S("tag")),
                    "cuesRead" => new CuesRead(S("tag"), G<List<string>>("kept"), G<List<Drop>>("drops")),
                    "boardTrial" => new BoardTrial(S("tag"), S("verdict"), SwiftEnum.OptionalValue<double>(p, "ms", o),
                                                   G<List<string>>("refused"), OS("into")),
                    "boardSwap" => new BoardSwap(S("tag"), S("cue"), S("fix"), S("into")),
                    "boardRepair" => new BoardRepair(S("tag"), S("result"), OS("answer"), OS("into"), D("ms"), I("inputTokens"),
                                                     I("outputTokens")),
                    "boardDraw" => new BoardDraw(S("asked"), S("result"), D("ms"), I("inputTokens"), I("outputTokens"),
                                                 SwiftEnum.OptionalValue<double>(p, "costUSD", o), G<bool>("retried"), OS("figure")),
                    "boardRefused" => new BoardRefused(S("cue"), S("reason")),
                    "notebook" => new Notebook(G<global::OpenGrind.Core.Notebook>("notebook")),
                    "talkerReply" => new TalkerReply(G<TalkerReplyRecord>("record")),
                    "latency" => new Latency(G<TurnLatency>("turn")),
                    "cutIn" => new CutIn(G<CutInReason>("reason"), OS("line")),
                    "bargeIn" => new BargeIn(S("outcome"), S("heard")),
                    "fragmentDropped" => new FragmentDropped(S("text"), S("reason")),
                    "backchannel" => new Backchannel(),
                    "nudge" => new Nudge(S("situation")),
                    "modelCall" => new ModelCall(G<ChatRequest.PurposeType>("purpose"), S("model"), G<Usage>("usage"),
                                                 G<ChatCompletion.StopReasonType>("stopReason"),
                                                 SwiftEnum.OptionalValue<double>(p, "timeToFirstToken", o), D("totalTime")),
                    "notice" => new Notice(G<EngineNotice>("notice")),
                    "paused" => new Paused(),
                    "resumed" => new Resumed(),
                    "lessonStep" => new LessonStep(I("number"), S("title")),
                    "lessonNote" => new LessonNote(SwiftEnum.OptionalValue<int>(p, "step", o), S("by"), OS("text")),
                    "lostSwitch" => new LostSwitch(G<bool>("on"), S("why")),
                    "ended" => new Ended(G<EndReason>("reason")),
                    _ => throw SwiftEnum.UnknownCase("SessionEvent.Kind", name),
                };
            }

            public override void Write(Utf8JsonWriter w, KindType value, JsonSerializerOptions o)
            {
                void F<T>(string key, T v) => SwiftEnum.Field(w, key, v, o);
                switch (value)
                {
                    case Started e:
                        SwiftEnum.Begin(w, "started"); F("problemID", e.ProblemID); F("language", e.Language); F("durationMinutes", e.DurationMinutes);
                        F("mode", e.Mode); F("strictness", e.Strictness); F("talkerModel", e.TalkerModel); F("thinkerModel", e.ThinkerModel); break;
                    case OutputRoute e: SwiftEnum.Begin(w, "outputRoute"); F("route", e.Route); break;
                    case SpeechInput e: SwiftEnum.Begin(w, "speechInput"); F("event", e.Event); break;
                    case Playback e: SwiftEnum.Begin(w, "playback"); F("event", e.Event); break;
                    case Transcript e: SwiftEnum.Begin(w, "transcript"); F("entry", e.Entry); break;
                    case PhaseChanged e: SwiftEnum.Begin(w, "phaseChanged"); F("from", e.From); F("to", e.To); F("reason", e.Reason); break;
                    case Code e: SwiftEnum.Begin(w, "code"); F("text", e.Text); break;
                    case LanguageChanged e: SwiftEnum.Begin(w, "languageChanged"); F("from", e.From); F("to", e.To); break;
                    case TestRun e: SwiftEnum.Begin(w, "testRun"); F("result", e.Result); break;
                    case QuietCheck e: SwiftEnum.Begin(w, "quietCheck"); F("check", e.Check); break;
                    case BoardChanged e:
                        SwiftEnum.Begin(w, "boardChanged"); F("width", e.Width); F("height", e.Height); F("elementCount", e.ElementCount);
                        F("hash", e.Hash); F("byCandidate", e.ByCandidate); break;
                    case InterviewerDrew e: SwiftEnum.Begin(w, "interviewerDrew"); F("tag", e.Tag); break;
                    case CuesRead e: SwiftEnum.Begin(w, "cuesRead"); F("tag", e.Tag); F("kept", e.Kept); F("drops", e.Drops); break;
                    case BoardTrial e:
                        SwiftEnum.Begin(w, "boardTrial"); F("tag", e.Tag); F("verdict", e.Verdict); F("ms", e.Ms); F("refused", e.Refused);
                        F("into", e.Into); break;
                    case BoardSwap e: SwiftEnum.Begin(w, "boardSwap"); F("tag", e.Tag); F("cue", e.Cue); F("fix", e.Fix); F("into", e.Into); break;
                    case BoardRepair e:
                        SwiftEnum.Begin(w, "boardRepair"); F("tag", e.Tag); F("result", e.Result); F("answer", e.Answer); F("into", e.Into);
                        F("ms", e.Ms); F("inputTokens", e.InputTokens); F("outputTokens", e.OutputTokens); break;
                    case BoardDraw e:
                        SwiftEnum.Begin(w, "boardDraw"); F("asked", e.Asked); F("result", e.Result); F("ms", e.Ms); F("inputTokens", e.InputTokens);
                        F("outputTokens", e.OutputTokens); F("costUSD", e.CostUSD); F("retried", e.Retried); F("figure", e.Figure); break;
                    case BoardRefused e: SwiftEnum.Begin(w, "boardRefused"); F("cue", e.Cue); F("reason", e.Reason); break;
                    case Notebook e: SwiftEnum.Begin(w, "notebook"); F("notebook", e.Value); break;
                    case TalkerReply e: SwiftEnum.Begin(w, "talkerReply"); F("record", e.Record); break;
                    case Latency e: SwiftEnum.Begin(w, "latency"); F("turn", e.Turn); break;
                    case CutIn e: SwiftEnum.Begin(w, "cutIn"); F("reason", e.Reason); F("line", e.Line); break;
                    case BargeIn e: SwiftEnum.Begin(w, "bargeIn"); F("outcome", e.Outcome); F("heard", e.Heard); break;
                    case FragmentDropped e: SwiftEnum.Begin(w, "fragmentDropped"); F("text", e.Text); F("reason", e.Reason); break;
                    case Backchannel: SwiftEnum.Begin(w, "backchannel"); break;
                    case Nudge e: SwiftEnum.Begin(w, "nudge"); F("situation", e.Situation); break;
                    case ModelCall e:
                        SwiftEnum.Begin(w, "modelCall"); F("purpose", e.Purpose); F("model", e.Model); F("usage", e.Usage);
                        F("stopReason", e.StopReason); F("timeToFirstToken", e.TimeToFirstToken); F("totalTime", e.TotalTime); break;
                    case Notice e: SwiftEnum.Begin(w, "notice"); F("notice", e.Value); break;
                    case Paused: SwiftEnum.Begin(w, "paused"); break;
                    case Resumed: SwiftEnum.Begin(w, "resumed"); break;
                    case LessonStep e: SwiftEnum.Begin(w, "lessonStep"); F("number", e.Number); F("title", e.Title); break;
                    case LessonNote e: SwiftEnum.Begin(w, "lessonNote"); F("step", e.Step); F("by", e.By); F("text", e.Text); break;
                    case LostSwitch e: SwiftEnum.Begin(w, "lostSwitch"); F("on", e.On); F("why", e.Why); break;
                    case Ended e: SwiftEnum.Begin(w, "ended"); F("reason", e.Reason); break;
                    default: throw new JsonException("unknown SessionEvent.Kind");
                }
                SwiftEnum.End(w);
            }
        }
    }

    /// One compact JSON line (no trailing newline), keys sorted.
    public string JsonLine() => JSONValue.SortedCompactText(this, CoreJson.Default.SessionEvent);
}
