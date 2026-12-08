using System.Text;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// Big-O as speech recognition hears it, written back as notation before anything reads it.
///
/// Parakeet hears "O of n" as "often" and "O of 1" as "of one" ("time complexity is often",
/// "often squared", "space complexity is of one": recorded interviews). The talker's
/// prompt says so, and Haiku still argued with a correct answer, so the text is fixed first.
///
/// The rules only fire where big-O is meant, because "often" is an ordinary word too:
/// - "O of …" (said right) is always notation: "O of n log n" → O(n log n).
/// - "often" followed by squared, cubed or log is always O(n…): "often squared" → O(n²).
/// - Bare "often", "of one", "of n", "over 1", "is login", "OFN", "Oven" and "O1" only after a linking word (is,
///   be, in, and, takes…) in an utterance that talks about time, space or complexity: "space
///   complexity is often" → O(n), but not "I often forget", "how often", "that happens often".
/// - "n login", "n log in" and "an login" are always "n log n" ("cost of n login" in a recorded session,
///   31 Oct): nobody says "n login" meaning a sign-in.
/// - After an interviewer line that asked about cost ("what would each add cost?", "the time
///   complexity?", "how fast…"), the answer is about complexity: the cue above holds, its first
///   word counts as linked ("Of one." → O(1), "Login, because…" → O(log n)), and "login" or "log in"
///   elsewhere is "log n" ("uh, login I think" → "uh, log n I think").
/// "log in" stays a sign-in where it reads like one: after I, you, to, the, a… ("I'll log in", "the
/// login page") or before again, page, screen… ("log in again").
/// tools/stt-bench has the cases and the traps; `opengrind bench accuracy --rewrite` scores them.
public static class ComplexityPhrases
{
    /// `question`: the interviewer's last line, which may make a short answer about complexity
    /// ("what would each add cost?" → "Login." is log n).
    public static string Rewrite(string text, string? after = null)
    {
        var tokens = Tokenize(text);
        if (tokens.Count == 0) return text;
        var words = tokens.Select(t => t.Word).ToList();
        var asked = after is { } question && AsksAboutCost(question);
        var cue = asked || words.Any(w => CueWords.Contains(w)) || words.Any(w => w.StartsWith("complexit", StringComparison.Ordinal));

        var replacements = new List<(int Start, int End, string With)>();
        var i = 0;
        while (i < words.Count)
        {
            if (Match(i, words, cue, asked) is { } m)
            {
                var start = i;
                if (start > 0 && words[start - 1] == "big") start -= 1;
                replacements.Add((tokens[start].Start, tokens[m.End - 1].End, $"O({m.Expression})"));
                i = m.End;
            }
            else if (LogN(i, words, asked) is { } n)
            {
                var capital = char.IsUpper(text[tokens[i].Start]);
                replacements.Add((tokens[i].Start, tokens[n.End - 1].End,
                                  capital ? n.Expression[..1].ToUpperInvariant() + n.Expression[1..] : n.Expression));
                i = n.End;
            }
            else
            {
                i += 1;
            }
        }
        var result = new StringBuilder(text);
        for (var k = replacements.Count - 1; k >= 0; k--)
        {
            var r = replacements[k];
            result.Remove(r.Start, r.End - r.Start).Insert(r.Start, r.With);
        }
        return result.ToString();
    }

    // MARK: - Matching

    /// A big-O phrase starting at `i`: where it ends (exclusive) and its expression.
    private static (int End, string Expression)? Match(int i, List<string> words, bool cue, bool asked)
    {
        var w = words[i];
        // The first word of an answer to a cost question is linked too ("Of one.", "Login.").
        var linked = i > 0 ? LinkWords.Contains(words[i - 1]) : asked;
        // "O of …", said right.
        if (w == "o" && i + 1 < words.Count && words[i + 1] == "of" && Expression(i + 2, words, anIsN: true) is { } said)
        {
            return said;
        }
        // "O1", "O(1)", "OO1", "001".
        if (OneWords.Contains(w) && cue) return (i + 1, "1");
        // "over 1", "over an": O of, heard as a word.
        if (w == "over" && cue && linked && Expression(i + 1, words, anIsN: true) is { } over) return over;
        // "is login": O of log n. Not after "to" ("wants me to login"), and "log in" in two words
        // only in an answer to a cost question ("sign up and log in" is a sign-in).
        var before = i > 0 ? words[i - 1] : "";
        if (cue && linked && before != "to" && LogIn(i, words) is { } length && (length == 1 || (asked && before != "and")))
        {
            return Tail(i + length, words, ["log", "n"]);
        }
        // "often", "ofn", "oven": O of n, maybe with a tail ("often squared", "often log k").
        if (MisheardOfN.Contains(w))
        {
            if (Tail(i + 1, words, ["n"], anIsN: true) is { } tailed && tailed.End > i + 1) return tailed;
            if (!(cue && linked)) return null;
            return (i + 1, "n");
        }
        // "of one", "of n", "of n log n": the O dropped.
        if (w == "of" && cue && linked && Expression(i + 1, words) is { } dropped) return dropped;
        return null;
    }

