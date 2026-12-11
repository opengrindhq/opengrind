using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// The system voice's engine, made by the app (Windows' speech synthesiser is a WinRT API, which this plain project can't reach).
public static class SystemVoice
{
    /// Makes the engine for a voice identifier (null: the best installed voice). The app sets the real one at launch; the default says
    /// nothing, so a stack with no system voice stays quiet rather than failing.
    public static Func<string?, ISpeechEngine> Factory { get; set; } = identifier => new SilentVoice(identifier);

    /// A voice that renders half a second of silence for any text: what a build with no system voice speaks with.
    private sealed class SilentVoice(string? identifier) : ISpeechEngine
    {
        public string EngineID => "system";
        public string VoiceID { get; } = identifier ?? "default";
        public double SampleRate => 24_000;
        public Task Prepare() => Task.CompletedTask;
        public async IAsyncEnumerable<float[]> Synthesize(string text, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await Task.Yield();
            yield return new float[12_000];
        }
    }
}

/// The speech stack on Windows: ONNX Runtime on the CPU for the ears and Pocket TTS, WASAPI for the devices, our own
/// downloads for the models. The Mac's `SpeechStack` actor, with the same behaviour: models stay loaded while a session holds them
/// and go a few minutes after the last (`SpeechIdleRelease`), one stack per app, a fresh audio engine for each interview, and the system voice for whatever the chosen voice can't do.
public sealed class WindowsSpeechStack : SpeechStack, IDisposable
{
    public AudioPaths Paths { get; }
    public SpeechModelManager Manager { get; }
    private readonly PhraseCache phraseCache;
    /// How fast this PC makes each voice's speech, learned in one session and used from the next one's first line.
    private readonly SynthesisSpeed synthesisSpeed = new();
    private readonly Broadcast<Dictionary<ModelManager.Model, ModelManager.Status>> board = new();
    private readonly Dictionary<string, ISpeechEngine> engines = [];
    private readonly Lock gate = new();
    private readonly ClonedVoiceFiles cloned;

    /// Makes the audio devices of one interview. WASAPI on Windows; tests and headless runs give an `OfflineAudioBackend`.
    public Func<IAudioBackend> BackendFactory { get; set; }

    /// Replaces the microphone: given the interview's models and clock, the ears to use (`FileSpeechInput`, for the VM's runs and tests).
    /// Null is the real microphone.
    public Func<SpeechModels, IInterviewClock, ISpeechInput>? InputOverride { get; set; }

    public WindowsSpeechStack(AudioPaths paths, SpeechModelManager? manager = null, Func<IAudioBackend>? backend = null, TimeSpan? releaseAfter = null)
        : base(releaseAfter)
    {
        Paths = paths;
        Manager = manager ?? new SpeechModelManager(paths.Models);
        phraseCache = new PhraseCache(paths.PhraseCache);
        cloned = new ClonedVoiceFiles(paths);
        BackendFactory = backend ?? (() => OperatingSystem.IsWindows() ? new WasapiBackend() : new OfflineAudioBackend());
        var statuses = Manager.AllStatuses();
        board.Yield(statuses);
        Manager.StatusChanged += (model, status) =>
        {
            lock (gate)
            {
                statuses = new Dictionary<ModelManager.Model, ModelManager.Status>(statuses) { [model] = status };
                board.Yield(statuses);
            }
        };
    }

    // Models

    /// Disposes the loaded models (about 1 GB back) and forgets the voices made from them; the next session loads them again.
    protected override void ReleaseModels()
    {
        lock (gate)
        {
            foreach (var key in engines.Keys.Where(key => !key.StartsWith("system|", StringComparison.Ordinal)).ToList()) engines.Remove(key);
        }
        Manager.Release();
    }

    public override bool IsDownloaded(ModelManager.Model model) => Manager.IsDownloaded(model);

    public override bool IsAvailable(ModelManager.Model model) => Manager.IsAvailable(model);

    public override IAsyncEnumerable<Dictionary<ModelManager.Model, ModelManager.Status>> ModelStatusUpdates() => board.Subscribe();

    public override Dictionary<ModelManager.Model, ModelManager.Status> ModelStatuses() => Manager.AllStatuses();

