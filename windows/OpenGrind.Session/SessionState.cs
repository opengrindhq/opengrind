using OpenGrind.Core;

namespace OpenGrind.Session;

/// Where an `InterviewSession` is in its life. Each case is a nested record; read it with a `switch` on the type.
public abstract record SessionStatus
{
    private SessionStatus() { }

    /// Made, not prepared.
    public sealed record Created : SessionStatus;
    /// `Prepare()` is running; `SessionState.Preparation` has the steps.
    public sealed record Preparing : SessionStatus;
    /// Prepared; `Start()` will begin at once. Warnings, if any, are in `Preparation.Warnings`.
    public sealed record Ready : SessionStatus;
    /// Preparation found something the user has to fix first (`SessionBlocker`). `Prepare()` can be called again once it is fixed.
    public sealed record Blocked(SessionBlocker Blocker) : SessionStatus;
    /// The interview is on.
    public sealed record Running : SessionStatus;
    /// The interview has ended; saving and writing the report.
    public sealed record Finishing : SessionStatus;
    public sealed record Finished(SessionResult Result) : SessionStatus;
    /// Given up before it started (`Cancel()`).
    public sealed record Cancelled : SessionStatus;
}

/// Something that stops an interview from starting, in words the setup screen can show, with
/// whether switching to text mode would get around it. Each case is a nested class; match with `is`.
public abstract class SessionBlocker : Exception
{
    private SessionBlocker(string message) : base(message) { }

    /// No key for a chosen provider in the Keychain or the environment. The message speaks to the
    /// app; the command line says how to set it there (`CommandLineMessage`).
    public sealed class MissingAPIKey(APIKeyAccount account)
        : SessionBlocker($"No {account.DisplayName}. Add it in Settings → Keys, or use a model server on this PC in Settings → Models.")
    {
        public APIKeyAccount Account { get; } = account;
        public override bool Equals(object? obj) => obj is MissingAPIKey o && o.Account == Account;
        public override int GetHashCode() => HashCode.Combine(1, Account);
    }