    /// A spoken expression: "n", "one", "log k", "n log n", "n squared", "n times k".
    /// `anIsN`: "an" is heard for "n" right after "O of" ("O of an extra space").
    private static (int End, string Expression)? Expression(int start, List<string> words, bool anIsN = false)
    {
        if (start >= words.Count) return null;
        var w = words[start];
        if (w == "one" || w == "1") return (start + 1, "1");
        if (LogIn(start, words) is { } length) return Tail(start + length, words, ["log", "n"]);
        if (w == "log" && start + 1 < words.Count && IsVariable(words[start + 1], anIsN))
        {
            return Tail(start + 2, words, ["log", Variable(words[start + 1])], anIsN);
        }
        if (IsVariable(w, anIsN)) return Tail(start + 1, words, [Variable(w)], anIsN);
        return null;
    }

    private static bool IsVariable(string w, bool anIsN) => Variables.Contains(w) || (anIsN && w == "an");
    private static string Variable(string w) => w == "an" ? "n" : w;

    /// Continues an expression with what may follow a variable: squared, cubed, log x, login,
    /// times or into y, plus y.
    private static (int End, string Expression)? Tail(int start, List<string> words, List<string> @base, bool anIsN = false)
    {
        var parts = new List<string>(@base);
        var j = start;
        while (j < words.Count && parts.Count < 8)
        {
            var w = words[j];
            if (w == "squared" || w == "square")
            {
                parts[^1] += "²"; j += 1;
            }
            else if (w == "cubed" || w == "cube")
            {
                parts[^1] += "³"; j += 1;
            }
            else if (LogIn(j, words) is { } length)
            {
                parts.AddRange(["log", "n"]); j += length;
            }
            else if (w == "log" && j + 1 < words.Count && IsVariable(words[j + 1], anIsN))
            {
                parts.AddRange(["log", Variable(words[j + 1])]); j += 2;
            }
            else if ((w == "times" || w == "into") && j + 1 < words.Count && Variables.Contains(words[j + 1]))
            {
                parts[^1] += "·" + words[j + 1]; j += 2;
            }
            else if (w == "plus" && j + 1 < words.Count && Variables.Contains(words[j + 1]))
            {
                parts.AddRange(["+", words[j + 1]]); j += 2;
            }
            else
            {
                break;
            }
        }
        return (j, string.Join(" ", parts));
    }

    /// "login" or "log in" at `j` heard for "log n": how many words it takes, or nil where it
    /// reads as a sign-in ("log in again", "login page").
    private static int? LogIn(int j, List<string> words)
    {
        int length;
        if (words[j] == "login")
        {
            length = 1;
        }
        else if (words[j] == "log" && j + 1 < words.Count && words[j + 1] == "in")
        {
            length = 2;
        }
        else
        {
            return null;
        }
        if (j + length < words.Count && SignInAfter.Contains(words[j + length])) return null;
        return length;
    }

    /// Log n said without the O, written as words: "n login" anywhere, and "login" alone in an
    /// answer to a cost question.
    private static (int End, string Expression)? LogN(int i, List<string> words, bool asked)
    {
        if ((words[i] == "n" || words[i] == "an") && i + 1 < words.Count && LogIn(i + 1, words) is { } length)
        {
            return (i + 1 + length, "n log n");
        }
        if (asked && (i == 0 || !SignInBefore.Contains(words[i - 1])) && LogIn(i, words) is { } alone)
        {
            return (i + alone, "log n");
        }
        return null;
    }

