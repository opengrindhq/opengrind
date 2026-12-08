namespace OpenGrind.Speech;

/// Plays a continuous mono stream faster or slower without changing its pitch, in pieces. The Mac's `TimeStretcher`.
///
/// WSOLA (waveform-similarity overlap-add): the output is built from 30 ms Hann-windowed frames laid every 15 ms. Each frame is read from
/// the input near where the speed puts it, shifted by up to 7.5 ms to the place whose waveform best continues the frame before it
/// (normalised cross-correlation), so the overlaps add in phase and the voice's pitch period is kept. 7.5 ms is half the longest pitch
/// period of a low voice.
///
/// Fed in any block sizes, it gives exactly what one call with the whole signal gives: a frame is only taken once all the input it may
/// need has arrived, and output is returned once no later frame can touch it. `Flush` ends the stream: it takes the last frames, with
/// silence past the end, and returns the rest, so the whole output is `input / speed` samples long, rounded.
///
/// A speed of 1 is a pass-through: the samples come back untouched. A changeable stretcher (`SetSpeed`) never passes through: its
/// speed may change between any two frames, and the frames after the change are read at the new pace.
///
/// Not thread-safe; each stream owns one instance.
public sealed class TimeStretcher
{
    /// Output pace as a multiple of the input's: 0.85 makes speech last 1/0.85 as long.
    public double Speed { get; private set; }
    private readonly bool changeable;
    private readonly int frame;
    private readonly int hop;
    private readonly int tolerance;
    private readonly float[] window;

    /// Input not yet needed by any later frame is dropped; `inputBase` is the stream index of `input[0]`.
    private readonly List<float> input = [];
    private int inputBase;
    private int inputCount;
    /// The next frame's number, and where in the input the last one was read.
    private int frameIndex;
    private int? previous;
    /// Where the pace last changed: the frame, and where in the input it was read. Later frames are read from there at `Speed`.
    private int anchorFrame;
    private double anchorInput;
    /// Overlap-added output and the window weight under each sample, from stream index `outputBase`.
    private readonly List<float> output = [];
    private readonly List<float> weight = [];
    private int outputBase;

    /// `changeable`: whether `SetSpeed` may change the pace mid-stream.
    public TimeStretcher(double speed, double sampleRate, bool changeable = false)
    {
        if (speed <= 0) throw new ArgumentOutOfRangeException(nameof(speed), "a speed must be positive");
        Speed = speed;
        this.changeable = changeable;
        var length = Math.Max(16, (int)(sampleRate * 0.03) / 2 * 2);
        frame = length;
        hop = length / 2;
        tolerance = Math.Max(1, (int)(sampleRate * 0.0075));
        // A periodic Hann window: at half-frame hops the overlapping windows add up to exactly 1.
        window = new float[length];
        for (var n = 0; n < length; n++) window[n] = (float)(0.5 - 0.5 * Math.Cos(2 * Math.PI * n / length));
    }

    public bool IsPassThrough => !changeable && Speed == 1;

    /// A new pace from the next frame on: what is already stretched stays as it is. Only a changeable stretcher.
    public void SetSpeed(double newSpeed)
    {
        if (!changeable) throw new InvalidOperationException("a stretcher made with a fixed speed");
        if (newSpeed <= 0) throw new ArgumentOutOfRangeException(nameof(newSpeed), "a speed must be positive");
        if (newSpeed == Speed) return;
        anchorInput = ExactNominal(frameIndex);
        anchorFrame = frameIndex;
        Speed = newSpeed;
    }

    /// Stretches the next block of the stream.
    public float[] Process(float[] samples)
    {
        if (IsPassThrough) return samples;
        input.AddRange(samples);
        inputCount += samples.Length;
        while (NextFrame(final: false) is { } position) Add(position);
        return Emit(frameIndex * hop);
    }

