namespace OpenGrind.Speech;

/// Converts a continuous mono stream from one sample rate to another, in pieces: a polyphase windowed-sinc filter (Blackman window, 24 lobes
/// on the lower of the two rates), the Mac's `StreamingResampler` made of plain arithmetic. Feeding a signal in blocks of any size gives
/// what converting it whole gives; `Flush` drains the filter's tail. Not thread-safe: each stream owns one.
public sealed class StreamingResampler
{
    public double InputRate { get; }
    public double OutputRate { get; }
    private readonly bool passThrough;
    private readonly int up, down, halfWidth;
    private readonly double[][] phases;
    private readonly List<float> input = [];
    /// The input index of `input[0]`.
    private long inputStart;
    /// Outputs produced so far.
    private long produced;
    private long received;

    public StreamingResampler(double inputRate, double outputRate)
    {
        InputRate = inputRate;
        OutputRate = outputRate;
        passThrough = inputRate == outputRate;
        phases = [];
        if (passThrough) return;
        var a = (long)Math.Round(inputRate);
        var b = (long)Math.Round(outputRate);
        var g = Gcd(a, b);
        up = (int)(b / g);
        down = (int)(a / g);
        var cutoff = Math.Min(1.0, outputRate / inputRate) * 0.96;
        halfWidth = (int)Math.Ceiling(24 / cutoff);
        phases = new double[up][];
        for (var p = 0; p < up; p++)
        {
            var taps = new double[2 * halfWidth];
            var fraction = (double)p / up;
            double sum = 0;
            for (var t = 0; t < taps.Length; t++)
            {
                // The tap reads input[base - halfWidth + 1 + t]; its distance from the output's position.
                var x = fraction + halfWidth - 1 - t;
                var w = Math.Abs(x) >= halfWidth ? 0 : Blackman(x / halfWidth);
                var h = cutoff * Sinc(cutoff * x) * w;
                taps[t] = h;
                sum += h;
            }
            for (var t = 0; t < taps.Length; t++) taps[t] /= sum;
            phases[p] = taps;
        }
    }

    private static long Gcd(long a, long b) => b == 0 ? a : Gcd(b, a % b);
    private static double Sinc(double x) => Math.Abs(x) < 1e-12 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x);
    private static double Blackman(double x) => 0.42 + 0.5 * Math.Cos(Math.PI * x) + 0.08 * Math.Cos(2 * Math.PI * x);

    /// Converts the next block of the stream.
    public float[] Process(ReadOnlySpan<float> samples)
    {
        if (passThrough) return samples.ToArray();
        if (samples.IsEmpty) return [];
        foreach (var s in samples) input.Add(s);
        received += samples.Length;
        return Drain();
    }

    public float[] Process(float[] samples) => Process(samples.AsSpan());

    /// Ends the stream: the samples still held in the filter, and the filter reset.
    public float[] Flush()
    {
        if (passThrough) return [];
        var total = (long)Math.Floor((double)received * up / down);
        for (var i = 0; i < halfWidth + 2; i++) input.Add(0);
        var tail = Drain(total);
        input.Clear();
        inputStart = 0;
        produced = 0;
        received = 0;
        return tail;
    }

    /// Every output whose filter window lies in the input so far (and, when given, only up to output count `until`).
    private float[] Drain(long until = long.MaxValue)
    {
        var result = new List<float>();
        while (produced < until)
        {
            var n = produced * down;
            var baseIndex = n / up;
            if (baseIndex + halfWidth >= inputStart + input.Count) break;
            var taps = phases[(int)(n % up)];
            var first = baseIndex - halfWidth + 1;
            double sum = 0;
            for (var t = 0; t < taps.Length; t++)
            {
                var k = first + t - inputStart;
                if (k >= 0 && k < input.Count) sum += taps[t] * input[(int)k];
            }
            result.Add((float)sum);
            produced++;
        }
        // Forget what no later output can reach.
        var keepFrom = produced * down / up - halfWidth;
        var drop = keepFrom - inputStart;
        if (drop > 4096)
        {
            input.RemoveRange(0, (int)drop);
            inputStart += drop;
        }
        return [.. result];
    }

    /// One-shot conversion of a whole signal, including the filter's tail.
    public static float[] Resample(float[] samples, double from, double to)
    {
        if (from == to) return samples;
        var resampler = new StreamingResampler(from, to);
        return [.. resampler.Process(samples), .. resampler.Flush()];
    }
}
