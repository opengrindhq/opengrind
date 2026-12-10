using System.Runtime.Versioning;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace OpenGrind.Speech;

/// The microphone as a plain input, with no voice processing (the Mac's `MicrophoneTap`): for the level meter on the setup screens and
/// the recorder behind Add a voice, where noise suppression and gain control would be cloned along with the voice. It opens only when
/// `Start` is called, delivers mono blocks at the device's rate, and comes back by itself when the default microphone changes.
[SupportedOSPlatform("windows")]
public sealed class MicrophoneTap : IMicrophoneTap
{
    private readonly Lock gate = new();
    private WasapiRecorder? recorder;
    private MMDeviceEnumerator? devices;
    private Action<float[], int>? onBlock;
    private Action<string>? onProblem;

    /// Opens the microphone. Throws when there is none, or Windows won't let the app hear it.
    public void Start(Action<float[], int> onBlock, Action<string> onProblem)
    {
        lock (gate)
        {
            this.onBlock = onBlock;
            this.onProblem = onProblem;
            Open();
        }
    }

    private void Open()
    {
        devices ??= new MMDeviceEnumerator();
        var capture = devices.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
        var wasapi = new WasapiRecorderBuilder().WithDevice(capture).WithEventSync().WithLowLatency(false).Build();
        var rate = wasapi.WaveFormat.SampleRate;
        var channels = wasapi.WaveFormat.Channels;
        var isFloat = wasapi.WaveFormat.Encoding == WaveFormatEncoding.IeeeFloat || wasapi.WaveFormat.BitsPerSample == 32;
        wasapi.DataAvailable += (buffer, flags, position, qpc) =>
        {
            var frames = buffer.Length / ((isFloat ? 4 : 2) * channels);
            var mono = new float[frames];
            for (var i = 0; i < frames; i++)
            {
                float sum = 0;
                for (var c = 0; c < channels; c++)
                    sum += isFloat ? BitConverter.ToSingle(buffer.Slice((i * channels + c) * 4, 4)) : BitConverter.ToInt16(buffer.Slice((i * channels + c) * 2, 2)) / 32768f;
                mono[i] = sum / channels;
            }
            // Never `gate`: StopRecording, called with it held, waits for this thread to finish.
            Volatile.Read(ref onBlock)?.Invoke(mono, rate);
        };
        wasapi.RecordingStopped += (_, e) =>
        {
            if (e.Exception is not null) Volatile.Read(ref onProblem)?.Invoke($"The microphone stopped: {e.Exception.Message}");
        };
        recorder = wasapi;
        wasapi.StartRecording();
    }

    public void Stop()
    {
        lock (gate)
        {
            onBlock = null;
            onProblem = null;
            try { recorder?.StopRecording(); } catch { }
            recorder?.Dispose();
            recorder = null;
        }
    }

    public void Dispose()
    {
        Stop();
        devices?.Dispose();
    }
}
