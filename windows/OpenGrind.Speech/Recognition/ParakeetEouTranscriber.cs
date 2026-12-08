using System.Text.Json;
using Microsoft.ML.OnnxRuntime;

namespace OpenGrind.Speech;

/// Parakeet EOU 120M, the streaming recogniser (160 ms chunks): a cache-aware INT8 ONNX export of NVIDIA's model that gives the segment's
/// text so far and an end-of-utterance token. It is fed what the microphone delivers, in blocks of any size; the log-mel front end runs
/// frame by frame as the samples arrive, and each 160 ms of frames goes through the encoder once (12 ms on the bench).
public sealed class ParakeetEouTranscriber : IStreamingTranscriber, IDisposable
{
    private const int Window = 16, Layers = 17, Hidden = 640, Bands = 128;
    private readonly OnnxModel encoder, decoder, joint;
    private readonly Dictionary<int, string> vocabulary = [];
    private readonly int blank, eou, eob;
    private readonly EouLogMel mel = new();
    private readonly Lock gate = new();

    // The segment so far.
    private readonly List<float> pre = [];
    private float lastRaw;
    private int chunks;
    private readonly List<int> tokens = [];
    private bool endOfUtterance;
    private float[] preCache = new float[Bands * 9];
    private float[] channelCache = new float[Layers * 70 * 512];
    private float[] timeCache = new float[Layers * 512 * 8];
    private readonly long[] channelLength = [0];
    private float[] h = new float[Hidden], c = new float[Hidden], hidden = new float[Hidden];
    private readonly float[] chunk = new float[Bands * Window];
    private readonly float[] frames = new float[Bands * Window];

    public ParakeetEouTranscriber(string directory)
    {
        encoder = new OnnxModel(Path.Combine(directory, "parakeet-eou-encoder.onnx"));
        decoder = new OnnxModel(Path.Combine(directory, "parakeet-eou-decoder.onnx"));
        joint = new OnnxModel(Path.Combine(directory, "parakeet-eou-joint.onnx"));
        using var config = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "config.json")));
        blank = config.RootElement.GetProperty("blankTokenId").GetInt32();
        eou = config.RootElement.GetProperty("eouTokenId").GetInt32();
        eob = config.RootElement.GetProperty("eobTokenId").GetInt32();
        using var words = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "vocab.json")));
        foreach (var entry in words.RootElement.EnumerateObject()) vocabulary[int.Parse(entry.Name)] = entry.Value.GetString()!;
        ResetState();
    }

    public Task<StreamingTranscript> Append(float[] samples)
    {
        lock (gate)
        {
            if (samples.Length > 0) Feed(samples);
            return Task.FromResult(new StreamingTranscript(Text(), endOfUtterance));
        }
    }

    public Task Reset()
    {
        lock (gate) ResetState();
        return Task.CompletedTask;
    }

    private void ResetState()
    {
        pre.Clear();
        lastRaw = 0;
        chunks = 0;
        tokens.Clear();
        endOfUtterance = false;
        Array.Clear(preCache);
        Array.Clear(channelCache);
        Array.Clear(timeCache);
        channelLength[0] = 0;
        Array.Clear(h);
        Array.Clear(c);
        DecoderStep(blank);
    }

    private void Feed(float[] samples)
    {
        EouLogMel.PreEmphasize(samples, lastRaw, pre.Count == 0, pre);
        lastRaw = samples[^1];
        // A chunk's last frame reads up to 255 samples past its centre: wait until they have arrived.
        while (pre.Count > (chunks * Window + Window - 1) * EouLogMel.Hop + EouLogMel.Fft / 2 - 1)
        {
            for (var j = 0; j < Window; j++) mel.Frame(pre, 0, pre.Count, chunks * Window + j, frames, Window, j);
            Array.Copy(frames, chunk, chunk.Length);
            Encode();
            chunks++;
        }
    }

    private void Encode()
    {
        using var signal = Ort.Floats(chunk, 1, Bands, Window);
        using var length = Ort.Longs([Window], 1);
        using var preCacheValue = Ort.Floats(preCache, 1, Bands, 9);
        using var channelValue = Ort.Floats(channelCache, Layers, 1, 70, 512);
        using var timeValue = Ort.Floats(timeCache, Layers, 1, 512, 8);
        using var channelLengthValue = Ort.Longs(channelLength, 1);
        using var o = encoder.Run(new Dictionary<string, OrtValue>
        {
            ["audio_signal"] = signal, ["audio_length"] = length, ["pre_cache"] = preCacheValue,
            ["cache_last_channel"] = channelValue, ["cache_last_time"] = timeValue, ["cache_last_channel_len"] = channelLengthValue,
        }, ["encoded_output", "new_pre_cache", "new_cache_last_channel", "new_cache_last_time", "new_cache_last_channel_len"]);
        o[1].GetTensorDataAsSpan<float>().CopyTo(preCache);
        o[2].GetTensorDataAsSpan<float>().CopyTo(channelCache);
        o[3].GetTensorDataAsSpan<float>().CopyTo(timeCache);
        channelLength[0] = o[4].GetTensorDataAsSpan<int>()[0];
        var encoded = o[0].GetTensorDataAsSpan<float>();
        var count = encoded.Length / 512;
        for (var f = 0; f < count; f++)
        {
            var frame = encoded.Slice(f * 512, 512).ToArray();
            for (var symbol = 0; symbol < 8; symbol++)
            {
                using var ef = Ort.Floats(frame, 1, 1, 512);
                using var dh = Ort.Floats(hidden, 1, 1, Hidden);
                using var jr = joint.Run(
                    new Dictionary<string, OrtValue> { ["encoder_output"] = ef, ["decoder_output"] = dh }, ["logits"]);
                var logits = jr[0].GetTensorDataAsSpan<float>();
                var token = 0;
                for (var i = 1; i < logits.Length; i++) if (logits[i] > logits[token]) token = i;
                if (token == eou) endOfUtterance = true;
                if (token == blank || token == eou) break;
                DecoderStep(token);
                if (token != eob) tokens.Add(token);
            }
        }
    }

    private void DecoderStep(int token)
    {
        using var tok = Ort.Longs([token], 1, 1);
        using var hh = Ort.Floats(h, 1, 1, Hidden);
        using var cc = Ort.Floats(c, 1, 1, Hidden);
        using var r = decoder.Run(
            new Dictionary<string, OrtValue> { ["token"] = tok, ["h"] = hh, ["c"] = cc }, ["decoder_output", "h_out", "c_out"]);
        r[0].GetTensorDataAsSpan<float>().CopyTo(hidden);
        r[1].GetTensorDataAsSpan<float>().CopyTo(h);
        r[2].GetTensorDataAsSpan<float>().CopyTo(c);
    }

    private string Text() => string.Concat(tokens.Select(i => vocabulary[i])).Replace('▁', ' ').Trim();

    public void Dispose()
    {
        encoder.Dispose();
        decoder.Dispose();
        joint.Dispose();
    }
}
