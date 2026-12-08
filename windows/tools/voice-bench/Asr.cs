using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.ML.OnnxRuntime;

namespace VoiceBench;

/// Parakeet TDT 0.6B v2, the Mac's batch recogniser, as the published ONNX export: a NeMo mel front end, the FastConformer
/// encoder and a decoder-and-joint step. The decode is the greedy token-and-duration search of NeMo's TDT.
public sealed class ParakeetTdt : IDisposable
{
    const int Blank = 1024, Vocab = 1025, Layers = 2, Hidden = 640;
    readonly Model pre, enc, dj;
    readonly string[] vocab;
    public double LoadMs { get; }
    public string Describe => $"pre: {Ort.Describe(pre.Session)}\n{"",34} enc: {Ort.Describe(enc.Session)}\n{"",34} dj:  {Ort.Describe(dj.Session)}";
    public double PreMs, EncMs, DecodeMs;

    /// `precision` is `int8` (the 652 MB encoder) or `fp32` (2.4 GB). The front end always runs on the CPU.
    public ParakeetTdt(string dir, Options o)
    {
        var d = Path.Combine(dir, "tdt");
        var sw = Stopwatch.StartNew();
        var suffix = o.Precision == "fp32" ? "" : ".int8";
        pre = new Model(Path.Combine(d, "nemo128.onnx"), new Options(["--threads", "2"]), allowDml: false);
        enc = new Model(Path.Combine(d, $"encoder-model{suffix}.onnx"), o);
        dj = new Model(Path.Combine(d, $"decoder_joint-model{suffix}.onnx"), new Options(["--threads", "1"]), allowDml: false);
        vocab = new string[Vocab];
        foreach (var line in File.ReadLines(Path.Combine(d, "vocab.txt")))
        {
            var cut = line.LastIndexOf(' ');
            var id = int.Parse(line[(cut + 1)..]);
            if (id < Vocab) vocab[id] = line[..cut];
        }
        LoadMs = sw.Elapsed.TotalMilliseconds;
    }

    public string Transcribe(float[] audio)
    {
        var sw = Stopwatch.StartNew();
        using var wav = Ort.Floats(audio, 1, audio.Length);
        using var len = Ort.Longs([audio.Length], 1);
        using var features = pre.Session.Run(new RunOptions(), new Dictionary<string, OrtValue> { ["waveforms"] = wav, ["waveforms_lens"] = len }, ["features", "features_lens"]);
        PreMs = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        using var encOut = enc.Session.Run(new RunOptions(),
            new Dictionary<string, OrtValue> { ["audio_signal"] = features[0], ["length"] = features[1] }, ["outputs", "encoded_lengths"]);
        EncMs = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        var shape = encOut[0].GetTensorTypeAndShape().Shape;   // [1, 1024, T]
        var frames = (int)encOut[1].GetTensorDataAsSpan<long>()[0];
        var channels = (int)shape[1];
        var t = (int)shape[2];
        var e = encOut[0].GetTensorDataAsSpan<float>();
        var column = new float[channels];
        var h = new float[Layers * Hidden]; var c = new float[Layers * Hidden];
        var tokens = new List<int>();
        var prev = Blank;
        int frame = 0, emitted = 0;
        while (frame < frames)
        {
            for (var i = 0; i < channels; i++) column[i] = e[i * t + frame];
            using var x = Ort.Floats(column, 1, channels, 1);
            using var tgt = Ort.Ints([prev], 1, 1);
            using var tl = Ort.Ints([1], 1);
            using var s1 = Ort.Floats(h, Layers, 1, Hidden);
            using var s2 = Ort.Floats(c, Layers, 1, Hidden);
            using var r = dj.Session.Run(new RunOptions(), new Dictionary<string, OrtValue>
                { ["encoder_outputs"] = x, ["targets"] = tgt, ["target_length"] = tl, ["input_states_1"] = s1, ["input_states_2"] = s2 },
                ["outputs", "output_states_1", "output_states_2"]);
            var logits = r[0].GetTensorDataAsSpan<float>();
            int token = 0, step = 0;
            for (var i = 1; i < Vocab; i++) if (logits[i] > logits[token]) token = i;
            for (var i = 1; i < logits.Length - Vocab; i++) if (logits[Vocab + i] > logits[Vocab + step]) step = i;
            if (token != Blank)
            {
                tokens.Add(token);
                prev = token;
                r[1].GetTensorDataAsSpan<float>().CopyTo(h);
                r[2].GetTensorDataAsSpan<float>().CopyTo(c);
                emitted++;
            }
            if (step > 0) { frame += step; emitted = 0; }
            else if (token == Blank || emitted >= 10) { frame++; emitted = 0; }
        }
        DecodeMs = sw.Elapsed.TotalMilliseconds;
        return Text(tokens);
    }

