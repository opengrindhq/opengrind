using System.Text;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// Rewrites code-flavoured text into words a TTS voice says the way an engineer would
///: `O(n log n)` → "O of n log n",
/// `nums[i] + nums[j]` → "nums of i plus nums of j", `1e9+7` → "ten to the ninth plus seven",
/// `maxProfit` → "max profit". "Hmm" is left out and "Mm-hm" is said "Okay": no voice says
/// either as the sound it is.
///
/// Words voices get wrong ("ID", "a read replica", "300ms") are said as `formats/pronunciation.json` says.
///
/// The transcript keeps the written form; only the text sent to TTS is normalised.
/// Rules are conservative in ordinary prose (a hyphen is a minus only next to a single
/// letter or a short index name) and aggressive inside expressions (inside `O(...)`,
/// brackets and call arguments, every operator is spoken).
public sealed record SpokenTextNormalizer
{
    private readonly Pronunciation pronunciation;

    public SpokenTextNormalizer() { pronunciation = Pronunciation.Shared; }

    public string Normalize(string text)
    {
        var s = text.Replace("`", "");
        s = WithoutThinkingSounds(s);
        s = HumsAsOkay(s);
        s = UnicodeSymbols(s);
        s = Rx.Replace(CPlusPlus, s, "C plus plus");
        s = Rx.Replace(CSharp, s, "C sharp");
        // formats/pronunciation.json: units and respellings before the code rules, so "TB/day" isn't
        // "TB over day" and "NoSQL" isn't split; acronyms and homographs after, so "user_id" is said as "user ID".
        s = pronunciation.Numbers(s);
        s = pronunciation.Respelled(s);
        s = RewriteCode(s, expression: false);
        s = pronunciation.Words(s);
        return Cleanup(s);
    }

    /// The shared pipeline. `expression` is true inside O(...), brackets and arguments.
    private string RewriteCode(string text, bool expression)
    {
        // Big-O first: its contents are rewritten as an expression, and later passes must
        // not consume its parentheses.
        var s = BigO(text);
        s = Scientific(s);
        s = Powers(s);
        s = Indexing(s);
        s = Calls(s);
        s = EmptyLiterals(s);
        s = Operators(s, expression);
        s = Identifiers(s);
        return s;
    }

    private string Expression(string text) => Cleanup(RewriteCode(text, expression: true));

    // MARK: - Numbers

    private static readonly Regex CPlusPlus = Rx.Make(@"\bC\+\+");
    private static readonly Regex CSharp = Rx.Make(@"\bC#");
    private static readonly Regex ScientificNotation = Rx.Make(@"\b(\d+(?:\.\d+)?)[eE]([+-]?\d{1,3})\b");
    /// `base^exp`, `base**exp` or `base^(exp)`: parentheses around the exponent only in pairs.
    private static readonly Regex Power = Rx.Make(@"\b([A-Za-z_][A-Za-z0-9_]*|\d+)\s*(?:\^|\*\*)\s*(?:\((-?[A-Za-z0-9_]+)\)|(-?[A-Za-z0-9_]+))");
    private static readonly Regex PlusSmallNumber = Rx.Make(@"(\bten to the (?:minus )?[a-z]+(?:-[a-z]+)?)\s*\+\s*(\d{1,3})\b");

    private static int? Int(string text) => int.TryParse(text, System.Globalization.NumberStyles.AllowLeadingSign,
        System.Globalization.CultureInfo.InvariantCulture, out var n) ? n : null;

    /// "1e9" → "ten to the ninth", "2.5e5" → "2.5 times ten to the fifth".
    internal static string Scientific(string s)
    {
        var rewritten = Rx.Replace(ScientificNotation, s, g =>
        {
            if (Int(g[2]) is not { } exp) return g[0];
            var power = TenToThe(exp);
            return g[1] == "1" ? power : $"{g[1]} times {power}";
        });
        return Rx.Replace(PlusSmallNumber, rewritten, g =>
            $"{g[1]} plus {NumberWords.Cardinal(Int(g[2]) ?? 0) ?? g[2]}");
    }

