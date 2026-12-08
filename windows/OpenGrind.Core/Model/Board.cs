using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// A picture of the candidate's whiteboard, taken once it has been still for a moment (docs/mac/modules/board.md). The interviewer's
/// models see it as an image; nothing reads the drawing's structure.
public sealed record BoardSnapshot
{
    /// PNG bytes, the drawing's bounds plus a margin, long edge at most `MaxLongEdge`.
    public byte[] Png { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    /// How many things are drawn; 0 is an empty board.
    public int ElementCount { get; set; }
    /// The candidate changed the board since the last picture. False when only the interviewer's own drawing did.
    public bool ByCandidate { get; set; }
    /// How many of the drawn things are the candidate's own. Null when the page doesn't say; 0 is "they have drawn nothing".
    public int? CandidateElements { get; set; }

    /// Big enough to read handwriting on a full board, small enough to cost ~1,300–1,400 tokens for a board of the usual shape.
    public const int MaxLongEdge = 1_200;

    public BoardSnapshot(byte[] png, int width, int height, int elementCount, bool byCandidate = true, int? candidateElements = null)
    {
        Png = png; Width = width; Height = height; ElementCount = elementCount;
        ByCandidate = byCandidate; CandidateElements = candidateElements;
    }

    public bool IsEmpty => ElementCount == 0;

    /// The first 12 hex digits of the PNG's SHA-256: what the session log records instead of the bytes.
    public string Hash => HashOf(Png);

    internal static string HashOf(byte[] data) => Convert.ToHexStringLower(SHA256.HashData(data).AsSpan(0, 6));

    /// About what Claude bills for a picture this size: width × height / 750 tokens, rounded up. Not capped, so it errs high.
    public static int EstimatedTokensFor(int width, int height)
    {
        if (width <= 0 || height <= 0) return 0;
        return (width * height + 749) / 750;
    }

    public int EstimatedTokens => EstimatedTokensFor(Width, Height);

    /// Width and height from a PNG's header (the IHDR chunk); null for anything else.
    public static (int Width, int Height)? PngSize(byte[] data)
    {
        if (data.Length < 24) return null;
        byte[] signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        if (!data.AsSpan(0, 8).SequenceEqual(signature) || !data.AsSpan(12, 4).SequenceEqual("IHDR"u8)) return null;
        int Int(int at) => data[at] << 24 | data[at + 1] << 16 | data[at + 2] << 8 | data[at + 3];
        return (Int(16), Int(20));
    }
}

/// The whiteboard as the candidate left it, for the report (`ReportInput.Board`). Only the facts are encoded: the picture is the
/// session folder's `board.png`, so `Png` is empty when read back until the store fills it in.
public sealed record BoardPicture
{
    /// Interview seconds when it last changed.
    [JsonRequired] public double At { get; set; }
    [JsonRequired] public int Width { get; set; }
    [JsonRequired] public int Height { get; set; }
    [JsonRequired] public int ElementCount { get; set; }
    [JsonIgnore] public byte[] Png { get; set; } = [];

    public BoardPicture(BoardSnapshot snapshot, double at)
    {
        At = at; Width = snapshot.Width; Height = snapshot.Height; ElementCount = snapshot.ElementCount;
        Png = snapshot.Png;
    }

    [JsonConstructor] internal BoardPicture() { }
}
