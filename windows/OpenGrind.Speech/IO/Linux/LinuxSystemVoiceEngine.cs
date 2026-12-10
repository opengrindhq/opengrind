using System.Buffers.Binary;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace OpenGrind.Speech;

/// Linux system voice fallback powered by `espeak-ng --stdout`, producing 24 kHz mono float chunks matching `ISpeechEngine`.
/// Arguments are always passed via `ProcessStartInfo.ArgumentList` (never shell-interpolated); if `espeak-ng` is absent or fails,
/// it degrades quietly to half a second of silence just like `SystemVoice.SilentVoice`.
public sealed class LinuxSystemVoiceEngine : ISpeechEngine
{
    public const int OutputSampleRate = 24_000;
    private const int ChunkSamples = 4800; // 200 ms chunks at 24 kHz

    private readonly string? executable;

    public LinuxSystemVoiceEngine(string? voice = null, string? executable = null)
    {
        VoiceID = string.IsNullOrWhiteSpace(voice) ? "en-us" : voice;
        this.executable = executable ?? FindExecutable();
    }

    public string EngineID => "system";
    public string VoiceID { get; }
    public double SampleRate => OutputSampleRate;

    public static bool IsAvailable => FindExecutable() is not null;

    public Task Prepare() => Task.CompletedTask;