    private static string TenToThe(int exp)
    {
        if (exp < 0) return $"ten to the minus {NumberWords.Cardinal(-exp) ?? (-exp).ToString()}";
        return $"ten to the {NumberWords.Ordinal(exp) ?? exp.ToString()}";
    }

    /// "n^2" → "n squared", "10^9" → "ten to the ninth", "2^n" → "two to the n".
    internal static string Powers(string s)
    {
        var rewritten = Rx.Replace(Power, s, g =>
        {
            var baseText = g[1];
            var exp = g[2].Length == 0 ? g[3] : g[2];
            var baseWord = (Int(baseText) is { } b ? NumberWords.Cardinal(b) : null) ?? baseText;
            if (Int(exp) is { } e)
            {
                if (baseText == "10" && e >= 3) return TenToThe(e);
                if (e == 2) return $"{baseWord} squared";
                if (e == 3) return $"{baseWord} cubed";
                if (e < 0) return $"{baseWord} to the minus {NumberWords.Cardinal(-e) ?? (-e).ToString()}";
                return $"{baseWord} to the {NumberWords.Ordinal(e) ?? exp}";
            }
            return $"{baseWord} to the {exp}";
        });
        return Rx.Replace(PlusSmallNumber, rewritten, g =>
            $"{g[1]} plus {NumberWords.Cardinal(Int(g[2]) ?? 0) ?? g[2]}");
    }

    // MARK: - Big-O, indexing, calls

    private static readonly Dictionary<string, string> ComplexityNames = new() { ["O"] = "O", ["Θ"] = "theta", ["Ω"] = "omega" };

    /// "O(n log n)" → "O of n log n". Handles nested parentheses: "O(n log(n))".
    internal string BigO(string s)
    {
        var chars = Characters.Of(s);
        var output = new StringBuilder();
        var i = 0;
        while (i < chars.Count)
        {
            var ch = chars[i];
            var boundary = i == 0 || !(Characters.IsLetter(chars[i - 1]) || Characters.IsNumber(chars[i - 1]) || chars[i - 1] == "_");
            if (ComplexityNames.TryGetValue(ch, out var name) && boundary && i + 1 < chars.Count && chars[i + 1] == "("
                && MatchingParen(chars, i + 1) is { } close)
            {
                var inner = string.Concat(chars.GetRange(i + 2, close - (i + 2)));
                output.Append($"{name} of {Expression(inner)}");
                i = close + 1;
                continue;
            }
            output.Append(ch);
            i += 1;
        }
        return output.ToString();
    }

    private static int? MatchingParen(List<string> chars, int open)
    {
        var depth = 0;
        for (var i = open; i < chars.Count; i++)
        {
            if (chars[i] == "(") depth += 1;
            if (chars[i] == ")") { depth -= 1; if (depth == 0) return i; }
        }
        return null;
    }

    private static readonly Regex Indexed = Rx.Make(@"\b([A-Za-z_][A-Za-z0-9_]*)((?:\[[^\[\]]*\])+)");
    private static readonly Regex BracketGroup = Rx.Make(@"\[([^\[\]]*)\]");

    /// "arr[i]" → "arr of i", "grid[r][c]" → "grid of r, c", "int[]" → "int array".
    internal string Indexing(string s)
    {
        var current = s;
        for (var pass = 0; pass < 4; pass++)   // innermost brackets first: "a[b[i]]" needs two passes
        {
            var next = Rx.Replace(Indexed, current, g =>
            {
                var parts = BracketGroup.Matches(g[2]).Select(m => m.Groups[1].Value.Trimmed).ToList();
                if (parts.Any(p => p.Length == 0)) return $"{g[1]} array";
                return $"{g[1]} of {string.Join(", ", parts.Select(Expression))}";
            });
            if (next == current) break;
            current = next;
        }
        return current;
    }

    private static readonly Regex Call = Rx.Make(@"\b([A-Za-z_][A-Za-z0-9_]*)\(([^()]*)\)");