    public override async Task DownloadModels(HashSet<ModelManager.Model>? models = null)
    {
        // Held while it loads, as `Voice` is: a release due now would dispose a model `Ensure` is building.
        var hold = Idle.Hold();
        try
        {
            foreach (var model in models ?? ModelManager.Model.Essential)
            {
                if (!Manager.IsAvailable(model)) continue;
                try
                {
                    await Manager.Download(model).ConfigureAwait(false);
                    await Manager.Ensure(model).ConfigureAwait(false);
                }
                catch { }
            }
        }
        finally { hold.Release(); }
    }

    public override Task Download(ModelManager.Model model) => Manager.Download(model);

    internal override async Task<Dictionary<ModelManager.Model, string>> LoadModels(
        IOMode mode, VoiceSettings voice, TurnRecognizer? recognizer = null, Func<int, int, Task>? progress = null)
    {
        var failures = new Dictionary<ModelManager.Model, string>();
        var wanted = RequiredModels(mode, recognizer).Concat(RecommendedModels(mode, voice)).Distinct().ToList();
        var done = 0;
        await Task.WhenAll(wanted.Select(async model =>
        {
            string? failure = null;
            if (!Manager.IsDownloaded(model)) failure = "not downloaded";
            else
            {
                try { await Manager.Ensure(model).ConfigureAwait(false); }
                catch (Exception error) { failure = error.Message; }
            }
            int finished;
            lock (gate)
            {
                if (failure is not null) failures[model] = failure;
                finished = ++done;
            }
            if (progress is not null) await progress(finished, wanted.Count).ConfigureAwait(false);
        })).ConfigureAwait(false);
        return failures;
    }

    // Recognition

    public override Task<RecognizerChoice> Recognizer(RecognitionSettings settings) =>
        Task.FromResult(RecognizerChoice.Resolve(settings.Model, recognizer => recognizer.Model is { } model && Manager.IsDownloaded(model)));

    /// Apple's recogniser is macOS's.
    internal override Task WarmAppleSpeech() => Task.CompletedTask;

    // Voice

    public override async Task<VoiceChoice> Voice(VoiceSettings settings)
    {
        // Held while the voice is made: a sample in Settings has no hold of its own, and a release due in the middle of `Prepare` would
        // dispose the model it runs on and cache an engine on a disposed model. Letting go starts the delay, as a touch does; a session
        // holds already, and this changes nothing for it.
        var hold = Idle.Hold();
        try { return await MakeVoice(settings).ConfigureAwait(false); }
        finally { hold.Release(); }
    }

    private async Task<VoiceChoice> MakeVoice(VoiceSettings settings)
    {
        if (settings.IsClone) return await ClonedVoice(settings).ConfigureAwait(false);
        var key = EngineKey(settings);
        lock (gate) if (engines.TryGetValue(key, out var kept)) return new VoiceChoice(kept, settings.Engine);

        string? fallbackReason = null;
        ModelManager.Model? missingModel = null;
        if (TtsModel(settings.Engine) is { } model)
        {
            if (!Manager.IsAvailable(model))
                fallbackReason = $"{settings.Engine.DisplayName} isn't on Windows yet; using the system voice.";
            else if (Manager.IsDownloaded(model))
            {
                try
                {
                    var voice = (PocketTtsEngine.Voice.BuiltIn)PocketTtsEngine.Named(settings.Voice ?? PocketTtsEngine.DefaultVoice);
                    await Manager.EnsureVoice(voice.Name).ConfigureAwait(false);
                    var engine = new PocketTtsEngine(await Manager.Pocket().ConfigureAwait(false), voice, Paths, Manager.Root);
                    await engine.Prepare().ConfigureAwait(false);
                    lock (gate) engines[key] = engine;
                    return new VoiceChoice(engine, settings.Engine);
                }
                catch (Exception error)
                {
                    fallbackReason = $"{settings.Engine.DisplayName} didn't load ({error.Message}), so this uses the built-in system voice, which sounds flat and robotic.";
                }
            }
            else
            {
                fallbackReason = $"{settings.Engine.DisplayName} isn't downloaded, so this uses the built-in system voice, which sounds flat and robotic. Download it in Settings → Voice.";
                missingModel = model;
            }
        }
        // The system voice's own setting only applies when it was chosen; as a fallback it uses the best installed voice.
        var systemVoice = settings.Engine == VoiceEngine.System ? settings.Voice : null;
        var system = SystemEngine(systemVoice);
        try { await system.Prepare().ConfigureAwait(false); } catch { }
        return new VoiceChoice(system, settings.Engine, fallbackReason, missingModel);
    }

