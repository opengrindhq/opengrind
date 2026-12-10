// Ported in part: the speech stack as far as it has no audio in it: which models a mode needs, the choice of voice and recogniser, the ears
// and mouth of one interview (`SpeechIO`) and the voice sample's mouth. Everything that touches an audio engine (loading models,
// rendering and playing a voice, the microphone) is abstract; `OpenGrind.Speech`'s `WindowsSpeechStack` is the one implementation. The audio module's own types it names (`ModelManager`, `ITTSEngine`, `IAudioIO`, `SpeechInputConfiguration`,
// `VoiceLevelMeter`) are small placeholders here, with only the members the session reads. The members the app's screens use to download
// models and make voices (`ModelStatusUpdates`, `Download`, `CloneVoice`...) are abstract too, as the Mac's actor has them.
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Whether the app may use the microphone.
[JsonConverter(typeof(RawEnum<MicrophoneAuthorization>))]
public enum MicrophoneAuthorization
{
    Authorized,
    /// Not asked yet: `SpeechStack.RequestMicrophoneAccess()` shows the system prompt.
    NotDetermined,
    /// The user said no; only the system's settings can change it.
    Denied,
    /// Blocked by policy.
    Restricted,
}

/// The audio module's model manager, as far as the session names it: the models a voice interview loads, and a model's status.
public static class ModelManager
{
    [JsonConverter(typeof(RawEnum<Model>))]
    public enum Model
    {
        /// Silero VAD (1 MB).
        Vad,
        /// Parakeet EOU 120M, streaming partials and end-of-utterance (~220 MB per chunk size).
        StreamingASR,
        /// Parakeet TDT 0.6B v2, English, the recommended re-decode (~443 MB). The name predates
        /// the choice of recogniser (Settings → Voice) and stays: onboarding downloads this one.
        BatchASR,
        /// Parakeet TDT 0.6B v3, 25 European languages; the re-decode until 30 Oct (~461 MB).
        BatchASRv3,
        /// Parakeet Ultra, moondream's post-training of v3, same languages (~614 MB).
        BatchASRUltra,
        /// Parakeet CTC 110M for vocabulary boosting (~100 MB).
        VocabularyBoost,
        /// PocketTTS 100M (~530 MB).
        PocketTTS,
        /// Kokoro 82M (~90 MB), the fallback voice.
        Kokoro,
        /// PocketTTS's Mimi encoder (`mimi_encoderv2`, 44 MB), fetched the first time a voice is
        /// cloned and only needed for cloning.
        VoiceEncoder,
    }

    public abstract record Status
    {
        public sealed record Idle : Status;
        /// `Progress` is null when the source doesn't report it.
        public sealed record Downloading(double? Progress) : Status;
        public sealed record Loading : Status;
        public sealed record Ready : Status;
        public sealed record Failed(string Message) : Status;
    }
}

public static class ModelManagerModelExtensions
{
    extension(ModelManager.Model)
    {
        /// Needed for a voice interview; the rest improve it.
        public static HashSet<ModelManager.Model> Essential =>
            [ModelManager.Model.Vad, ModelManager.Model.StreamingASR, ModelManager.Model.BatchASR, ModelManager.Model.PocketTTS];

        /// The Parakeet TDT models that can re-decode a turn, best first on the interview bench.
        public static List<ModelManager.Model> TurnModels =>
            [ModelManager.Model.BatchASR, ModelManager.Model.BatchASRUltra, ModelManager.Model.BatchASRv3];
    }

