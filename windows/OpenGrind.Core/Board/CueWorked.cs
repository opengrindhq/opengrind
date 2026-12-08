using System.Globalization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// Worked numbers (`formats/cues.json` reading.worked): integers that are structure, and statements whose working code checks. The
/// reference reading is `jobs/verify/figure_format.py` worked_refusals; the conformance set holds the two to the same answers.
public static partial class CueReader
{
    /// The numbers of a typed verb's words that are refused, in written order, each with its hint (tag.checks typed-number).
    /// `worked` is whether the room takes worked: without, no statement is read and only structure is spared.
    public static List<(string Literal, string Hint)> WorkedRefusals(string words, Given given, bool worked)
    {
        var g = CueGrammar.Shared;
        // A power written raised (reading.worked derived).
        var text = CueScalars.Of(g.Braces.Replace(words, " ").Replace("²", "^2", StringComparison.Ordinal).Replace("³", "^3", StringComparison.Ordinal));
        var (tokens, numbers) = WorkedTokens.Read(text);
        var known = new Given(new List<double>(given.Values), new HashSet<string>(given.Literals));
        var bare = "in the words was not given in any form by the learner, the question or your sentence; "
            + (worked ? "a value you worked out goes up only with its working in the same words, from given numbers or results before it, as in "
                + "A x B = C, and code checks it" : "a value worked out from given ones is not shown so");
        var refused = new Dictionary<int, string>();
        var inStatement = new HashSet<int>();
        string Side(WorkedStatement.Side s) => CueScalars.String(text, tokens[s.First].Start, tokens[s.Last].End);
        if (worked)
        {
            var reader = new WorkedStatement.Reader(tokens);
            var p = 0;
            while (p < tokens.Count)
            {
                if (!reader.OperandAt(p) || reader.Statement(p) is not { } found) { p += 1; continue; }
                p = found.Next;
                var ops = found.Sides.Select(side => side.Node.Operands).ToList();
                foreach (var side in ops) foreach (var k in side) inStatement.Add(numbers[tokens[k].Item!.Value].Start);
                var unknown = ops.SelectMany(o => o).Where(k => !numbers[tokens[k].Item!.Value].Known(known)).ToList();
                if (unknown.Count == 0) continue;
                var lone = Enumerable.Range(0, found.Sides.Count).Select(i => ops[i].Count == 1 && found.Sides[i].Node.IsNumber).ToList();
                void Refuse(string hint)
                {
                    foreach (var k in unknown)
                    {
                        var start = numbers[tokens[k].Item!.Value].Start;
                        if (!refused.ContainsKey(start)) refused[start] = hint;
                    }
                }
                int? loose = null;
                for (var i = 0; i < ops.Count && loose is null; i++)
                {
                    foreach (var k in ops[i])
                    {
                        if (unknown.Contains(k) && !(i > 0 && lone[i] && new[] { "=", "≈" }.Contains(found.Relations[i - 1])))
                        {
                            loose = k;
                            break;
                        }
                    }
                }
                var every = ops.SelectMany(o => o).Distinct().Order().ToList();
                var lists = every.Select(k => numbers[tokens[k].Item!.Value].Values).ToList();
                if (lists.Any(list => list.Count == 0))
                {
                    Refuse($"{Side(found.Sides[0])} gives no number");
                    continue;
                }
                if (lists.Aggregate(1L, (total, list) => total * list.Count) > 64) lists = lists.Select(list => list.Take(1).ToList()).ToList();
                (int? Failed, List<double?> Vals) Check(Dictionary<int, double> choice)
                {
                    var vals = found.Sides.Select(side => side.Node.Value(choice)).ToList();
                    for (var i = 0; i < found.Relations.Count; i++)
                    {
                        (WorkedNumber, double?)? loneSide = lone[i + 1] ? (numbers[tokens[ops[i + 1][0]].Item!.Value], vals[i + 1]) : null;
                        if (!Holds(found.Relations[i], vals[i], vals[i + 1], loneSide, derived: true)) return (i, vals);
                    }
                    return (null, vals);
                }
                var choices = new List<List<double>> { new() };
                foreach (var list in lists) choices = choices.SelectMany(c => list.Select(v => new List<double>(c) { v })).ToList();
                // A statement that holds goes up, whichever of its numbers were given: true arithmetic is never refused, and its
                // numbers are given from then on (reading.worked derived).
                if (choices.Any(choice => Check(every.Zip(choice).ToDictionary(pair => pair.First, pair => pair.Second)).Failed is null))
                {
                    foreach (var k in unknown)
                    {
                        var item = numbers[tokens[k].Item!.Value];
                        known.Values.AddRange(item.Forms);
                        known.Literals.Add(item.Literal.Replace(",", ""));
                    }
                    continue;
                }
                if (loose is { } looseAt)
                {
                    Refuse($"{numbers[tokens[looseAt].Item!.Value].Literal} is a number the working in the words works from, and each one it works "
                        + "from must be given or the result of a statement earlier in the words");
                    continue;
                }
                var (failed, vals2) = Check(every.ToDictionary(k => k, k => numbers[tokens[k].Item!.Value].Values[0]));
                var at = failed ?? 0;
                string hint;
                if (vals2[at] is null || vals2[at + 1] is null)
                {
                    hint = $"{Side(found.Sides[vals2[at] is null ? at : at + 1])} gives no number";
                }
                else if (new[] { "=", "≈" }.Contains(found.Relations[at]))
                {
                    hint = $"{Side(found.Sides[at])} comes to {WorkedText(vals2[at]!.Value)}, not {Side(found.Sides[at + 1])}";
                }
                else
                {
                    hint = $"{Side(found.Sides[at])} {found.Relations[at]} {Side(found.Sides[at + 1])} does not hold, as {Side(found.Sides[at])} comes to {WorkedText(vals2[at]!.Value)}";
                }
                Refuse(hint + ": a statement in the words must hold, so write what its working comes to, a rounded value marked with ≈");
            }
        }
        // A number neither given nor in a statement follows by plain arithmetic from the words' other numbers (reading.worked derived).
        var mine = numbers.Where(n => !n.Structure && !refused.ContainsKey(n.Start) && (inStatement.Contains(n.Start) || n.Known(known)))
            .SelectMany(n => n.Values).ToList();
        foreach (var item in numbers)
        {
            if (item.Structure || refused.ContainsKey(item.Start) || inStatement.Contains(item.Start) || item.Known(known)) continue;
            var before = CueScalars.String(text, 0, item.Start);
            var approx = Regex.IsMatch(before, @"(?:≈|~|\babout|\baround|\broughly|\bnearly)\s*$", RegexOptions.IgnoreCase);
            if (worked && Derivable(item, mine, known.Values, approx))
            {
                mine.AddRange(item.Values);
                continue;
            }
            refused[item.Start] = $"{item.Literal} {bare}";
        }
        return refused.Keys.Order().Select(start => (numbers.First(n => n.Start == start).Literal, refused[start])).ToList();
    }

