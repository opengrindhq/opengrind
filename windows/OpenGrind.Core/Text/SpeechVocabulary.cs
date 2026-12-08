namespace OpenGrind.Core;

/// The words speech recognition is biased toward in a voice interview: the user's own
/// dictionary, the problem's vocabulary, how candidates say complexities and techniques, and the
/// identifiers in the candidate's code, most important first. Recognisers keep as many as suit
/// them (`VocabularyTerms` in OpenGrindAudio), so the order is the priority.
public static class SpeechVocabulary
{
    /// What candidates say in any coding interview, in the spoken form a recogniser hears
    /// ("O of n log n", not "O(n log n)"). Measured against `opengrind bench accuracy`; the
    /// complexities lead because they were the first recorded interview's mishearings.
    public static readonly List<string> General =
    [
        "O of n", "O of one", "O of n log n", "O of n squared", "O of log n", "n log n", "log n", "n squared",
        "time complexity", "space complexity", "linear time", "constant space", "brute force",
        "hash map", "hash set", "two pointers", "sliding window", "prefix sum", "binary search",
        "min heap", "max heap", "priority queue", "heapify", "monotonic stack", "deque",
        "BFS", "DFS", "recursion", "memoization", "dynamic programming", "bottom up", "top down",
        "base case", "greedy", "backtracking", "integer", "subarray", "amortized", "quadratic",
    ];

    /// Every term, in priority order, without duplicates (case-insensitive).
    ///
    /// - Parameters:
    ///   - dictionary: the user's own words (Settings → Voice); first, because the user listed
    ///     them knowing the recogniser gets them wrong.
    ///   - dossier: the problem's `vocabulary`.
    ///   - identifiers: names from the candidate's code (`InterviewEngine.identifiers(in:limit:)`).
    public static List<string> Terms(List<string> dictionary, List<string> dossier, List<string> identifiers)
    {
        var seen = new HashSet<string>();
        var output = new List<string>();
        foreach (var raw in dictionary.Concat(dossier).Concat(General).Concat(identifiers))
        {
            var term = raw.Trim();
            if (term.Length == 0 || !seen.Add(term.ToLowerInvariant())) continue;
            output.Add(term);
        }
        return output;
    }

    /// The user's dictionary as typed in Settings: one entry per line or comma, trimmed, inner
    /// whitespace collapsed, at most 40 characters each, duplicates (case-insensitive) dropped,
    /// at most `maximumDictionaryCount`.
    public static List<string> ParseDictionary(string text) =>
        CleanDictionary(text.Split(['\n', ',', ';']).ToList());

    public const int MaximumDictionaryCount = 100;

    /// `parseDictionary` for a list that is already split (a settings file edited by hand).
    public static List<string> CleanDictionary(List<string> entries)
    {
        var seen = new HashSet<string>();
        var output = new List<string>();
        foreach (var raw in entries)
        {
            var words = new List<string>();
            var current = new System.Text.StringBuilder();
            foreach (var ch in Characters.Of(raw))
            {
                if (Characters.IsWhitespace(ch))
                {
                    if (current.Length > 0) { words.Add(current.ToString()); current.Clear(); }
                }
                else current.Append(ch);
            }
            if (current.Length > 0) words.Add(current.ToString());
            var term = string.Join(" ", words);
            if (term.Length == 0 || Characters.Count(term) > 40
                || !Characters.Of(term).Any(c => Characters.IsLetter(c) || Characters.IsNumber(c))
                || !seen.Add(term.ToLowerInvariant())) continue;
            output.Add(term);
            if (output.Count == MaximumDictionaryCount) break;
        }
        return output;
    }
}
