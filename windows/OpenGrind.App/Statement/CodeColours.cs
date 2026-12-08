using System.Globalization;
using System.Text;

namespace OpenGrind.App;

/// Code in the editor's colours, worked out here as escaped HTML with marked words. A page runs no
/// script, so a solution is coloured here. A mark never runs over a line end: a long string or comment is closed at each newline and
/// opened again after it, because the chapter page sets every line in a span of its own.
///
/// Classes: `tok-k` keyword (and the primitive types, as in the editor), `tok-s` string, `tok-n` number, `tok-c` comment, `tok-t` type,
/// `tok-f` function name, `tok-p` preprocessor line, annotation or decorator.
public static class CodeColours
{
    /// `code` as escaped HTML. A language this doesn't know comes back escaped and plain.
    public static string Html(string code, string language)
    {
        if (Canonical(language) is not { } name) return MarkdownHTML.Escape(code);
        if (name == "sql") return SQLStatementHTML.Highlighted(code);
        if (!rules.TryGetValue(name, out var found)) return MarkdownHTML.Escape(code);
        var lexer = new Lexer(code.Replace("\r\n", "\n"), found);
        return lexer.Run();
    }

    /// Whether `Html` colours this language (a file extension or a fence name).
    public static bool Knows(string language) => Canonical(language) is not null;

    private static string? Canonical(string language) => language.Trim(' ').ToLowerInvariant() switch
    {
        "python" or "py" => "python",
        "java" => "java",
        "cpp" or "c++" or "cc" or "cxx" or "c" or "h" or "hh" or "hpp" => "cpp",
        "javascript" or "js" or "mjs" or "jsx" or "ts" or "tsx" or "typescript" => "javascript",
        "sql" => "sql",
        _ => null,
    };

    // Colours

    /// The tok- rules in the editor's colours (`mac/editor/src/theme.js`), light and dark, needing no variables.
    public const string Css = """
        .tok-k { color: #6a3fd8; font-weight: 600; }
        .tok-s, .tok-n { color: #a6470f; }
        .tok-c { color: #6e7384; }
        .tok-t { color: #9c3584; }
        .tok-f { color: #0b7fa8; }
        .tok-p { color: #7a5200; }
        @media (prefers-color-scheme: dark) {
            .tok-k { color: #b3a8ff; }
            .tok-s, .tok-n { color: #f0a868; }
            .tok-c { color: #7f8396; }
            .tok-t { color: #f08bd0; }
            .tok-f { color: #5cc8f2; }
            .tok-p { color: #f2b65a; }
        }
        """;

    // Languages

    private enum Annotations { None, Java, Python }

    private sealed record Rules
    {
        public HashSet<string> Keywords { get; init; } = [];
        public HashSet<string> Types { get; init; } = [];
        /// A capitalised word like `Map` is a type.
        public bool CapitalisedTypes { get; init; }
        public bool HashComments { get; init; }
        public bool SlashComments { get; init; }
        public List<string> TripleQuotes { get; init; } = [];
        public bool Backtick { get; init; }
        public bool Preprocessor { get; init; }
        public Annotations Annotations { get; init; } = Annotations.None;
        /// Words after which the next name is a function being defined.
        public HashSet<string> Definers { get; init; } = [];
        public bool StringPrefixes { get; init; }
        public bool Dollar { get; init; }
    }

