using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// What an audio device layer gives `AudioIO`: playback pulled from a source at 24 kHz mono, and capture pushed as mono blocks at the
/// device's rate. `WasapiBackend` is the real one; `OfflineAudioBackend` has no devices and is stepped by tests and the VM's file input.
public interface IAudioBackend : IDisposable
{
    OutputRoute Route { get; }
    /// Between the source being read and the sound leaving the speaker.
    double OutputLatencySeconds { get; }
    event Action<OutputRoute>? RouteChanged;
    event Action<string>? Problem;
    /// The device was lost and came back: the playback timeline restarted and capture restarted after a gap.
    event Action? Rebuilt;
    void StartPlayback(IPlaybackSource source);
    void StopPlayback();
    /// Opens the microphone; `onBlock` gets mono samples and their rate, on the device's thread.
    void StartCapture(Action<float[], int> onBlock);
    void StopCapture();
    /// What the capture path was told about the speakers' sound (for a software canceller): mono at `sampleRate`, as played.
    void AddEchoReference(ReadOnlySpan<float> samples, int sampleRate) { }
}

/// Where playback gets its samples: `Read` fills `destination` (mono, `Rate` Hz) with what should come out of the speaker next.
public interface IPlaybackSource
{
    int Rate { get; }
    void Read(Span<float> destination);
}

/// The audio engine of one interview: the microphone and the speaker on one backend, so that echo cancellation has the speaker's sound as
/// its reference. The Mac's `AudioIO`, with WASAPI and the Voice Capture DSP in place of AVAudioEngine and VPIO.
///
/// Playback is a timeline in samples at 24 kHz mono (what Pocket TTS produces); buffers are scheduled at explicit sample times, so the
/// played position maps exactly onto what was scheduled (see `LocalSpeechOutput`). The timeline's position keeps counting across
/// `StopPlayback`; what changes is the epoch. Capture is resampled to 16 kHz and handed on in blocks.
public sealed class AudioIO : IAudioIO, IPlaybackSource
{
    public sealed record Configuration
    {
        /// The player's format; TTS audio at other rates is resampled before scheduling.
        public int PlaybackSampleRate { get; init; } = 24_000;
    }

    public abstract record Event
    {
        public sealed record RouteChanged(OutputRoute Route) : Event;
        /// The audio devices were rebuilt after a device change. The player's timeline restarted and anything scheduled on it is gone.
        public sealed record GraphRebuilt : Event;
        public sealed record Problem(string Message) : Event;
    }

    /// Receives 16 kHz mono blocks in order. `afterGap` is true for the first block after capture (re)started.
    public delegate void CaptureHandler(float[] block, bool afterGap);

    public Configuration Config { get; }
    private readonly IAudioBackend backend;
    private readonly Lock gate = new();
    private readonly Dictionary<Guid, Action<AudioIOEvent>> routeObservers = [];
    private readonly Dictionary<Guid, Action<Event>> observers = [];

    // Playback.
    private readonly List<(long Start, float[] Data)> segments = [];
    private long rendered;
    private long renderedAt = Stopwatch.GetTimestamp();
    private int epoch;
    private float gain = 1;
    private float gainStep;
    private float fadeProgress;
    private bool fading;
    private int fadeSamples;
    private bool running;

    // Capture.
    private StreamingResampler? resampler;
    private CaptureHandler? captureHandler;
    private bool firstBlock = true;
    private CaptureHandler? wantedCapture;

    /// The voice's level as it leaves the speaker, from every buffer scheduled here.
    public OutputEnvelope OutputLevel { get; }

    public AudioIO(IAudioBackend backend, VoiceLevelMeter? outputLevel = null, Configuration? configuration = null)
    {
        this.backend = backend;
        Config = configuration ?? new Configuration();
        OutputLevel = new OutputEnvelope(Config.PlaybackSampleRate, outputLevel);
        OutputLevel.SetPositionSource(PlayedSampleTime);
        backend.RouteChanged += route => Publish(new Event.RouteChanged(route));
        backend.Problem += message => Publish(new Event.Problem(message));
        backend.Rebuilt += Rebuilt;
    }

