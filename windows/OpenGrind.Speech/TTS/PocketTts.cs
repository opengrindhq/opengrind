using System.Text.Json;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.Tokenizers;

namespace OpenGrind.Speech;

/// One recurrent tensor of a model (a transformer's key-value cache, a convolution's last frames): a typed array and a shape.
public sealed class TensorState
{
    public required string Name;
    public required string Dtype;
    public required long[] Shape;
    public required Array Data;
    /// For a large tensor whose shape never changes (a transformer's key-value cache): the buffer the model writes the next value into,
    /// swapped with `Data` after the run. Copying the cache out instead moved about 50 MB for every 80 ms frame.
    public float[]? Spare;
    public bool WrittenInPlace => Data is float[] { Length: >= 1 << 16 };

    public static TensorState Create(JsonElement entry)
    {
        var shape = entry.GetProperty("shape").EnumerateArray().Select(e => e.GetInt64()).ToArray();
        var n = shape.Aggregate(1L, (a, b) => a * b);
        var dtype = entry.GetProperty("dtype").GetString()!;
        var fill = entry.GetProperty("fill").GetString()!;
        Array data = dtype switch
        {
            "float32" => new float[n],
            "int64" => new long[n],
            "bool" => new bool[n],
            _ => throw new NotSupportedException(dtype),
        };
        if (data is float[] f) Array.Fill(f, fill == "nan" ? float.NaN : fill == "ones" ? 1f : 0f);
        if (data is long[] l && fill == "ones") Array.Fill(l, 1);
        if (data is bool[] b && fill == "ones") Array.Fill(b, true);
        return new TensorState { Name = entry.GetProperty("input_name").GetString()!, Dtype = dtype, Shape = shape, Data = data };
    }

    public TensorState Clone() => new() { Name = Name, Dtype = Dtype, Shape = (long[])Shape.Clone(), Data = (Array)Data.Clone() };

    /// Becomes a copy of `other`, in its own arrays where they fit: a sentence starts from the voice's state without allocating it again.
    public void Assign(TensorState other)
    {
        Shape = (long[])other.Shape.Clone();
        if (Data.GetType() == other.Data.GetType() && Data.Length == other.Data.Length) Array.Copy(other.Data, Data, Data.Length);
        else Data = (Array)other.Data.Clone();
    }

    public OrtValue Wrap() => Data switch
    {
        float[] f => OrtValue.CreateTensorValueFromMemory(f, Shape),
        long[] l => OrtValue.CreateTensorValueFromMemory(l, Shape),
        bool[] b => OrtValue.CreateTensorValueFromMemory(b, Shape),
        _ => throw new NotSupportedException(Dtype),
    };

    /// Takes a model's output as the next input.
    public void Take(OrtValue v)
    {
        var shape = v.GetTensorTypeAndShape().Shape;
        switch (Data)
        {
            case float[] f: Fit(ref f, shape); v.GetTensorDataAsSpan<float>().CopyTo(f); Data = f; break;
            case long[] l: Fit(ref l, shape); v.GetTensorDataAsSpan<long>().CopyTo(l); Data = l; break;
            case bool[] b: Fit(ref b, shape); v.GetTensorDataAsSpan<bool>().CopyTo(b); Data = b; break;
        }
        Shape = shape;
    }

    private static void Fit<T>(ref T[] a, long[] shape)
    {
        var n = (int)shape.Aggregate(1L, (x, y) => x * y);
        if (a.Length != n) a = new T[n];
    }
}

/// Pocket TTS (Kyutai's 100M text-to-speech) as the published ONNX export (the INT8 files): a text conditioner, a transformer
/// that produces one conditioning vector per audio frame, a flow network that turns it into a latent, and the Mimi decoder that turns
/// latents into 24 kHz audio. The loop follows the export's own Python reference. 48 ms to the first audio and 6.8 times real time on the
/// bench. One synthesis at a time.
public sealed class PocketTts : IDisposable
{
    private readonly OnnxModel textConditioner, main, flow, mimiDecoder;
    /// The voice encoder is its own download (`ModelManager.Model.VoiceEncoder`), needed only to make a voice: loaded on first use.
    private OnnxModel? mimiEncoder;
    private readonly string directory;
    private readonly SentencePieceTokenizer tokenizer;
    private readonly List<JsonElement> flowManifest, mimiManifest;
    private readonly JsonDocument bundle;
    private readonly float[] bos;
    private readonly int latentDim, conditioningDim;
    private readonly float temperature;
    private readonly Random random;
    private readonly double frameRate;
    public int SampleRate { get; }
    public int SamplesPerFrame { get; }
    /// Frames decoded and handed on together. Two, not four: the speaker waits for each piece, so the longest wait between pieces is the
    /// cushion a sentence needs before it starts (`LocalSpeechOutput`), and two frames halve it on a slow PC for the decoder's small
    /// per-run cost.
    public int FramesPerPiece { get; set; } = 2;
    /// The pack these weights are (`bundle.json`'s language), part of every cached embedding's and phrase's key.
    public string Pack { get; }
    private readonly SemaphoreSlim one = new(1, 1);
    private List<TensorState>? mimiFresh;