    /// A value as a statement's hint writes it (reading.worked refused).
    internal static string WorkedText(double v)
    {
        if (Math.Abs(v) < 1e15 && Math.Abs(v - Math.Round(v, MidpointRounding.AwayFromZero)) <= 1e-9 * Math.Max(1, Math.Abs(v)))
            return ((long)Math.Round(v, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture);
        // C's "%.6g".
        return v.ToString("G6", CultureInfo.InvariantCulture).Replace("E", "e");
    }

    /// The given numbers derivation reads at most (reading.worked derived).
    internal const int Derived = 300;

    /// Whether a number not given follows by plain arithmetic (reading.worked derived): it is, to the digit it is written to, a
    /// number of `words` or a given one (at most `Derived` of those, distinct) rounded, or one of the words' with one of those
    /// added, taken, times or over, rounded either way; with ≈ or about before it (`approx`), within a twentieth of one of those.
    /// Two given numbers alone reach too much to stand for a working, unless they make a number with a point exactly.
    internal static bool Derivable(WorkedNumber item, List<double> words, List<double> pool, bool approx = false)
    {
        if (item.Values.Count == 0) return false;
        var plain = new System.Text.StringBuilder();
        foreach (var scalar in CueScalars.Of(item.Literal))
        {
            if (scalar == ',') continue;
            if (CueScalars.IsDecimal(scalar)) plain.Append(CueScalars.DigitValue(scalar).ToString(CultureInfo.InvariantCulture));
            else plain.Append(CueScalars.String(scalar));
        }
        var text = plain.ToString();
        var dot = text.IndexOf('.');
        var step = dot >= 0 ? Math.Pow(10, -(double)Characters.Count(text[(dot + 1)..])) : 1;
        var others = new List<double>();
        foreach (var v in words.Concat(pool))
        {
            if (others.Contains(v)) continue;
            others.Add(v);
            if (others.Count == Derived) break;
        }
        foreach (var v in item.Values)
        {
            var unit = step * ((item.Base ?? 0) != 0 ? Math.Abs(v / item.Base!.Value) : 1);
            // x rounded down or up to v's digit: within a unit, and x itself when x is already on that digit.
            bool Near(double? x)
            {
                if (x is not { } y) return false;
                var tiny = 1e-9 * Math.Max(Math.Abs(v), Math.Abs(y));
                return Math.Abs(v - y) <= tiny || Math.Abs(v - y) < unit - tiny;
            }
            if (others.Any(w => Near(w)) || (approx && others.Any(o => Math.Abs(v - o) <= Math.Abs(o) / 20))) return true;
            foreach (var a in words)
            {
                foreach (var b in others)
                {
                    if (Near(a + b) || Near(a - b) || Near(b - a) || Near(a * b) || Near(b != 0 ? a / b : null) || Near(a != 0 ? b / a : null)) return true;
                }
            }
            // A number with a point that two given ones make exactly: a decimal that exact is no accident.
            if (dot >= 0)
            {
                foreach (var a in others)
                {
                    foreach (var b in others)
                    {
                        if (Same(v, a + b) || Same(v, a - b) || Same(v, a * b) || (b != 0 && Same(v, a / b))) return true;
                    }
                }
            }
        }
        return false;
    }

    internal static bool Holds(string rel, double? a, double? b, (WorkedNumber Item, double? Value)? lone, bool derived = false)
    {
        if (a is not { } x || b is not { } y) return false;
        // A number written rounded stands for its value rounded (reading.worked derived).
        if (rel == "=" && derived && lone is { } rounded && rounded.Item.Rounded) rel = "≈";
        switch (rel)
        {
            case "=":
                return Same(x, y);
            case "≈":
                {
                    if (lone is not { } l || l.Value is not { } value) return Same(x, y);
                    var ratio = (l.Item.Base ?? 0) != 0 ? value / l.Item.Base!.Value : 1;
                    return Math.Abs(x - y) <= l.Item.Unit * Math.Abs(ratio) / 2 + 1e-9 * Math.Max(Math.Abs(x), Math.Abs(y));
                }
            case "<":
            case "≤":
                return x < y || (Same(x, y) && rel == "≤");
            default:
                return x > y || (Same(x, y) && rel == "≥");
        }
    }
}

/// One number in digits of a typed verb's words (reading.worked tokens).
internal sealed record WorkedNumber
{
    public string Literal { get; set; }
    public int Start { get; set; }
    public int End { get; set; }
    public double? Base { get; set; }
    /// The values reading.forms after gives it, for matching given ones.
    public List<double> Forms { get; set; }
    public List<double>? Time { get; set; }
    public bool Structure { get; set; }
    /// Its values as an operand: with a word of scale, or over 100 after a %.
    public List<double> Values { get; set; } = [];

