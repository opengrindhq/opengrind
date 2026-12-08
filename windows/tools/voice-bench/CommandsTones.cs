using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace VoiceBench;

public static partial class Commands
{
    /// Plays a different tone on each active speaker endpoint, one after the other, and says which was which.
    /// With the VM's sound sent to a file (`OG_VM_AUDIO=wav`) the pitch in the file shows which endpoint reaches the host.
    public static void Tones(Options o, double baseline)
    {
        if (!OperatingSystem.IsWindows()) return;
        Out.Head("a tone on each speaker endpoint");
        using var devices = new MMDeviceEnumerator();
        var list = devices.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active).ToList();
        for (var i = 0; i < list.Count; i++)
        {
            var hz = 440 * (i + 1);
            var mix = list[i].CreateAudioClient().MixFormat;
            var samples = mix.SampleRate;
            var bytes = new byte[samples * mix.Channels * 4];
            for (var n = 0; n < samples; n++)
                for (var c = 0; c < mix.Channels; c++)
                    BitConverter.TryWriteBytes(bytes.AsSpan((n * mix.Channels + c) * 4), (float)(0.3 * Math.Sin(2 * Math.PI * hz * n / samples)));
            using var player = new WasapiPlayerBuilder().WithDevice(list[i]).WithEventSync().Build();
            player.Init(new RawSourceWaveStream(bytes, 0, bytes.Length, WaveFormat.CreateIeeeFloatWaveFormat(samples, mix.Channels)));
            player.Play();
            Out.Row($"{list[i].FriendlyName}", $"{hz} Hz for 1 s");
            Thread.Sleep(1300);
            player.Stop();
        }
    }
}