    private ISpeechEngine SystemEngine(string? voice)
    {
        var key = $"system|{voice ?? ""}";
        lock (gate)
        {
            if (!engines.TryGetValue(key, out var engine)) engines[key] = engine = SystemVoice.Factory(voice);
            return engine;
        }
    }

    private static string EngineKey(VoiceSettings settings) => $"{RawEnum.Of(settings.Engine)}|{settings.Voice ?? ""}";

    // Cloned voices

    public override ClonedVoiceFiles ClonedVoiceFiles => cloned;

    /// A prepared cloned voice, or the default voice and why. Never downloads: the encoder is needed only when the embedding cached at
    /// cloning time is gone.
    private async Task<VoiceChoice> ClonedVoice(VoiceSettings settings)
    {
        var key = EngineKey(settings);
        if (settings.CloneID is not { } id) return await DefaultVoice("The chosen cloned voice isn't one OpenGrind knows").ConfigureAwait(false);
        var clip = cloned.Clip(id);
        if (!File.Exists(clip))
        {
            lock (gate) engines.Remove(key);
            return await DefaultVoice("The cloned voice's recording is missing").ConfigureAwait(false);
        }
        lock (gate) if (engines.TryGetValue(key, out var kept)) return new VoiceChoice(kept, VoiceEngine.Pocket);
        // Without Pocket TTS the default voice falls back too, and says it isn't downloaded.
        if (!Manager.IsDownloaded(ModelManager.Model.PocketTTS)) return await Voice(new VoiceSettings()).ConfigureAwait(false);
        var embedded = File.Exists(ClonedVoiceFiles.EmbeddingFile(clip, Paths));
        if (!embedded && !Manager.IsDownloaded(ModelManager.Model.VoiceEncoder))
            return await DefaultVoice("The cloned voice needs re-making: the voice cloning encoder isn't downloaded").ConfigureAwait(false);
        try
        {
            var engine = new PocketTtsEngine(await Manager.Pocket().ConfigureAwait(false), new PocketTtsEngine.Voice.Cloned(clip), Paths, Manager.Root);
            await engine.Prepare().ConfigureAwait(false);
            lock (gate) engines[key] = engine;
            return new VoiceChoice(engine, VoiceEngine.Pocket);
        }
        catch (Exception error)
        {
            return await DefaultVoice($"The cloned voice didn't load ({error.Message})").ConfigureAwait(false);
        }
    }

    /// The default voice (or the system voice if that falls back too), with `reason` first in the fallback reason.
    private async Task<VoiceChoice> DefaultVoice(string reason)
    {
        var choice = await Voice(new VoiceSettings()).ConfigureAwait(false);
        choice.Requested = VoiceEngine.Pocket;
        choice.FallbackReason = choice.FallbackReason is { } more ? $"{reason}. {more}" : $"{reason}; using the default voice.";
        return choice;
    }

    public override async Task<ITTSEngine> CloneVoice(Guid id, Func<VoiceCloneStep, Task>? progress = null)
    {
        // Held while it encodes, as `Voice` is.
        var hold = Idle.Hold();
        try { return await EncodeClone(id, progress).ConfigureAwait(false); }
        finally { hold.Release(); }
    }

    private async Task<ITTSEngine> EncodeClone(Guid id, Func<VoiceCloneStep, Task>? progress)
    {
        if (!Manager.IsDownloaded(ModelManager.Model.PocketTTS)) throw new VoiceCloneError.PocketNotDownloaded();
        var clip = cloned.Clip(id);
        if (!File.Exists(clip)) throw new VoiceCloneError.ClipMissing();
        if (!Manager.IsDownloaded(ModelManager.Model.VoiceEncoder))
        {
            if (progress is not null) await progress(new VoiceCloneStep.DownloadingEncoder(null)).ConfigureAwait(false);
            void Watch(ModelManager.Model model, ModelManager.Status status)
            {
                if (model == ModelManager.Model.VoiceEncoder && status is ModelManager.Status.Downloading downloading && progress is not null)
                    _ = progress(new VoiceCloneStep.DownloadingEncoder(downloading.Progress));
            }
            Manager.StatusChanged += Watch;
            try { await Manager.Download(ModelManager.Model.VoiceEncoder).ConfigureAwait(false); }
            finally { Manager.StatusChanged -= Watch; }
        }
        if (progress is not null) await progress(new VoiceCloneStep.Encoding()).ConfigureAwait(false);
        var engine = new PocketTtsEngine(await Manager.Pocket().ConfigureAwait(false), new PocketTtsEngine.Voice.Cloned(clip), Paths, Manager.Root);
        await engine.Prepare().ConfigureAwait(false);
        lock (gate) engines[EngineKey(VoiceSettings.CloneVoice(id))] = engine;
        return engine;
    }

