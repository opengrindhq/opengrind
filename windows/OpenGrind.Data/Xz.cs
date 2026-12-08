using SharpCompress.Compressors.Xz;

namespace OpenGrind.Data;

/// Shards and test files are xz. The BCL has no xz, so decoding is SharpCompress's (pure managed).
public static class Xz
{
    public abstract class XzError(string message) : Exception(message)
    {
        public sealed class NotXz() : XzError("A downloaded file isn't compressed the way it should be.");
        public sealed class Undecodable(string why) : XzError($"A downloaded file couldn't be unpacked: {why}")
        {
            public string Why { get; } = why;
        }
    }

    internal static readonly byte[] Magic = [0xFD, 0x37, 0x7A, 0x58, 0x5A, 0x00];

    public static byte[] Decompress(byte[] data)
    {
        if (data.Length <= 12 || !data.AsSpan(0, 6).SequenceEqual(Magic)) throw new XzError.NotXz();
        try
        {
            using var input = new MemoryStream(data, writable: false);
            using var xz = new XZStream(input);
            using var output = new MemoryStream();
            xz.CopyTo(output);
            return output.ToArray();
        }
        catch (Exception error)
        {
            throw new XzError.Undecodable(error.Message);
        }
    }

    /// Used by tests to make shards, and by nothing else: the Publisher compresses the real ones. A valid xz stream whose one block
    /// holds the bytes in stored LZMA2 chunks, so any xz reader opens it; no compression is needed for that.
    public static byte[] Compress(byte[] data)
    {
        using var output = new MemoryStream();
        // Stream header: magic, flags (CRC32 check), their CRC32.
        byte[] flags = [0x00, 0x01];
        output.Write(Magic);
        output.Write(flags);
        WriteUInt32(output, Crc32(flags));
        // Block header: size, flags (one filter), LZMA2 with a dictionary size property, padding, CRC32.
        byte[] header = [0x02, 0x00, 0x21, 0x01, 0x16, 0x00, 0x00, 0x00];
        output.Write(header);
        WriteUInt32(output, Crc32(header));
        long compressed = 0;
        for (var offset = 0; offset < data.Length; offset += 65_536)
        {
            var count = Math.Min(65_536, data.Length - offset);
            output.WriteByte(offset == 0 ? (byte)0x01 : (byte)0x02);
            output.WriteByte((byte)((count - 1) >> 8));
            output.WriteByte((byte)((count - 1) & 0xFF));
            output.Write(data, offset, count);
            compressed += 3 + count;
        }
        output.WriteByte(0x00);
        compressed += 1;
        for (var pad = compressed; pad % 4 != 0; pad++) output.WriteByte(0);
        WriteUInt32(output, Crc32(data));
        // Index: one record (unpadded block size, uncompressed size), padding, CRC32.
        using var index = new MemoryStream();
        index.WriteByte(0x00);
        WriteVarint(index, 1);
        WriteVarint(index, 12 + compressed + 4);
        WriteVarint(index, data.Length);
        while (index.Length % 4 != 0) index.WriteByte(0);
        var indexBytes = index.ToArray();
        output.Write(indexBytes);
        WriteUInt32(output, Crc32(indexBytes));
        // Stream footer: CRC32 of backward size and flags, backward size, flags, magic.
        var backward = BitConverter.GetBytes((uint)(indexBytes.Length + 4) / 4 - 1);
        WriteUInt32(output, Crc32([.. backward, .. flags]));
        output.Write(backward);
        output.Write(flags);
        output.Write([0x59, 0x5A]);
        return output.ToArray();
    }

    private static void WriteUInt32(Stream stream, uint value) => stream.Write(BitConverter.GetBytes(value));

    private static void WriteVarint(Stream stream, long value)
    {
        while (value >= 0x80)
        {
            stream.WriteByte((byte)(value | 0x80));
            value >>= 7;
        }
        stream.WriteByte((byte)value);
    }

    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(n =>
    {
        var c = (uint)n;
        for (var k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
        return c;
    }).ToArray();

    private static uint Crc32(ReadOnlySpan<byte> bytes)
    {
        var crc = 0xFFFFFFFFu;
        foreach (var b in bytes) crc = CrcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc ^ 0xFFFFFFFFu;
    }
}