    public WorkedNumber(string literal, int start, int end, double? @base, List<double> forms, List<double>? time, bool structure)
    {
        Literal = literal; Start = start; End = end; Base = @base; Forms = forms; Time = time; Structure = structure;
    }

    /// Whether it is written rounded (reading.worked derived): with a decimal point, or a word of scale after it.
    public bool Rounded => Literal.Contains('.') || !(Values.Count == 1 && Base is { } b && Values[0] == b);

    /// Whether it is given (reading.forms match and constant).
    public bool Known(CueReader.Given given)
    {
        if (given.Literals.Contains(Literal.Replace(",", ""))) return true;
        if (Forms.Any(v => given.Values.Any(other => CueReader.Same(v, other)))) return true;
        var sizes = CueGrammar.Shared.Time.Values.SelectMany(list => list).ToList();
        if (Time is { } time && Forms.Any(v => time.Any(t => sizes.Any(size => size > t && CueReader.Same(v * t, size))))) return true;
        return false;
    }

    /// A unit of its last significant digit written (reading.worked check).
    public double Unit
    {
        get
        {
            var plain = new System.Text.StringBuilder();
            foreach (var scalar in CueScalars.Of(Literal))
            {
                if (CueScalars.IsDecimal(scalar)) plain.Append(CueScalars.DigitValue(scalar).ToString(CultureInfo.InvariantCulture));
                else if (scalar != ',') plain.Append(CueScalars.String(scalar));
            }
            var text = plain.ToString();
            var dot = text.IndexOf('.');
            if (dot >= 0) return Math.Pow(10, -(double)Characters.Count(text[(dot + 1)..]));
            var stripped = text.TrimEnd('0');
            return stripped.Length == 0 ? 1 : Math.Pow(10, Characters.Count(text) - Characters.Count(stripped));
        }
    }
}

/// A token of the words (reading.worked tokens).
internal sealed record WorkedToken
{
    internal enum KindType { Num, Op, Rel, Open, Close, Word, Stop }