    extension(ModelManager.Model model)
    {
        public string DisplayName => model switch
        {
            ModelManager.Model.Vad => "Voice activity detection",
            ModelManager.Model.StreamingASR => "Live transcription",
            ModelManager.Model.BatchASR => "Accurate transcription",
            ModelManager.Model.BatchASRv3 => "Accurate transcription (Parakeet TDT v3)",
            ModelManager.Model.BatchASRUltra => "Accurate transcription (Parakeet Ultra)",
            ModelManager.Model.VocabularyBoost => "Technical vocabulary",
            ModelManager.Model.PocketTTS => "Interviewer voice",
            ModelManager.Model.Kokoro => "Backup voice",
            ModelManager.Model.VoiceEncoder => "Voice cloning encoder",
            _ => throw new ArgumentOutOfRangeException(nameof(model)),
        };

        /// Rough download size for the onboarding screen. The Windows files' own sizes where there are any: Silero with Smart
        /// Turn, the INT8 Parakeet files, Pocket TTS's INT8 files.
        public long ApproximateBytes => model switch
        {
            ModelManager.Model.Vad => 35_000_000,
            ModelManager.Model.StreamingASR => 153_000_000,
            ModelManager.Model.BatchASR => 661_000_000,
            ModelManager.Model.BatchASRv3 => 461_000_000,
            ModelManager.Model.BatchASRUltra => 614_000_000,
            ModelManager.Model.VocabularyBoost => 98_000_000,
            ModelManager.Model.PocketTTS => 126_000_000,
            ModelManager.Model.Kokoro => 91_000_000,
            ModelManager.Model.VoiceEncoder => 39_800_000,
            _ => throw new ArgumentOutOfRangeException(nameof(model)),
        };
    }

    extension(TurnRecognizer recognizer)
    {
        /// The model that re-decodes a turn; null for Apple's, which macOS (or Windows) supplies.
        public ModelManager.Model? Model => recognizer switch
        {
            TurnRecognizer.ParakeetV2 => ModelManager.Model.BatchASR,
            TurnRecognizer.ParakeetV3 => ModelManager.Model.BatchASRv3,
            TurnRecognizer.ParakeetUltra => ModelManager.Model.BatchASRUltra,
            TurnRecognizer.Apple => null,
            _ => throw new ArgumentOutOfRangeException(nameof(recognizer)),
        };
    }
}

/// The audio module's text-to-speech engine, as far as the session reads it.
public interface ITTSEngine
{
    /// Stable short name, part of phrase-cache keys: "pocket", "kokoro", "system".
    string EngineID { get; }
    /// Identifies the voice (a built-in name, or a hash of a cloned voice's reference audio).
    string VoiceID { get; }
    /// Downloads/loads models and warms them up so the first real sentence is fast.
    Task Prepare();
}

/// The TTS engine a session will speak with, and whether it is a fallback.
public sealed record VoiceChoice
{
    public ITTSEngine Engine { get; set; }
    /// The engine the settings asked for.
    public VoiceEngine Requested { get; set; }
    /// Set when `Engine` isn't the requested one: why (for the UI).
    public string? FallbackReason { get; set; }
    /// The requested engine's model, when the fallback is because it isn't downloaded.
    public ModelManager.Model? MissingModel { get; set; }

    public VoiceChoice(ITTSEngine engine, VoiceEngine requested, string? fallbackReason = null, ModelManager.Model? missingModel = null)
    {
        Engine = engine;
        Requested = requested;
        FallbackReason = fallbackReason;
        MissingModel = missingModel;
    }

    public bool IsFallback => FallbackReason is not null;
}

/// The ears' thresholds for a room (the audio module's `VoiceActivityConfiguration`, as far as `RoomSensitivity` sets them).
public sealed record VoiceActivityConfiguration
{
    public int OnsetFrames { get; set; } = 3;
    public int EvidenceFrames { get; set; } = 3;
    public float MarginDB { get; set; } = 10;
    public float SpeechThreshold { get; set; } = 0.5f;
    public float VadOnlyThreshold { get; set; } = 0.85f;
}

/// The audio module's `SpeechInputConfiguration`, as far as `RoomSensitivity.InputConfiguration` fills it.
public sealed record SpeechInputConfiguration
{
    public VoiceActivityConfiguration VoiceActivity { get; set; } = new();
}