    /// The API rejected the key (401/403 while priming the cache).
    public sealed class ApiKeyRejected(string detail) : SessionBlocker($"The Claude API rejected the key ({detail}). Check it in Settings.")
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is ApiKeyRejected o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(2, Detail);
    }

    /// The model settings can't work: a bad local server URL, no local model name, a credential store that won't open.
    public sealed class ModelConfiguration(string detail) : SessionBlocker(detail)
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is ModelConfiguration o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(3, Detail);
    }

    /// Speech models a voice interview needs aren't downloaded yet.
    public sealed class SpeechModelsMissing(List<ModelManager.Model> models)
        : SessionBlocker($"Speech models still to download: {string.Join(", ", models.Select(m => m.DisplayName))}. Text mode works meanwhile.")
    {
        public List<ModelManager.Model> Models { get; } = models;
        public override bool Equals(object? obj) => obj is SpeechModelsMissing o && o.Models.SequenceEqual(Models);
        public override int GetHashCode() => HashCode.Combine(4, Models.Count);
    }

    /// Required speech models are on disk but failed to load.
    public sealed class SpeechModelsFailed(List<string> reasons)
        : SessionBlocker($"Speech models failed to load: {string.Join("; ", reasons)}.")
    {
        public List<string> Reasons { get; } = reasons;
        public override bool Equals(object? obj) => obj is SpeechModelsFailed o && o.Reasons.SequenceEqual(Reasons);
        public override int GetHashCode() => HashCode.Combine(5, Reasons.Count);
    }

    /// A voice mode was chosen but the session has no `SpeechStack`.
    public sealed class SpeechUnavailable() : SessionBlocker("Speech isn't available in this session.")
    {
        public override bool Equals(object? obj) => obj is SpeechUnavailable;
        public override int GetHashCode() => 6;
    }

    /// Microphone access was refused (voice mode).
    public sealed class MicrophoneDenied()
        : SessionBlocker("OpenGrind isn't allowed to use the microphone. Allow it in Settings → Privacy & security → Microphone, or use a typed mode.")
    {
        public override bool Equals(object? obj) => obj is MicrophoneDenied;
        public override int GetHashCode() => 7;
    }

    /// Something unexpected: prompt templates missing from the bundle, a file that can't be written.
    public sealed class SetupFailed(string detail) : SessionBlocker(detail)
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is SetupFailed o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(8, Detail);
    }

    /// A chosen model isn't in its provider's list for this key, or the list refused the key (`ModelAvailabilityChecker`). The
    /// setup screen offers a model switcher per role.
    public sealed class ModelsUnavailable(List<ModelProblem> problems) : SessionBlocker(string.Join(" ", problems.Select(p => p.Message)))
    {
        public List<ModelProblem> Problems { get; } = problems;
        public override bool Equals(object? obj) => obj is ModelsUnavailable o && o.Problems.SequenceEqual(Problems);
        public override int GetHashCode() => HashCode.Combine(9, Problems.Count);
    }

    /// The plan refused while the session was being prepared (`formats/plan.yaml`): signed out, nothing left, an old app, this
    /// account. Its words and its fix are the plan's own (`PlanFailure.Sentences`), never a key's.
    public sealed class Plan(PlanFailure failure) : SessionBlocker(failure.Line)
    {
        public PlanFailure Failure { get; } = failure;
        public override bool Equals(object? obj) => obj is Plan o && o.Failure.Equals(Failure);
        public override int GetHashCode() => HashCode.Combine(10, Failure);
    }

    /// `Message`, naming the OpenGrind plan as the other way out of a missing or refused key when the app offers it. (Swift's
    /// `message(offersPlan:)`.)
    public string MessageOffering(bool offersPlan)
    {
        if (!offersPlan) return Message;
        return this switch
        {
            MissingAPIKey missing => $"No {missing.Account.DisplayName}. Add it in Settings → Keys, or use the OpenGrind plan, which needs no key.",
            ApiKeyRejected rejected => $"The Claude API rejected the key ({rejected.Detail}). Check it in Settings → Keys, or use the OpenGrind plan.",
            _ => Message,
        };
    }

    /// `Message` for the command line, where a key is set differently.
    public string CommandLineMessage
    {
        get
        {
            if (this is not MissingAPIKey missing) return Message;
            var name = missing.Account == APIKeyAccount.Anthropic ? "" : $" {RawEnum.Of(missing.Account)}";
            return $"No {missing.Account.DisplayName}. Set {missing.Account.EnvironmentVariable}, or store it with `opengrind keys set{name}`.";
        }
    }

    /// Whether the same interview in `Text` mode would get past this (offer "Continue in text mode").
    public bool TextModeWouldHelp => this is SpeechModelsMissing or SpeechModelsFailed or SpeechUnavailable or MicrophoneDenied;
}

/// The preparation checklist, for the "Connecting…" state.
public sealed record PreparationProgress
{
    public enum StepKind
    {
        /// Building the chat models: keys and provider settings.
        ChatModels,
        /// Opening the TLS + HTTP/2 connection to the Claude API.
        Connection,
        /// Writing the talker's frozen prompt into the prompt cache.
        PromptCache,
        /// Loading (never downloading) the speech recognition and turn models.
        SpeechModels,
        /// Loading and warming the interviewer's voice.
        Voice,
        /// Pre-rendering stock lines, clarification answers and hints.
        Phrases,
        /// Checking the language's toolchain and warming the runner.
        Runner,
        /// Microphone permission.
        Microphone,
        /// Each chosen model is in its provider's list for this key.
        ModelCheck,
    }

    public abstract record StepState
    {
        private StepState() { }

        public sealed record Pending : StepState;
        /// `Fraction` is null when unknown.
        public sealed record Running(double? Fraction) : StepState;
        public sealed record Done(string? Detail) : StepState;
        /// Not needed in this setup (e.g. no connection to warm for a local talker).
        public sealed record Skipped(string Reason) : StepState;
        /// Finished with a problem the interview can live with.
        public sealed record Warning(string Message) : StepState;
        /// Finished with a problem that blocks the interview (see `SessionStatus.Blocked`).
        public sealed record Failed(string Message) : StepState;

        public bool IsFinished => this is not (Pending or Running);
    }

    public sealed record Step(StepKind Kind, StepState State)
    {
        public StepState State { get; set; } = State;
        public StepKind Id => Kind;
        public string Title => Kind.Title;
    }

    public List<Step> Steps { get; set; }