    public KindType Kind { get; set; }
    /// The operator or relation it names, and whether it was written as a word.
    public string Sign { get; set; } = "";
    public bool IsWord { get; set; }
    /// The index of its number, for an operand.
    public int? Item { get; set; }
    public int Start { get; set; }
    public int End { get; set; }

    public WorkedToken(KindType kind, int start, int end, string sign = "", bool isWord = false, int? item = null)
    {
        Kind = kind; Start = start; End = end; Sign = sign; IsWord = isWord; Item = item;
    }
}

internal static class WorkedTokens
{
    public static bool IsLetter(int c) => c is >= 'a' and <= 'z' || c is >= 'A' and <= 'Z';
    public static bool IsNameChar(int c) => IsLetter(c) || c == '_';
    public static bool IsDigit(int c) => CueScalars.IsDigit(c);

    /// A run of [A-Za-z_][A-Za-z0-9_]* at i, or nil.
    public static string? WordRun(int[] text, int i)
    {
        if (i >= text.Length || !IsNameChar(text[i])) return null;
        var j = i + 1;
        while (j < text.Length && (IsNameChar(text[j]) || text[j] is >= '0' and <= '9')) j++;
        return CueScalars.String(text, i, j);
    }

    public static string? LettersAt(int[] text, int i)
    {
        var j = i;
        while (j < text.Length && IsLetter(text[j])) j++;
        return j > i ? CueScalars.String(text, i, j) : null;
    }

    public static bool IsTime(string word) => CueReader.Listed(CueGrammar.Shared.Time, word) is not null;

    /// Whether letters right after an integer of so many digits make it structure.
    public static bool NamedBy(string letters, int digits)
    {
        if (IsTime(letters)) return false;
        return CueReader.Listed(CueGrammar.Shared.Scale, letters) is null
            || (CueScalars.Count(letters) == 1 && letters[0] is >= 'a' and <= 'z' && digits == 1);
    }

