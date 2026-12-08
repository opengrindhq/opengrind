using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// English words for small numbers, used where a TTS voice would otherwise say digits
/// awkwardly ("10^9" as "ten to the ninth", not "ten caret nine").
internal static class NumberWords
{
    private static readonly string[] Ones =
    [
        "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
        "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen",
    ];
    private static readonly string[] Tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];
    private static readonly Dictionary<string, string> IrregularOrdinals = new()
    {
        ["one"] = "first", ["two"] = "second", ["three"] = "third", ["five"] = "fifth", ["eight"] = "eighth",
        ["nine"] = "ninth", ["twelve"] = "twelfth",
    };

    /// "21" -> "twenty-one". Returns null outside 0...999.
    public static string? Cardinal(int n)
    {
        if (n is < 0 or > 999) return null;
        if (n < 20) return Ones[n];
        if (n < 100)
        {
            var t = Tens[n / 10];
            return n % 10 == 0 ? t : $"{t}-{Ones[n % 10]}";
        }
        var hundreds = $"{Ones[n / 100]} hundred";
        return n % 100 == 0 ? hundreds : $"{hundreds} {Cardinal(n % 100)!}";
    }

    /// "9" -> "ninth", "21" -> "twenty-first". Returns null outside 0...999.
    public static string? Ordinal(int n)
    {
        if (Cardinal(n) is not { } words) return null;
        // Only the last word changes: "twenty-one" -> "twenty-first".
        var lastStart = words.LastIndexOfAny([' ', '-']) + 1;
        var head = words[..lastStart];
        var last = words[lastStart..];
        string ordinalLast;
        if (IrregularOrdinals.TryGetValue(last, out var irregular)) ordinalLast = irregular;
        else if (last.EndsWith('y')) ordinalLast = last[..^1] + "ieth";
        else ordinalLast = last + "th";
        return head + ordinalLast;
    }
}

/// Small helpers over Regex for rewrite passes.
internal static class Rx
{
    /// Patterns are constants in this module; a bad one is a programming error.
    public static Regex Make(string pattern, RegexOptions options = RegexOptions.None) =>
        new(pattern, options | RegexOptions.CultureInvariant);

    /// Replaces every match. `transform` gets the capture groups (index 0 is the whole match; missing groups are empty).
    public static string Replace(Regex regex, string text, Func<string[], string> transform) =>
        regex.Replace(text, match =>
        {
            var groups = new string[match.Groups.Count];
            for (var i = 0; i < groups.Length; i++) groups[i] = match.Groups[i].Success ? match.Groups[i].Value : "";
            return transform(groups);
        });

    public static string Replace(Regex regex, string text, string template) => regex.Replace(text, template);

    public static bool Matches(Regex regex, string text) => regex.IsMatch(text);
}

/// Swift's `extension String` in NumberWords.swift.
internal static class NumberWordsExtensions
{
    extension(string text)
    {
        /// Words as a listener would count them: letters, digits and apostrophes.
        public List<string> SpokenWords
        {
            get
            {
                var words = new List<string>();
                var current = new System.Text.StringBuilder();
                foreach (var ch in Characters.Of(text))
                {
                    if (Characters.IsLetter(ch) || Characters.IsNumber(ch) || ch == "'" || ch == "’") current.Append(ch);
                    else if (current.Length > 0) { words.Add(current.ToString()); current.Clear(); }
                }
                if (current.Length > 0) words.Add(current.ToString());
                return words;
            }
        }

        /// Lowercased, hyphens and underscores as spaces, whitespace collapsed. Used for
        /// phrase matching that should not care about "two-pointer" vs "two pointer".
        public string MatchKey
        {
            get
            {
                var mapped = string.Concat(Characters.Of(text.ToLowerInvariant())
                    .Select(ch => ch is "-" or "_" or "‐" or "–" ? " " : ch));
                return string.Join(" ", mapped.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            }
        }

        public string Trimmed => text.Trim();

        public string CapitalizingFirstLetter()
        {
            if (text.Length == 0) return text;
            var first = Characters.Prefix(text, 1);
            return first.ToUpperInvariant() + text[first.Length..];
        }
    }
}