    // IPlaybackSource

    int IPlaybackSource.Rate => Config.PlaybackSampleRate;

    /// Called by the device layer for each block it needs.
    void IPlaybackSource.Read(Span<float> destination)
    {
        lock (gate)
        {
            destination.Clear();
            var end = rendered + destination.Length;
            segments.RemoveAll(s => s.Start + s.Data.Length <= rendered);
            foreach (var (start, data) in segments)
            {
                if (start >= end) continue;
                var from = (int)Math.Max(0, rendered - start);
                var to = (int)Math.Min(data.Length, end - start);
                for (var i = from; i < to; i++) destination[(int)(start + i - rendered)] = data[i];
            }
            if (fading || gain != 1)
            {
                for (var i = 0; i < destination.Length; i++)
                {
                    if (fading)
                    {
                        fadeProgress = Math.Min(1, fadeProgress + gainStep);
                        gain = (1 - fadeProgress) * (1 - fadeProgress);
                    }
                    destination[i] *= gain;
                }
            }
            rendered = end;
            renderedAt = Stopwatch.GetTimestamp();
        }
    }

    // Observers

    /// Registers for route, rebuild and problem events (delivered on an arbitrary thread).
    public Guid ObserveEvents(Action<Event> handler)
    {
        var id = Guid.NewGuid();
        lock (gate) observers[id] = handler;
        return id;
    }

    Guid IAudioIO.Observe(Action<AudioIOEvent> handler)
    {
        var id = Guid.NewGuid();
        lock (gate) routeObservers[id] = handler;
        return id;
    }

    void IAudioIO.RemoveObserver(Guid id)
    {
        lock (gate)
        {
            routeObservers.Remove(id);
            observers.Remove(id);
        }
    }

    public void RemoveObserver(Guid id) => ((IAudioIO)this).RemoveObserver(id);

    private void Publish(Event @event)
    {
        List<Action<Event>> handlers;
        List<Action<AudioIOEvent>> routeHandlers;
        lock (gate)
        {
            handlers = [.. observers.Values];
            routeHandlers = [.. routeObservers.Values];
        }
        // Off the caller's thread: a handler may call back into this object.
        ThreadPool.QueueUserWorkItem(_ =>
        {
            foreach (var handler in handlers) handler(@event);
            if (@event is Event.RouteChanged changed) foreach (var handler in routeHandlers) handler(new AudioIOEvent.RouteChanged(changed.Route));
        });
    }

    /// Where playback goes right now.
    public OutputRoute Route => backend.Route;

    // Lifecycle

    /// Starts playback. It is always available once started; the microphone only after `StartCapture`.
    public void Start()
    {
        lock (gate)
        {
            if (running) return;
            running = true;
        }
        backend.StartPlayback(this);
    }

    public void Stop()
    {
        lock (gate)
        {
            running = false;
            wantedCapture = null;
            captureHandler = null;
            segments.Clear();
            epoch++;
        }
        OutputLevel.Reset();
        backend.StopCapture();
        backend.StopPlayback();
    }

    void IAudioIO.Stop() => Stop();

    /// Something the user should know that isn't the device layer's own doing (a voice that failed).
    public void ReportProblem(string message) => Publish(new Event.Problem(message));

    private void Rebuilt()
    {
        lock (gate)
        {
            segments.Clear();
            epoch++;
            firstBlock = true;
        }
        OutputLevel.Reset();
        Publish(new Event.GraphRebuilt());
    }

    // Capture

    /// Starts the microphone. Capture comes back by itself after device changes until `StopCapture`.
    public void StartCapture(CaptureHandler handler)
    {
        lock (gate)
        {
            wantedCapture = handler;
            captureHandler = handler;
            firstBlock = true;
            resampler = null;
        }
        if (!running) Start();
        backend.StartCapture(OnBlock);
    }