/// How loud the interviewer's voice is as it leaves the speaker, for Sam's orb: the audio module's meter. Silent here.
public sealed class VoiceLevelMeter
{
    /// What the orb reads (`VoiceLevelMeter.Reading` on the Mac).
    public sealed record ReadingType(float Level = 0, float Anticipation = 0, bool Playing = false)
    {
        public static readonly ReadingType Silent = new();
    }

    /// The voice as it leaves the speaker now. Set by whatever plays it (a scripted level for the tour).
    public ReadingType Reading { get; set; } = ReadingType.Silent;

    /// Loudness 0…1.
    public float Level
    {
        get => Reading.Level;
        set => Reading = Reading with { Level = value };
    }
}

/// What an audio engine tells the session: the audio module's `AudioIO.Event`.
public abstract record AudioIOEvent
{
    public sealed record RouteChanged(OutputRoute Route) : AudioIOEvent;
}

/// The audio module's engine of one interview, as far as the session reads it: where the sound goes, and letting it go.
public interface IAudioIO
{
    OutputRoute Route { get; }
    Guid Observe(Action<AudioIOEvent> handler);
    void RemoveObserver(Guid id);
    void Stop();
}

/// The app's speech machinery, shared by every interview: the model manager, the phrase cache, and prepared TTS engines.
/// Models stay loaded and warm while anything holds them (`Hold()`), and go a few minutes after the last use
/// (`SpeechIdleRelease`); `Preload` loads them again ahead of a session, so its start doesn't wait.
///
/// One per app. Each interview asks it for a `SpeechIO`: a fresh audio engine with the ears and
/// mouth on it. Nothing here touches the microphone until a voice interview starts its ears; text
/// mode never creates a `SpeechStack` at all.
///
/// The members that need an audio engine are abstract: Windows' own comes with the voice phase.
public abstract class SpeechStack
{
    /// When the models go: a few minutes after the last session lets go of them.
    public SpeechIdleRelease Idle { get; }
    /// A preload is under way (`Preload`), so a second one waits for nothing.
    private bool preloading;
    private readonly Lock preloadGate = new();

    /// - Parameters:
    ///   - releaseAfter: how long the models stay loaded once nothing uses them.
    protected SpeechStack(TimeSpan? releaseAfter = null)
    {
        Idle = new SpeechIdleRelease(releaseAfter);
        Idle.SetRelease(() =>
        {
            lock (preloadGate) if (preloading) return;
            ReleaseModels();
        });
    }

    // MARK: - Keeping the models

    /// Keeps the models loaded until the hold is released: a session takes one as it prepares and lets go as it ends.
    public SpeechHold Hold() => Idle.Hold();

    /// Starts loading, in the background, what a session in `mode` would load (the ears' models, the voice), so a session
    /// started soon after finds them warm. Only models on disk; a mode without speech loads nothing.
    public void Preload(IOMode mode, VoiceSettings voice, RecognitionSettings recognition)
    {
        if (mode == IOMode.Text) return;
        // Taken outside `preloadGate`: the release takes `Idle`'s lock, then this one.
        var hold = Idle.Hold();
        bool started;
        lock (preloadGate)
        {
            started = !preloading;
            preloading = true;
        }
        if (!started)
        {
            hold.Release();
            return;
        }
        _ = Task.Run(async () =>
        {
            try { await RunPreload(mode, voice, recognition).ConfigureAwait(false); }
            catch { }
            finally
            {
                lock (preloadGate) preloading = false;
                hold.Release();
            }
        });
    }