    /// The steps that apply to `mode`.
    public PreparationProgress(IOMode mode)
    {
        List<StepKind> kinds = [StepKind.ModelCheck, StepKind.Connection, StepKind.PromptCache];
        kinds.Insert(0, StepKind.ChatModels);
        // Ears need their models; a mouth needs its voice and its lines. Talk and read has the ears only.
        if (mode.HearsSpeech) kinds.Add(StepKind.SpeechModels);
        if (mode.SpeaksAloud) kinds.AddRange([StepKind.Voice, StepKind.Phrases]);
        kinds.Add(StepKind.Runner);
        if (mode.HearsSpeech) kinds.Add(StepKind.Microphone);
        Steps = kinds.Select(k => new Step(k, new StepState.Pending())).ToList();
    }

    private PreparationProgress(List<Step> steps) { Steps = steps; }

    /// A copy whose steps change on their own (a published state is never changed after it is published).
    public PreparationProgress Copy() => new(Steps.Select(s => new Step(s.Kind, s.State)).ToList());

    public StepState? this[StepKind kind]
    {
        get => Steps.FirstOrDefault(s => s.Kind == kind)?.State;
        set
        {
            if (value is null) return;
            var index = Steps.FindIndex(s => s.Kind == kind);
            if (index < 0) return;
            Steps[index].State = value;
        }
    }

    /// 0…1 across all steps, counting a running step's own fraction when known.
    public double Fraction
    {
        get
        {
            if (Steps.Count == 0) return 1;
            var total = Steps.Aggregate(0.0, (sum, step) => step.State switch
            {
                StepState.Pending => sum,
                StepState.Running running => sum + (running.Fraction ?? 0) * 0.9,
                _ => sum + 1,
            });
            return total / Steps.Count;
        }
    }

    public bool IsFinished => Steps.All(s => s.State.IsFinished);

    /// Problems the interview can live with, for a note under the Start button.
    public List<string> Warnings => Steps.Where(s => s.State is StepState.Warning).Select(s => $"{s.Title}: {((StepState.Warning)s.State).Message}").ToList();

    public bool Equals(PreparationProgress? other) =>
        other is not null && Steps.Count == other.Steps.Count && Steps.Zip(other.Steps).All(p => p.First.Kind == p.Second.Kind && p.First.State == p.Second.State);

    public override int GetHashCode() => Steps.Count;
}

public static class PreparationStepKindExtensions
{
    extension(PreparationProgress.StepKind kind)
    {
        public string Title => kind switch
        {
            PreparationProgress.StepKind.ChatModels => "Language models",
            PreparationProgress.StepKind.Connection => "Connecting to the talker's server",
            PreparationProgress.StepKind.PromptCache => "Priming the prompt cache",
            PreparationProgress.StepKind.SpeechModels => "Loading speech models",
            PreparationProgress.StepKind.Voice => "Warming up the voice",
            PreparationProgress.StepKind.Phrases => "Rendering stock lines",
            PreparationProgress.StepKind.Runner => "Preparing the code runner",
            PreparationProgress.StepKind.Microphone => "Microphone access",
            PreparationProgress.StepKind.ModelCheck => "Checking the models",
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }
}

/// Everything the UI observes about a session except the engine's snapshots. A published state is a copy
/// (`Copy()`): what a subscriber holds never changes afterwards, as a Swift struct's copy doesn't.
public sealed record SessionState
{
    public SessionStatus Status { get; set; }
    public PreparationProgress Preparation { get; set; }
    /// The problem as the room may show it (identity hidden in a random interview until finished).
    public ProblemPresentation Problem { get; set; }
    public bool IsMicrophoneMuted { get; set; }
    /// The microphone is muted and the candidate was heard talking in the last few seconds: the
    /// room says "You're muted".
    public bool IsTalkingWhileMuted { get; set; }
    /// Push-to-talk's key, when this interview listens only while it is held (voice mode).
    public TalkKey? TalkKey { get; set; }
    /// The talk key or the room's hold button is down.
    public bool IsTalkHeld { get; set; }
    /// The TTS engine and voice in use ("pocket/alba"); null in text mode or before preparation.
    public string? Voice { get; set; }
    /// Why the voice isn't the one in Settings, if it isn't.
    public string? VoiceFallbackReason { get; set; }
    /// Where the session is being saved, once started.
    public string? Directory { get; set; }
    /// Problems saving files; the interview goes on regardless.
    public List<string> SaveProblems { get; set; }
    /// What writing the report is expected to cost with the report model in use; set once the interview has ended and its report
    /// input is known.
    public ReportCostEstimate? ReportEstimate { get; set; }

