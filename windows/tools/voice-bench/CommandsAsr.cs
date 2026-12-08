using System.Diagnostics;

namespace VoiceBench;

public static partial class Commands
{
    /// Parakeet TDT: word error rate on the clips, and the re-decode's latency for turns of 5 to 65 seconds.
    public static void Tdt(Options o, double baseline)
    {
        Out.Head($"Parakeet TDT 0.6B v2 (ONNX, {o.Precision} encoder)");
        using var asr = new ParakeetTdt(o.Models, o);
        Out.Row("signature", asr.Describe);
        Out.Row("load", $"{Out.F(asr.LoadMs, 0)} ms");
        Console.WriteLine(Mem.Line("after load", baseline));
        var clips = Clips.Load(o.Clips);
        var audio = clips.ToDictionary(c => c.File, c => Wav.Read(c.File, 16000));
        asr.Transcribe(audio[clips[0].File]);   // warm-up: the first run pays for kernel setup
        Out.Row("after first run", Mem.Line("", baseline).Replace("memory : ", ""));

        int errors = 0, words = 0;
        var perVoice = new Dictionary<string, (int E, int N)>();
        var totals = new List<double>(); var rtf = new List<double>();
        var pre = new List<double>(); var encs = new List<double>(); var dec = new List<double>();
        foreach (var clip in clips)
        {
            var x = audio[clip.File];
            var sw = Stopwatch.StartNew();
            var text = asr.Transcribe(x);
            var ms = sw.Elapsed.TotalMilliseconds;
            totals.Add(ms); rtf.Add(ms / (x.Length / 16.0));
            pre.Add(asr.PreMs); encs.Add(asr.EncMs); dec.Add(asr.DecodeMs);
            var (e, n) = Wer.Score(clip.Text, text);
            errors += e; words += n;
            perVoice[clip.Voice] = perVoice.GetValueOrDefault(clip.Voice) is var v ? (v.E + e, v.N + n) : (e, n);
            if (e > 0) Out.Row($"  {clip.Voice} {clip.Id}", $"{e} error(s): \"{text}\"");
        }
        Out.Row("word error rate", $"{Out.F(100.0 * errors / words, 1)} % ({errors} of {words} words, {clips.Count} clips)");
        foreach (var (voice, (e, n)) in perVoice) Out.Row($"  {voice}", $"{Out.F(100.0 * e / n, 1)} %");
        Out.Row("per clip (median {0:F1} s of audio)".Replace("{0:F1}", Out.F(Stats.Percentile(clips.Select(c => audio[c.File].Length / 16000.0).ToList(), 50), 1)), Stats.Summary(totals));
        Out.Row("  front end / encoder / decode", $"{Out.F(Stats.Percentile(pre, 50))} / {Out.F(Stats.Percentile(encs, 50))} / {Out.F(Stats.Percentile(dec, 50))} ms (medians)");
        Out.Row("  compute per second of audio", $"median {Out.F(Stats.Percentile(rtf, 50) * 1000, 0)} ms; {Out.F(1 / Stats.Percentile(rtf, 50), 1)}x faster than real time");

        // Whole turns: consecutive clips of one voice, joined (the Mac re-decodes the whole turn at each pause).
        var joined = clips.Where(c => c.Voice == clips[0].Voice).Select(c => audio[c.File]).ToList();
        foreach (var target in new[] { 5.0, 16.0, 33.0, 65.0 })
        {
            var turn = new List<float>();
            for (var i = 0; turn.Count < target * 16000; i++) turn.AddRange(joined[i % joined.Count]);
            var x = turn.Take((int)(target * 16000)).ToArray();
            var runs = new List<double>();
            for (var r = 0; r < 3; r++) { var sw = Stopwatch.StartNew(); asr.Transcribe(x); runs.Add(sw.Elapsed.TotalMilliseconds); }
            Out.Row($"whole turn of {target:F0} s", $"median {Out.F(Stats.Percentile(runs, 50), 0)} ms (encoder {Out.F(asr.EncMs, 0)}, decode {Out.F(asr.DecodeMs, 0)})");
        }
    }

    /// Parakeet EOU: streaming partials, the compute per 160 ms chunk and when the end-of-utterance token comes.
    public static void Eou(Options o, double baseline)
    {
        Out.Head("Parakeet EOU 120M, 160 ms chunks (ONNX, INT8 encoder)");
        using var asr = new ParakeetEou(o.Models, o);
        Out.Row("signature", asr.Describe);
        Out.Row("load", $"{Out.F(asr.LoadMs, 0)} ms");
        Console.WriteLine(Mem.Line("after load", baseline));
        var clips = Clips.Load(o.Clips);
        var audio = clips.ToDictionary(c => c.File, c => Wav.Read(c.File, 16000));
        asr.Stream(audio[clips[0].File]);   // warm-up
        int errors = 0, words = 0;
        var chunkMs = new List<double>(); var featureShare = new List<double>(); var eouDelay = new List<double>();
        var firstPartial = new List<double>();
        foreach (var clip in clips)
        {
            var x = audio[clip.File];
            var r = asr.Stream(x);
            chunkMs.AddRange(r.ChunkMs.Take(r.Chunks - 2));
            featureShare.Add(r.FeatureMs / (x.Length / 16000.0));
            if (r.EouChunk >= 0) eouDelay.Add((r.EouChunk + 1) * 0.16 - x.Length / 16000.0);
            var (e, n) = Wer.Score(clip.Text, r.Text);
            errors += e; words += n;
            if (e > 0) Out.Row($"  {clip.Voice} {clip.Id}", $"{e} error(s): \"{r.Text}\"");
        }
        Out.Row("word error rate", $"{Out.F(100.0 * errors / words, 1)} % ({errors} of {words} words)");
        Out.Row("compute per 160 ms chunk", Stats.Summary(chunkMs));
        Out.Row("  as a share of real time", $"{Out.F(Stats.Percentile(chunkMs, 50) / 160 * 100, 1)} % of one stream (median), {Out.F(Stats.Percentile(chunkMs, 95) / 160 * 100, 1)} % (p95)");
        Out.Row("front end", $"{Out.F(Stats.Percentile(featureShare, 50), 1)} ms per second of audio (batch, whole clip)");
        Out.Row("end-of-utterance token", $"{eouDelay.Count} of {clips.Count} clips, {Out.F(Stats.Percentile(eouDelay, 50), 2)} s after the clip's last sample (median; clip ends at the last word)");
    }
}
