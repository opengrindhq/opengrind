using System.Diagnostics;

namespace VoiceBench;

public static partial class Commands
{
    /// Feeds Windows' Voice Capture DSP a synthetic echo (a voice played, and heard back late, quieter and smeared by a
    /// three-tap room) and measures how much of it is taken out, with and without the person talking at the same time.
    public static void Aec(Options o, double baseline)
    {
        if (!OperatingSystem.IsWindows()) { Console.WriteLine("the Voice Capture DSP exists on Windows only"); return; }
        Out.Head("Voice Capture DSP (Windows' software echo canceller), synthetic echo");
        if (o.Positional.Contains("scan")) { foreach (var line in VoiceCaptureDsp.Scan()) Console.WriteLine(line); return; }
        var clips = Clips.Load(o.Clips);
        short[] Take(string voice, int seconds)
        {
            var mine = clips.Where(c => c.Voice == voice).ToList();
            var all = new List<float>();
            for (var i = 0; all.Count < seconds * 16000; i++) all.AddRange(Wav.Read(mine[i % mine.Count].File, 16000));
            return all.Take(seconds * 16000).Select(x => (short)Math.Clamp(x * 20000, -32768, 32767)).ToArray();
        }
        var far = Take("samantha", 14);
        var near = Take("rishi", 14);
        (int Delay, double Gain)[] room = [(640, 0.45), (752, 0.2), (976, 0.1)];
        short[] Echo(bool withNear)
        {
            var mic = new short[far.Length];
            var rng = new Random(3);
            for (var n = 0; n < mic.Length; n++)
            {
                var v = rng.NextDouble() * 8 - 4;
                foreach (var (d, g) in room) if (n >= d) v += g * far[n - d];
                if (withNear) v += near[n];
                mic[n] = (short)Math.Clamp(v, -32768, 32767);
            }
            return mic;
        }
        static double Power(short[] x, int from, int to) => Enumerable.Range(from, to - from).Sum(i => (double)x[i] * x[i]) / (to - from);
        foreach (var withNear in new[] { false, true })
        {
            var mic = Echo(withNear);
            using var dsp = new VoiceCaptureDsp();
            var sw = Stopwatch.StartNew();
            var cleaned = dsp.Process(mic, far);
            var ms = sw.Elapsed.TotalMilliseconds;
            var from = 8 * 16000;
            var to = Math.Min(cleaned.Length, 14 * 16000);   // after it has adapted
            var before = 10 * Math.Log10(Power(mic, from, to));
            var after = 10 * Math.Log10(Math.Max(1, Power(cleaned, from, to)));
            if (!withNear)
                Out.Row("echo only", $"in {Out.F(before)} dB, out {Out.F(after)} dB: echo return loss enhancement {Out.F(before - after)} dB ({cleaned.Length / 16000.0:F1} s processed in {Out.F(ms, 0)} ms)");
            else
            {
                // With the person talking: how much of their voice is in the output (correlation, best over lags up to 200 ms).
                var best = 0.0;
                for (var lag = 0; lag < 3200; lag += 16)
                {
                    double dot = 0, a = 0, b = 0;
                    for (var i = from; i < to - lag; i++) { dot += (double)cleaned[i + lag] * near[i]; a += (double)cleaned[i + lag] * cleaned[i + lag]; b += (double)near[i] * near[i]; }
                    best = Math.Max(best, dot / Math.Sqrt(a * b));
                }
                Out.Row("echo plus the person talking", $"correlation of the output with their voice {Out.F(best)} (1 is untouched); output {Out.F(after - 10 * Math.Log10(Power(near, from, to)))} dB against their voice alone");
            }
        }
    }
}