    /// Whether a name ends right before `end`.
    public static bool NameEnds(int[] text, int end)
    {
        var i = end;
        while (i > 0 && IsNameChar(text[i - 1])) i--;
        if (i == end) return false;
        if (i > 0 && IsDigit(text[i - 1]))
        {
            var j = i;
            while (j > 0 && IsDigit(text[j - 1])) j--;
            var letters = CueScalars.String(text, i, end);
            return !letters.Contains('_') && NamedBy(letters, i - j);
        }
        return true;
    }

    /// Whether the number text[start..<end] is structure (reading.worked structure).
    public static bool Structure(int[] text, int start, int end)
    {
        var g = CueGrammar.Shared;
        for (var k = start; k < end; k++) if (text[k] == '.' || text[k] == ',') return false;
        int a = start, b = end;
        while (a > 0 && !CueScalars.IsWhitespace(text[a - 1])) a--;
        while (b < text.Length && !CueScalars.IsWhitespace(text[b])) b++;
        var held = false;
        for (var k = a; k < b; k++) if (g.Joins.Contains(text[k]) || g.Brackets.Contains(text[k])) { held = true; break; }
        if (!held) return false;
        if (LettersAt(text, end) is { } after) return NamedBy(after, end - start);
        if (start > 0 && g.Joins.Contains(text[start - 1]) && NameEnds(text, start - 1)) return true;
        if (end < text.Length && g.Joins.Contains(text[end]) && end + 1 < text.Length && IsNameChar(text[end + 1]) && WordRun(text, end + 1) is { } word)
            return !(text[end] == '/' && IsTime(word));
        return false;
    }

    /// The words as tokens, and every number of them in order.
    public static (List<WorkedToken> Tokens, List<WorkedNumber> Numbers) Read(int[] text)
    {
        var g = CueGrammar.Shared;
        var plain = CueScalars.String(text);
        var offsets = CueScalars.Offsets(plain);
        var numbers = new List<WorkedNumber>();
        var marks = new Dictionary<int, (int Index, int Stop)>();
        foreach (Match m in g.Number.Matches(plain))
        {
            var start = offsets[m.Index];
            var end = offsets[m.Index + m.Length];
            var literal = CueScalars.String(text, start, end);
            var @base = CueReader.DigitsValue(literal);
            var word = CueReader.WordAfter(text, end);
            var factors = word is null ? null : CueReader.Listed(g.Scale, word);
            List<double> forms = @base is { } b0 ? (factors is null ? new List<double> { b0 } : factors.Select(f => b0 * f).ToList()) : new List<double>();
            var item = new WorkedNumber(literal, start, end, @base, forms, @base is null || word is null ? null : CueReader.Listed(g.Time, word),
                                        Structure(text, start, end));
            if (!item.Structure)
            {
                var percent = end < text.Length && text[end] == '%';
                var stop = percent ? end + 1 : end;
                if (word is not null && factors is not null && !percent)
                    stop += (stop < text.Length && text[stop] == ' ' ? 1 : 0) + CueScalars.Count(word);
                item.Values = @base is { } b ? (percent ? new List<double> { b / 100 } : factors is null ? new List<double> { b } : factors.Select(f => b * f).ToList()) : new List<double>();
                marks[start] = (numbers.Count, stop);
            }
            numbers.Add(item);
        }
        var signs = g.Operators.Keys.Concat(g.Relations.Keys).Where(s => WordRun(CueScalars.Of(s), 0) != s)
            .OrderByDescending(s => CueScalars.Count(s)).ToList();
        var output = new List<WorkedToken>();
        var i = 0;
        while (i < text.Length)
        {
            var ch = text[i];
            if (marks.TryGetValue(i, out var mark))
            {
                output.Add(new WorkedToken(WorkedToken.KindType.Num, i, mark.Stop, item: mark.Index));
                i = mark.Stop;
                continue;
            }
            if (CueScalars.IsWhitespace(ch) || CueScalars.IsCurrencySymbol(ch)) { i += 1; continue; }
            if (ch == '(' || ch == ')')
            {
                output.Add(new WorkedToken(ch == '(' ? WorkedToken.KindType.Open : WorkedToken.KindType.Close, i, i + 1));
                i += 1;
                continue;
            }
            if (WordRun(text, i) is { } run)
            {
                var w = run.ToLowerInvariant();
                var end = i + CueScalars.Count(run);
                if (g.Operators.TryGetValue(w, out var op)) output.Add(new WorkedToken(WorkedToken.KindType.Op, i, end, op, isWord: true));
                else if (g.Relations.TryGetValue(w, out var rel)) output.Add(new WorkedToken(WorkedToken.KindType.Rel, i, end, rel, isWord: true));
                else output.Add(new WorkedToken(WorkedToken.KindType.Word, i, end));
                i = end;
                continue;
            }
            var found = signs.FirstOrDefault(s =>
            {
                var sc = CueScalars.Of(s);
                if (i + sc.Length > text.Length) return false;
                for (var k = 0; k < sc.Length; k++) if (text[i + k] != sc[k]) return false;
                return true;
            });
            if (found is not null)
            {
                var n = CueScalars.Count(found);
                if (g.Operators.TryGetValue(found, out var op)) output.Add(new WorkedToken(WorkedToken.KindType.Op, i, i + n, op));
                else output.Add(new WorkedToken(WorkedToken.KindType.Rel, i, i + n, g.Relations.GetValueOrDefault(found) ?? found));
                i += n;
                continue;
            }
            if (IsDigit(ch))
            {
                var j = i;
                while (j < text.Length && (CueScalars.IsAlphabetic(text[j]) || CueScalars.HasNumericType(text[j]) || text[j] == '_')) j++;
                output.Add(new WorkedToken(WorkedToken.KindType.Word, i, j));
                i = j;
                continue;
            }
            output.Add(new WorkedToken(WorkedToken.KindType.Stop, i, i + 1));
            i += 1;
        }
        return (output, numbers);
    }
}

/// A statement read from the tokens (reading.worked statement).
internal static class WorkedStatement
{
    internal abstract record Node
    {
        private Node() { }

