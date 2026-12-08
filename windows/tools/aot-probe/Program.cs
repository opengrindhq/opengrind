// The libraries are compiled whole by the project file. Run with no argument, it only proves the binary starts. With `speech`, on Windows, it runs
// the speech engines' native glue compiled ahead of time: the Voice Capture DSP (COM) over a second of tone and its echo, NAudio's
// device list (COM), and, with OG_SPEECH_MODELS naming a models folder, every ONNX model loaded and Pocket TTS speaking a line. A failure is an
// exception and a non-zero exit; each step is printed before it runs, so a crash names its step.
using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;

Console.WriteLine(JSONValue.NullValue);
if (args.Contains("speech") && OperatingSystem.IsWindows())
{
    static void Step(string what) { Console.WriteLine($"- {what}"); Console.Out.Flush(); }
    // A step that never returns fails the check rather than hanging it.
    _ = Task.Delay(TimeSpan.FromMinutes(2)).ContinueWith(_ => { Console.WriteLine("stuck for 2 minutes"); Environment.Exit(3); });
    Step("the Voice Capture DSP");
    using (var dsp = new VoiceCaptureDsp())
    {
        var reference = new short[16_000];
        var mic = new short[16_000];
        for (var i = 0; i < reference.Length; i++)
        {
            reference[i] = (short)(8000 * Math.Sin(2 * Math.PI * 440 * i / 16_000.0));
            mic[i] = (short)(i >= 480 ? reference[i - 480] / 2 : 0);   // the tone heard back 30 ms later, at half its level
        }
        var cleaned = dsp.Process(mic, reference);
        static double Rms(short[] s, int from) => Math.Sqrt(s.Skip(from).Average(x => (double)x * x));
        Console.WriteLine($"dsp: {cleaned.Length} samples out of {mic.Length}; echo rms {Rms(mic, 8000):F0}, after {Rms(cleaned, Math.Min(8000, cleaned.Length / 2)):F0}");
    }
    Step("NAudio's devices");
    using (var devices = new NAudio.CoreAudioApi.MMDeviceEnumerator())
    {
        foreach (var flow in new[] { NAudio.CoreAudioApi.DataFlow.Render, NAudio.CoreAudioApi.DataFlow.Capture })
            foreach (var device in devices.EnumerateAudioEndPoints(flow, NAudio.CoreAudioApi.DeviceState.Active))
                Console.WriteLine($"{flow}: {device.FriendlyName}");
    }
    Step("the microphone tap");
    using (var tap = new MicrophoneTap())
    {
        var heard = 0;
        tap.Start((block, rate) => Interlocked.Add(ref heard, block.Length), problem => Console.WriteLine($"tap: {problem}"));
        await Task.Delay(1500);
        Console.WriteLine($"tap: {heard} samples in 1.5 s");
    }
    Step("the interview's devices: the microphone, through the echo canceller");
    using (var backend = new WasapiBackend())
    {
        var heard = 0;
        backend.Problem += problem => Console.WriteLine($"backend: {problem}");
        backend.StartCapture((block, rate) => Interlocked.Add(ref heard, block.Length));
        Step("listening; playing a tone");
        backend.StartPlayback(new Tone());
        Step("playing");
        await Task.Delay(2000);
        Console.WriteLine($"backend: echo control {backend.EchoMode}, {heard} samples heard in 2 s, route {backend.Route}");
        backend.StopCapture();
        Step("microphone closed");
        backend.StopPlayback();
    }
    if (Environment.GetEnvironmentVariable("OG_SPEECH_MODELS") is { Length: > 0 } root)
    {
        using var manager = new SpeechModelManager(root);
        // All at once, as the interview's preparation loads them (`WindowsSpeechStack.LoadModels`).
        Step("Silero, Smart Turn, Parakeet EOU and TDT, Pocket TTS, together");
        await Task.WhenAll(manager.VadModel(), manager.StreamingTranscriber(), manager.TurnTranscriber(), manager.Pocket());
        Step("Pocket TTS");
        var voice = (PocketTtsEngine.Voice.BuiltIn)PocketTtsEngine.Named(PocketTtsEngine.DefaultVoice);
        await manager.EnsureVoice(voice.Name);
        var paths = new AudioPaths(Path.Combine(Path.GetTempPath(), "og-aot-probe"));
        var engine = new PocketTtsEngine(await manager.Pocket(), voice, paths, manager.Root);
        await engine.Prepare();
        var samples = 0;
        await foreach (var block in engine.Synthesize("Let's start with the problem.")) samples += block.Length;
        Console.WriteLine($"tts: {samples / engine.SampleRate:F2} s of speech");
    }
}

/// A quiet 440 Hz tone at 24 kHz.
sealed class Tone : IPlaybackSource
{
    private long at;
    public int Rate => 24_000;
    public void Read(Span<float> destination)
    {
        for (var i = 0; i < destination.Length; i++, at++) destination[i] = 0.05f * MathF.Sin(2 * MathF.PI * 440 * at / 24_000f);
    }
}
