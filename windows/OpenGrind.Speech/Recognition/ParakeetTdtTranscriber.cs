using Microsoft.ML.OnnxRuntime;

namespace OpenGrind.Speech;

/// Parakeet TDT 0.6B v2, the batch recogniser that re-decodes a turn at each pause: a NeMo mel front end, the INT8 FastConformer encoder
/// and a decoder-and-joint step, with the greedy token-and-duration search of NeMo's TDT (126 ms for a 5 s turn, word
/// error 1.8% on the bench). Its confidence is the mean probability of the tokens it emitted, as the Mac's is (FluidAudio's).
public sealed class ParakeetTdtTranscriber : ITurnTranscriber, IDisposable
{
    private const int Blank = 1024, Vocabulary = 1025, Layers = 2, Hidden = 640;
    /// The decoder rejects less than 0.3 s; a one-word "yes" can be that short once trimmed, so it is padded with silence.
    public const int MinimumSamples = 4800;

    private readonly OnnxModel front, encoder, step;
    private readonly string[] words;
    private readonly Lock gate = new();

    public ParakeetTdtTranscriber(string directory)
    {
        // The front end and the encoder run once per decode on the whole turn, so their arenas swell with its length; they give it back after each run.
        front = new OnnxModel(Path.Combine(directory, "nemo128.onnx"), threads: 2, shrinkArena: true);
        encoder = new OnnxModel(Path.Combine(directory, "encoder-model.int8.onnx"), shrinkArena: true);
        step = new OnnxModel(Path.Combine(directory, "decoder_joint-model.int8.onnx"), threads: 1);
        words = new string[Vocabulary];
        foreach (var line in File.ReadLines(Path.Combine(directory, "vocab.txt")))
        {
            var cut = line.LastIndexOf(' ');
            var id = int.Parse(line[(cut + 1)..]);
            if (id < Vocabulary) words[id] = line[..cut];
        }
    }

    public async Task<string> Transcribe(float[] samples) => (await Recognize(samples).ConfigureAwait(false)).Text;

    public Task<RecognizedTurn> Recognize(float[] samples) => Recognize(samples, CancellationToken.None);

    /// Stops once `cancel` fires: a decode still waiting for the one before it never starts, and one under way ends at ONNX Runtime's next
    /// kernel (`RunOptions.Terminate`).
    public Task<RecognizedTurn> Recognize(float[] samples, CancellationToken cancel)
    {
        lock (gate)
        {
            cancel.ThrowIfCancellationRequested();
            var stop = cancel.Register(() =>
            {
                front.Terminate();
                encoder.Terminate();
                step.Terminate();
            });
            try
            {
                return Task.FromResult(Decode(samples));
            }
            catch (Exception error) when (cancel.IsCancellationRequested && error is not OperationCanceledException)
            {
                throw new OperationCanceledException("The re-decode was stopped.", error, cancel);
            }
            finally
            {
                // Once the registration is gone no stop can land, so the next decode starts with the models running.
                stop.Dispose();
                front.Resume();
                encoder.Resume();
                step.Resume();
            }
        }
    }

    private RecognizedTurn Decode(float[] samples)
    {
        var audio = samples;
        if (audio.Length < MinimumSamples)
        {
            audio = new float[MinimumSamples];
            Array.Copy(samples, audio, samples.Length);
        }
        using var wav = Ort.Floats(audio, 1, audio.Length);
        using var len = Ort.Longs([audio.Length], 1);
        using var features = front.Run(
            new Dictionary<string, OrtValue> { ["waveforms"] = wav, ["waveforms_lens"] = len }, ["features", "features_lens"]);
        using var encoded = encoder.Run(
            new Dictionary<string, OrtValue> { ["audio_signal"] = features[0], ["length"] = features[1] }, ["outputs", "encoded_lengths"]);

        var shape = encoded[0].GetTensorTypeAndShape().Shape;   // [1, 1024, T]
        var frames = (int)encoded[1].GetTensorDataAsSpan<long>()[0];
        var channels = (int)shape[1];
        var t = (int)shape[2];
        var e = encoded[0].GetTensorDataAsSpan<float>();
        var column = new float[channels];
        var h = new float[Layers * Hidden];
        var c = new float[Layers * Hidden];
        var tokens = new List<int>();
        double probabilitySum = 0;
        var previous = Blank;
        int frame = 0, emitted = 0;
        while (frame < frames)
        {
            for (var i = 0; i < channels; i++) column[i] = e[i * t + frame];
            using var x = Ort.Floats(column, 1, channels, 1);
            using var target = Ort.Ints([previous], 1, 1);
            using var targetLength = Ort.Ints([1], 1);
            using var s1 = Ort.Floats(h, Layers, 1, Hidden);
            using var s2 = Ort.Floats(c, Layers, 1, Hidden);
            using var r = step.Run(new Dictionary<string, OrtValue>
                { ["encoder_outputs"] = x, ["targets"] = target, ["target_length"] = targetLength, ["input_states_1"] = s1, ["input_states_2"] = s2 },
                ["outputs", "output_states_1", "output_states_2"]);
            var logits = r[0].GetTensorDataAsSpan<float>();
            int token = 0, duration = 0;
            for (var i = 1; i < Vocabulary; i++) if (logits[i] > logits[token]) token = i;
            for (var i = 1; i < logits.Length - Vocabulary; i++) if (logits[Vocabulary + i] > logits[Vocabulary + duration]) duration = i;
            if (token != Blank)
            {
                tokens.Add(token);
                probabilitySum += Softmax(logits[..Vocabulary], token);
                previous = token;
                r[1].GetTensorDataAsSpan<float>().CopyTo(h);
                r[2].GetTensorDataAsSpan<float>().CopyTo(c);
                emitted++;
            }
            if (duration > 0) { frame += duration; emitted = 0; }
            else if (token == Blank || emitted >= 10) { frame++; emitted = 0; }
        }
        var text = string.Concat(tokens.Select(i => words[i])).Replace('▁', ' ').Trim();
        return new RecognizedTurn(text, text.Length == 0 || tokens.Count == 0 ? null : (float)(probabilitySum / tokens.Count));
    }

    /// The probability of `index` among `logits`.
    public static double Softmax(ReadOnlySpan<float> logits, int index)
    {
        var max = float.NegativeInfinity;
        foreach (var l in logits) max = Math.Max(max, l);
        double sum = 0;
        foreach (var l in logits) sum += Math.Exp(l - max);
        return Math.Exp(logits[index] - max) / sum;
    }

    public void Dispose()
    {
        front.Dispose();
        encoder.Dispose();
        step.Dispose();
    }
}
