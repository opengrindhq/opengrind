namespace OpenGrind.Core;

/// Catches a talker repeating itself: a reply that says
/// the same thing as one of the interviewer's last few lines is treated as `[WAIT]`.
///
/// "The same thing" means the same key words in the same order, where key words are what's
/// left once acknowledgements, fillers, articles and short prepositions are set aside: "Okay,
/// take your time. What are you thinking about?" repeats "Take your time. What are you
/// thinking?". Word edit distance was rejected: "What's the time complexity of your solution?"
/// and "What's the space complexity of your solution?" are one word apart and are different
/// questions. Lines with fewer than `minWords` key words ("Yes.", "Right, go ahead.") are
/// legitimately repeated and never count.
///
/// The engine checks while the reply streams, so a reply that isn't a repeat loses nothing: a
/// sentence is held back only while the reply so far is still the start of a recent line, and
/// a sentence with no key words ("Okay.") is never held.
internal sealed record RepetitionGuard
{
    /// Key words of the recent lines that are long enough to count.
    public List<List<string>> Recent { get; init; }
    public int MinWords { get; init; }

    public RepetitionGuard(IEnumerable<string> recentLines, int minWords)
    {
        MinWords = minWords;
        Recent = recentLines.Select(KeyWords).Where(w => w.Count >= minWords).ToList();
    }

    /// Nothing to compare with: no check needed.
    public bool IsEmpty => Recent.Count == 0;

    /// The reply so far (its key words) could still turn out to repeat a recent line.
    public bool MightRepeat(IReadOnlyList<string> words) =>
        Recent.Any(r => r.Count >= words.Count && r.Take(words.Count).SequenceEqual(words));

    /// The whole reply repeats a recent line.
    public bool Repeats(IReadOnlyList<string> words) =>
        words.Count >= MinWords && Recent.Any(r => r.SequenceEqual(words));

    public static List<string> KeyWords(string text) =>
        text.ToLowerInvariant().Replace("’", "'").SpokenWords.Where(w => !IgnoredWords.Contains(w)).ToList();

    /// Words that don't change what a line says.
    public static readonly HashSet<string> IgnoredWords =
    [
        "okay", "ok", "right", "alright", "sure", "so", "well", "um", "uh", "er", "erm", "mm", "hm", "hmm", "mhm",
        "yeah", "got", "it", "a", "an", "the", "and", "but", "or", "then", "now", "just", "also", "really",
        "actually", "of", "to", "in", "on", "at", "for", "with", "about", "from", "by",
    ];
}