    string Text(List<int> tokens) =>
        string.Concat(tokens.Select(i => vocab[i])).Replace('▁', ' ').Trim();

    public void Dispose() { pre.Dispose(); enc.Dispose(); dj.Dispose(); }
}

/// Parakeet EOU 120M, the Mac's streaming recogniser (160 ms chunks), as an INT8 cache-aware ONNX export.
/// It gives partial text every 160 ms and an end-of-utterance token.
public sealed class ParakeetEou : IDisposable
{
    const int Window = 16, Layers = 17, Hidden = 640;
    readonly Model enc, dec, joint;
    readonly Dictionary<int, string> vocab = new();
    readonly int blank, eou, eob;
    readonly EouLogMel mel = new();
    public double LoadMs { get; }
    public string Describe => $"enc: {Ort.Describe(enc.Session)}\n{"",34} dec: {Ort.Describe(dec.Session)}\n{"",34} joint: {Ort.Describe(joint.Session)}";

    public ParakeetEou(string dir, Options o)
    {
        var d = Path.Combine(dir, "eou");
        var sw = Stopwatch.StartNew();
        enc = new Model(Path.Combine(d, "parakeet-eou-encoder.onnx"), o);
        dec = new Model(Path.Combine(d, "parakeet-eou-decoder.onnx"), o, allowDml: false);
        joint = new Model(Path.Combine(d, "parakeet-eou-joint.onnx"), o, allowDml: false);
        using var cfg = JsonDocument.Parse(File.ReadAllText(Path.Combine(d, "config.json")));
        blank = cfg.RootElement.GetProperty("blankTokenId").GetInt32();
        eou = cfg.RootElement.GetProperty("eouTokenId").GetInt32();
        eob = cfg.RootElement.GetProperty("eobTokenId").GetInt32();
        using var v = JsonDocument.Parse(File.ReadAllText(Path.Combine(d, "vocab.json")));
        foreach (var p in v.RootElement.EnumerateObject()) vocab[int.Parse(p.Name)] = p.Value.GetString()!;
        LoadMs = sw.Elapsed.TotalMilliseconds;
    }

    public sealed record Result(string Text, List<double> ChunkMs, double FeatureMs, int EouChunk, int Chunks, List<string> Partials);