    /// "len(nums)" → "length of nums", "max(a, b)" → "max of a and b", "item(s)" → "items".
    internal string Calls(string s)
    {
        var current = s;
        for (var pass = 0; pass < 4; pass++)   // innermost calls first: "max(a, len(b))"
        {
            var next = Rx.Replace(Call, current, g =>
            {
                var name = g[1];
                var inner = g[2].Trimmed;
                if ((inner == "s" || inner == "es") && name.All(char.IsLetter)) return name + inner;
                var args = SplitArguments(inner).Select(Expression).ToList();
                string spokenName;
                switch (name.ToLowerInvariant())
                {
                    case "sqrt": spokenName = "square root"; break;
                    case "abs": spokenName = "absolute value"; break;
                    case "len": spokenName = "length"; break;
                    case "log" or "log2" or "ln":
                        if (args.Count == 1 && !args[0].Contains(' ')) return $"log {args[0]}";
                        spokenName = "log";
                        break;
                    default: spokenName = name; break;
                }
                return args.Count switch
                {
                    0 => spokenName,
                    1 => $"{spokenName} of {args[0]}",
                    2 => $"{spokenName} of {args[0]} and {args[1]}",
                    _ => $"{spokenName} of {string.Join(", ", args.Take(args.Count - 1))}, and {args[^1]}",
                };
            });
            if (next == current) break;
            current = next;
        }
        return current;
    }

    private static List<string> SplitArguments(string inner)
    {
        if (inner.Length == 0) return [];
        return inner.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(a => a.Trimmed).Where(a => a.Length > 0).ToList();
    }

