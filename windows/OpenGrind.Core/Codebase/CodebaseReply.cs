using System.Globalization;

namespace OpenGrind.Core;

/// An assistant reply as the room shows it, with the format's rights applied in code: in Assessment a code
/// block over its limit is cut, whatever the model wrote. Works on a reply still streaming too, so a cut block is never shown
/// whole, even for a moment.
public sealed partial record CodebaseReply
{
    /// The text the person sees, cut where the rights say.
    public string Text { get; set; }
    /// Its code blocks, in order, as shown (what Copy copies and a paste is matched against).
    public List<string> CodeBlocks { get; set; }
    /// Blocks that were cut, by index.
    public List<int> CutBlocks { get; set; }

    /// `raw` with every code block longer than `codeBlockLines` cut to that many lines and a note after it.
    public CodebaseReply(string raw, int? codeBlockLines)
    {
        var @out = new List<string>();
        var blocks = new List<string>();
        var cut = new List<int>();
        var inBlock = false;
        var blockLines = new List<string>();
        var fence = "";
        // The fence's mark, ``` or ~~~: a block closes only on its own.
        var mark = "```";
        void CloseBlock(bool closed)
        {
            var index = blocks.Count;
            var kept = blockLines;
            var wasCut = false;
            if (codeBlockLines is { } limit && kept.Count > limit)
            {
                kept = kept.Take(limit).ToList();
                wasCut = true;
            }
            @out.AddRange(kept);
            if (closed || wasCut) @out.Add(fence);
            if (wasCut)
            {
                cut.Add(index);
                @out.Add(CutNote(codeBlockLines ?? 0));
            }
            blocks.Add(string.Join("\n", kept));
        }
        var lines = Normalized(raw).Split('\n');
        var skippingCut = false;
        foreach (var line in lines)
        {
            var trimmed = line.TrimStart(' ');
            if (inBlock)
            {
                if (trimmed.StartsWith(mark, StringComparison.Ordinal))
                {
                    if (!skippingCut) CloseBlock(closed: true);
                    inBlock = false;
                    skippingCut = false;
                    blockLines = [];
                }
                else if (!skippingCut)
                {
                    blockLines.Add(line);
                    if (codeBlockLines is { } limit && blockLines.Count > limit)
                    {
                        // Cut now, so the rest of the block never reaches the screen while it streams.
                        CloseBlock(closed: false);
                        skippingCut = true;
                    }
                }
            }
            else if (new[] { "```", "~~~" }.FirstOrDefault(m => trimmed.StartsWith(m, StringComparison.Ordinal)) is { } opening)
            {
                inBlock = true;
                mark = opening;
                fence = line[..(line.Length - trimmed.Length)] + opening;
                @out.Add(line);
                blockLines = [];
            }
            else
            {
                @out.Add(line);
            }
        }
        // A block still open (the reply is streaming, or the model never closed it).
        if (inBlock && !skippingCut)
        {
            @out.AddRange(blockLines);
            blocks.Add(string.Join("\n", blockLines));
        }
        Text = string.Join("\n", @out);
        CodeBlocks = blocks;
        CutBlocks = cut;
    }

    /// The line after a cut block. The person reads it; the model never does.
    public static string CutNote(int limit) =>
        $"(Cut to {limit} lines: in an assessment the assistant gives explanations, hints and syntax only.)";

    /// Lines in the reply, and lines inside its code blocks.
    public int LineCount => Text.Length == 0 ? 0 : Text.Split('\n').Length;
    public int CodeLineCount => CodeBlocks.Aggregate(0, (total, block) => total + Lines(block).Length);

    /// Line breaks as `\n` only: a model or a paste may send `\r\n` or `\r`.
    public static string Normalized(string text) => text.Replace("\r\n", "\n").Replace("\r", "\n");

    internal static string[] Lines(string text) => text.Length == 0 ? [] : text.Split('\n');

    /// Swift's `.newlines`: U+000A to U+000D, U+0085, U+2028 and U+2029.
    internal static readonly char[] Newlines = ['\n', '\r', '\v', '\f', '\u0085', (char)0x2028, (char)0x2029];

    /// Value equality, as Swift's `Hashable` gives.
    public bool Equals(CodebaseReply? other) =>
        other is not null && Text == other.Text && CodeBlocks.SequenceEqual(other.CodeBlocks) && CutBlocks.SequenceEqual(other.CutBlocks);

    public override int GetHashCode() => HashCode.Combine(Text, CodeBlocks.Count, CutBlocks.Count);
}

/// Whether pasted text is the assistant's: it matches one of its code blocks, whole or a run of its lines, ignoring
/// indentation, trailing spaces and blank lines.
public static class CodebasePasteMatch
{
    /// Pastes shorter than this many non-blank lines only count when they are a whole block.
    public const int MinimumRunLines = 2;
    /// A paste must hold this much code, or a line with a letter or digit in it: two lines of `}` match anything.
    public const int MinimumCharacters = 40;

    public static bool Matches(string pasted, string block)
    {
        var paste = Normalized(pasted);
        var code = Normalized(block);
        if (paste.Count == 0 || code.Count == 0 || !HasContent(paste)) return false;
        if (paste.SequenceEqual(code)) return true;
        if (paste.Count < MinimumRunLines || paste.Count > code.Count) return false;
        for (var start = 0; start <= code.Count - paste.Count; start++)
            if (code.Skip(start).Take(paste.Count).SequenceEqual(paste)) return true;
        return false;
    }

    /// At least `MinimumCharacters` characters that aren't spaces, or a line with a letter or a digit in it.
    internal static bool HasContent(List<string> lines) =>
        Characters.Of(string.Concat(lines)).Count(c => !Characters.IsWhitespace(c)) >= MinimumCharacters
        || lines.Any(line => Characters.Of(line).Any(c => Characters.IsLetter(c) || Characters.IsNumber(c)));

    internal static List<string> Normalized(string text) =>
        CodebaseReply.Normalized(text).Split('\n')
            .Select(line => TrimWhitespaces(line))
            .Where(line => line.Length != 0)
            .ToList();

    /// Swift's `.whitespaces`: the space separators and the tab (not the other line-break characters).
    private static string TrimWhitespaces(string line) => line.Trim(Whitespaces);

    private static readonly char[] Whitespaces = Enumerable.Range(0, 0x10000).Select(i => (char)i)
        .Where(c => c == '\t' || CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator).ToArray();
}
