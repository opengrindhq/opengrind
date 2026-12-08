using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// What the Windows runs on the build VM need and a person never does: the VM has no microphone (it hears silence), and its model files
/// are in a folder of the bench's. Read from the environment, so nothing in the app's own flow changes:
///
/// - `OG_SPEECH_MODELS=<folder>`: the speech models are there (the folder `windows/tools/voice-bench/fetch-models.ps1` makes) instead of
///   `%LOCALAPPDATA%\OpenGrind\models`.
/// - `OG_SPEECH_DOWNLOAD=1`: the `interview-voice-live` tour stop first downloads the voice's models into that folder (empty, to prove the
///   download from the files host), with the app's own voice download, and runs on them.
/// - `OG_SPEECH_DUMP=<wav>`: everything the speaker is handed is also written to this file when the interview's audio stops (the VM's
///   sound device is real, but only the Mac hears it; this is what Windows played, at 24 kHz).
/// - `OG_SPEECH_INPUT=<wav>`: the ears hear this recording in place of the microphone, `OG_SPEECH_INPUT_DELAY` seconds (default 12) after
///   listening begins, then silence, in real time. The recording goes through the same pipeline and models as a person's voice would.
public static class SpeechTestHooks
{
    public static WindowsSpeechStack Stack(AudioPaths paths)
    {
        var models = Environment.GetEnvironmentVariable("OG_SPEECH_MODELS");
        var stack = models is { Length: > 0 } && Directory.Exists(models)
            ? new WindowsSpeechStack(paths, new SpeechModelManager(models))
            : new WindowsSpeechStack(paths);
        if (Environment.GetEnvironmentVariable("OG_SPEECH_INPUT") is { Length: > 0 } wav && File.Exists(wav))
        {
            var delay = double.TryParse(Environment.GetEnvironmentVariable("OG_SPEECH_INPUT_DELAY"), System.Globalization.CultureInfo.InvariantCulture, out var seconds) ? seconds : 12;
            stack.InputOverride = (models, clock) =>
            {
                var input = new FileSpeechInput(models, new PipelineConfiguration(), FileSpeechInput.PaceKind.RealTime, clock);
                var (samples, rate) = WavFile.Read(wav);
                var clip = StreamingResampler.Resample(samples, rate, 16_000);
                _ = Task.Run(async () =>
                {
                    await Task.Delay(TimeSpan.FromSeconds(delay));
                    input.Inject(clip);
                });
                return input;
            };
        }
        if (Environment.GetEnvironmentVariable("OG_SPEECH_DUMP") is { Length: > 0 } dump)
        {
            var make = stack.BackendFactory;
            stack.BackendFactory = () => new RecordingBackend(make(), dump);
        }
        return stack;
    }

    /// Hands everything to the real backend and keeps a copy of what was played.
    private sealed class RecordingBackend : IAudioBackend
    {
        private readonly IAudioBackend inner;
        private readonly string path;

        public RecordingBackend(IAudioBackend inner, string path)
        {
            this.inner = inner;
            this.path = path;
            AppDomain.CurrentDomain.ProcessExit += (_, _) => Flush();
        }

        private readonly List<float> played = [];
        public OpenGrind.Core.OutputRoute Route => inner.Route;
        public double OutputLatencySeconds => inner.OutputLatencySeconds;
        public event Action<OpenGrind.Core.OutputRoute>? RouteChanged { add => inner.RouteChanged += value; remove => inner.RouteChanged -= value; }
        public event Action<string>? Problem { add => inner.Problem += value; remove => inner.Problem -= value; }
        public event Action? Rebuilt { add => inner.Rebuilt += value; remove => inner.Rebuilt -= value; }

        public void StartPlayback(IPlaybackSource source)
        {
            inner.StartPlayback(new Tee(source, played));
            Log.Notice("Speech test hooks: playback started");
        }

        public void StopPlayback()
        {
            inner.StopPlayback();
            Flush();
        }

        private void Flush()
        {
            float[] copy;
            lock (played) copy = [.. played];
            if (copy.Length == 0) return;
            try { WavFile.Write(path, copy, 24_000); } catch { }
            var peak = copy.Max(Math.Abs);
            Log.Notice($"Speech test hooks: {copy.Length / 24_000.0:F1} s played so far, peak {peak:F2}");
        }

        public void StartCapture(Action<float[], int> onBlock)
        {
            inner.StartCapture(onBlock);
            if (inner is WasapiBackend wasapi) Log.Notice($"Speech test hooks: the microphone is open, echo control {wasapi.EchoMode}");
        }
        public void StopCapture() => inner.StopCapture();
        public void Dispose() => inner.Dispose();

        private sealed class Tee(IPlaybackSource source, List<float> played) : IPlaybackSource
        {
            public int Rate => source.Rate;
            public void Read(Span<float> destination)
            {
                source.Read(destination);
                lock (played) played.AddRange(destination.ToArray());
            }
        }
    }
}