    private static readonly Regex EmptyList = Rx.Make(@"(?<![\w\]])\[\](?!\w)");
    private static readonly Regex EmptyMap = Rx.Make(@"(?<![\w}])\{\}(?!\w)");
    private static readonly Regex EmptyString = Rx.Make(@"(?<!\w)""""(?!\w)");

    internal static string EmptyLiterals(string s)
    {
        var r = Rx.Replace(EmptyList, s, "an empty list");
        r = Rx.Replace(EmptyMap, r, "an empty map");
        return Rx.Replace(EmptyString, r, "an empty string");
    }

    // MARK: - Operators

    private sealed class Rule(string pattern, string template)
    {
        public Regex Regex { get; } = Rx.Make(pattern);
        public string Template { get; } = template;
    }

    /// Applied in order in both modes. Multi-character operators come first.
    private static readonly Rule[] OperatorRules =
    [
        new(@"(?<=\w)\+\+", " plus plus"),
        new(@"(?<=\w)--(?![\w-])", " minus minus"),
        new(@"\s*!==?\s*", " not equal to "),
        new(@"\s*===?\s*", " equals "),
        new(@"\s*<=\s*", " less than or equal to "),
        new(@"\s*>=\s*", " greater than or equal to "),
        new(@"\s*(?:->|=>)\s*", " arrow "),
        new(@"\s*&&\s*", " and "),
        new(@"\s*\|\|\s*", " or "),
        new(@"\s*\+=\s*", " plus equals "),
        new(@"\s*-=\s*", " minus equals "),
        new(@"\s*\*=\s*", " times equals "),
        new(@"\s*<<\s*", " shift left "),
        new(@"\s*>>\s*", " shift right "),
        new(@"\s+//\s+", " floor divided by "),
        new(@"\s+=\s+", " equals "),
        new(@"\s+<\s+", " less than "),
        new(@"\s+>\s+", " greater than "),
        new(@"\s+\+\s+", " plus "),
        new(@"(?<=[a-z0-9\])])\+(?=[a-z0-9(])", " plus "),
        new(@"(?<=[\w)\]])\s*\*\s*(?=[\w(])", " times "),
        new(@"(?<=\d)%", " percent"),
        new(@"(?<=\w)\s*%\s*(?=\w)", " mod "),
        new(@"\b([a-z]|\d+)\s*/\s*(\d+|[a-z])\b", "$1 over $2"),
        new(@"(?<=[\w)\]])\s+/\s+(?=[\w(])", " over "),
        new(@"\s+&\s+", " and "),
        new(@"#\s*of\b", "number of"),
        new(@"~\s*(?=\d)", "about "),
    ];

    /// Hyphens in prose: a minus only after a single letter or a short index name.
    private static readonly Rule[] ProseRules =
    [
        new(@"\b(\d+)\s?[-–]\s?(\d+)\b", "$1 to $2"),
        new(@"\b([a-z]|mid|len|lo|hi|left|right|end|start|size)\s*-\s*(\d+|[a-z])\b", "$1 minus $2"),
        new(@"\b(squared|cubed|to the [a-z]+(?:-[a-z]+)?)\s+-\s+(\d+)\b", "$1 minus $2"),
        new(@"(?<![\w)\]])-(?=\d)", "minus "),
    ];

    /// Inside expressions every hyphen between operands is a minus, and "n!" is factorial.
    private static readonly Rule[] ExpressionRules =
    [
        new(@"(?<=[\w)\]])\s*-\s*(?=[\w(])", " minus "),
        new(@"(?<![\w)\]])-(?=[\w(])", "minus "),
        new(@"(?<=\w)!", " factorial"),
    ];

    internal static string Operators(string s, bool expression)
    {
        var r = s;
        foreach (var rule in OperatorRules) r = Rx.Replace(rule.Regex, r, rule.Template);
        foreach (var rule in expression ? ExpressionRules : ProseRules) r = Rx.Replace(rule.Regex, r, rule.Template);
        return r;
    }

    // MARK: - Identifiers

    private static readonly Regex Dotted = Rx.Make(@"\b([a-z_][a-z0-9_]+)\.([a-z_][a-z0-9_]+)\b(?!\()");
    private static readonly Regex Snake = Rx.Make(@"\b_*[A-Za-z][A-Za-z0-9]*(?:_+[A-Za-z0-9]+)+_*\b");
    private static readonly Regex CamelCandidate = Rx.Make(@"\b[A-Za-z][A-Za-z0-9]*(?:[a-z0-9][A-Z]|[A-Z][A-Z][a-z])[A-Za-z0-9]*\b");
    private static readonly Regex PluralAcronym = Rx.Make(@"^[A-Z]{2,}s$");
    private static readonly Regex CamelBoundary = Rx.Make(@"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])");
    private static readonly HashSet<string> KeepAsIs =
    [
        "JavaScript", "TypeScript", "GitHub", "YouTube", "PowerPoint", "iPhone", "iPad", "macOS", "iOS",
        "OpenAI", "ChatGPT", "PyTorch", "NumPy", "LinkedIn",
    ];

    /// "node.next" → "node dot next", "max_profit" → "max profit", "isValidBST" → "is valid BST".
    internal static string Identifiers(string s)
    {
        var r = s;
        for (var pass = 0; pass < 3; pass++)   // "node.next.val" needs a second pass
        {
            var next = Rx.Replace(Dotted, r, g => $"{g[1]} dot {g[2]}");
            if (next == r) break;
            r = next;
        }
        r = Rx.Replace(Snake, r, g =>
            string.Join(" ", g[0].Split('_', StringSplitOptions.RemoveEmptyEntries).Select(SpokenSegment)));
        r = Rx.Replace(CamelCandidate, r, g =>
        {
            var token = g[0];
            if (KeepAsIs.Contains(token) || Rx.Matches(PluralAcronym, token)) return token;
            // "iPhone"-style brand casing: one lowercase letter, then a capital.
            if (token.Length > 1 && char.IsLower(token[0]) && char.IsUpper(token[1])) return token;
            var marked = Rx.Replace(CamelBoundary, token, " ");
            return string.Join(" ", marked.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(SpokenSegment));
        });
        return r;
    }

    /// Lowercases a word segment unless it is all capitals: an acronym ("BST") or a
    /// constant-style name ("N" in `MAX_N`).
    private static string SpokenSegment(string segment)
    {
        var letters = segment.Where(char.IsLetter).ToList();
        if (letters.Count > 0 && letters.All(char.IsUpper)) return segment;
        return segment.ToLowerInvariant();
    }

    // MARK: - Thinking sounds

    /// "Hmm", "Hm", "Hmmm…", with the punctuation that belongs to it and the space after.
    private static readonly Regex ThinkingSound = Rx.Make(@"(?<![\w'’-])[Hh]m+(?![\w'’-])(?:\s*(?:[.!?…,;:]+|[—–]))?\s*");
    /// The same closing a clause: "That's odd, hmm." keeps its full stop and loses the comma.
    private static readonly Regex ClosingThinkingSound = Rx.Make(@"(?<=[\w)\]'’""])(?:\s*[,;—–])?\s*\b[Hh]m+(?![\w'’-])(?=\s*[.!?…]|\s*$)");
    /// Where one was taken from the start of a sentence, before a lower-case word.
    private static readonly Regex OpenedSentence = Rx.Make(@"(^\s*|[.!?…]\s+)\u0001+([a-z])(?=[a-z]+\b)");

    /// "Hmm. What does the sort cost?" → "What does the sort cost?", "Okay, hmm, so…" → "Okay,
    /// so…", "Hmm." → "". No voice the app offers says "Hmm" as a thinking sound, so the
    /// caption keeps it and the voice skips it; a sentence it opened gets its capital back.
    internal static string WithoutThinkingSounds(string s)
    {
        if (!s.Contains("hm", StringComparison.OrdinalIgnoreCase)) return s;
        var closed = Rx.Replace(ClosingThinkingSound, s, "");
        var marked = Rx.Replace(ThinkingSound, closed, "\u0001");
        if (marked == s) return s;
        var capitalised = Rx.Replace(OpenedSentence, marked, g => g[1] + g[2].ToUpperInvariant());
        return capitalised.Replace("\u0001", "").Trimmed;
    }

    /// "Mm-hm", "Mm-hmm", "Mhm", "Uh-huh", and "Mm" or "Mmm" when capitalised (a lower-case
    /// "mm" may be millimetres).
    private static readonly Regex Hum = Rx.Make(@"(?<![\w'’-])(?:[Mm]m*-?[Hh]m+|[Uu]h-?huh|Mm+)(?![\w'’-])");

    /// "Mm-hm. Go on." → "Okay. Go on.". The voices hum "Mm-hm" in a quarter of takes at best
    /// and otherwise say other words, and a stock line's take is cached for good. The caption keeps what was written.
    internal static string HumsAsOkay(string s) =>
        Rx.Replace(Hum, s, g => g[0].Length > 0 && char.IsUpper(g[0][0]) ? "Okay" : "okay");

    // MARK: - Symbols and cleanup

    private static readonly (string Symbol, string Words)[] SymbolWords =
    [
        ("≤", " less than or equal to "), ("≥", " greater than or equal to "), ("≠", " not equal to "),
        ("→", " to "), ("⇒", " so "), ("×", " times "), ("·", " times "), ("÷", " divided by "),
        ("²", " squared"), ("³", " cubed"), ("√", "square root of "), ("∞", "infinity"), ("≈", "about "),
    ];

    internal static string UnicodeSymbols(string s)
    {
        var r = s;
        foreach (var (symbol, words) in SymbolWords)
        {
            if (r.Contains(symbol, StringComparison.Ordinal)) r = r.Replace(symbol, words, StringComparison.Ordinal);
        }
        return r;
    }

    private static readonly Regex MultipleSpaces = Rx.Make(@"[ \t]{2,}");
    private static readonly Regex SpaceBeforePunctuation = Rx.Make(@"\s+([,.!?;:])");

    internal static string Cleanup(string s)
    {
        var r = Rx.Replace(MultipleSpaces, s, " ");
        r = Rx.Replace(SpaceBeforePunctuation, r, "$1");
        return r.Trimmed;
    }
}