        public sealed record Num(int P) : Node;
        public sealed record Neg(Node Inner) : Node;
        public sealed record Bin(string Op, Node X, Node Y) : Node;

        public List<int> Operands => this switch
        {
            Num n => [n.P],
            Neg n => n.Inner.Operands,
            Bin b => [.. b.X.Operands, .. b.Y.Operands],
            _ => throw new InvalidOperationException(),
        };

        public bool IsNumber => this is Num;

        public double? Value(Dictionary<int, double> choice)
        {
            switch (this)
            {
                case Num n:
                    return choice.TryGetValue(n.P, out var v) ? v : null;
                case Neg n:
                    return -n.Inner.Value(choice);
                case Bin b:
                    {
                        if (b.X.Value(choice) is not { } x || b.Y.Value(choice) is not { } y) return null;
                        var result = b.Op switch
                        {
                            "+" => x + y,
                            "-" => x - y,
                            "*" => x * y,
                            "/" => x / y,
                            _ => Math.Pow(x, y),
                        };
                        return double.IsFinite(result) ? result : null;
                    }
                default:
                    throw new InvalidOperationException();
            }
        }
    }

    internal sealed record Side(Node Node, int First, int Last);

    internal sealed class NoStatement : Exception;

    internal sealed class Reader(List<WorkedToken> tokens)
    {
        private readonly List<WorkedToken> tokens = tokens;

        private bool Kind(int p, params WorkedToken.KindType[] kinds) => p < tokens.Count && kinds.Contains(tokens[p].Kind);
        private bool Minus(int p) => Kind(p, WorkedToken.KindType.Op) && tokens[p].Sign == "-" && !tokens[p].IsWord;

        public bool OperandAt(int p) => Kind(p, WorkedToken.KindType.Num, WorkedToken.KindType.Open) || (Minus(p) && OperandAt(p + 1));