    private static HashSet<string> Words(string text) => [.. text.Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries)];

    private static readonly Dictionary<string, Rules> rules = new()
    {
        ["python"] = new Rules
        {
            Keywords = Words("False None True and as assert async await break class continue def del elif else except finally for from global if import in is lambda nonlocal not or pass raise return try while with yield self cls"),
            HashComments = true, TripleQuotes = ["\"\"\"", "'''"], Annotations = Annotations.Python, Definers = ["def"], StringPrefixes = true,
        },
        ["java"] = new Rules
        {
            Keywords = Words("abstract assert boolean break byte case catch char class const continue default do double else enum extends final finally float for goto if " +
                "implements import instanceof int interface long native new package private protected public return short static strictfp super switch " +
                "synchronized this throw throws transient try var void volatile while record yield null true false"),
            CapitalisedTypes = true, SlashComments = true, TripleQuotes = ["\"\"\""], Annotations = Annotations.Java, Dollar = true,
        },
        ["cpp"] = new Rules
        {
            Keywords = Words("alignas alignof and auto bool break case catch char class const consteval constexpr const_cast continue decltype default delete do double " +
                "dynamic_cast else enum explicit export extern false final float for friend goto if inline int long mutable namespace new noexcept not nullptr " +
                "operator or override private protected public register reinterpret_cast return short signed sizeof static static_assert static_cast struct " +
                "switch template this throw true try typedef typeid typename union unsigned using virtual void volatile wchar_t while xor NULL"),
            Types = Words("vector string map set unordered_map unordered_set multiset multimap pair tuple array deque list stack queue priority_queue bitset optional " +
                "variant function shared_ptr unique_ptr weak_ptr size_t ssize_t int8_t int16_t int32_t int64_t uint8_t uint16_t uint32_t uint64_t string_view " +
                "ostream istream cout cin cerr"),
            CapitalisedTypes = true, SlashComments = true, Preprocessor = true,
        },
        ["javascript"] = new Rules
        {
            Keywords = Words("async await break case catch class const continue debugger default delete do else export extends false finally for from function if import " +
                "in instanceof let new null of return static super switch this throw true try typeof undefined var void while with yield interface type enum"),
            SlashComments = true, Backtick = true, Definers = ["function"], Dollar = true,
        },
    };

    // The lexer. It walks characters as Swift counts them (text elements), so an emoji or an accent in a string is never split.

    private sealed class Lexer(string code, Rules rules)
    {
        private readonly string[] chars = Elements(code);
        private readonly StringBuilder out_ = new();
        private int i;
        private bool expectName;

        private static string[] Elements(string text)
        {
            var list = new List<string>(text.Length);
            var e = StringInfo.GetTextElementEnumerator(text);
            while (e.MoveNext()) list.Add(e.GetTextElement());
            return [.. list];
        }

        public string Run()
        {
            var n = chars.Length;
            while (i < n)
            {
                var c = chars[i];
                if (IsWhitespace(c))
                {
                    Take(i + 1, null);
                    continue;
                }
                var defining = expectName;
                expectName = false;
                if (rules.HashComments && c == "#")
                {
                    Take(LineEnd(i), "c");
                }
                else if (rules.SlashComments && Starts("//", i))
                {
                    Take(LineEnd(i), "c");
                }
                else if (rules.SlashComments && Starts("/*", i))
                {
                    var j = i + 2;
                    while (j < n && !Starts("*/", j)) j++;
                    Take(Math.Min(j + 2, n), "c");
                }
                else if (rules.Preprocessor && c == "#" && AtLineStart(i))
                {
                    Take(LineEnd(i), "p");
                }
                else if (rules.TripleQuotes.FirstOrDefault(q => Starts(q, i)) is { } q)
                {
                    Take(TripleEnd(q, i), "s");
                }
                else if (c == "\"" || c == "'")
                {
                    Take(QuotedEnd(i, multiline: false), "s");
                }
                else if (rules.Backtick && c == "`")
                {
                    Take(QuotedEnd(i, multiline: true), "s");
                }
                else if (c == "@" && i + 1 < n && IsLetter(chars[i + 1]) &&
                         (rules.Annotations == Annotations.Java || (rules.Annotations == Annotations.Python && AtLineStart(i))))
                {
                    var j = i + 1;
                    while (j < n && (IsWordPart(chars[j]) || chars[j] == ".")) j++;
                    Take(j, "p");
                }
                else if (IsAsciiDigit(c))
                {
                    Take(NumberEnd(i), "n");
                }
                else if (IsWordStart(c))
                {
                    Word(defining);
                }
                else
                {
                    Take(i + 1, null);
                }
            }
            return out_.ToString();
        }

        private void Word(bool defining)
        {
            var n = chars.Length;
            var end = i + 1;
            while (end < n && IsWordPart(chars[end])) end++;
            var text = string.Concat(chars[i..end]);
            const string prefixes = "rRbBfFuU";
            if (rules.StringPrefixes && end - i <= 2 && text.All(ch => prefixes.Contains(ch)) && end < n && (chars[end] == "\"" || chars[end] == "'"))
            {
                if (rules.TripleQuotes.FirstOrDefault(q => Starts(q, end)) is { } q) Take(TripleEnd(q, end), "s");
                else Take(QuotedEnd(end, multiline: false), "s");
                return;
            }
            var called = end < n && chars[end] == "(";
            var capital = rules.CapitalisedTypes && char.IsUpper(text, 0) && text.Any(char.IsLower);
            if (defining)
            {
                Take(end, "f");
            }
            else if (rules.Keywords.Contains(text))
            {
                expectName = rules.Definers.Contains(text);
                Take(end, "k");
            }
            else if (rules.Types.Contains(text) || capital)
            {
                Take(end, "t");
            }
            else if (called)
            {
                Take(end, "f");
            }
            else
            {
                Take(end, null);
            }
        }

        // Scanning

        private bool Starts(string text, int index)
        {
            var j = index;
            foreach (var ch in text)
            {
                if (j >= chars.Length || chars[j] != ch.ToString()) return false;
                j++;
            }
            return true;
        }

        private int LineEnd(int index)
        {
            var j = index;
            while (j < chars.Length && chars[j] != "\n") j++;
            return j;
        }

        private bool AtLineStart(int index)
        {
            var j = index - 1;
            while (j >= 0 && (chars[j] == " " || chars[j] == "\t")) j--;
            return j < 0 || chars[j] == "\n";
        }

        private static bool IsWhitespace(string c) => c.Length > 0 && (char.IsWhiteSpace(c, 0) || c == "\r\n");
        private static bool IsLetter(string c) => c.Length > 0 && Rune.TryGetRuneAt(c, 0, out var r) && Rune.IsLetter(r);
        private static bool IsNumber(string c) => c.Length > 0 && Rune.TryGetRuneAt(c, 0, out var r) && Rune.IsNumber(r);
        private static bool IsAsciiDigit(string c) => c.Length == 1 && c[0] is >= '0' and <= '9';
        private bool IsWordStart(string c) => IsLetter(c) || c == "_" || (rules.Dollar && c == "$");
        private bool IsWordPart(string c) => IsLetter(c) || IsNumber(c) || c == "_" || (rules.Dollar && c == "$");

        /// After the closing triple quote, or the end of the code.
        private int TripleEnd(string quote, int start)
        {
            var j = start + 3;
            while (j < chars.Length)
            {
                if (chars[j] == "\\") j += 2;
                else if (Starts(quote, j)) return j + 3;
                else j++;
            }
            return chars.Length;
        }

        /// After the closing quote. A string on one line stops at the line's end if it was never closed.
        private int QuotedEnd(int start, bool multiline)
        {
            var quote = chars[start];
            var j = start + 1;
            while (j < chars.Length)
            {
                var ch = chars[j];
                if (ch == "\\") j += 2;
                else if (ch == quote) return j + 1;
                else if (ch == "\n" && !multiline) return j;
                else j++;
            }
            return chars.Length;
        }

        private int NumberEnd(int start)
        {
            var n = chars.Length;
            var j = start;
            if (Starts("0x", j) || Starts("0X", j) || Starts("0b", j) || Starts("0B", j))
            {
                j += 2;
                while (j < n && (Uri.IsHexDigit(chars[j][0]) && chars[j].Length == 1 || chars[j] == "_")) j++;
            }
            else
            {
                while (j < n && (IsAsciiDigit(chars[j]) || chars[j] == "_")) j++;
                if (j + 1 < n && chars[j] == "." && IsAsciiDigit(chars[j + 1]))
                {
                    j++;
                    while (j < n && (IsAsciiDigit(chars[j]) || chars[j] == "_")) j++;
                }
                if (j < n && (chars[j] == "e" || chars[j] == "E"))
                {
                    var k = j + 1;
                    if (k < n && (chars[k] == "+" || chars[k] == "-")) k++;
                    if (k < n && IsAsciiDigit(chars[k]))
                    {
                        j = k;
                        while (j < n && IsAsciiDigit(chars[j])) j++;
                    }
                }
            }
            // A suffix such as L, f, u or j.
            while (j < n && (IsLetter(chars[j]) || chars[j] == "_")) j++;
            return j;
        }

        // Output

        /// Writes `chars[i..<end]` and moves on. A mark is closed at each newline and opened again after it, and leading spaces stay
        /// outside it so the chapter page can still read a line's indent.
        private void Take(int end, string? kind)
        {
            var text = string.Concat(chars[i..end]);
            i = end;
            if (kind is null)
            {
                out_.Append(MarkdownHTML.Escape(text));
                return;
            }
            var first = true;
            foreach (var piece in text.Split('\n'))
            {
                if (!first) out_.Append('\n');
                first = false;
                var lead = piece.Length - piece.TrimStart(' ', '\t').Length;
                out_.Append(piece, 0, lead);
                var body = piece[lead..];
                if (body.Length > 0) out_.Append($"<span class=\"tok-{kind}\">{MarkdownHTML.Escape(body)}</span>");
            }
        }
    }
}
