using OpenGrind.Speech;

namespace OpenGrind.Speech.Tests;

/// Twin of the Mac's `TimeStretcherTests` (in its `SupportTests`): the speed changes, the pitch and the joins don't.
public class TimeStretcherTests
{
    /// A voice-like test signal: a 140 Hz fundamental and two harmonics.
    private static float[] Voiced(double seconds, double rate)
    {
        var samples = new float[(int)(rate * seconds)];
        for (var i = 0; i < samples.Length; i++)
        {
            var t = i / rate;
            samples[i] = (float)(0.3 * Math.Sin(2 * Math.PI * 140 * t) + 0.15 * Math.Sin(2 * Math.PI * 280 * t + 0.5)
                + 0.08 * Math.Sin(2 * Math.PI * 420 * t + 1.1));
        }
        return samples;
    }

    private static int ZeroCrossings(ReadOnlySpan<float> x)
    {
        var count = 0;
        for (var i = 1; i < x.Length; i++) if (x[i - 1] < 0 != x[i] < 0) count++;
        return count;
    }

    private static float LargestStep(ReadOnlySpan<float> x)
    {
        var largest = 0f;
        for (var i = 1; i < x.Length; i++) largest = Math.Max(largest, Math.Abs(x[i] - x[i - 1]));
        return largest;
    }

    [Theory]
    [InlineData(0.72)]
    [InlineData(0.85)]
    [InlineData(1.15)]
    public void TheOutputIsTheInputOverTheSpeed(double speed)
    {
        var input = Voiced(1.3, 24_000);
        var output = TimeStretcher.Stretch(input, speed, 24_000);
        Assert.Equal((int)Math.Round(input.Length / speed, MidpointRounding.AwayFromZero), output.Length);
    }

    [Theory]
    [InlineData(0.72)]
    [InlineData(0.85)]
    [InlineData(1.15)]
    public void ThePitchStays(double speed)
    {
        const int rate = 24_000;
        var input = Voiced(2, rate);
        var output = TimeStretcher.Stretch(input, speed, rate);
        // Zero crossings per second in the middle second: the fundamental's, whatever the speed.
        var before = ZeroCrossings(input.AsSpan(rate / 2, rate));
        var after = ZeroCrossings(output.AsSpan(output.Length / 2 - rate / 2, rate));
        Assert.True(Math.Abs(after - before) / (double)before < 0.02, $"{before} crossings a second became {after}");
    }

    [Theory]
    [InlineData(0.72)]
    [InlineData(0.85)]
    [InlineData(1.15)]
    public void TheJoinsDoNotClick(double speed)
    {
        var input = Voiced(1.5, 24_000);
        var output = TimeStretcher.Stretch(input, speed, 24_000);
        // A frame joined out of phase jumps; in phase, no step is bigger than the signal's own. The last 40 ms are left out: there the
        // input itself stops mid-wave, as it does when played as it is.
        var steepest = LargestStep(input);
        var body = output.AsSpan(0, output.Length - 960);
        Assert.True(LargestStep(body) <= steepest * 1.1, $"largest step {LargestStep(body)} against {steepest}");
    }

    [Fact]
    public void StreamingInOddBlocksMatchesOneShot()
    {
        var input = Voiced(1, 24_000);
        var oneShot = TimeStretcher.Stretch(input, 0.85, 24_000);
        var stretcher = new TimeStretcher(0.85, 24_000);
        var streamed = new List<float>();
        int[] sizes = [1, 37, 1_920, 5, 4_000, 333];
        for (int offset = 0, i = 0; offset < input.Length; i++)
        {
            var end = Math.Min(input.Length, offset + sizes[i % sizes.Length]);
            streamed.AddRange(stretcher.Process(input[offset..end]));
            offset = end;
        }
        streamed.AddRange(stretcher.Flush());
        Assert.Equal(oneShot, streamed);
        // Flushed, it starts a new stream from scratch.
        float[] again = [.. stretcher.Process(input), .. stretcher.Flush()];
        Assert.Equal(oneShot, again);
    }

    [Fact]
    public void OutputComesWhileTheStreamIsStillArriving()
    {
        var stretcher = new TimeStretcher(0.85, 24_000);
        var first = stretcher.Process(Voiced(0.2, 24_000));
        // 200 ms in: all but the last frame's worth of what it can be sure of is already out.
        Assert.True(first.Length > (int)(0.1 * 24_000));
    }

    [Fact]
    public void StretchingIsMuchFasterThanSpeech()
    {
        var input = Voiced(10, 24_000);
        var stretcher = new TimeStretcher(0.85, 24_000);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        // Pieces the size PocketTTS yields (80 ms).
        for (var block = 0; block < input.Length; block += 1_920) stretcher.Process(input[block..Math.Min(input.Length, block + 1_920)]);
        stretcher.Flush();
        var perSecond = watch.Elapsed.TotalSeconds / 10;
        // It runs beside synthesis, which must stay ahead of playback. A speed budget, judged by jobs/local/local.sh budgets.
        Budgets.WithinBudget(perSecond < 0.1, $"{perSecond * 1000} ms per second of audio");
    }

    [Fact]
    public void SpeedOneIsAPassThrough()
    {
        var input = Voiced(0.5, 24_000);
        var stretcher = new TimeStretcher(1, 24_000);
        Assert.Equal(input, stretcher.Process(input));
        Assert.Empty(stretcher.Flush());
    }

    [Fact]
    public void ASpeedChangedMidStreamPlaysTheRestAtTheNewPace()
    {
        const double rate = 24_000;
        var input = Voiced(2, rate);
        var stretcher = new TimeStretcher(1, rate, changeable: true);
        var output = new List<float>(stretcher.Process(input[..(int)rate]));
        stretcher.SetSpeed(2);
        output.AddRange(stretcher.Process(input[(int)rate..]));
        output.AddRange(stretcher.Flush());
        // The first second as it was, give or take the frames not yet out at the change; the second at twice the pace.
        Assert.True(Math.Abs(output.Count - 1.5 * rate) < 0.05 * rate, $"{output.Count / rate} s");
        // The pitch stays, and the join doesn't click.
        var all = output.ToArray();
        var after = ZeroCrossings(all.AsSpan(all.Length - (int)(0.4 * rate), (int)(0.35 * rate)));
        var before = ZeroCrossings(input.AsSpan((int)(0.2 * rate), (int)(0.35 * rate)));
        Assert.True(Math.Abs(after - before) / (double)before < 0.03, $"{before} crossings became {after}");
        Assert.True(LargestStep(all.AsSpan(0, all.Length - 960)) <= LargestStep(input) * 1.1);
    }

    [Fact]
    public void AChangeableStretcherAtSpeedOneKeepsTheLength()
    {
        var input = Voiced(1, 24_000);
        var stretcher = new TimeStretcher(1, 24_000, changeable: true);
        Assert.False(stretcher.IsPassThrough);
        Assert.Equal(input.Length, stretcher.Process(input).Length + stretcher.Flush().Length);
    }
}