    private async Task RunPreload(IOMode mode, VoiceSettings settings, RecognitionSettings recognition)
    {
        var recognizer = TurnRecognizer.Recommended;
        if (mode.HearsSpeech)
        {
            var choice = await Recognizer(recognition).ConfigureAwait(false);
            recognizer = choice.Recognizer ?? choice.Requested;
            if (MissingRequiredModels(mode, recognizer).Count > 0) return;
        }
        await LoadModels(mode, settings, recognizer).ConfigureAwait(false);
        if (mode.HearsSpeech && recognizer == TurnRecognizer.Apple) await WarmAppleSpeech().ConfigureAwait(false);
        if (mode.SpeaksAloud) await Voice(settings).ConfigureAwait(false);
    }

    /// Lets go of the models and the voices made from them, when nothing has held them for a while (`Idle`). Runs inside
    /// `Idle`'s lock, so no hold is taken while it does.
    protected abstract void ReleaseModels();

    /// Models a mode can't run without. Voice needs Silero (voice activity) and the turn
    /// recogniser's model (the transcript the talker reads; Apple's has none of ours); the
    /// streaming recogniser and Smart Turn make it better but the ears degrade without them
    /// (docs/mac/modules/audio.md § Degraded modes). Speech out falls back to the system voice, so
    /// no TTS model is ever required.
    public List<ModelManager.Model> RequiredModelsFor(IOMode mode, TurnRecognizer? recognizer = null) => RequiredModels(mode, recognizer);

    internal static List<ModelManager.Model> RequiredModels(IOMode mode, TurnRecognizer? recognizer = null)
    {
        if (!mode.HearsSpeech) return [];
        var model = (recognizer ?? TurnRecognizer.Recommended).Model;
        return model is { } m ? [ModelManager.Model.Vad, m] : [ModelManager.Model.Vad];
    }

    /// Models that improve `mode` (and `voice`) but aren't required.
    public List<ModelManager.Model> RecommendedModelsFor(IOMode mode, VoiceSettings voice) => RecommendedModels(mode, voice);

    internal static List<ModelManager.Model> RecommendedModels(IOMode mode, VoiceSettings voice)
    {
        List<ModelManager.Model> models = [];
        if (mode.HearsSpeech) models.Add(ModelManager.Model.StreamingASR);
        if (mode.SpeaksAloud && TtsModel(voice.Engine) is { } tts) models.Add(tts);
        return models;
    }

    /// Required models that aren't on disk yet.
    public List<ModelManager.Model> MissingRequiredModels(IOMode mode, TurnRecognizer? recognizer = null) =>
        RequiredModels(mode, recognizer).Where(m => !IsDownloaded(m)).ToList();

    /// The model `engine` speaks with; null for the system voice, which needs no download.
    public static ModelManager.Model? TtsModel(VoiceEngine engine) => engine switch
    {
        VoiceEngine.Pocket => ModelManager.Model.PocketTTS,
        VoiceEngine.Kokoro => ModelManager.Model.Kokoro,
        VoiceEngine.System => null,
        _ => throw new ArgumentOutOfRangeException(nameof(engine)),
    };

    /// Whether `model` is on disk (it may still need loading, which takes seconds, not minutes).
    public abstract bool IsDownloaded(ModelManager.Model model);

    /// Whether there is a file to download for `model` at all (Windows has no export of the other Parakeet models, or of Kokoro).
    public virtual bool IsAvailable(ModelManager.Model model) => true;

    /// Status of every model, now and on every change. Starts with the latest known statuses. A model that is downloaded but not loaded
    /// is `Idle`: combine with `IsDownloaded` to show it.
    public abstract IAsyncEnumerable<Dictionary<ModelManager.Model, ModelManager.Status>> ModelStatusUpdates();

    public abstract Dictionary<ModelManager.Model, ModelManager.Status> ModelStatuses();

    /// Downloads, loads and warms `models` (all essentials by default), reporting through `ModelStatusUpdates`. Can take minutes on first run.
    public abstract Task DownloadModels(HashSet<ModelManager.Model>? models = null);

    /// Downloads one model without loading it, reporting through `ModelStatusUpdates`.
    public abstract Task Download(ModelManager.Model model);