    public override void ForgetClone(Guid id)
    {
        lock (gate) engines.Remove(EngineKey(VoiceSettings.CloneVoice(id)));
    }

    public override async Task<int> Prerender(List<string> phrases, ITTSEngine engine, Func<int, int, Task>? progress = null)
    {
        var rendered = 0;
        if (engine is not ISpeechEngine speech) return 0;
        for (var index = 0; index < phrases.Count; index++)
        {
            rendered += await phraseCache.Prepare([phrases[index]], speech).ConfigureAwait(false);
            if (progress is not null) await progress(index + 1, phrases.Count).ConfigureAwait(false);
        }
        return rendered;
    }

    // Per-interview audio

    internal override async Task<SpeechIO> MakeIO(
        IOMode mode, ITTSEngine? voice, TurnRecognizer? recognizer, IInterviewClock clock, VoiceLevelMeter? outputLevel = null,
        SpeechInputConfiguration? listening = null, SpeakingPace? pace = null)
    {
        if (mode == IOMode.Text) throw new InvalidOperationException("text mode has no audio");
        if (mode.SpeaksAloud && voice is null) throw new InvalidOperationException("a spoken reply needs a voice");
        var audio = new AudioIO(BackendFactory(), outputLevel);
        audio.Start();
        // Talk and read has ears and no mouth.
        ISpeechOutput? output = mode.SpeaksAloud && voice is ISpeechEngine speech
            ? new LocalSpeechOutput(audio, speech, phraseCache, clock,
                new LocalSpeechOutput.Configuration { SpeakingRate = pace?.Rate ?? 1, SentencePause = pace?.SentencePause ?? 0 }, SystemEngine(null),
                synthesisSpeed)
            : null;
        MicrophoneGate? input = null;
        if (mode.HearsSpeech)
        {
            var models = await SpeechModelsFor(recognizer).ConfigureAwait(false);
            ISpeechInput ears = InputOverride is { } over
                ? over(models, clock)
                : new LocalSpeechInput(audio, models, clock, PipelineConfiguration.From(listening ?? new SpeechInputConfiguration()));
            input = new MicrophoneGate(ears, clock);
        }
        return new SpeechIO(audio, input, output);
    }

    /// The ears' models, using only what is on disk: nothing downloads in the middle of an interview.
    private async Task<SpeechModels> SpeechModelsFor(TurnRecognizer? recognizer)
    {
        var voice = await Manager.VadModel().ConfigureAwait(false);
        IStreamingTranscriber? streaming = null;
        if (Manager.IsDownloaded(ModelManager.Model.StreamingASR))
        {
            try { streaming = await Manager.StreamingTranscriber().ConfigureAwait(false); } catch { }
        }
        ITurnEndModel? turnEnd = null;
        try { turnEnd = await Manager.SmartTurnModel().ConfigureAwait(false); } catch { }
        ITurnTranscriber? transcriber = null;
        if (recognizer?.Model is { } model && Manager.IsDownloaded(model))
        {
            try { transcriber = await Manager.TurnTranscriber().ConfigureAwait(false); } catch { }
        }
        return new SpeechModels(voice, streaming, turnEnd, transcriber);
    }

    // Voice samples

    public override VoiceSampleOutput MakeSampleOutput(ITTSEngine voice, SpeakingSpeed speed = SpeakingSpeed.Normal)
    {
        var audio = new AudioIO(BackendFactory());
        audio.Start();
        var output = new LocalSpeechOutput(audio, (ISpeechEngine)voice, phraseCache, new SystemClock(),
            new LocalSpeechOutput.Configuration { CacheLiveSentences = false, SpeakingRate = speed.Rate }, SystemEngine(null), synthesisSpeed);
        return new VoiceSampleOutput(output, () => audio.Stop());
    }

    public void Dispose() => Manager.Dispose();
}