    /// `temperature` 0.3 is what the pack was tuned for. `seed` makes a take repeatable (tests).
    public PocketTts(string directory, float temperature = 0.3f, int? seed = null)
    {
        this.directory = directory;
        textConditioner = new OnnxModel(Path.Combine(directory, "text_conditioner.onnx"));
        main = new OnnxModel(Path.Combine(directory, "flow_lm_main_int8.onnx"));
        flow = new OnnxModel(Path.Combine(directory, "flow_lm_flow_int8.onnx"));
        mimiDecoder = new OnnxModel(Path.Combine(directory, "mimi_decoder_int8.onnx"));
        bundle = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "bundle.json")));
        var b = bundle.RootElement;
        flowManifest = b.GetProperty("flow_lm_state_manifest").EnumerateArray().ToList();
        mimiManifest = b.GetProperty("mimi_state_manifest").EnumerateArray().ToList();
        SampleRate = b.GetProperty("sample_rate").GetInt32();
        SamplesPerFrame = b.GetProperty("samples_per_frame").GetInt32();
        frameRate = b.GetProperty("frame_rate").GetDouble();
        latentDim = b.GetProperty("latent_dim").GetInt32();
        conditioningDim = b.GetProperty("conditioning_dim").GetInt32();
        Pack = b.GetProperty("bundle_name").GetString()!;
        this.temperature = temperature;
        random = seed is { } s ? new Random(s) : new Random();
        using (var stream = File.OpenRead(Path.Combine(directory, "tokenizer.model")))
            tokenizer = SentencePieceTokenizer.Create(stream, false, false);
        bos = ReadNpy(Path.Combine(directory, "bos_before_voice.npy"));
    }

    private static float[] ReadNpy(string path)
    {
        var b = File.ReadAllBytes(path);
        var headerLength = BitConverter.ToUInt16(b, 8);
        var start = 10 + headerLength;
        var f = new float[(b.Length - start) / 4];
        Buffer.BlockCopy(b, start, f, 0, f.Length * 4);
        return f;
    }

    private List<TensorState> NewState(List<JsonElement> manifest) => manifest.Select(TensorState.Create).ToList();
    /// The working copies a sentence speaks from, kept between sentences (under `one`).
    private List<TensorState>? flowWork, mimiWork;

    private static List<TensorState> Reuse(ref List<TensorState>? work, List<TensorState> from)
    {
        if (work is null || work.Count != from.Count) work = from.Select(x => x.Clone()).ToList();
        else for (var i = 0; i < from.Count; i++) work[i].Assign(from[i]);
        return work;
    }

    /// Runs `m` with `inputs` and `state`, and takes the state outputs (those after the first `lead`) back. A large state tensor is
    /// written by the model straight into its spare buffer, which then becomes the state (`TensorState.Spare`).
    private static IDisposableReadOnlyCollection<OrtValue> Run(OnnxModel m, Dictionary<string, OrtValue> inputs, List<TensorState> state, int lead)
    {
        var wrapped = state.Select(s => (s.Name, Value: s.Wrap())).ToList();
        foreach (var (name, value) in wrapped) inputs[name] = value;
        var spares = new List<OrtValue>();
        try
        {
            using var binding = m.Session.CreateIoBinding();
            foreach (var (name, value) in inputs) binding.BindInput(name, value);
            var names = m.Session.OutputNames;
            for (var i = 0; i < names.Count; i++)
            {
                if (i >= lead && state[i - lead] is { WrittenInPlace: true } s)
                {
                    s.Spare ??= new float[s.Data.Length];
                    var spare = OrtValue.CreateTensorValueFromMemory(s.Spare, s.Shape);
                    spares.Add(spare);
                    binding.BindOutput(names[i], spare);
                }
                else binding.BindOutputToDevice(names[i], OrtMemoryInfo.DefaultInstance);
            }
            var results = m.RunBound(binding);
            for (var i = 0; i < state.Count; i++)
            {
                var s = state[i];
                if (s.WrittenInPlace) (s.Data, s.Spare) = (s.Spare!, (float[])s.Data);
                else s.Take(results[lead + i]);
            }
            return results;
        }
        finally
        {
            foreach (var (_, v) in wrapped) v.Dispose();
            foreach (var v in spares) v.Dispose();
        }
    }

    /// What the voice encoder makes of `audio` (24 kHz mono, clean speech of up to about ten seconds): the embedding a cloned voice keeps
    /// on disk, per pack.
    public float[] Encode(float[] audio24k)
    {
        one.Wait();
        try
        {
            mimiEncoder ??= new OnnxModel(Path.Combine(directory, "mimi_encoder.onnx"));
            using var input = Ort.Floats(audio24k, 1, 1, audio24k.Length);
            using var encoded = mimiEncoder.Run(new Dictionary<string, OrtValue> { ["audio"] = input }, mimiEncoder.Session.OutputNames);
            return encoded[0].GetTensorDataAsSpan<float>().ToArray();
        }
        finally { one.Release(); }
    }

    /// A built-in voice from its `.safetensors` file: the transformer's state after it has heard that voice, as Kyutai saved it (the
    /// export's own Python reference loads it the same way, `prepare_voice_state`). The file's cache is a prompt long (125 positions);
    /// the model's state has room for 1000, so the cache is copied in at the start, and the step is the file's offset.
    public List<TensorState> VoiceFromFile(string path)
    {
        var file = SafeTensors.Read(path);
        var state = NewState(flowManifest);
        for (var i = 0; i < state.Count; i++)
        {
            var entry = flowManifest[i];
            var module = entry.GetProperty("module").GetString()!;
            var key = entry.GetProperty("key").GetString()!;
            if (file.TryGetValue($"{module}/{key}", out var tensor)) Load(state[i], tensor);
            else if (key == "step") state[i].Data = new[] { StepOf(file, module) };
        }
        return state;
    }

    /// The step a module is at when the file doesn't say: its offset, else the length of its `current_end`, else the start.
    private static long StepOf(Dictionary<string, SafeTensor> file, string module)
    {
        if (file.TryGetValue($"{module}/offset", out var offset) && !file.ContainsKey($"{module}/end_offset")) return offset.ToLongs()[0];
        if (file.TryGetValue($"{module}/current_end", out var end)) return end.Shape[0];
        return 0;
    }

    /// Puts a stored tensor into a state: the same shape as it is, the same count reshaped, else copied into the start of the state's own
    /// (padded) shape.
    private static void Load(TensorState target, SafeTensor source)
    {
        switch (target.Data)
        {
            case long[] l:
            {
                var values = source.ToLongs();
                if (values.Length == l.Length) values.CopyTo(l, 0);
                else Array.Copy(values, l, Math.Min(values.Length, l.Length));
                break;
            }
            case float[] f:
            {
                var values = source.ToFloats();
                if (values.Length == f.Length) values.CopyTo(f, 0);
                else CopyStart(values, source.Shape, f, target.Shape);
                break;
            }
            case bool[] b:
            {
                var values = source.ToFloats();
                for (var i = 0; i < Math.Min(values.Length, b.Length); i++) b[i] = values[i] != 0;
                break;
            }
        }
    }

    /// Copies the part of `source` that fits into the start of `target` (both row-major), leaving the rest as `target` was.
    private static void CopyStart(float[] source, long[] sourceShape, float[] target, long[] targetShape)
    {
        if (sourceShape.Length != targetShape.Length || sourceShape.Length == 0) return;
        var rank = sourceShape.Length;
        var overlap = Enumerable.Range(0, rank).Select(d => Math.Min(sourceShape[d], targetShape[d])).ToArray();
        if (overlap.Any(n => n == 0)) return;
        var run = (int)overlap[^1];
        var index = new long[rank - 1];
        while (true)
        {
            long from = 0, to = 0;
            for (var d = 0; d < rank - 1; d++)
            {
                from = from * sourceShape[d] + index[d];
                to = to * targetShape[d] + index[d];
            }
            from = from * sourceShape[^1];
            to = to * targetShape[^1];
            Array.Copy(source, from, target, to, run);
            var carry = rank - 2;
            while (carry >= 0 && ++index[carry] == overlap[carry]) index[carry--] = 0;
            if (carry < 0) break;
        }
    }

    /// The transformer's state after it has heard a voice's embedding.
    public List<TensorState> Voice(float[] embedding)
    {
        one.Wait();
        try
        {
            var embeddings = new float[bos.Length + embedding.Length];
            bos.CopyTo(embeddings, 0);
            embedding.CopyTo(embeddings.AsSpan(bos.Length));
            var state = NewState(flowManifest);
            using var seq = Ort.Floats([], 1, 0, latentDim);
            using var text = Ort.Floats(embeddings, 1, embeddings.Length / conditioningDim, conditioningDim);
            using var r = Run(main, new Dictionary<string, OrtValue> { ["sequence"] = seq, ["text_embeddings"] = text }, state, 2);
            return state;
        }
        finally { one.Release(); }
    }

    /// Speaks one sentence in the voice, yielding audio as it is decoded, `FramesPerPiece` frames at a time (160 ms of speech). Runs on the
    /// calling thread; stops when `token` is cancelled.
    public IEnumerable<float[]> Speak(string text, List<TensorState> voice, CancellationToken token = default)
    {
        one.Wait(token);
        try
        {
            text = Prepare(text);
            var ids = tokenizer.EncodeToIds(text, addBeginningOfSentence: false, addEndOfSentence: false).Select(i => (long)i).ToArray();
            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            var framesAfterEos = (words <= 4 ? 3 : 1) + 2;
            var state = Reuse(ref flowWork, voice);
            var mimi = Reuse(ref mimiWork, mimiFresh ??= NewState(mimiManifest));

            float[] embeddings;
            using (var tokens = Ort.Longs(ids, 1, ids.Length))
            using (var te = textConditioner.Run(new Dictionary<string, OrtValue> { ["token_ids"] = tokens }, textConditioner.Session.OutputNames))
                embeddings = te[0].GetTensorDataAsSpan<float>().ToArray();
            using (var seq = Ort.Floats([], 1, 0, latentDim))
            using (var emb = Ort.Floats(embeddings, 1, embeddings.Length / conditioningDim, conditioningDim))
            using (Run(main, new Dictionary<string, OrtValue> { ["sequence"] = seq, ["text_embeddings"] = emb }, state, 2)) { }

            var current = new float[latentDim];
            Array.Fill(current, float.NaN);
            var latents = new List<float[]>();
            var decoded = 0;
            var limit = (int)Math.Ceiling((ids.Length / 3.0 + 2.0) * frameRate);
            var eosStep = -1;
            var noText = Array.Empty<float>();

            for (var step = 0; step < limit; step++)
            {
                token.ThrowIfCancellationRequested();
                float[] conditioning;
                float eos;
                using (var seq = Ort.Floats(current, 1, 1, latentDim))
                using (var emb = Ort.Floats(noText, 1, 0, conditioningDim))
                using (var r = Run(main, new Dictionary<string, OrtValue> { ["sequence"] = seq, ["text_embeddings"] = emb }, state, 2))
                {
                    conditioning = r[0].GetTensorDataAsSpan<float>().ToArray();
                    eos = r[1].GetTensorDataAsSpan<float>()[0];
                }
                if (eos > -4.0f && eosStep < 0) eosStep = step;
                if (eosStep >= 0 && step >= eosStep + framesAfterEos) break;

                var x = new float[latentDim];
                var sd = (float)Math.Sqrt(temperature);
                for (var i = 0; i < latentDim; i++)
                    x[i] = sd * (float)(Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble()));
                using (var c = Ort.Floats(conditioning, 1, conditioningDim))
                using (var s = Ort.Floats([0f], 1, 1))
                using (var t = Ort.Floats([1f], 1, 1))
                using (var xi = Ort.Floats(x, 1, latentDim))
                using (var r = flow.Run(new Dictionary<string, OrtValue> { ["c"] = c, ["s"] = s, ["t"] = t, ["x"] = xi }, flow.Session.OutputNames))
                {
                    var direction = r[0].GetTensorDataAsSpan<float>();
                    for (var i = 0; i < latentDim; i++) x[i] += direction[i];
                }
                latents.Add(x);
                current = x;
                var pending = latents.Count - decoded;
                if (pending >= FramesPerPiece)
                {
                    yield return Decode(latents, ref decoded, pending, mimi);
                }
            }
            if (decoded < latents.Count) yield return Decode(latents, ref decoded, latents.Count - decoded, mimi);
        }
        finally { one.Release(); }
    }

    private float[] Decode(List<float[]> latents, ref int decoded, int count, List<TensorState> mimi)
    {
        var chunk = new float[count * latentDim];
        for (var i = 0; i < count; i++) latents[decoded + i].CopyTo(chunk, i * latentDim);
        using var lat = Ort.Floats(chunk, 1, count, latentDim);
        using var r = Run(mimiDecoder, new Dictionary<string, OrtValue> { ["latent"] = lat }, mimi, 1);
        decoded += count;
        return r[0].GetTensorDataAsSpan<float>().ToArray();
    }

    /// What the model expects of a sentence: one line, a capital first and a full stop at the end.
    public static string Prepare(string text)
    {
        text = text.Trim().Replace("\n", " ").Replace("  ", " ");
        if (text.Length == 0) return text;
        if (!char.IsUpper(text[0])) text = char.ToUpperInvariant(text[0]) + text[1..];
        if (char.IsLetterOrDigit(text[^1])) text += ".";
        return text;
    }

    public void Dispose()
    {
        mimiEncoder?.Dispose(); textConditioner.Dispose(); main.Dispose(); flow.Dispose(); mimiDecoder.Dispose(); bundle.Dispose();
    }
}