    /// Ends the stream: returns the rest of the output and resets, ready for a new stream.
    public float[] Flush()
    {
        if (IsPassThrough) return [];
        // Silence past the end, as far as the last frames and their search can read.
        input.AddRange(new float[frame + hop + tolerance]);
        while (NextFrame(final: true) is { } position) Add(position);
        var target = (int)Math.Round(anchorFrame * hop + (inputCount - anchorInput) / Speed, MidpointRounding.AwayFromZero);
        var emitted = outputBase;
        var tail = Emit(Math.Min(target, outputBase + output.Count));
        if (emitted + tail.Length < target)
        {
            var padded = new float[target - emitted];
            tail.CopyTo(padded, 0);
            tail = padded;
        }
        input.Clear();
        inputBase = 0;
        inputCount = 0;
        frameIndex = 0;
        previous = null;
        anchorFrame = 0;
        anchorInput = 0;
        output.Clear();
        weight.Clear();
        outputBase = 0;
        return tail;
    }

    /// One-shot stretching of a whole signal.
    public static float[] Stretch(float[] samples, double speed, double sampleRate)
    {
        var stretcher = new TimeStretcher(speed, sampleRate);
        return [.. stretcher.Process(samples), .. stretcher.Flush()];
    }

    // Frames

    private double ExactNominal(int index) => anchorInput + (index - anchorFrame) * (double)hop * Speed;

    private int Nominal(int index) => (int)Math.Round(ExactNominal(index), MidpointRounding.AwayFromZero);

    /// Where the next frame is read from, or null while the input it may need hasn't all arrived (`final`: past the end of the stream).
    private int? NextFrame(bool final)
    {
        var centre = Nominal(frameIndex);
        if (final)
        {
            if (centre >= inputCount) return null;
        }
        else
        {
            if (centre + tolerance + frame > inputCount) return null;
            if (previous is { } last && last + hop + frame > inputCount) return null;
        }
        if (previous is not { } before) return centre;
        // The frame that would naturally follow the last one: the next frame should sound like it.
        var template = before + hop - inputBase;
        int low = Math.Max(0, centre - tolerance), high = centre + tolerance;
        var x = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(input);
        // Every other place first, then the two beside the best of those.
        var best = low;
        var bestScore = float.NegativeInfinity;
        for (var candidate = low; candidate <= high; candidate += 2)
        {
            var value = Score(x, candidate - inputBase, template);
            if (value > bestScore) (best, bestScore) = (candidate, value);
        }
        foreach (var candidate in (int[])[best - 1, best + 1])
        {
            if (candidate < low || candidate > high) continue;
            var value = Score(x, candidate - inputBase, template);
            if (value > bestScore) (best, bestScore) = (candidate, value);
        }
        return best;
    }

    /// Every other sample: half the work, and speech has little above a quarter of the rate.
    private float Score(ReadOnlySpan<float> x, int start, int template)
    {
        float dot = 0, energy = 0;
        for (var n = 0; n < frame; n += 2)
        {
            var value = x[start + n];
            dot += value * x[template + n];
            energy += value * value;
        }
        return dot / MathF.Sqrt(energy + 1e-9f);
    }

    private void Add(int position)
    {
        var start = frameIndex * hop - outputBase;
        var needed = start + frame;
        while (output.Count < needed)
        {
            output.Add(0);
            weight.Add(0);
        }
        var from = position - inputBase;
        for (var n = 0; n < frame; n++)
        {
            // The first frame starts at full height: no frame before it to fade in against, and a stream that starts mid-wave would
            // otherwise begin with a jump from 0.
            var w = frameIndex == 0 && n < hop ? 1f : window[n];
            output[start + n] += w * input[from + n];
            weight[start + n] += w;
        }
        previous = position;
        frameIndex++;
        // Nothing before the next frame's earliest read is needed again.
        var keep = Math.Min(position + hop, Nominal(frameIndex) - tolerance);
        if (keep > inputBase)
        {
            var drop = Math.Min(keep - inputBase, input.Count);
            input.RemoveRange(0, drop);
            inputBase += drop;
        }
    }

    /// Returns the finished output before stream index `end`, divided by the window weight under it.
    private float[] Emit(int end)
    {
        var count = Math.Min(Math.Max(0, end - outputBase), output.Count);
        if (count <= 0) return [];
        var result = new float[count];
        for (var i = 0; i < count; i++)
        {
            if (weight[i] > 1e-6f) result[i] = output[i] / weight[i];
        }
        output.RemoveRange(0, count);
        weight.RemoveRange(0, count);
        outputBase += count;
        return result;
    }
}