    public async IAsyncEnumerable<float[]> Synthesize(
        string text,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text)) yield break;
        var wav = await RunEspeakAsync(text, cancellationToken).ConfigureAwait(false);
        if (wav is null || wav.Length < 44)
        {
            yield return new float[OutputSampleRate / 2];
            yield break;
        }
        var samples = DecodeWav(wav);
        if (samples.Length == 0)
        {
            yield return new float[OutputSampleRate / 2];
            yield break;
        }
        for (var offset = 0; offset < samples.Length; offset += ChunkSamples)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = Math.Min(ChunkSamples, samples.Length - offset);
            var chunk = new float[count];
            Array.Copy(samples, offset, chunk, 0, count);
            yield return chunk;
        }
    }

    /// Parses an uncompressed RIFF/WAVE PCM (16-bit integer or 32-bit IEEE float) buffer of any channel count and sample rate,
    /// including streamed WAVs whose `data` chunk size is `0xFFFFFFFF` (`uint.MaxValue`), downmixes to mono, and resamples to 24 kHz.
    public static float[] DecodeWav(byte[] wav)
    {
        if (wav.Length < 44) return [];
        if (Encoding.ASCII.GetString(wav, 0, 4) != "RIFF" || Encoding.ASCII.GetString(wav, 8, 4) != "WAVE")
            return [];

        ushort audioFormat = 0, channels = 0, bitsPerSample = 0;
        int sampleRate = 0;
        var dataOffset = -1;
        var dataLength = 0;

        long pos = 12;
        while (pos + 8 <= wav.Length)
        {
            var id = Encoding.ASCII.GetString(wav, (int)pos, 4);
            var size = BinaryPrimitives.ReadUInt32LittleEndian(wav.AsSpan((int)pos + 4, 4));
            pos += 8;
            if (id == "fmt " && size >= 16 && pos + 16 <= wav.Length)
            {
                audioFormat = BinaryPrimitives.ReadUInt16LittleEndian(wav.AsSpan((int)pos, 2));
                channels = BinaryPrimitives.ReadUInt16LittleEndian(wav.AsSpan((int)pos + 2, 2));
                sampleRate = BinaryPrimitives.ReadInt32LittleEndian(wav.AsSpan((int)pos + 4, 4));
                bitsPerSample = BinaryPrimitives.ReadUInt16LittleEndian(wav.AsSpan((int)pos + 14, 2));
            }
            else if (id == "data")
            {
                dataOffset = (int)pos;
                var available = (long)wav.Length - pos;
                dataLength = (int)Math.Min(size, available);
                break;
            }
            var step = (long)size + (size & 1u);
            if (step < 0 || pos + step > wav.Length) break;
            pos += step;
        }

        if (dataOffset < 0 || channels == 0 || sampleRate <= 0) return [];
        var bytesPerSample = bitsPerSample / 8;
        if (bytesPerSample == 0) return [];
        var frameSize = bytesPerSample * channels;
        var frameCount = dataLength / frameSize;
        if (frameCount <= 0) return [];

        var mono = new float[frameCount];
        var span = wav.AsSpan(dataOffset, frameCount * frameSize);
        if (audioFormat == 1 && bitsPerSample == 16)
        {
            for (var i = 0; i < frameCount; i++)
            {
                float sum = 0;
                for (var c = 0; c < channels; c++)
                    sum += BinaryPrimitives.ReadInt16LittleEndian(span.Slice((i * channels + c) * 2, 2)) / 32768f;
                mono[i] = sum / channels;
            }
        }
        else if (audioFormat == 3 && bitsPerSample == 32)
        {
            for (var i = 0; i < frameCount; i++)
            {
                float sum = 0;
                for (var c = 0; c < channels; c++)
                    sum += BitConverter.ToSingle(span.Slice((i * channels + c) * 4, 4));
                mono[i] = sum / channels;
            }
        }
        else
        {
            return [];
        }

        return sampleRate == OutputSampleRate ? mono : StreamingResampler.Resample(mono, sampleRate, OutputSampleRate);
    }

    /// Lists English voices installed for `espeak-ng`, bounded by a 3 s timeout with concurrent stderr draining.
    public static List<(string Id, string Name)> ListVoices(string? executable = null)
    {
        var exe = executable ?? FindExecutable();
        if (exe is null || !File.Exists(exe)) return [];
        Process? proc = null;
        try
        {
            var psi = new ProcessStartInfo(exe)
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            psi.ArgumentList.Add("--voices=en");
            proc = Process.Start(psi);
            if (proc is null) return [];
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            var outTask = proc.StandardOutput.ReadToEndAsync(cts.Token);
            var errTask = proc.StandardError.ReadToEndAsync(cts.Token);
            if (!proc.WaitForExit(3000))
            {
                try { proc.Kill(entireProcessTree: true); } catch { }
                return [];
            }
            var stdout = outTask.GetAwaiter().GetResult();
            _ = errTask.GetAwaiter().GetResult();
            var voices = new List<(string Id, string Name)>();
            foreach (var raw in stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1))
            {
                var cols = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (cols.Length >= 4)
                {
                    var id = cols[1];
                    var name = cols[3].Replace('_', ' ');
                    if (!voices.Any(v => v.Id == id)) voices.Add((id, name));
                }
            }
            return voices;
        }
        catch
        {
            try { if (proc is { HasExited: false }) proc.Kill(entireProcessTree: true); } catch { }
            return [];
        }
        finally
        {
            proc?.Dispose();
        }
    }

    private async Task<byte[]?> RunEspeakAsync(string text, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(executable) || !File.Exists(executable)) return null;
        Process? proc = null;
        try
        {
            var psi = new ProcessStartInfo(executable)
            {
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            psi.ArgumentList.Add("-v");
            psi.ArgumentList.Add(VoiceID);
            psi.ArgumentList.Add("--stdout");
            psi.ArgumentList.Add("--");
            psi.ArgumentList.Add(text);

            proc = Process.Start(psi);
            if (proc is null) return null;
            proc.StandardInput.Close();
            using var ms = new MemoryStream();
            var copyOut = proc.StandardOutput.BaseStream.CopyToAsync(ms, cancellationToken);
            var drainErr = proc.StandardError.ReadToEndAsync(cancellationToken);
            await Task.WhenAll(copyOut, drainErr).ConfigureAwait(false);
            await proc.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            return proc.ExitCode == 0 ? ms.ToArray() : null;
        }
        catch (OperationCanceledException)
        {
            try { if (proc is { HasExited: false }) proc.Kill(entireProcessTree: true); } catch { }
            throw;
        }
        catch
        {
            try { if (proc is { HasExited: false }) proc.Kill(entireProcessTree: true); } catch { }
            return null;
        }
        finally
        {
            proc?.Dispose();
        }
    }

    private static string? FindExecutable()
    {
        foreach (var candidate in new[] { "/usr/bin/espeak-ng", "/usr/local/bin/espeak-ng", "/bin/espeak-ng", "/usr/bin/espeak" })
            if (File.Exists(candidate)) return candidate;
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in path.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            foreach (var name in new[] { "espeak-ng", "espeak" })
            {
                var candidate = Path.Combine(dir, name);
                if (File.Exists(candidate)) return candidate;
            }
        }
        return null;
    }
}