    /// Streams `audio` through the model 160 ms at a time. `ChunkMs` is the compute for each chunk (encoder plus decode);
    /// `FeatureMs` is the front end over the whole clip, which a live pipeline spreads over its chunks.
    public Result Stream(float[] audio)
    {
        var sw = Stopwatch.StartNew();
        var padded = new float[audio.Length + 16000];
        Array.Copy(audio, padded, audio.Length);
        var features = mel.Features(padded);
        var total = padded.Length / EouLogMel.Hop + 1;
        var featureMs = sw.Elapsed.TotalMilliseconds;

        var preCache = new float[128 * 9];
        var chan = new float[Layers * 70 * 512]; var chanShape = new long[] { Layers, 1, 70, 512 };
        var time = new float[Layers * 512 * 8]; var timeShape = new long[] { Layers, 1, 512, 8 };
        var chanLen = new long[] { 0 };
        var h = new float[Hidden]; var c = new float[Hidden];
        var hidden = new float[Hidden];
        var tokens = new List<int>();
        var chunkMs = new List<double>();
        var partials = new List<string>();
        var eouChunk = -1;
        var chunk = new float[128 * Window];
        var chunkIndex = 0;

        void Step(int token)
        {
            using var tok = Ort.Longs([token], 1, 1);
            using var hh = Ort.Floats(h, 1, 1, Hidden);
            using var cc = Ort.Floats(c, 1, 1, Hidden);
            using var r = dec.Session.Run(new RunOptions(), new Dictionary<string, OrtValue> { ["token"] = tok, ["h"] = hh, ["c"] = cc }, ["decoder_output", "h_out", "c_out"]);
            r[0].GetTensorDataAsSpan<float>().CopyTo(hidden);
            r[1].GetTensorDataAsSpan<float>().CopyTo(h);
            r[2].GetTensorDataAsSpan<float>().CopyTo(c);
        }
        Step(blank);

        for (var offset = 0; offset + Window <= total; offset += Window, chunkIndex++)
        {
            var t0 = Stopwatch.GetTimestamp();
            for (var m = 0; m < 128; m++) Array.Copy(features, m * total + offset, chunk, m * Window, Window);
            using var sig = Ort.Floats(chunk, 1, 128, Window);
            using var len = Ort.Longs([Window], 1);
            using var pc = Ort.Floats(preCache, 1, 128, 9);
            using var cl = Ort.Floats(chan, chanShape);
            using var ct = Ort.Floats(time, timeShape);
            using var cn = Ort.Longs(chanLen, 1);
            using var o = enc.Session.Run(new RunOptions(), new Dictionary<string, OrtValue>
            {
                ["audio_signal"] = sig, ["audio_length"] = len, ["pre_cache"] = pc,
                ["cache_last_channel"] = cl, ["cache_last_time"] = ct, ["cache_last_channel_len"] = cn,
            }, ["encoded_output", "new_pre_cache", "new_cache_last_channel", "new_cache_last_time", "new_cache_last_channel_len"]);
            o[1].GetTensorDataAsSpan<float>().CopyTo(preCache);
            o[2].GetTensorDataAsSpan<float>().CopyTo(chan);
            o[3].GetTensorDataAsSpan<float>().CopyTo(time);
            chanLen[0] = o[4].GetTensorDataAsSpan<int>()[0];
            var encoded = o[0].GetTensorDataAsSpan<float>();
            var frames = encoded.Length / 512;
            var before = tokens.Count;
            for (var f = 0; f < frames; f++)
            {
                var frame = encoded.Slice(f * 512, 512).ToArray();
                for (var symbol = 0; symbol < 8; symbol++)
                {
                    using var ef = Ort.Floats(frame, 1, 1, 512);
                    using var dh = Ort.Floats(hidden, 1, 1, Hidden);
                    using var jr = joint.Session.Run(new RunOptions(), new Dictionary<string, OrtValue> { ["encoder_output"] = ef, ["decoder_output"] = dh }, ["logits"]);
                    var logits = jr[0].GetTensorDataAsSpan<float>();
                    var token = 0;
                    for (var i = 1; i < logits.Length; i++) if (logits[i] > logits[token]) token = i;
                    if (token == eou && eouChunk < 0) eouChunk = chunkIndex;
                    if (token == blank || token == eou) break;
                    Step(token);
                    if (token != eob) tokens.Add(token);
                }
            }
            chunkMs.Add(Stopwatch.GetElapsedTime(t0).TotalMilliseconds);
            if (tokens.Count != before) partials.Add(Text(tokens));
        }
        return new Result(Text(tokens), chunkMs, featureMs, eouChunk, chunkIndex, partials);
    }

    string Text(List<int> tokens) =>
        string.Concat(tokens.Select(i => vocab[i])).Replace('▁', ' ').Trim();

    public void Dispose() { enc.Dispose(); dec.Dispose(); joint.Dispose(); }
}
