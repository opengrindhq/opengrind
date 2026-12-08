using OpenGrind.Session;

namespace OpenGrind.Speech;

/// Kyutai Pocket TTS (100M) on ONNX Runtime: streaming 80 ms frames at 24 kHz, 48 ms to the first audio on the bench, and voices made
/// from a few seconds of clean speech.
///
/// A **cloned** voice is the person's own recording (`ClonedVoiceFiles`), its embedding cached per pack. A **built-in** voice is Kyutai's
/// own voice file for the pack, `<models>\pocket\voices\<name>.safetensors`, fetched the first time the voice is chosen
/// (`SpeechModelManager.EnsureVoice`). One that isn't on disk can't be prepared: `Prepare` throws, and the
/// stack speaks with the system voice and says why.
public sealed class PocketTtsEngine : ISpeechEngine
{
    public abstract record Voice
    {
        public sealed record BuiltIn(string Name) : Voice;
        public sealed record Cloned(string Clip) : Voice;
    }

    public const string DefaultVoice = "michael";

    private readonly PocketTts tts;
    private readonly AudioPaths paths;
    private readonly string modelsFolder;
    public Voice VoiceKind { get; }
    private List<TensorState>? state;

    public string EngineID => "pocket";
    public string VoiceID { get; }
    public string WeightsID => tts.Pack;
    public double SampleRate => tts.SampleRate;
    /// Pocket TTS repeats words in a short sentence crowded with names it doesn't know: a short sentence is said with the next one.
    public int ShortestSentenceWords => 6;

    public PocketTtsEngine(PocketTts tts, Voice voice, AudioPaths paths, string? modelsRoot = null)
    {
        this.tts = tts;
        this.paths = paths;
        modelsFolder = Path.Combine(modelsRoot ?? paths.Models, "pocket");
        VoiceKind = voice;
        VoiceID = voice switch
        {
            Voice.BuiltIn builtIn => builtIn.Name,
            Voice.Cloned cloned => ClonedVoiceFiles.VoiceID(cloned.Clip),
            _ => throw new ArgumentOutOfRangeException(nameof(voice)),
        };
    }

    /// The voice a settings name means: the default one for a name this build doesn't offer
    /// (the Mac speaks any voice Pocket TTS has, Windows only the ones it can fetch, `ModelFiles.HasVoice`).
    public static Voice Named(string name) => new Voice.BuiltIn(ModelFiles.HasVoice(name) ? name : DefaultVoice);

    public Task Prepare() => state is not null ? Task.CompletedTask : Task.Run(() =>
    {
        state = VoiceState();
        // The first synthesis after loading pays ONNX Runtime's first-run costs; do it now rather than on the interviewer's first line.
        _ = this.Render("Okay.").GetAwaiter().GetResult();
    });

    /// Where a built-in voice's file lives.
    public static string BuiltInVoiceFile(string pocketFolder, string name) => Path.Combine(pocketFolder, "voices", name + ".safetensors");

    private List<TensorState> VoiceState()
    {
        switch (VoiceKind)
        {
            case Voice.Cloned cloned:
                return tts.Voice(LoadOrClone(cloned.Clip));
            case Voice.BuiltIn builtIn:
            {
                var file = BuiltInVoiceFile(modelsFolder, builtIn.Name);
                if (!File.Exists(file)) throw TtsFailure.NotPrepared($"the {builtIn.Name} voice file isn't on this PC");
                return tts.VoiceFromFile(file);
            }
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    /// Cloned embeddings are cached under `voices\`, keyed by the reference file's content, so cloning (a Mimi-encoder pass) happens once per
    /// reference recording.
    private float[] LoadOrClone(string clip)
    {
        var cached = ClonedVoiceFiles.EmbeddingFile(clip, paths);
        if (File.Exists(cached))
        {
            var bytes = File.ReadAllBytes(cached);
            var embedding = new float[bytes.Length / 4];
            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);
            if (embedding.Length > 0) return embedding;
        }
        return Embedding(clip);
    }

    private float[] Embedding(string clip)
    {
        var (samples, rate) = WavFile.Read(clip);
        var audio = StreamingResampler.Resample(samples, rate, tts.SampleRate);
        // The encoder hears at most ten seconds.
        if (audio.Length > 10 * tts.SampleRate) audio = audio[..(10 * tts.SampleRate)];
        var embedding = tts.Encode(audio);
        AudioPaths.EnsureDirectory(paths.Voices);
        var bytes = new byte[embedding.Length * 4];
        Buffer.BlockCopy(embedding, 0, bytes, 0, bytes.Length);
        var cached = ClonedVoiceFiles.EmbeddingFile(clip, paths);
        File.WriteAllBytes(cached + ".part", bytes);
        File.Move(cached + ".part", cached, overwrite: true);
        return embedding;
    }

    public IAsyncEnumerable<float[]> Synthesize(string text, CancellationToken cancellationToken = default) =>
        SpeechEngineExtensions.Producing((emit, token) =>
        {
            state ??= VoiceState();
            foreach (var piece in tts.Speak(text, state, token))
            {
                token.ThrowIfCancellationRequested();
                emit(piece);
            }
        }, cancellationToken);
}
