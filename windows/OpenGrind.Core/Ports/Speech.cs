using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

// MARK: - Ears

/// Turns microphone audio into turn-taking events. The audio module implements it; a file-fed implementation drives headless
/// tests. Time values are seconds on the engine's clock (`IInterviewClock.Now`).
public interface ISpeechInput
{
    IAsyncEnumerable<SpeechInputEvent> Events { get; }
    Task Start();
    Task Stop();
    /// The engine has consumed the current turn; start a fresh turn buffer.
    Task CommitTurn();
    /// Lets the input raise its thresholds while the interviewer is talking (echo leakage). Never said on headphones.
    Task SetInterviewerSpeaking(bool speaking);
    /// Bias recognition toward these terms (identifiers from the code, algorithm names).
    Task SetVocabulary(List<string> terms);
    /// Push-to-talk released, or muted mid-turn: speech in progress ends now, without waiting
    /// for a pause, and its turn is analysed as at any pause. Speech after it is no part of that
    /// turn until the next `CommitTurn`; it is reported only as speech started.
    Task EndSpeech() => Task.CompletedTask;
    /// Whether `Start()` begins with a room measurement that ends in `RoomMeasured`.
    bool MeasuresRoom => false;
}

[JsonConverter(typeof(Coding))]
public abstract record SpeechInputEvent
{
    /// Voice activity confirmed (debounced onset).
    public sealed record SpeechStarted(double At) : SpeechInputEvent;
    /// Streaming transcript of the current turn so far (cumulative, not a delta).
    public sealed record Partial(string Text, double At) : SpeechInputEvent;
    /// Voice activity stopped; `At` is when the silence began.
    public sealed record Paused(double At) : SpeechInputEvent;
    /// Speech resumed after a pause, inside the same turn.
    public sealed record Resumed(double At) : SpeechInputEvent;
    /// Probability (0…1) that the candidate has finished their turn, computed at a pause.
    public sealed record TurnScore(double Probability, double At) : SpeechInputEvent;
    /// Accurate transcript of the whole current turn (re-decoded), up to `End`.
    public sealed record Transcript(string Text, double Start, double End) : SpeechInputEvent;
    /// Mic level 0…1 for the UI meter (throttled).
    public sealed record Level(float Value) : SpeechInputEvent;
    /// The input failed or the device changed; `Message` is for the user.
    public sealed record Problem(string Message) : SpeechInputEvent;
    /// How voice-like the current turn's audio was, sent just before each `Transcript`.
    public sealed record Evidence(SpeechEvidence Value) : SpeechInputEvent;
    /// The room's background level, measured when listening began (or why it wasn't).
    public sealed record RoomMeasured(RoomMeasurement Value) : SpeechInputEvent;

    public sealed class Coding : JsonConverter<SpeechInputEvent>
    {
        public override SpeechInputEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var (name, p) = SwiftEnum.ReadCase(ref reader, nameof(SpeechInputEvent));
            return name switch
            {
                "speechStarted" => new SpeechStarted(SwiftEnum.Get<double>(p, "at", options)),
                "partial" => new Partial(SwiftEnum.Get<string>(p, "text", options), SwiftEnum.Get<double>(p, "at", options)),
                "paused" => new Paused(SwiftEnum.Get<double>(p, "at", options)),
                "resumed" => new Resumed(SwiftEnum.Get<double>(p, "at", options)),
                "turnScore" => new TurnScore(SwiftEnum.Get<double>(p, "probability", options), SwiftEnum.Get<double>(p, "at", options)),
                "transcript" => new Transcript(SwiftEnum.Get<string>(p, "text", options), SwiftEnum.Get<double>(p, "start", options),
                                               SwiftEnum.Get<double>(p, "end", options)),
                "level" => new Level(SwiftEnum.Get<float>(p, "_0", options)),
                "problem" => new Problem(SwiftEnum.Get<string>(p, "message", options)),
                "evidence" => new Evidence(SwiftEnum.Get<SpeechEvidence>(p, "_0", options)),
                "roomMeasured" => new RoomMeasured(SwiftEnum.Get<RoomMeasurement>(p, "_0", options)),
                _ => throw SwiftEnum.UnknownCase(nameof(SpeechInputEvent), name),
            };
        }