    /// Whether the interviewer's line asked what something costs: "what would each add cost?",
    /// "and the time complexity?", "how fast is that?", "can we beat O(n log n)?".
    internal static bool AsksAboutCost(string line)
    {
        if (BigONotation.IsMatch(line)) return true;
        var words = Tokenize(line).Select(t => t.Word).ToList();
        for (var k = 0; k < words.Count; k++)
        {
            var w = words[k];
            if (AskWords.Contains(w) || w.StartsWith("complexit", StringComparison.Ordinal)) return true;
            if (k <= 0) continue;
            if (w == "time" && new[] { "much", "running", "run", "total", "overall" }.Contains(words[k - 1])) return true;
            if (w == "o" && words[k - 1] == "big") return true;
        }
        return false;
    }

    // MARK: - Words

    private static readonly Regex BigONotation = Rx.Make(@"\bO\(");
    private static readonly HashSet<string> MisheardOfN = ["often", "ofn", "oven"];
    private static readonly HashSet<string> OneWords = ["o1", "o(1)", "oo1", "001"];
    private static readonly HashSet<string> Variables = ["n", "k", "m", "v", "e", "h", "w"];
    /// Words that put the utterance about cost.
    private static readonly HashSet<string> CueWords =
    [
        "time", "space", "runtime", "memory", "linear", "quadratic", "constant", "logarithmic",
        "big", "worst", "average", "amortized", "bound", "cost", "costs", "per", "each", "operation", "operations",
    ];
    /// Words in the interviewer's line that ask for a complexity. Not "time" alone ("take your
    /// time"): only "how much time", "running time".
    private static readonly HashSet<string> AskWords =
    [
        "cost", "costs", "costly", "expensive", "runtime", "memory", "space", "fast", "faster", "slow", "slower",
        "efficient", "efficiency", "scale", "scales", "linear", "quadratic", "logarithmic", "amortized",
    ];
    /// Before "log in" that is a sign-in: "I'll log in", "to log in", "the login page", "sign up and log in".
    private static readonly HashSet<string> SignInBefore =
    [
        "i", "you", "we", "they", "he", "she", "i'll", "you'll", "we'll", "they'll", "i'd", "you'd", "we'd", "i'm",
        "let's", "can", "could", "should", "will", "would", "must", "might", "can't", "cannot", "don't", "didn't",
        "doesn't", "won't", "to", "and", "or", "the", "a", "your", "my", "our", "their", "his", "her", "user", "users",
        "user's", "please", "after", "before", "on", "at", "during", "until",
    ];
    /// After "login" or "log in" that is a sign-in: "log in again", "the login page".
    private static readonly HashSet<string> SignInAfter =
    [
        "again", "page", "pages", "screen", "screens", "flow", "form", "button", "credentials", "details", "info",
        "service", "server", "endpoint", "api", "request", "requests", "token", "tokens", "session", "sessions",
        "system", "attempt", "attempts", "window", "prompt", "link", "error", "errors", "issue", "issues",
        "problem", "problems", "id", "name", "username", "password",
    ];
    /// What comes right before a complexity said as a value: "is often", "in O of n",
    /// "complexity often", "and of one".
    private static readonly HashSet<string> LinkWords =
    [
        "is", "be", "was", "were", "becomes", "become", "it's", "its", "that's", "thats", "in", "and",
        "both", "also", "still", "just", "only", "takes", "take", "costs", "cost", "gives", "get", "gets",
        "to", "from", "stays", "remains", "than", "complexity", "complexities", "space", "time", "runtime",
        "memory", "probably", "basically", "actually",
    ];

    // MARK: - Tokens

    /// A word, and where it sits in the text (UTF-16 offsets, `End` exclusive).
    private readonly record struct Token(string Word, int Start, int End);

    private static readonly Regex WordPattern = Rx.Make("[A-Za-z0-9]+(?:['’][A-Za-z]+)?(?:\\(1\\))?");

    private static List<Token> Tokenize(string text) =>
        WordPattern.Matches(text)
            .Select(m => new Token(m.Value.ToLowerInvariant().Replace("’", "'"), m.Index, m.Index + m.Length))
            .ToList();
}
