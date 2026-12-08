using OpenGrind.Speech;

namespace OpenGrind.App;

/// The "say something" level meter on the first-run and setup screens.
///
/// A plain input tap (`MicrophoneTap`), deliberately not the interview's `AudioIO`: the meter only needs a level, and voice processing (echo
/// cancellation) would build a processing chain for nothing. It opens the microphone **only when `Start()` is called**, which the views do
/// from a button, never on appear: a screen that silently opens the microphone is creepy, and automated launches (`--demo`) must never
/// touch it.
public sealed class MicrophoneLevelMeter : Observable
{
    private double level;
    /// 0…1, smoothed for display.
    public double Level { get => level; private set => Set(ref level, value); }
    private bool isRunning;
    public bool IsRunning { get => isRunning; private set => Set(ref isRunning, value); }
    private string? problem;
    public string? Problem { get => problem; private set => Set(ref problem, value); }

    private MicrophoneTap? microphone;
    private readonly MainActor main = new();
    /// Bumped by every start and stop; a start that finishes after a stop closes again.
    private int generation;

    /// Asks for permission if it hasn't been decided, then starts metering. The microphone opens off the window's thread (a Bluetooth input
    /// can take seconds) and survives device changes.
    public async Task Start()
    {
        if (IsRunning || microphone is not null) return;
        this.generation += 1;
        var generation = this.generation;
        Problem = null;
        if (await MicrophonePermission.Problem() is { } refusal)
        {
            Problem = refusal;
            return;
        }
        if (generation != this.generation) return;
        if (!OperatingSystem.IsWindows())
        {
            Problem = "The microphone couldn't start: this isn't Windows.";
            return;
        }
        var tap = new MicrophoneTap();
        microphone = tap;
        try
        {
            await Task.Run(() => tap.Start(
                (block, _) =>
                {
                    var rms = Rms(block);
                    main.Post(() => Receive(rms));
                },
                message => main.Post(() => Lost(message, generation))));
        }
        catch (Exception error)
        {
            if (generation != this.generation) return;
            microphone = null;
            tap.Dispose();
            Problem = $"The microphone couldn't start: {error.Message}";
            return;
        }
        // Stopped, or the screen went away, while it was opening.
        if (generation != this.generation)
        {
            tap.Dispose();
            return;
        }
        IsRunning = true;
    }

    public void Stop()
    {
        generation += 1;
        if (OperatingSystem.IsWindows()) microphone?.Dispose();
        microphone = null;
        IsRunning = false;
        Level = 0;
    }

    private void Lost(string message, int generation)
    {
        if (generation != this.generation) return;
        Stop();
        Problem = message;
    }

    private void Receive(float rms)
    {
        if (!IsRunning) return;
        Level = Smoothed(Level, NormalizedLevel(rms));
    }

    public static float Rms(float[] block)
    {
        if (block.Length == 0) return 0;
        float sum = 0;
        foreach (var sample in block) sum += sample * sample;
        return MathF.Sqrt(sum / block.Length);
    }

    /// Maps RMS to 0…1 on a dB scale: −60 dBFS (a quiet room) is empty, −12 dBFS (speaking close to the microphone) is full. A linear scale
    /// would sit near zero for normal speech.
    public static double NormalizedLevel(float rms)
    {
        var db = 20 * Math.Log10(Math.Max(rms, 1e-7));
        return Math.Min(1, Math.Max(0, (db + 60) / 48));
    }

    /// Fast attack, slow release, like a hardware meter: it jumps up with a syllable and falls back over a few hundred milliseconds instead of
    /// flickering.
    public static double Smoothed(double previous, double @new) => @new >= previous ? @new : Math.Max(@new, previous * 0.8);
}