        public override void Write(Utf8JsonWriter w, SpeechInputEvent value, JsonSerializerOptions o)
        {
            switch (value)
            {
                case SpeechStarted e: SwiftEnum.Begin(w, "speechStarted"); SwiftEnum.Field(w, "at", e.At, o); break;
                case Partial e: SwiftEnum.Begin(w, "partial"); SwiftEnum.Field(w, "text", e.Text, o); SwiftEnum.Field(w, "at", e.At, o); break;
                case Paused e: SwiftEnum.Begin(w, "paused"); SwiftEnum.Field(w, "at", e.At, o); break;
                case Resumed e: SwiftEnum.Begin(w, "resumed"); SwiftEnum.Field(w, "at", e.At, o); break;
                case TurnScore e:
                    SwiftEnum.Begin(w, "turnScore"); SwiftEnum.Field(w, "probability", e.Probability, o); SwiftEnum.Field(w, "at", e.At, o); break;
                case Transcript e:
                    SwiftEnum.Begin(w, "transcript"); SwiftEnum.Field(w, "text", e.Text, o); SwiftEnum.Field(w, "start", e.Start, o);
                    SwiftEnum.Field(w, "end", e.End, o); break;
                case Level e: SwiftEnum.Begin(w, "level"); SwiftEnum.Field(w, "_0", e.Value, o); break;
                case Problem e: SwiftEnum.Begin(w, "problem"); SwiftEnum.Field(w, "message", e.Message, o); break;
                case Evidence e: SwiftEnum.Begin(w, "evidence"); SwiftEnum.Field(w, "_0", e.Value, o); break;
                case RoomMeasured e: SwiftEnum.Begin(w, "roomMeasured"); SwiftEnum.Field(w, "_0", e.Value, o); break;
                default: throw new JsonException("unknown SpeechInputEvent");
            }
            SwiftEnum.End(w);
        }
    }
}

// MARK: - Mouth

/// Speaks interviewer lines. The audio module implements it with streaming TTS and a phrase cache on the same audio engine as
/// the microphone (so echo cancellation has its reference).
public interface ISpeechOutput
{
    IAsyncEnumerable<PlaybackEvent> Events { get; }
    /// Pre-render lines that will likely be said (backchannels, stock lines, dossier hints).
    Task Prepare(List<string> phrases);
    /// Start speaking. Text arrives as sentence-sized chunks while the talker streams; the stream ends when the line is complete.
    Task Speak(Guid id, IAsyncEnumerable<string> chunks);
    /// Stop the current line (or a specific one) with a short fade. Emits `Finished` with what was actually heard.
    Task Stop(Guid? id);
    /// The pace from the next sentence not yet scheduled: `rate` times the voice's own, with `sentencePause` seconds more between
    /// sentences. A mouth with no pace of its own ignores it.
    Task SetPace(double rate, double sentencePause) => Task.CompletedTask;
}

[JsonConverter(typeof(Coding))]
public abstract record PlaybackEvent
{
    /// First audio sample of this line reached the speaker.
    public sealed record Started(Guid Id, double At) : PlaybackEvent;
    /// Text heard so far (best estimate from sample position and per-chunk timings).
    public sealed record Progress(Guid Id, string HeardText, double At) : PlaybackEvent;
    /// Line ended. `Completed` is false if it was stopped early.
    public sealed record Finished(Guid Id, string HeardText, bool Completed, double At) : PlaybackEvent;

    public sealed class Coding : JsonConverter<PlaybackEvent>
    {
        private static Guid Id(JsonElement p) =>
            Guid.TryParseExact(p.TryGetProperty("id", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null, "D", out var id)
                ? id : throw new JsonException("PlaybackEvent: id is not a UUID");

        public override PlaybackEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var (name, p) = SwiftEnum.ReadCase(ref reader, nameof(PlaybackEvent));
            return name switch
            {
                "started" => new Started(Id(p), SwiftEnum.Get<double>(p, "at", options)),
                "progress" => new Progress(Id(p), SwiftEnum.Get<string>(p, "heardText", options), SwiftEnum.Get<double>(p, "at", options)),
                "finished" => new Finished(Id(p), SwiftEnum.Get<string>(p, "heardText", options), SwiftEnum.Get<bool>(p, "completed", options),
                                           SwiftEnum.Get<double>(p, "at", options)),
                _ => throw SwiftEnum.UnknownCase(nameof(PlaybackEvent), name),
            };
        }