    /// Where cloned voices' clips and embeddings are kept.
    public abstract ClonedVoiceFiles ClonedVoiceFiles { get; }

    /// Makes the cloned voice `id` from its clip (saved with `ClonedVoiceFiles.Write`): the one-time encoder download (with progress), then
    /// the voice encoder's pass over the clip, whose embedding is cached, then a warm-up line. The voice is kept for samples and interviews.
    /// Throws `VoiceCloneError` when PocketTTS isn't downloaded or the clip is missing, or whatever the download or the encoder threw.
    public abstract Task<ITTSEngine> CloneVoice(Guid id, Func<VoiceCloneStep, Task>? progress = null);

    /// Lets go of the cloned voice `id`'s engine (its files are `ClonedVoiceFiles.Delete`'s).
    public abstract void ForgetClone(Guid id);

    /// Somewhere to play a voice sample (Settings, the setup screen): a fresh audio engine with an interview's own mouth on it, for playback
    /// only. The microphone is never opened. The sample's sentences aren't kept in the phrase cache.
    public abstract VoiceSampleOutput MakeSampleOutput(ITTSEngine voice, SpeakingSpeed speed = SpeakingSpeed.Normal);

    /// The recogniser `settings` asks for if it can run now, else a stand-in (`RecognizerChoice`): a Parakeet model must be on
    /// disk, Apple's must be installed. Nothing is downloaded.
    public abstract Task<RecognizerChoice> Recognizer(RecognitionSettings settings);

    /// Loads (from disk, never downloading) the models `mode` uses, concurrently. Returns the ones that failed, with why; models that
    /// aren't on disk are reported as "not downloaded". Never downloading matters: an interview must not start a 500 MB download
    /// behind the candidate's back.
    internal abstract Task<Dictionary<ModelManager.Model, string>> LoadModels(
        IOMode mode, VoiceSettings voice, TurnRecognizer? recognizer = null, Func<int, int, Task>? progress = null);

    /// Runs Apple's recogniser once on a second of silence, so the first turn doesn't pay for loading its model.
    internal abstract Task WarmAppleSpeech();

    /// A prepared (loaded and warmed) TTS engine for `settings`. Falls back to the system voice, which needs no download,
    /// when the requested engine's model isn't on disk or fails to load. Engines are kept, so the second interview doesn't warm
    /// them again.
    public abstract Task<VoiceChoice> Voice(VoiceSettings settings);

    /// Renders every phrase not yet in the phrase cache, one at a time so progress can be shown. Returns how many were
    /// rendered (the rest were cached already).
    ///
    /// Rendered with the same engine instance the interview will speak with, because cache keys include the engine and voice: a
    /// different voice would never hit.
    public abstract Task<int> Prerender(List<string> phrases, ITTSEngine engine, Func<int, int, Task>? progress = null);

    /// A fresh audio engine with the mouth on it, and for `Voice` the ears too (behind a mute gate). Starts the audio engine for
    /// playback; the microphone opens only when the interview engine starts the ears. Only models already on disk are used.
    ///
    /// - Parameters:
    ///   - recognizer: transcribes each turn (`Recognizer(_)` resolved it); null leaves the ears without one, as when its model failed.
    ///   - clock: the interview engine's clock; ears, mouth and engine must share it.
    ///   - outputLevel: measures the voice as it plays (the session's, for the orb).
    ///   - listening: the ears' thresholds (`RoomSensitivity.InputConfiguration`).
    ///   - pace: how fast the mouth speaks, and its pause between sentences.
    internal abstract Task<SpeechIO> MakeIO(
        IOMode mode, ITTSEngine? voice, TurnRecognizer? recognizer, IInterviewClock clock, VoiceLevelMeter? outputLevel = null,
        SpeechInputConfiguration? listening = null, SpeakingPace? pace = null);

    // MARK: - Microphone

