using System.Text;

namespace OpenGrind.Core;

/// How the leak check reads text: the words a listener
/// hears, each reduced to a base form, compared as whole words. Interviewer sentences,
/// `neverReveal` phrases, hint texts and the candidate's words all go through it:
///
/// - identifiers split the way the voice says them: `MinPriorityQueue` is "min priority queue";
/// - plural and verb endings and British spellings folded: "pointers", "swapping", "memoisation";
/// - a few spoken abbreviations expanded: "DP" is "dynamic programming", "max" is "maximum";
/// - articles, possessives and demonstratives ignored;
/// - small numbers as words: "1 coin" is "one coin".
///
/// Whole words on both sides: "top k" doesn't match "top key", nor "hash set" "rehash setting".
internal static class LeakWords
{
    /// The folded words of `text`.
    public static List<string> Of(string text)
    {
        var words = new List<string>();
        foreach (var token in Tokens(SpokenTextNormalizer.Identifiers(text)))
        {
            if (Ignored.Contains(token)) continue;
            foreach (var word in Expand(token)) words.Add(Fold(word));
        }
        return words;
    }

    /// `phrase` occurs in `words` as a run of whole words.
    public static bool Contains(IReadOnlyList<string> words, IReadOnlyList<string> phrase)
    {
        if (phrase.Count == 0 || phrase.Count > words.Count) return false;
        for (var start = 0; start <= words.Count - phrase.Count; start++)
        {
            var all = true;
            for (var offset = 0; offset < phrase.Count; offset++)
            {
                if (words[start + offset] != phrase[offset]) { all = false; break; }
            }
            if (all) return true;
        }
        return false;
    }

    // MARK: - Words

    /// Lowercased runs of letters and digits. An apostrophe inside a word is dropped, and a
    /// possessive with it: "Kadane's" is "kadane", "don't" is "dont".
    public static List<string> Tokens(string text)
    {
        var tokens = new List<string>();
        var current = new StringBuilder();
        void Flush()
        {
            var word = current.ToString();
            current.Clear();
            if (word.EndsWith("'s", StringComparison.Ordinal)) word = word[..^2];
            word = word.Replace("'", "");
            if (word.Length > 0) tokens.Add(word);
        }
        foreach (var ch in Characters.Of(text.ToLowerInvariant()))
        {
            if (Characters.IsLetter(ch) || Characters.IsNumber(ch)) current.Append(ch);
            else if ((ch == "'" || ch == "’") && current.Length > 0) current.Append('\'');
            else Flush();
        }
        Flush();
        return tokens;
    }

    /// Words that only point at a noun. Ignoring them makes "order of the loops" match "order
    /// of your loops" and "order of loops".
    public static readonly HashSet<string> Ignored =
    [
        "a", "an", "the", "this", "that", "these", "those", "my", "your", "our", "their", "its", "his", "her",
    ];

    /// Spoken short forms of words a `neverReveal` phrase spells out. Only forms an interviewer says aloud and that mean
    /// nothing else in an interview.
    public static readonly Dictionary<string, string[]> Abbreviations = new()
    {
        ["dp"] = ["dynamic", "programming"],
        ["bfs"] = ["breadth", "first", "search"],
        ["dfs"] = ["depth", "first", "search"],
        ["bst"] = ["binary", "search", "tree"],
        ["min"] = ["minimum"], ["minima"] = ["minimum"],
        ["max"] = ["maximum"], ["maxima"] = ["maximum"],
        ["memo"] = ["memoize"],
    };

    private static IEnumerable<string> Expand(string token)
    {
        if (Characters.Of(token).All(Characters.IsNumber) && int.TryParse(token, out var n) && NumberWords.Cardinal(n) is { } words)
        {
            return words.Split([' ', '-'], StringSplitOptions.RemoveEmptyEntries);
        }
        if (Abbreviations.TryGetValue(Fold(token), out var expanded)) return expanded;
        return [token];
    }

    // MARK: - Folding

    private static readonly (string British, string American)[] BritishSpellings =
        [("isation", "ization"), ("ising", "izing"), ("ised", "ized"), ("ises", "izes"), ("ise", "ize")];

    /// A light stemmer, the same for every text it reads, so two forms of a word meet at one
    /// base: "memoize", "memoises", "memoization" and "memoized" are all "memoiz"; "swapping"
    /// and "swaps" are "swap"; "moving" and "move" are "mov". Not a dictionary: some
    /// forms stay apart ("use" and "using"), which only lets a sentence through.
    public static string Fold(string word)
    {
        // ASCII letters only, so a character is a UTF-16 unit from here on.
        if (word.Length < 4 || !word.All(c => c < 128 && char.IsLetter(c))) return word;
        var w = word;
        // British spellings, then the noun: "memoisation" → "memoization" → "memoize".
        foreach (var (british, american) in BritishSpellings)
        {
            if (w.EndsWith(british, StringComparison.Ordinal) && w.Length > british.Length + 2)
            {
                w = w[..^british.Length] + american;
                break;
            }
        }
        if (w.EndsWith("ization", StringComparison.Ordinal)) w = w[..^7] + "ize";
        // Plurals and third person: "queries" → "query", "loops" → "loop"; not "class", "plus", "axis".
        if (w.EndsWith("ies", StringComparison.Ordinal) && w.Length >= 5)
        {
            w = w[..^3] + "y";
        }
        else if (w.EndsWith('s') && !w.EndsWith("ss", StringComparison.Ordinal) && !w.EndsWith("us", StringComparison.Ordinal)
                 && !w.EndsWith("is", StringComparison.Ordinal))
        {
            w = w[..^1];
        }
        // -ing and -ed, keeping at least three letters with a vowel: "string", "thing" and "need" stay.
        foreach (var suffix in new[] { "ing", "ed" })
        {
            if (!w.EndsWith(suffix, StringComparison.Ordinal)) continue;
            var stem = w[..^suffix.Length];
            if (stem.Length >= 3 && stem.Any(c => "aeiouy".Contains(c))) w = Undoubled(stem);
            break;
        }
        // A final e, so "move" meets "moving" and "size" meets "sizes".
        if (w.Length >= 4 && w.EndsWith('e')) w = w[..^1];
        return w;
    }

    /// "swapp" → "swap", "runn" → "run"; not "add", "fill", "pass" or "buzz", whose doubles are their own.
    private static string Undoubled(string stem)
    {
        if (stem.Length < 4) return stem;
        var last = stem[^1];
        if (stem[^2] != last || !"bgmnprt".Contains(last)) return stem;
        return stem[..^1];
    }
}