        public override void Write(Utf8JsonWriter w, PlaybackEvent value, JsonSerializerOptions o)
        {
            switch (value)
            {
                case Started e:
                    SwiftEnum.Begin(w, "started"); w.WriteString("id", SwiftUUID.Text(e.Id)); SwiftEnum.Field(w, "at", e.At, o); break;
                case Progress e:
                    SwiftEnum.Begin(w, "progress"); w.WriteString("id", SwiftUUID.Text(e.Id)); SwiftEnum.Field(w, "heardText", e.HeardText, o);
                    SwiftEnum.Field(w, "at", e.At, o); break;
                case Finished e:
                    SwiftEnum.Begin(w, "finished"); w.WriteString("id", SwiftUUID.Text(e.Id)); SwiftEnum.Field(w, "heardText", e.HeardText, o);
                    SwiftEnum.Field(w, "completed", e.Completed, o); SwiftEnum.Field(w, "at", e.At, o); break;
                default: throw new JsonException("unknown PlaybackEvent");
            }
            SwiftEnum.End(w);
        }
    }
}

/// Output routing, which changes how aggressive barge-in can be.
[JsonConverter(typeof(RawEnum<OutputRoute>))]
public enum OutputRoute { Speakers, Headphones, Unknown }

// MARK: - Code runner

public interface ICodeRunner
{
    /// Languages whose toolchain is installed on this machine.
    Task<List<CodeLanguage>> AvailableLanguages();
    /// Run `code` against `tests` using the dossier's signature and compare mode.
    Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests);
    /// Run a project of several files the same way. Runners that compile nothing, the test doubles, only look at the entry file.
    Task<RunResult> Run(BuildProject project, ProblemDossier dossier, List<TestCase> tests) =>
        Run(project.Files.GetValueOrDefault(project.Entry) ?? "", project.Language, dossier, tests);
    /// Run an app task's test files in its framework (`framework` is its word in `formats/stacks.json`): `files` is the whole project,
    /// `tests` the test files to run. Never throws: what stopped it is in the report. Runners with no frameworks run no app.
    Task<AppReport> Run(Dictionary<string, string> files, string framework, List<string> tests) =>
        Task.FromResult(AppReport.Unavailable("This runner has no framework runs."));
    /// The same runs, stopped when `cancellationToken` is cancelled: Swift's runner sees its calling task cancelled. A runner
    /// that can't stop runs to the end.
    Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken) =>
        Run(code, language, dossier, tests);
    Task<RunResult> Run(BuildProject project, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken) =>
        Run(project.Files.GetValueOrDefault(project.Entry) ?? "", project.Language, dossier, tests, cancellationToken);
    /// Whether `compare` accepts `actual` for `expected` on `args`, judged as a run judges one test (a custom test's answer against
    /// the reference's, `CustomTestRun`). Runners with no comparator of their own, the test doubles, accept only an equal answer.
    Task<bool> Accepts(JSONValue actual, JSONValue expected, List<JSONValue> args, CompareMode compare) => Task.FromResult(actual == expected);
}

// MARK: - Clock

/// Monotonic seconds since the interview started. Injected so tests can drive time.
public interface IInterviewClock
{
    double Now { get; }
    /// Suspend until `Now >= deadline` (manual clocks resume when advanced).
    Task Sleep(double until, CancellationToken cancellationToken = default);
}

public sealed class SystemClock : IInterviewClock
{
    private readonly long origin = Stopwatch.GetTimestamp();

    public double Now => Stopwatch.GetElapsedTime(origin).TotalSeconds;

    public async Task Sleep(double until, CancellationToken cancellationToken = default)
    {
        var wait = until - Now;
        if (wait > 0) await Task.Delay(TimeSpan.FromMilliseconds((int)(wait * 1000)), cancellationToken);
    }
}
