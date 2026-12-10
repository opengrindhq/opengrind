using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// Environment hooks (`OG_SPEECH_MODELS`, `OG_SPEECH_INPUT`, `OG_SPEECH_DUMP`) for headless voice testing on Linux.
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
            stack.InputOverride = (speechModels, clock) =>
            {
                var input = new FileSpeechInput(speechModels, new PipelineConfiguration(), FileSpeechInput.PaceKind.RealTime, clock);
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

    private sealed class RecordingBackend : IAudioBackend
    {
        private readonly IAudioBackend inner;
        private readonly string path;
        private readonly List<float> played = [];

        public RecordingBackend(IAudioBackend inner, string path)
        {
            this.inner = inner;
            this.path = path;
            AppDomain.CurrentDomain.ProcessExit += (_, _) => Flush();
        }

        public OutputRoute Route => inner.Route;
        public double OutputLatencySeconds => inner.OutputLatencySeconds;
        public event Action<OutputRoute>? RouteChanged { add => inner.RouteChanged += value; remove => inner.RouteChanged -= value; }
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
            Log.Notice($"Speech test hooks: the microphone is open ({inner.GetType().Name})");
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