    public SessionState(
        SessionStatus status, PreparationProgress preparation, ProblemPresentation problem, bool isMicrophoneMuted, string? voice,
        string? voiceFallbackReason, string? directory, List<string> saveProblems)
    {
        Status = status; Preparation = preparation; Problem = problem; IsMicrophoneMuted = isMicrophoneMuted; Voice = voice;
        VoiceFallbackReason = voiceFallbackReason; Directory = directory; SaveProblems = saveProblems;
    }

    /// A copy no later change to this state reaches.
    public SessionState Copy() => this with { Preparation = Preparation.Copy(), SaveProblems = [.. SaveProblems], Problem = Problem with { } };
}

/// What an interview produced.
public sealed record SessionResult
{
    public SessionProblem Problem { get; set; }
    /// Where it was saved; null when the session had no store.
    public SessionDirectory? Directory { get; set; }
    public SessionOutcome Outcome { get; set; }
    public Report? Report { get; set; }
    /// Learn's summary, in place of a report.
    public LearnSummary? Summary { get; set; }
    public List<TranscriptEntry> Transcript { get; set; }
    public string? FinalCode { get; set; }
    public RunResult? LastRun { get; set; }

    public SessionResult(
        SessionProblem problem, SessionDirectory? directory, SessionOutcome outcome, Report? report, List<TranscriptEntry> transcript,
        string? finalCode, RunResult? lastRun, LearnSummary? summary = null)
    {
        Problem = problem; Directory = directory; Outcome = outcome; Report = report; Summary = summary; Transcript = transcript;
        FinalCode = finalCode; LastRun = lastRun;
    }

    /// Takes in a report or summary just written, with what the outcome keeps of it.
    internal void Apply(WriteUp writeUp)
    {
        switch (writeUp)
        {
            case WriteUp.ReportCase report:
                Report = report.Report;
                Outcome.Overall = report.Report.Overall;
                break;
            case WriteUp.SummaryCase summary:
                Summary = summary.Summary;
                Outcome.Pattern = summary.Summary.PatternName;
                break;
        }
    }
}

/// What a session ends with: an interview's report, or Learn's summary.
public abstract record WriteUp
{
    private WriteUp() { }

    public sealed record ReportCase(Report Report) : WriteUp;
    public sealed record SummaryCase(LearnSummary Summary) : WriteUp;
}

public abstract class SessionError : Exception
{
    private SessionError(string message) : base(message) { }

    /// `Start()` needs a prepared session; the status says why it isn't.
    public sealed class NotReady(SessionBlocker? blocker) : SessionError(blocker?.Message ?? "The interview isn't prepared.")
    {
        public SessionBlocker? Blocker { get; } = blocker;
        public override bool Equals(object? obj) => obj is NotReady o && Equals(o.Blocker, Blocker);
        public override int GetHashCode() => HashCode.Combine(1, Blocker);
    }

    public sealed class AlreadyStarted() : SessionError("The interview has already started.")
    {
        public override bool Equals(object? obj) => obj is AlreadyStarted;
        public override int GetHashCode() => 2;
    }

    /// `End()` before `Start()`.
    public sealed class NotStarted() : SessionError("The interview hasn't started.")
    {
        public override bool Equals(object? obj) => obj is NotStarted;
        public override int GetHashCode() => 3;
    }

    /// The interview couldn't be set up (audio engine, prompt templates).
    public sealed class StartFailed(string detail) : SessionError($"The interview couldn't start: {detail}")
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is StartFailed o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(4, Detail);
    }

    /// `RetryReport()` with nothing to write it from.
    public sealed class NoReportInput() : SessionError("There is nothing to write a report from.")
    {
        public override bool Equals(object? obj) => obj is NoReportInput;
        public override int GetHashCode() => 5;
    }

    /// The report model failed.
    public sealed class ReportFailed(string detail) : SessionError($"The report couldn't be written: {detail}")
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is ReportFailed o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(6, Detail);
    }

    /// `SwitchModel` on a session whose models were supplied without a way to make others.
    public sealed class CannotSwitchModel() : SessionError("This session can't switch models.")
    {
        public override bool Equals(object? obj) => obj is CannotSwitchModel;
        public override int GetHashCode() => 7;
    }
}
