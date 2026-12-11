using System.Diagnostics;
using System.Text.Json;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.Tokenizers;

namespace VoiceBench;

/// One recurrent tensor of a model (a transformer's key-value cache, a convolution's last frames): a typed array and a shape.
public sealed class TensorState
{
    public required string Name;
    public required string Dtype;
    public required long[] Shape;
    public required Array Data;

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

    static void Fit<T>(ref T[] a, long[] shape)
    {
        var n = (int)shape.Aggregate(1L, (x, y) => x * y);
        if (a.Length != n) a = new T[n];
    }
}

/// Pocket TTS (Kyutai's 100M text-to-speech) as the published ONNX export: a text conditioner, a transformer that
/// produces one conditioning vector per audio frame, a flow network that turns it into a latent, and the Mimi decoder
/// that turns latents into 24 kHz audio. The loop follows the export's own Python reference.
public sealed class PocketTts : IDisposable
{
    readonly Model mimiEncoder, textConditioner, main, flow, mimiDecoder;
    readonly SentencePieceTokenizer tokenizer;
    readonly List<JsonElement> flowManifest, mimiManifest;
    readonly JsonDocument bundle;
    readonly float[] bos;
    readonly int latentDim, conditioningDim;
    readonly float temperature;
    readonly int framesPerPiece;
    readonly Random random = new(7);
    public readonly int SampleRate, SamplesPerFrame;
    readonly double frameRate;
    public double LoadMs { get; }
    public string Describe => $"main: {main.Path.Split(Path.DirectorySeparatorChar)[^1]}, flow: {flow.Path.Split(Path.DirectorySeparatorChar)[^1]}, decoder: {mimiDecoder.Path.Split(Path.DirectorySeparatorChar)[^1]}";

    public PocketTts(string dir, Options o)
    {
        var d = Path.Combine(dir, "pocket");
        var sw = Stopwatch.StartNew();
        var suffix = o.Precision == "fp32" ? "" : "_int8";
        mimiEncoder = new Model(Path.Combine(d, "mimi_encoder.onnx"), o, allowDml: false);
        textConditioner = new Model(Path.Combine(d, "text_conditioner.onnx"), o, allowDml: false);
        main = new Model(Path.Combine(d, $"flow_lm_main{suffix}.onnx"), o, allowDml: false);
        flow = new Model(Path.Combine(d, $"flow_lm_flow{suffix}.onnx"), o, allowDml: false);
        mimiDecoder = new Model(Path.Combine(d, $"mimi_decoder{suffix}.onnx"), o, allowDml: false);
        bundle = JsonDocument.Parse(File.ReadAllText(Path.Combine(d, "bundle.json")));
        var b = bundle.RootElement;
        flowManifest = b.GetProperty("flow_lm_state_manifest").EnumerateArray().ToList();
        mimiManifest = b.GetProperty("mimi_state_manifest").EnumerateArray().ToList();
        SampleRate = b.GetProperty("sample_rate").GetInt32();
        SamplesPerFrame = b.GetProperty("samples_per_frame").GetInt32();
        frameRate = b.GetProperty("frame_rate").GetDouble();
        latentDim = b.GetProperty("latent_dim").GetInt32();
        conditioningDim = b.GetProperty("conditioning_dim").GetInt32();
        temperature = float.Parse(o.Get("temperature", "0.3"), System.Globalization.CultureInfo.InvariantCulture);
        // Frames decoded together after the first piece: the app hands on two at a time (`--piece 4` was its old size).
        framesPerPiece = o.Int("piece", 2);
        using (var stream = File.OpenRead(Path.Combine(d, "tokenizer.model")))
            tokenizer = SentencePieceTokenizer.Create(stream, false, false);
        bos = ReadNpy(Path.Combine(d, "bos_before_voice.npy"));
        LoadMs = sw.Elapsed.TotalMilliseconds;
    }

    static float[] ReadNpy(string path)
    {
        var b = File.ReadAllBytes(path);
        var headerLength = BitConverter.ToUInt16(b, 8);
        var start = 10 + headerLength;
        var f = new float[(b.Length - start) / 4];
        Buffer.BlockCopy(b, start, f, 0, f.Length * 4);
        return f;
    }

    List<TensorState> NewState(List<JsonElement> manifest) => manifest.Select(TensorState.Create).ToList();
    static List<TensorState> Clone(List<TensorState> s) => s.Select(x => x.Clone()).ToList();

    /// Runs `session` with `fixedInputs` and `state`, and takes the state outputs (those after the first `lead`) back.
    IDisposableReadOnlyCollection<OrtValue> Run(Model m, Dictionary<string, OrtValue> inputs, List<TensorState> state, int lead)
    {
        var wrapped = state.Select(s => (s.Name, Value: s.Wrap())).ToList();
        foreach (var (name, value) in wrapped) inputs[name] = value;
        try
        {
            var results = m.Session.Run(new RunOptions(), inputs, m.Session.OutputNames);
            for (var i = 0; i < state.Count; i++) state[i].Take(results[lead + i]);
            return results;
        }
        finally { foreach (var (_, v) in wrapped) v.Dispose(); }
    }

