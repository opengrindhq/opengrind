using System.Text;

namespace OpenGrind.Session;

/// Plain WAV files, for the audio the app keeps (a cloned voice's recording, a cached phrase) and the audio it is handed (a clip to
/// clone from, a test's recorded answer). The Mac reads and writes any format AVFoundation knows; here the formats are the ones WAV
/// holds: 16-bit and 32-bit integer or float PCM, any channel count (mixed to mono by averaging), any rate.
public static class WavFile
{
    /// Mono float samples and their rate. Throws `InvalidDataException` for anything that is not PCM WAV.
    public static (float[] Samples, int Rate) Read(string path)
    {
        var bytes = File.ReadAllBytes(path);
        if (bytes.Length < 44 || Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF" || Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
            throw new InvalidDataException($"{Path.GetFileName(path)} is not a WAV file");
        int pos = 12, channels = 1, rate = 16000, bits = 16, format = 1;
        int dataAt = -1, dataLength = 0;
        while (pos + 8 <= bytes.Length)
        {
            var id = Encoding.ASCII.GetString(bytes, pos, 4);
            var length = BitConverter.ToInt32(bytes, pos + 4);
            if (id == "fmt ")
            {
                format = BitConverter.ToUInt16(bytes, pos + 8);
                channels = BitConverter.ToUInt16(bytes, pos + 10);
                rate = BitConverter.ToInt32(bytes, pos + 12);
                bits = BitConverter.ToUInt16(bytes, pos + 22);
                if (format == 0xFFFE && length >= 26) format = BitConverter.ToUInt16(bytes, pos + 32);
            }
            else if (id == "data")
            {
                dataAt = pos + 8;
                dataLength = Math.Min(length < 0 ? int.MaxValue : length, bytes.Length - dataAt);
                break;
            }
            pos += 8 + length + (length & 1);
        }
        if (dataAt < 0 || channels < 1) throw new InvalidDataException($"{Path.GetFileName(path)} has no audio");
        var frameBytes = channels * bits / 8;
        var frames = dataLength / frameBytes;
        var samples = new float[frames];
        for (var i = 0; i < frames; i++)
        {
            double sum = 0;
            for (var c = 0; c < channels; c++)
            {
                var at = dataAt + i * frameBytes + c * bits / 8;
                sum += bits switch
                {
                    16 when format == 1 => BitConverter.ToInt16(bytes, at) / 32768.0,
                    32 when format == 3 => BitConverter.ToSingle(bytes, at),
                    32 when format == 1 => BitConverter.ToInt32(bytes, at) / 2147483648.0,
                    _ => throw new InvalidDataException($"{bits}-bit WAV (format {format}) isn't supported"),
                };
            }
            samples[i] = (float)(sum / channels);
        }
        return (samples, rate);
    }

    /// Writes mono 32-bit float samples, as the Mac's clips are written.
    public static void Write(string path, float[] samples, int rate)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temporary = path + ".part";
        using (var file = File.Create(temporary))
        using (var w = new BinaryWriter(file))
        {
            w.Write("RIFF"u8); w.Write(36 + samples.Length * 4); w.Write("WAVE"u8);
            w.Write("fmt "u8); w.Write(16); w.Write((short)3); w.Write((short)1); w.Write(rate); w.Write(rate * 4); w.Write((short)4); w.Write((short)32);
            w.Write("data"u8); w.Write(samples.Length * 4);
            foreach (var x in samples) w.Write(x);
        }
        File.Move(temporary, path, overwrite: true);
    }
}