    /// What the microphone's privacy switch says now. Windows reads the registry (`MicrophonePrivacy` in OpenGrind.Speech); until something
    /// installs a reader, or a test sets a value, it is denied.
    public static Func<MicrophoneAuthorization>? MicrophoneAuthorizationReader { get; set; }

    private static MicrophoneAuthorization? setAuthorization;

    public static MicrophoneAuthorization MicrophoneAuthorizationNow
    {
        get => setAuthorization ?? MicrophoneAuthorizationReader?.Invoke() ?? MicrophoneAuthorization.Denied;
        set => setAuthorization = value;
    }

    /// Asks for microphone access if it hasn't been decided; true if granted. A desktop app on Windows has nothing to ask (the privacy
    /// switch is the person's, in Settings): the answer is the switch as it reads now.
    public static Func<Task<bool>> MicrophoneAccessRequest { get; set; } = () => Task.FromResult(false);

    public static Task<bool> RequestMicrophoneAccess() => MicrophoneAccessRequest();
}

/// A voice sample's mouth (`SpeechStack.MakeSampleOutput`), and what lets its audio go.
public sealed class VoiceSampleOutput
{
    public ISpeechOutput Output { get; }
    private readonly Action onClose;

    public VoiceSampleOutput(ISpeechOutput output, Action? onClose = null)
    {
        Output = output;
        this.onClose = onClose ?? (() => { });
    }

    /// Stops the audio engine behind it, if it has one.
    public void Close() => onClose();
}

/// One interview's audio: the engine, the mouth and (in voice mode) the ears. Either built on
/// a fresh audio engine (`SpeechStack.MakeIO`) or around ports the caller supplied
/// (`SessionServices.SpeechPorts`), which have no audio engine of ours to manage.
internal sealed class SpeechIO
{
    /// Null for supplied ports.
    public IAudioIO? Audio { get; }
    /// The ears behind a mute gate; null in typed-input modes.
    public MicrophoneGate? Input { get; }
    /// The mouth; null when the replies are read (talk and read).
    public ISpeechOutput? Output { get; }
    /// The route of supplied ports, which can't report changes.
    private readonly OutputRoute? fixedRoute;
    private readonly Lock gate = new();
    private Guid? observer;

    public SpeechIO(IAudioIO audio, MicrophoneGate? input, ISpeechOutput? output)
    {
        Audio = audio;
        Input = input;
        Output = output;
        fixedRoute = null;
    }

    /// Supplied ports. The ears go behind a mute gate like the real microphone's, so the
    /// session's mute works the same; they are dropped outside `Voice`.
    public SpeechIO(SpeechPorts ports, IOMode mode, IInterviewClock clock)
    {
        Audio = null;
        Input = mode.HearsSpeech && ports.Input is { } ears ? new MicrophoneGate(ears, clock) : null;
        Output = mode.SpeaksAloud ? ports.Output : null;
        fixedRoute = ports.Route;
    }

    /// Tells the engine the current route and every change: headphones allow quicker barge-in
    ///, and the engine assumes speakers until told otherwise.
    public async Task Attach(InterviewEngine engine)
    {
        if (Audio is not { } audio)
        {
            if (fixedRoute is { } route) await engine.SetOutputRoute(route).ConfigureAwait(false);
            return;
        }
        await engine.SetOutputRoute(audio.Route).ConfigureAwait(false);
        var id = audio.Observe(@event =>
        {
            if (@event is not AudioIOEvent.RouteChanged changed) return;
            _ = engine.SetOutputRoute(changed.Route);
        });
        lock (gate) observer = id;
    }

    /// Releases the audio engine. The interview engine stops the ears itself when it ends.
    public void Shutdown()
    {
        Input?.Dispose();
        if (Audio is not { } audio) return;
        Guid? id;
        lock (gate) id = observer;
        if (id is { } known) audio.RemoveObserver(known);
        audio.Stop();
    }
}
