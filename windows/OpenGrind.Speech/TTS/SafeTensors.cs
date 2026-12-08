using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OpenGrind.Speech;

/// One tensor of a `.safetensors` file: its element type as the file names it ("F32", "I64"), its shape and its little-endian bytes.
public sealed record SafeTensor(string Dtype, long[] Shape, byte[] Bytes)
{
    /// The values as floats, whatever the stored type (a state's counters are integers).
    public float[] ToFloats() => Dtype switch
    {
        "F32" => Copy<float>(),
        "I64" => Copy<long>().Select(v => (float)v).ToArray(),
        "I32" => Copy<int>().Select(v => (float)v).ToArray(),
        "BOOL" => Bytes.Select(v => v == 0 ? 0f : 1f).ToArray(),
        _ => throw new NotSupportedException($"safetensors type {Dtype}"),
    };

    /// The values as 64-bit integers.
    public long[] ToLongs() => Dtype switch
    {
        "I64" => Copy<long>(),
        "I32" => Copy<int>().Select(v => (long)v).ToArray(),
        "F32" => Copy<float>().Select(v => (long)v).ToArray(),
        _ => throw new NotSupportedException($"safetensors type {Dtype}"),
    };

    private T[] Copy<T>() where T : unmanaged
    {
        var values = new T[Bytes.Length / Unsafe.SizeOf<T>()];
        Buffer.BlockCopy(Bytes, 0, values, 0, values.Length * Unsafe.SizeOf<T>());
        return values;
    }
}

/// A minimal reader for the `.safetensors` format (an eight-byte header length, a JSON header naming each tensor's type, shape and byte
/// range, then the bytes): what Pocket TTS's built-in voices are stored in.
public static class SafeTensors
{
    public static Dictionary<string, SafeTensor> Read(string path)
    {
        var file = File.ReadAllBytes(path);
        if (file.Length < 8) throw new InvalidDataException($"{Path.GetFileName(path)} is too short to be a voice file");
        var headerLength = BitConverter.ToUInt64(file, 0);
        if (headerLength > (ulong)(file.Length - 8)) throw new InvalidDataException($"{Path.GetFileName(path)} has a broken header");
        using var header = JsonDocument.Parse(file.AsMemory(8, (int)headerLength));
        var dataStart = 8 + (int)headerLength;
        var tensors = new Dictionary<string, SafeTensor>();
        foreach (var entry in header.RootElement.EnumerateObject())
        {
            if (entry.Name == "__metadata__") continue;
            var shape = entry.Value.GetProperty("shape").EnumerateArray().Select(e => e.GetInt64()).ToArray();
            var range = entry.Value.GetProperty("data_offsets").EnumerateArray().Select(e => e.GetInt64()).ToArray();
            if (range.Length != 2 || range[0] < 0 || range[1] < range[0] || dataStart + range[1] > file.Length)
                throw new InvalidDataException($"{Path.GetFileName(path)}: {entry.Name} points outside the file");
            tensors[entry.Name] = new SafeTensor(entry.Value.GetProperty("dtype").GetString()!, shape, file[(dataStart + (int)range[0])..(dataStart + (int)range[1])]);
        }
        return tensors;
    }
}