    public void StopCapture()
    {
        lock (gate)
        {
            wantedCapture = null;
            captureHandler = null;
        }
        backend.StopCapture();
    }

    private int resamplerRate;

    private void OnBlock(float[] block, int rate)
    {
        CaptureHandler? handler;
        bool after;
        float[] converted;
        lock (gate)
        {
            handler = captureHandler;
            if (handler is null) return;
            if (resampler is null || resamplerRate != rate)
            {
                resampler = new StreamingResampler(rate, 16_000);
                resamplerRate = rate;
            }
            converted = resampler.Process(block);
            after = firstBlock;
            if (converted.Length > 0) firstBlock = false;
        }
        if (converted.Length > 0) handler(converted, after);
    }

    // Playback

    /// Identifies the player's current timeline; it changes whenever the timeline restarts.
    public int PlaybackEpoch { get { lock (gate) return epoch; } }

    /// The player's render position in samples at the playback rate, or null before the first render.
    public long? PlaybackSampleTime { get { lock (gate) return renderedAnything ? rendered : null; } }

    private bool renderedAnything => rendered > 0;

    /// Where the speaker is on the player's timeline at host time `now` (seconds): the last render's position, moved on by the host time
    /// since it, less the output latency. Between renders the position would otherwise stand still and jump.
    private double? PlayedSampleTime(double now)
    {
        lock (gate)
        {
            if (!renderedAnything) return null;
            var since = now - renderedAt / (double)Stopwatch.Frequency;
            var position = rendered + Math.Min(Math.Max(since, -0.05), 0.1) * Config.PlaybackSampleRate;
            return position - PlaybackLatencySamples;
        }
    }

    /// Samples between the render position and what is actually coming out of the speaker.
    public long PlaybackLatencySamples => (long)Math.Round(backend.OutputLatencySeconds * Config.PlaybackSampleRate);

    /// Schedules mono samples (at the playback rate) to start at `sampleTime` on the player's timeline.
    public void Schedule(float[] samples, long sampleTime)
    {
        if (samples.Length == 0) return;
        var copy = (float[])samples.Clone();
        OutputLevel.Record(copy, sampleTime);
        lock (gate)
        {
            segments.Add((sampleTime, copy));
            segments.Sort((a, b) => a.Start.CompareTo(b.Start));
        }
        backend.AddEchoReference(copy, Config.PlaybackSampleRate);
    }

    /// Ramps the player down over `fade` seconds, drops everything scheduled, and starts a new timeline (the returned epoch).
    public async Task<int> StopPlayback(double fade = 0.05)
    {
        if (fade > 0)
        {
            lock (gate)
            {
                fadeSamples = Math.Max(1, (int)(fade * Config.PlaybackSampleRate));
                fadeProgress = 0;
                gainStep = 1f / fadeSamples;
                fading = true;
            }
            // The device pulls on its own clock: wait for the ramp to have been rendered.
            var deadline = Stopwatch.GetTimestamp() + (long)((fade + 0.15) * Stopwatch.Frequency);
            while (true)
            {
                lock (gate) if (fadeProgress >= 1) break;
                if (Stopwatch.GetTimestamp() > deadline) break;
                await Task.Delay(5).ConfigureAwait(false);
            }
        }
        int next;
        lock (gate)
        {
            segments.Clear();
            fading = false;
            gain = 1;
            next = ++epoch;
        }
        // Outside the lock, as in Stop and Rebuilt: the envelope's timer holds its own lock while it asks PlayedSampleTime, which takes
        // this one, so resetting it under this lock could deadlock the two.
        OutputLevel.Reset();
        return next;
    }

    public void Dispose()
    {
        Stop();
        OutputLevel.Dispose();
        backend.Dispose();
    }
}
