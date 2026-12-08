namespace OpenGrind.Core;

/// The short reaction a line opens with ("I see.", "Got it.", "Okay."), kept from repeating.
///
/// 44% of the interviewer's lines in eight recorded sessions opened with "Okay"
/// at first. The prompt now asks for variety; this catches what it misses: an opener used by either of
/// the last two lines is swapped for one that wasn't. "Right." is never put in, because it
/// says the candidate is right.
public static class Openers
{
    /// Reactions a line may open with, lower-case and without punctuation.
    internal static readonly string[] Known =
    [
        "okay", "ok", "alright", "all right", "right", "mm-hm", "mm-hmm", "mhm", "hmm", "hm", "i see",
        "got it", "sure", "fair", "fair enough", "makes sense", "understood", "mm", "uh-huh",
    ];
    /// What a repeated opener becomes, in this order of preference.
    internal static readonly string[] Replacements = ["I see", "Got it", "Hmm", "Alright", "Fair enough", "Makes sense", "Okay"];

    private static readonly string[] KnownLongestFirst = Known.OrderByDescending(k => k.Length).ToArray();

    /// `sentence` (a line's first) with its opener swapped if one of `recentLines` (newest
    /// last) opened the same way within the last two lines.
    public static string Vary(string sentence, IReadOnlyList<string> recentLines)
    {
        if (Opener(sentence) is not { } found) return sentence;
        var opener = found.Word;
        var recent = recentLines.TakeLast(2).Select(Opener).Where(o => o is not null).Select(o => o!.Value.Word);
        if (!recent.Any(r => Same(r, opener))) return sentence;
        var used = recentLines.TakeLast(4).Select(Opener).Where(o => o is not null).Select(o => o!.Value.Word.ToLowerInvariant()).ToHashSet();
        var offset = recentLines.Count % Replacements.Length;
        var rotated = Replacements[offset..].Concat(Replacements[..offset]);
        var pick = rotated.FirstOrDefault(r => !used.Contains(r.ToLowerInvariant()) && !Same(r, opener));
        if (pick is null) return sentence;
        return sentence[..found.Start] + pick + sentence[(found.Start + found.Length)..];
    }

    /// The opener's words as written and their range (punctuation after it excluded).
    internal static (string Word, int Start, int Length)? Opener(string sentence)
    {
        var lead = 0;
        while (lead < sentence.Length && sentence[lead] == ' ') lead++;
        var trimmed = sentence[lead..];
        var lower = trimmed.ToLowerInvariant();
        foreach (var candidate in KnownLongestFirst)
        {
            if (!lower.StartsWith(candidate, StringComparison.Ordinal)) continue;
            var end = candidate.Length;
            // A whole word: followed by punctuation, a space or the end.
            if (end < trimmed.Length)
            {
                var next = Characters.Prefix(trimmed[end..], 1);
                if (Characters.IsLetter(next) || next == "-") continue;
            }
            return (trimmed[..end], lead, end);
        }
        return null;
    }

    /// "okay" and "ok" count as the same reaction, and so does "mm-hm", which is said "Okay"
    /// (`SpokenTextNormalizer.HumsAsOkay`).
    internal static bool Same(string a, string b)
    {
        HashSet<string>[] groups =
        [
            ["okay", "ok", "mm-hm", "mm-hmm", "mhm", "mm", "uh-huh"], ["hmm", "hm"], ["alright", "all right"],
        ];
        var x = a.ToLowerInvariant();
        var y = b.ToLowerInvariant();
        return x == y || groups.Any(g => g.Contains(x) && g.Contains(y));
    }
}