    /// The model's state after it has heard a voice: encodes the reference audio (24 kHz mono) and primes the transformer with it.
    public List<TensorState> Voice(float[] audio24k)
    {
        using var input = Ort.Floats(audio24k, 1, 1, audio24k.Length);
        using var encoded = mimiEncoder.Session.Run(new RunOptions(), new Dictionary<string, OrtValue> { ["audio"] = input }, mimiEncoder.Session.OutputNames);
        var latents = encoded[0].GetTensorDataAsSpan<float>();
        var embeddings = new float[bos.Length + latents.Length];
        bos.CopyTo(embeddings, 0);
        latents.CopyTo(embeddings.AsSpan(bos.Length));
        var state = NewState(flowManifest);
        using var seq = Ort.Floats([], 1, 0, latentDim);
        using var text = Ort.Floats(embeddings, 1, embeddings.Length / conditioningDim, conditioningDim);
        using var r = Run(main, new Dictionary<string, OrtValue> { ["sequence"] = seq, ["text_embeddings"] = text }, state, 2);
        return state;
    }

    public sealed record Speech(float[] Audio, double FirstAudioMs, double TotalMs, int Frames, List<double> FrameMs);

    /// Speaks one sentence in the voice. `FirstAudioMs` is the time until the first audio is decoded (two frames, 160 ms of speech).
    public Speech Speak(string text, List<TensorState> voice)
    {
        var sw = Stopwatch.StartNew();
        text = Prepare(text);
        var ids = tokenizer.EncodeToIds(text, addBeginningOfSentence: false, addEndOfSentence: false).Select(i => (long)i).ToArray();
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        var framesAfterEos = (words <= 4 ? 3 : 1) + 2;
        var state = Clone(voice);
        var mimi = NewState(mimiManifest);

        float[] embeddings;
        using (var tokens = Ort.Longs(ids, 1, ids.Length))
        using (var te = textConditioner.Session.Run(new RunOptions(), new Dictionary<string, OrtValue> { ["token_ids"] = tokens }, textConditioner.Session.OutputNames))
            embeddings = te[0].GetTensorDataAsSpan<float>().ToArray();
        using (var seq = Ort.Floats([], 1, 0, latentDim))
        using (var emb = Ort.Floats(embeddings, 1, embeddings.Length / conditioningDim, conditioningDim))
        using (Run(main, new Dictionary<string, OrtValue> { ["sequence"] = seq, ["text_embeddings"] = emb }, state, 2)) { }

        var current = new float[latentDim];
        Array.Fill(current, float.NaN);
        var latents = new List<float[]>();
        var audio = new List<float>();
        var frameMs = new List<double>();
        double firstAudio = -1;
        var decoded = 0;
        var limit = (int)Math.Ceiling((ids.Length / 3.0 + 2.0) * frameRate);
        int eosStep = -1;
        var noText = Array.Empty<float>();
        var dt = 1f;

        void Decode(int count)
        {
            var chunk = new float[count * latentDim];
            for (var i = 0; i < count; i++) latents[decoded + i].CopyTo(chunk, i * latentDim);
            using var lat = Ort.Floats(chunk, 1, count, latentDim);
            using var r = Run(mimiDecoder, new Dictionary<string, OrtValue> { ["latent"] = lat }, mimi, 1);
            audio.AddRange(r[0].GetTensorDataAsSpan<float>().ToArray());
            decoded += count;
            if (firstAudio < 0) firstAudio = sw.Elapsed.TotalMilliseconds;
        }

        for (var step = 0; step < limit; step++)
        {
            var t0 = Stopwatch.GetTimestamp();
            float[] conditioning; float eos;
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
            using (var r = flow.Session.Run(new RunOptions(), new Dictionary<string, OrtValue> { ["c"] = c, ["s"] = s, ["t"] = t, ["x"] = xi }, flow.Session.OutputNames))
            {
                var dir = r[0].GetTensorDataAsSpan<float>();
                for (var i = 0; i < latentDim; i++) x[i] += dir[i] * dt;
            }
            latents.Add(x);
            current = x;
            frameMs.Add(Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
            var pending = latents.Count - decoded;
            if (firstAudio < 0 ? pending >= 2 : pending >= framesPerPiece) Decode(pending);
        }
        if (decoded < latents.Count) Decode(latents.Count - decoded);
        return new Speech(audio.ToArray(), firstAudio, sw.Elapsed.TotalMilliseconds, latents.Count, frameMs);
    }

    static string Prepare(string text)
    {
        text = text.Trim().Replace("\n", " ").Replace("  ", " ");
        if (!char.IsUpper(text[0])) text = char.ToUpperInvariant(text[0]) + text[1..];
        if (char.IsLetterOrDigit(text[^1])) text += ".";
        return text;
    }

    public void Dispose() { mimiEncoder.Dispose(); textConditioner.Dispose(); main.Dispose(); flow.Dispose(); mimiDecoder.Dispose(); bundle.Dispose(); }
}