        private int Units(int p)
        {
            while (p < tokens.Count && (tokens[p].Kind == WorkedToken.KindType.Word
                || ((tokens[p].Kind == WorkedToken.KindType.Op || tokens[p].Kind == WorkedToken.KindType.Rel) && tokens[p].IsWord && !OperandAt(p + 1))
                || (tokens[p].Kind == WorkedToken.KindType.Op && tokens[p].Sign == "/" && !tokens[p].IsWord && Kind(p + 1, WorkedToken.KindType.Word))))
            {
                p += 1;
            }
            return p;
        }

        private bool Binary(int p, string[] ops)
        {
            if (!Kind(p, WorkedToken.KindType.Op) || !ops.Contains(tokens[p].Sign)) return false;
            if (OperandAt(p + 1)) return true;
            if (!tokens[p].IsWord) throw new NoStatement();
            return false;
        }

        private (Node Node, int P, int Last) Sum(int p)
        {
            var (node, q, last) = Product(p);
            p = q;
            while (Binary(p, ["+", "-"]))
            {
                var op = tokens[p].Sign;
                var (right, q2, l) = Product(p + 1);
                node = new Node.Bin(op, node, right); p = q2; last = l;
            }
            return (node, p, last);
        }

        private (Node Node, int P, int Last) Product(int p)
        {
            var (node, q, last) = Unary(p);
            p = q;
            while (Binary(p, ["*", "/"]))
            {
                var op = tokens[p].Sign;
                var (right, q2, l) = Unary(p + 1);
                node = new Node.Bin(op, node, right); p = q2; last = l;
            }
            return (node, p, last);
        }

        private (Node Node, int P, int Last) Unary(int p)
        {
            if (Minus(p) && OperandAt(p + 1))
            {
                var (node, q, last) = Unary(p + 1);
                return (new Node.Neg(node), q, last);
            }
            return Power(p);
        }

        private (Node Node, int P, int Last) Power(int p)
        {
            var (node, q, last) = Primary(p);
            p = q;
            if (Binary(p, ["^"]))
            {
                var (right, q2, l) = Unary(p + 1);
                node = new Node.Bin("^", node, right); p = q2; last = l;
            }
            return (node, p, last);
        }

        private (Node Node, int P, int Last) Primary(int p)
        {
            if (Kind(p, WorkedToken.KindType.Num)) return (new Node.Num(p), Units(p + 1), p);
            if (Kind(p, WorkedToken.KindType.Open))
            {
                var (node, q, _) = Sum(p + 1);
                if (!Kind(q, WorkedToken.KindType.Close)) throw new NoStatement();
                return (node, Units(q + 1), q);
            }
            throw new NoStatement();
        }

        public (List<Side> Sides, List<string> Relations, int Next)? Statement(int p)
        {
            if (p > 0 && tokens[p - 1].Kind == WorkedToken.KindType.Op && !tokens[p - 1].IsWord) return null;
            try
            {
                var (first, q0, last0) = Sum(p);
                var sides = new List<Side> { new(first, p, last0) };
                var rels = new List<string>();
                var q = q0;
                while (Kind(q, WorkedToken.KindType.Rel))
                {
                    var r = q;
                    while (Kind(r, WorkedToken.KindType.Rel)) r += 1;
                    if (!OperandAt(r)) break;
                    var found = tokens.GetRange(q, r - q).Select(t => t.Sign).ToList();
                    var rel = found.FirstOrDefault(s => new[] { "<", ">", "≤", "≥" }.Contains(s)) ?? (found.Contains("≈") ? "≈" : "=");
                    var (node, q2, last) = Sum(r);
                    sides.Add(new Side(node, r, last));
                    rels.Add(rel);
                    q = q2;
                }
                return rels.Count == 0 ? null : (sides, rels, q);
            }
            catch (NoStatement)
            {
                return null;
            }
        }
    }
}
