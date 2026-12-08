namespace OpenGrind.Core;

/// Splits streaming text into sentences as early as it safely can, so the first sentence
/// can go to text-to-speech while the model is still writing the rest.
///
/// A boundary is a run of `.`, `!`, `?` or `…` (plus closing quotes or brackets) followed
/// by whitespace, or a newline. It does not split:
/// - inside numbers, dotted names and abbreviations with no space after the dot ("1.5", "node.next");
/// - after "e.g.", "i.e.", "vs.", "etc." and similar when the next word is lowercase;
/// - inside unclosed parentheses or brackets ("(e.g. sorted. Or not)");
/// - after a list marker at the start of a line ("1. First").
///
/// For a `.` the segmenter waits for the next non-space character before deciding, which
/// costs one streamed token; `!` and `?` followed by whitespace split immediately.
/// A sentence that grows past `softLimit` characters without a boundary is split at the
/// last clause break (comma, semicolon, colon, dash) so TTS isn't kept waiting.
public sealed record SentenceSegmenter
{
    public int SoftLimit { get; set; }
    /// Swift's `[Character]`: one text element per entry.
    private List<string> buffer = [];

    private static readonly HashSet<string> Abbreviations =
    [
        "e.g", "i.e", "eg", "ie", "vs", "etc", "approx", "cf", "mr", "mrs", "ms", "dr", "st", "no", "fig", "resp", "aka",
    ];
    private static readonly HashSet<string> Terminators = [".", "!", "?", "…"];
    private static readonly HashSet<string> Closers = ["\"", "'", ")", "]", "”", "’"];

    public SentenceSegmenter(int softLimit = 220)
    {
        SoftLimit = softLimit;
    }

    /// A copy has a buffer of its own, as a Swift struct does.
    private SentenceSegmenter(SentenceSegmenter other)
    {
        SoftLimit = other.SoftLimit;
        buffer = [.. other.buffer];
    }

    /// Adds streamed text and returns any sentences that are now complete.
    public List<string> Feed(string text)
    {
        buffer.AddRange(Characters.Of(text));
        return Drain(final: false);
    }

    /// Ends the stream and returns whatever is left as a final sentence.
    public List<string> Finish() => Drain(final: true);

    /// Words of the sentence being written that no output has carried yet: where a board tag
    /// in the middle of it sits.
    public int PendingWordCount
    {
        get
        {
            var count = 0;
            var inWord = false;
            foreach (var ch in buffer)
            {
                var space = Characters.IsWhitespace(ch);
                if (!space && !inWord) count++;
                inWord = !space;
            }
            return count;
        }
    }

    private string Text(int start, int end) => string.Concat(buffer.GetRange(start, end - start));

    private List<string> Drain(bool final)
    {
        var output = new List<string>();
        while (true)
        {
            var boundary = NextBoundary(final);
            if (boundary is { } split)
            {
                Emit(Text(0, split.End), output);
                buffer.RemoveRange(0, split.Resume);
                continue;
            }
            if (final)
            {
                Emit(Text(0, buffer.Count), output);
                buffer.Clear();
            }
            else if (buffer.Count > SoftLimit && SoftCut() is { } cut)
            {
                Emit(Text(0, cut), output);
                buffer.RemoveRange(0, cut);
                continue;
            }
            return output;
        }
    }

    private static void Emit(string sentence, List<string> output)
    {
        var s = sentence.Trimmed;
        if (s.Length > 0) output.Add(s);
    }

    /// The sentence is `buffer[..<End]`; drop `Resume` characters before continuing. Null is Swift's `.undecided` and
    /// `.none`, which the caller treats alike.
    private (int End, int Resume)? NextBoundary(bool final)
    {
        var depth = 0;
        var i = 0;
        var n = buffer.Count;
        while (i < n)
        {
            var ch = buffer[i];
            if (ch == "\n") return (i, i + 1);
            if (ch is "(" or "[") depth += 1;
            if (ch is ")" or "]" && depth > 0) depth -= 1;
            if (!Terminators.Contains(ch)) { i += 1; continue; }

            // Consume the whole terminator run and any closing quotes/brackets.
            var j = i;
            while (j < n && Terminators.Contains(buffer[j])) j += 1;
            while (j < n && Closers.Contains(buffer[j]))
            {
                if (buffer[j] is ")" or "]" && depth > 0) depth -= 1;
                j += 1;
            }
            if (j >= n) return null;
            if (!Characters.IsWhitespace(buffer[j])) { i = j; continue; }
            if (depth > 0) { i = j; continue; }

            var isDotOnly = true;
            for (var r = i; r < j; r++) if (!(buffer[r] == "." || Closers.Contains(buffer[r]))) isDotOnly = false;
            if (isDotOnly)
            {
                if (IsListMarker(i) || IsAbbreviation(i, mustBeFinal: true)) { i = j; continue; }
                // A dot needs to see the next word: a lowercase continuation means it wasn't an ending.
                var k = j;
                while (k < n && Characters.IsWhitespace(buffer[k]) && buffer[k] != "\n") k += 1;
                if (k >= n) return null;
                if (buffer[k] != "\n" && Characters.IsLowercase(buffer[k])) { i = j; continue; }
                if (IsAbbreviation(i, mustBeFinal: false) && buffer[k] != "\n" && !Characters.IsUppercase(buffer[k])) { i = j; continue; }
            }
            return (j, j);
        }
        return null;
    }

    /// The word right before position `dot` (exclusive), lowercased, with inner dots kept.
    private string Word(int dot)
    {
        var s = dot;
        while (s > 0 && (Characters.IsLetter(buffer[s - 1]) || buffer[s - 1] == ".")) s -= 1;
        return Text(s, dot).ToLowerInvariant();
    }

    private static readonly HashSet<string> NeverFinal = ["e.g", "i.e", "eg", "ie", "vs", "cf", "approx"];

    /// "e.g." and "i.e." never end a sentence; others ("etc.") only before a capital.
    private bool IsAbbreviation(int dot, bool mustBeFinal)
    {
        var w = Word(dot);
        if (!Abbreviations.Contains(w)) return false;
        return !mustBeFinal || NeverFinal.Contains(w);
    }

    /// "1." or "12." alone at the start of a line is a list marker, not a sentence.
    private bool IsListMarker(int dot)
    {
        var s = dot;
        while (s > 0 && Characters.IsNumber(buffer[s - 1])) s -= 1;
        if (!(s < dot && dot - s <= 2)) return false;
        var k = s;
        while (k > 0 && buffer[k - 1] is " " or "\t") k -= 1;
        return k == 0 || buffer[k - 1] == "\n";
    }

    /// Where to cut an over-long sentence: after the last clause break, else the last space.
    private int? SoftCut()
    {
        const int minimum = 40;
        int? lastSpace = null;
        for (var i = buffer.Count - 1; i >= minimum; i--)
        {
            if (buffer[i] != " ") continue;
            var prev = buffer[i - 1];
            if (prev is "," or ";" or ":" or "—" or "–") return i;
            lastSpace ??= i;
        }
        return lastSpace;
    }
}
