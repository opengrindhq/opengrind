using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// When the session may draw: always, or only when asked (an inputs-when-asked interviewer, R16).
[JsonConverter(typeof(RawEnum<SheetWhen>))]
public enum SheetWhen { Always, Asked }

/// The session sheet: one session's names and a worked cue for each verb, rendered from `SheetFacts` and the
/// fixed words of `formats/sheet.json` alone, byte for byte the same as mac/tools/board-bench/sheet.py's `Session`. The verbs
/// listed are the room's rights for what the question has, within `verbs`, in the order of `formats/cues.json`.
///
/// Every number, closed word and room text comes from the bundled copies of formats/cues.json, figure.json and sheet.json, so
/// a format change reaches this sheet with no change here. The conformance files under jobs/verify/conformance/sheets prove the
/// two sheets agree.
public sealed record SessionSheet
{
    public SheetFacts Facts { get; set; }
    public BoardRoom Room { get; set; }
    public List<string> Verbs { get; set; }
    public SheetWhen When { get; set; }
    /// The caller records the learner's runs (`formats/sheet.json` session.build.record): run and step stay listed when the facts
    /// list no run, since a run of theirs may come (`CueRights.records`).
    public bool Records { get; set; }
    /// The teacher walks the learner through the lesson (`formats/sheet.json` session.build.walk): the lesson's room and rights,
    /// with its own words on when a group goes up and on names of its own.
    public bool Walks { get; set; }

    public SessionSheet(SheetFacts facts, BoardRoom room, List<string> verbs, SheetWhen when = SheetWhen.Always, bool records = false,
                        bool walks = false)
    {
        Facts = facts; Room = room; Verbs = verbs; When = when; Records = records; Walks = walks;
    }

    public string Text => new SheetSession(this).Text();

    /// The line that says what a help room's board opens once the solution is shown (`formats/sheet.json` session.opened):
    /// the solutions' runs when the lesson lists run, try when it is newly a verb, and every group of a menu figure. Null when
    /// none opens.
    public static string? OpenedLine(SheetFacts facts, List<string> newly, List<string> lessonVerbs)
    {
        var format = SheetFormat.Shared;
        var seen = new HashSet<string>();
        var solutions = (facts.Json["runs"]?.ArrayValue ?? []).Where(r => !SheetWords.Truthy(r["wrong"]))
            .Select(r => r["solution"]?.StringValue).OfType<string>().Where(seen.Add).ToList();
        var open = new List<string>();
        if (lessonVerbs.Contains("run") && solutions.Count > 0)
            open.Add(SheetWords.FillSlots(format.Word("openedRuns"), SheetWords.Slots("runs", string.Join(format.Joiner("list"), solutions))));
        if (newly.Contains("try")) open.Add(format.Word("openedTry"));
        if ((facts.Json["figures"]?.ArrayValue ?? []).Count > 0 && lessonVerbs.Contains("show")) open.Add(format.Word("openedGroups"));
        // cues.json rights.takes worked: a lesson's reader checks the working of a number, a help room's before then reads none.
        if (lessonVerbs.Any(format.Typed.Contains)) open.Add(format.Word("openedWorked"));
        if (open.Count == 0) return null;
        return SheetWords.FillSlots(format.Word("opened"), SheetWords.Slots("open", string.Join(format.Joiner("items"), open)));
    }

    /// The verbs the sheet lists: the room's rights for what the question has, within `verbs`, in cues.json's order.
    public List<string> ListedVerbs => new SheetSession(this).Verbs;

    /// The worked line of each listed verb that has one, without the tag around it.
    public Dictionary<string, string> WorkedLines => new SheetSession(this).Lines;

    // MARK: - Sheets from lines of facts

    /// One sheet as `opengrind dev sheet` prints it. verbs is the list the sheet was given, not the verbs it lists.
    public sealed record Line
    {
        [JsonRequired] public string Id { get; set; }
        [JsonRequired] public string Room { get; set; }
        [JsonRequired] public List<string> Verbs { get; set; }
        [JsonRequired] public string When { get; set; }
        [JsonRequired] public string Text { get; set; }

        public Line(string id, string room, List<string> verbs, string when, string text)
        {
            Id = id; Room = room; Verbs = verbs; When = when; Text = text;
        }
    }

    /// A line of facts that can't be read: its number from 1, and why.
    public sealed class LineError(int line, string reason) : Exception($"line {line} {reason}")
    {
        public int Line { get; } = line;
        public string Reason { get; } = reason;
    }

    /// The sheets of JSON lines `{"id", "facts"}`, as mac/tools/board-bench/sheet.py facts prints them: one per line and room,
    /// in that order. Blank lines are skipped. This is `opengrind dev sheet`, so that sheet.py twin compares the app's own path.
    public static List<Line> Lines(string input, List<BoardRoom> rooms, List<string> verbs, SheetWhen when)
    {
        var output = new List<Line>();
        var lines = input.Split('\n');
        for (var number = 0; number < lines.Length; number++)
        {
            var text = lines[number];
            if (SheetWords.IsBlank(text)) continue;
            JSONValue row;
            try
            {
                row = JSONValue.Parse(text);
            }
            catch (Exception e)
            {
                throw new LineError(number + 1, $"is not JSON: {e.Message}");
            }
            if (row["id"]?.StringValue is not { } id || row["facts"] is not { } facts) throw new LineError(number + 1, "has no id and facts");
            foreach (var room in rooms)
            {
                var sheet = new SessionSheet(new SheetFacts(facts), room, verbs, when);
                output.Add(new Line(id, RawEnum.Of(room), verbs, RawEnum.Of(when), sheet.Text));
            }
        }
        return output;
    }

    /// formats/figure.json placeholders.shown (R10): the shortest digits that read back as the same number, in positional form and
    /// never with an exponent. A whole number of any size is an integer, minus zero is 0, NaN is empty and infinity keeps its sign.
    internal static string SessionSheetNumberText(double d)
    {
        if (double.IsNaN(d)) return "";
        if (double.IsInfinity(d)) return d > 0 ? "∞" : "-∞";
        if (d == Math.Truncate(d))
        {
            if (Math.Abs(d) < Math.Pow(2, 62)) return ((long)d).ToString(CultureInfo.InvariantCulture);
            return (d < 0 ? "-" : "") + new BigInteger(Math.Abs(d)).ToString(CultureInfo.InvariantCulture);
        }
        // The shortest digits that read back as d, moved into positional form.
        var shortest = SwiftDouble.Description(Math.Abs(d));
        var parts = shortest.Split('e', 2);
        var exponent = parts.Length > 1 && int.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var e) ? e : 0;
        var mantissa = parts[0].Split('.', 2, StringSplitOptions.RemoveEmptyEntries);
        var whole = mantissa[0];
        var fraction = mantissa.Length > 1 ? mantissa[1] : "";
        var digits = whole + fraction;
        var point = whole.Length + exponent;
        while (digits.Length > 1 && digits[0] == '0') { digits = digits[1..]; point -= 1; }
        while (digits.Length > 1 && digits[^1] == '0' && digits.Length > point) digits = digits[..^1];
        string body;
        if (point <= 0) body = "0." + new string('0', -point) + digits;
        else if (point >= digits.Length) body = digits + new string('0', point - digits.Length);
        else body = digits[..point] + "." + digits[point..];
        return (d < 0 ? "-" : "") + body;
    }

    /// A verb's pattern written as a form in meta-names (`formats/sheet.json` session.forms, sheet.py `verb_form`).
    internal static string SessionSheetForm(string verb, HashSet<string>? flags)
    {
        var format = SheetFormat.Shared;
        var forms = format.Forms;
        var number = forms["number"]?.String ?? "";
        var pattern = SheetWords.CharacterClasses.Replace(format.Patterns.GetValueOrDefault(verb) ?? "", _ => number);
        var (alts, _) = SheetWords.PatternItems(pattern.ToCharArray(), 0);
        var mark = format.MarkKinds.Contains(verb);
        var opt = forms["option"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? ["", ""];
        var grp = forms["group"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? ["", ""];
        var repeatWord = forms["repeat"]?.String ?? "";
        var either = forms["or"]?.String ?? "";
        var seen = new Dictionary<string, int>();

        string Meta(string name, string before)
        {
            if (name == "id" && before.EndsWith("named ", StringComparison.Ordinal)) return forms["named"]?[mark ? "mark" : "figure"]?.String ?? "";
            var own = name == "id" || name == "slug" ? forms[name + "s"]?[verb]?.Array.Select(v => v.String).OfType<string>().ToList() : null;
            var k = seen.GetValueOrDefault(name, 0);
            seen[name] = k + 1;
            if (own is not null && k < own.Count) return own[k];
            return forms["tokens"]?[name]?.String ?? name.ToUpperInvariant();
        }
        string Seq(List<SheetWords.PatternItem> items)
        {
            var output = "";
            foreach (var item in items)
            {
                switch (item)
                {
                    case SheetWords.PatternItem.Lit lit: output += lit.Text; break;
                    case SheetWords.PatternItem.Tok tok: output += Meta(tok.Name, output); break;
                    case SheetWords.PatternItem.Grp g: output += Group(g.Alts, g.Quant); break;
                }
            }
            return output;
        }
        string Group(List<List<SheetWords.PatternItem>> groupAlts, string? quant)
        {
            if (quant == "?" && flags is not null)
            {
                foreach (var option in forms["options"]?.Array ?? [])
                {
                    var needs = option["needs"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? [];
                    bool holds;
                    if (option["token"]?.String is { } token)
                    {
                        holds = groupAlts.Any(a => SheetWords.HasToken(a, token));
                    }
                    else
                    {
                        var words = option["words"]?.String ?? "\u0001";
                        holds = groupAlts.Any(a => SheetWords.LiteralWords(a).Contains(words, StringComparison.Ordinal));
                    }
                    if (holds && !needs.Any(flags.Contains)) return "";
                }
            }
            if (quant is null)
            {
                var texts = groupAlts.Select(Seq).ToList();
                return texts.Count == 1 ? texts[0] : grp[0] + string.Join(either, texts) + grp[1];
            }
            var lead = "";
            string inner;
            if (groupAlts.Count == 1)
            {
                var items = new List<SheetWords.PatternItem>(groupAlts[0]);
                if (items.Count > 0 && items[0] is SheetWords.PatternItem.Lit { Text: " " }) { lead = " "; items.RemoveAt(0); }
                if (items.Count == 1 && items[0] is SheetWords.PatternItem.Grp { Quant: null } single)
                    inner = string.Join(either, single.Alts.Select(Seq));
                else
                    inner = Seq(items);
            }
            else
            {
                inner = string.Join(either, groupAlts.Select(Seq));
            }
            return lead + opt[0] + inner + opt[1] + (quant == "?" ? "" : repeatWord);
        }
        return string.Join(either, alts.Select(Seq));
    }
}

// MARK: - The format files, read with their key order

/// A JSON value that keeps an object's keys in written order: the sheet lists verbs and what a question has in the order
/// formats/cues.json writes them, which `JSONValue` (a dictionary) does not keep. The drawer's prompt reads it too (`DrawerPrompt`).
internal abstract record SheetJSON
{
    private SheetJSON() { }

    public sealed record Null : SheetJSON;
    public sealed record Bool(bool Value) : SheetJSON;
    public sealed record Number(string Text) : SheetJSON;
    public sealed record StringCase(string Value) : SheetJSON;
    public sealed record ArrayCase(List<SheetJSON> Items) : SheetJSON;
    public sealed record Object(List<(string Key, SheetJSON Value)> Members) : SheetJSON;

    public SheetJSON? this[string key] => this is Object o ? o.Members.Where(m => m.Key == key).Select(m => m.Value).FirstOrDefault() : null;

    public List<string> Keys => this is Object o ? o.Members.Select(m => m.Key).ToList() : [];
    public string? String => this is StringCase s ? s.Value : null;
    public List<SheetJSON> Array => this is ArrayCase a ? a.Items : [];
    public int? Int => this is Number n && long.TryParse(n.Text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var v) && v >= int.MinValue && v <= int.MaxValue ? (int)v : null;
    public List<(string, SheetJSON)> Pairs => this is Object o ? o.Members.Select(m => (m.Key, m.Value)).ToList() : [];
    public string? NumberText => this is Number n ? n.Text : null;

    public static SheetJSON Parse(byte[] data)
    {
        var reader = new SheetJSONReader(CueScalars.Of(Encoding.UTF8.GetString(data)));
        var value = reader.Value();
        reader.Space();
        if (reader.At != reader.Text.Length) throw new SheetJSONReader.Failure(reader.At);
        return value;
    }
}

internal sealed class SheetJSONReader(int[] text)
{
    public sealed class Failure(int at) : Exception($"the JSON can't be read at {at}")
    {
        public int At { get; } = at;
    }

    public int[] Text { get; } = text;
    public int At { get; private set; }

    public void Space()
    {
        while (At < Text.Length && (Text[At] == ' ' || Text[At] == '\n' || Text[At] == '\r' || Text[At] == '\t')) At += 1;
    }

    private void Expect(string s)
    {
        foreach (var c in s)
        {
            if (At >= Text.Length || Text[At] != c) throw new Failure(At);
            At += 1;
        }
    }

    public SheetJSON Value()
    {
        Space();
        if (At >= Text.Length) throw new Failure(At);
        switch (Text[At])
        {
            case '{':
                {
                    At += 1;
                    var pairs = new List<(string, SheetJSON)>();
                    Space();
                    if (At < Text.Length && Text[At] == '}') { At += 1; return new SheetJSON.Object(pairs); }
                    while (true)
                    {
                        Space();
                        var key = String();
                        Space();
                        Expect(":");
                        pairs.Add((key, Value()));
                        Space();
                        if (At >= Text.Length) throw new Failure(At);
                        if (Text[At] == ',') { At += 1; continue; }
                        Expect("}");
                        return new SheetJSON.Object(pairs);
                    }
                }
            case '[':
                {
                    At += 1;
                    var items = new List<SheetJSON>();
                    Space();
                    if (At < Text.Length && Text[At] == ']') { At += 1; return new SheetJSON.ArrayCase(items); }
                    while (true)
                    {
                        items.Add(Value());
                        Space();
                        if (At >= Text.Length) throw new Failure(At);
                        if (Text[At] == ',') { At += 1; continue; }
                        Expect("]");
                        return new SheetJSON.ArrayCase(items);
                    }
                }
            case '"':
                return new SheetJSON.StringCase(String());
            case 't':
                Expect("true");
                return new SheetJSON.Bool(true);
            case 'f':
                Expect("false");
                return new SheetJSON.Bool(false);
            case 'n':
                Expect("null");
                return new SheetJSON.Null();
            default:
                {
                    var start = At;
                    while (At < Text.Length && "-+.eE0123456789".Contains((char)Text[At]) && Text[At] < 128) At += 1;
                    if (At <= start) throw new Failure(At);
                    return new SheetJSON.Number(CueScalars.String(Text, start, At));
                }
        }
    }

    public string String()
    {
        Expect("\"");
        var output = new StringBuilder();
        uint? pendingHigh = null;
        while (At < Text.Length)
        {
            var c = Text[At];
            At += 1;
            if (c == '"') return output.ToString();
            if (c != '\\') { output.Append(CueScalars.String(c)); continue; }
            if (At >= Text.Length) break;
            var e = Text[At];
            At += 1;
            switch (e)
            {
                case 'n': output.Append('\n'); break;
                case 't': output.Append('\t'); break;
                case 'r': output.Append('\r'); break;
                case 'b': output.Append('\b'); break;
                case 'f': output.Append('\f'); break;
                case 'u':
                    {
                        if (At + 4 > Text.Length || !uint.TryParse(CueScalars.String(Text, At, At + 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var code)
                            || CueScalars.String(Text, At, At + 4).Any(ch => !char.IsAsciiHexDigit(ch)))
                            throw new Failure(At);
                        At += 4;
                        if (code is >= 0xD800 and < 0xDC00)
                        {
                            pendingHigh = code;
                        }
                        else if (code is >= 0xDC00 and < 0xE000 && pendingHigh is { } high)
                        {
                            pendingHigh = null;
                            output.Append(char.ConvertFromUtf32((int)(0x10000 + ((high - 0xD800) << 10) + (code - 0xDC00))));
                        }
                        else if (code is < 0xD800 or >= 0xE000)
                        {
                            output.Append(char.ConvertFromUtf32((int)code));
                        }
                        break;
                    }
                default:
                    output.Append(CueScalars.String(e));
                    break;
            }
        }
        throw new Failure(At);
    }
}

/// What the sheet reads of formats/cues.json, figure.json and sheet.json, read once from the bundled copies.
file sealed class SheetFormat
{
    public SheetJSON Words { get; }
    public string Asked { get; }
    public List<string> VerbOrder { get; }
    public Dictionary<string, string> Patterns { get; }
    public List<string> HasOrder { get; }
    public Dictionary<string, string> HasText { get; }
    public Dictionary<string, string> RoomText { get; }
    public Dictionary<string, Dictionary<string, List<string>>> Rights { get; }
    public string Nothing { get; }
    public Dictionary<string, int> Most { get; }
    public int Longest { get; }
    public Dictionary<string, string> Tokens { get; }
    /// cues.json tag.typed, and figure.json marks' text: how many characters of words each mark holds.
    public List<string> Typed { get; }
    public Dictionary<string, int> MarkText { get; }
    /// cues.json verbs' teach words, the views in order with their form, alias and type, and figure.json's kept words, mark
    /// kinds, mark ages and each room's most cells in a list (limits strip-cells).
    public Dictionary<string, SheetJSON> Teach { get; }
    /// cues.json rights.takes: what else each right lets a room do, as the rooms that take it.
    public Dictionary<string, HashSet<string>> Takes { get; }
    public List<(string Word, string Form, string? Alias, string? Type)> Views { get; }
    public Dictionary<string, string> ViewTeach { get; }
    public List<string> Kept { get; }
    public HashSet<string> MarkKinds { get; }
    public int Ages { get; }
    public Dictionary<string, int> StripCells { get; }

    public static readonly SheetFormat Shared = Load();

    private static SheetFormat Load()
    {
        try
        {
            return new SheetFormat();
        }
        catch (Exception e)
        {
            throw new InvalidOperationException($"the bundled board formats can't be read for the session sheet: {e.Message}", e);
        }
    }

    private SheetFormat()
    {
        var sheet = SheetJSON.Parse(BoardFormats.Data("sheet"));
        var cues = SheetJSON.Parse(BoardFormats.Data("cues"));
        var figure = SheetJSON.Parse(BoardFormats.Data("figure"));
        Words = sheet["session"] ?? new SheetJSON.Null();
        Asked = sheet["asked"]?.String ?? "";
        var verbs = cues["verbs"] ?? new SheetJSON.Null();
        VerbOrder = verbs.Keys;
        Patterns = [];
        foreach (var verb in verbs.Keys) if (verbs[verb]?["pattern"]?.String is { } pattern) Patterns[verb] = pattern;
        var rightsJSON = cues["rights"] ?? new SheetJSON.Null();
        HasOrder = rightsJSON["has"]?.Keys ?? [];
        HasText = [];
        foreach (var k in HasOrder) if (rightsJSON["has"]?[k]?.String is { } text) HasText[k] = text;
        RoomText = [];
        foreach (var k in rightsJSON["rooms"]?.Keys ?? []) if (rightsJSON["rooms"]?[k]?.String is { } text) RoomText[k] = text;
        Rights = [];
        var rightsVerbs = rightsJSON["verbs"] ?? new SheetJSON.Null();
        foreach (var verb in rightsVerbs.Keys)
        {
            if (verb == "about") continue;
            if (rightsVerbs[verb] is not SheetJSON.Object rooms) continue;
            var byRoom = new Dictionary<string, List<string>>();
            foreach (var (room, needs) in rooms.Members) byRoom[room] = needs.Array.Select(v => v.String).OfType<string>().ToList();
            Rights[verb] = byRoom;
        }
        Nothing = rightsJSON["nothing"]?.String ?? "";
        Most = [];
        foreach (var k in cues["tag"]?["most"]?.Keys ?? []) if (cues["tag"]?["most"]?[k]?.Int is { } n) Most[k] = n;
        Longest = cues["tag"]?["longest"]?.Int ?? 0;
        Typed = cues["tag"]?["typed"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? [];
        MarkText = [];
        foreach (var verb in figure["marks"]?.Keys ?? []) if (figure["marks"]?[verb]?["text"]?.Int is { } n) MarkText[verb] = n;
        Teach = [];
        foreach (var verb in verbs.Keys) if (verbs[verb]?["teach"] is { } t) Teach[verb] = t;
        Takes = [];
        foreach (var k in rightsJSON["takes"]?.Keys ?? [])
        {
            if (k == "about") continue;
            Takes[k] = (rightsJSON["takes"]?[k]?.Array.Select(v => v.String).OfType<string>() ?? []).ToHashSet();
        }
        var viewsJSON = cues["views"] ?? new SheetJSON.Null();
        Views = [];
        foreach (var word in viewsJSON.Keys)
        {
            if (viewsJSON[word]?["form"]?.String is not { } form) continue;
            Views.Add((word, form, viewsJSON[word]?["alias"]?.String, viewsJSON[word]?["type"]?.String));
        }
        ViewTeach = [];
        foreach (var word in viewsJSON.Keys) if (viewsJSON[word]?["teach"]?.String is { } t) ViewTeach[word] = t;
        Kept = figure["identity"]?["kept"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? [];
        MarkKinds = (figure["marks"]?.Keys ?? []).ToHashSet();
        Ages = figure["marks"]?["ages"]?.Int ?? 0;
        StripCells = [];
        foreach (var limit in figure["limits"]?["list"]?.Array ?? [])
        {
            if (limit["id"]?.String != "strip-cells") continue;
            foreach (var room in new[] { "page", "lesson", "interview" })
            {
                if (limit[room]?.Int is { } n) StripCells[room] = n;
                else StripCells.Remove(room);
            }
        }
        // As the reference merges them: figure.json's address tokens, then cues.json's own over them.
        Tokens = [];
        var address = figure["address"]?["tokens"] ?? new SheetJSON.Null();
        foreach (var k in address.Keys)
        {
            if (address[k]?.String is { } t) Tokens[k] = t;
            else Tokens.Remove(k);
        }
        var own = cues["tokens"] ?? new SheetJSON.Null();
        foreach (var k in own.Keys)
        {
            if (own[k]?.String is { } t) Tokens[k] = t;
            else Tokens.Remove(k);
        }
    }

    public string Word(string key) => Words[key]?.String ?? "";

    /// A teach text as the session writes it (`formats/sheet.json` session.forms.needs, sheet.py `parts`).
    public string Parts(SheetJSON? value, HashSet<string> flags)
    {
        if (value?.String is { } s) return s;
        return string.Concat((value?.Array ?? []).Select(part =>
        {
            var needs = part["needs"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? [];
            return needs.Count == 0 || needs.Any(flags.Contains) ? part["text"]?.String : null;
        }).OfType<string>());
    }

    /// A number of the sheet's own words, such as menuPointsEach; 0 when it has none.
    public int WordNumber(string key) => Words[key]?.Int ?? 0;
    public SheetJSON Join => Words["join"] ?? new SheetJSON.Null();
    public string Joiner(string key) => Join[key]?.String ?? "";
    public string Line(string verb) => Words["lines"]?[verb]?.String ?? "";
    public List<string> Sketches => Words["sketches"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? [];
    public string? CueWords(string key) => Words["words"]?[key]?.String;
    public SheetJSON Forms => Words["forms"] ?? new SheetJSON.Null();
    public SheetJSON Means => Words["means"] ?? new SheetJSON.Null();
    public List<string> OwnNames => Words["ownNames"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? [];

    /// The most cells a list may draw in a room (`room_cells`).
    public int RoomCells(string room) => StripCells.TryGetValue(room, out var n) ? n : StripCells.GetValueOrDefault("lesson");

    /// (least, most) from a token's `{a,b}`, as cues.json writes its lengths.
    public (int, int)? Limits(string token)
    {
        if (!Tokens.TryGetValue(token, out var pattern)) return null;
        var m = SheetWords.Bounds.Match(pattern);
        if (!m.Success || !int.TryParse(m.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var lo)
            || !int.TryParse(m.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var hi)) return null;
        return (lo, hi);
    }

    /// The tone token's words, as the sheet lists them after `as`.
    public List<string> Tones => Tokens.TryGetValue("tone", out var tone) ? SheetWords.Lowercase.Matches(tone).Select(m => m.Value).ToList() : [];
}

// MARK: - Values written as a cue writes them

file static class SheetWords
{
    public static readonly Regex Bounds = Rx.Make("\\{(\\d+),(\\d+)\\}");
    public static readonly Regex Lowercase = Rx.Make("[a-z]+");
    public static readonly Regex CharacterClasses = Rx.Make("\\[[0-9]-[0-9]\\](?:\\[[0-9]-[0-9]\\][?*+]?)*");
    private static readonly Regex CueNumber = Rx.Make("\\A-?[0-9]+(?:\\.[0-9]+)?\\z");
    private static readonly Regex Quantifier = Rx.Make("\\A\\d*,\\d*\\z");
    private static readonly Regex Capitals = Rx.Make("\\b[A-Z]+\\b");
    private static readonly Regex Repeats = Rx.Make("\\{0,(\\d+)\\}");
    private static readonly Regex RowAddress = Rx.Make("\\A(\\d+)/\\d+\\z");

    /// A JSON value's truth as the reference's language reads it: null, false, zero, an empty text, list or object are false.
    public static bool Truthy(JSONValue? v) => v switch
    {
        null or JSONValue.Null => false,
        JSONValue.Bool b => b.Value,
        JSONValue.Int i => i.Value != 0,
        JSONValue.Double d => d.Value != 0,
        JSONValue.String s => s.Value.Length > 0,
        JSONValue.Array a => a.Value.Count > 0,
        JSONValue.Object o => o.Value.Count > 0,
        _ => false,
    };

    /// A value as a slot holds it: a text as written, a whole number in digits.
    public static string SlotText(JSONValue? v) => v switch
    {
        JSONValue.String s => s.Value,
        JSONValue.Int i => i.Value.ToString(CultureInfo.InvariantCulture),
        JSONValue.Double d => SessionSheet.SessionSheetNumberText(d.Value),
        JSONValue.Bool b => b.Value ? "True" : "False",
        null or JSONValue.Null => "None",
        _ => v.CompactText,
    };

    /// A number of the cue grammar: formats/cues.json tokens.value, its number.
    public static bool IsCueNumber(string s) => CueNumber.IsMatch(s);

    /// A text in double quotes, with every character a quoted value can't hold written as \x and two hex digits.
    public static string QuotedValue(string s)
    {
        var output = new StringBuilder("\"");
        foreach (var c in CueScalars.Of(s))
        {
            if (c == '"' || c == '[' || c == ']' || c == '\\' || c < 32 || c == 127) output.Append("\\x").Append(c.ToString("x2", CultureInfo.InvariantCulture));
            else output.Append(CueScalars.String(c));
        }
        return output.Append('"').ToString();
    }

    public static string? ScalarValue(JSONValue v)
    {
        switch (v)
        {
            case JSONValue.Null: return "null";
            case JSONValue.Bool b: return b.Value ? "true" : "false";
            case JSONValue.Int i: return i.Value.ToString(CultureInfo.InvariantCulture);
            case JSONValue.Double d:
                {
                    var s = SessionSheet.SessionSheetNumberText(d.Value);
                    return IsCueNumber(s) ? s : null;
                }
            case JSONValue.String s: return QuotedValue(s.Value);
            default: return null;
        }
    }

    public static bool IsScalar(JSONValue v) => v is not JSONValue.Array and not JSONValue.Object;

    /// Values as formats/cues.json tokens.values writes them: spaces between, / before the next row. Null when the value can't be
    /// written so: a map, a list nested deeper than rows, an empty list.
    public static string? CueValues(JSONValue v)
    {
        if (v is not JSONValue.Array array) return ScalarValue(v);
        var items = array.Value;
        if (items.Count == 0) return null;
        List<string?> parts;
        if (items.All(IsScalar))
        {
            parts = items.Select(ScalarValue).ToList();
        }
        else if (items.All(item => item is JSONValue.Array row && row.Value.Count > 0 && row.Value.All(IsScalar)))
        {
            var rows = new List<string>();
            foreach (var item in items)
            {
                var cells = ((JSONValue.Array)item).Value.Select(ScalarValue).ToList();
                if (cells.Any(c => c is null)) return null;
                rows.Add(string.Join(" ", cells.OfType<string>()));
            }
            parts = [string.Join(" / ", rows)];
        }
        else
        {
            return null;
        }
        if (parts.Any(p => p is null)) return null;
        return string.Join(" ", parts.OfType<string>());
    }

    /// The sheet's slots filled in one pass, `{name}` alone (never `{{name}}`): a value is never read again for slots.
    public static string FillSlots(string template, Dictionary<string, string> slots)
    {
        var output = new StringBuilder();
        var i = 0;
        static bool IsSlotLetter(char c) => c is >= 'a' and <= 'z' || c == '_';
        while (i < template.Length)
        {
            if (template[i] == '{' && (i == 0 || template[i - 1] != '{'))
            {
                var j = i + 1;
                while (j < template.Length && IsSlotLetter(template[j])) j++;
                if (j > i + 1 && j < template.Length && template[j] == '}' && (j + 1 == template.Length || template[j + 1] != '}'))
                {
                    if (slots.TryGetValue(template[(i + 1)..j], out var value))
                    {
                        output.Append(value);
                        i = j + 1;
                        continue;
                    }
                }
            }
            output.Append(template[i]);
            i += 1;
        }
        return output.ToString();
    }

    /// Slots from name and value pairs.
    public static Dictionary<string, string> Slots(params string[] pairs)
    {
        var slots = new Dictionary<string, string>();
        for (var i = 0; i + 1 < pairs.Length; i += 2) slots[pairs[i]] = pairs[i + 1];
        return slots;
    }

    /// `text.trimmingCharacters(in: .whitespaces).isEmpty`: nothing but spaces and tabs.
    public static bool IsBlank(string text) => text.All(c => c == '\t' || char.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator);

    // MARK: - The grammar, written from formats/cues.json's patterns

    /// One item of a verb's pattern: a literal, a token, or a group of alternatives with its quantifier (sheet.py `_pattern_items`).
    public abstract record PatternItem
    {
        private PatternItem() { }

        public sealed record Lit(string Text) : PatternItem;
        public sealed record Tok(string Name) : PatternItem;
        public sealed record Grp(List<List<PatternItem>> Alts, string? Quant) : PatternItem;
    }

    public static (List<List<PatternItem>> Alts, int End) PatternItems(char[] p, int start)
    {
        var alts = new List<List<PatternItem>>();
        var items = new List<PatternItem>();
        var i = start;
        while (i < p.Length)
        {
            var c = p[i];
            if (c == ')') break;
            int close;
            if (c == '|')
            {
                alts.Add(items); items = []; i += 1;
            }
            else if (c == '(' && i + 2 < p.Length && p[i + 1] == '?' && p[i + 2] == ':')
            {
                var (inner, end) = PatternItems(p, i + 3);
                i = end + 1;
                string? quant = null;
                if (i < p.Length && "?*+".Contains(p[i]))
                {
                    quant = p[i].ToString(); i += 1;
                }
                else if (i < p.Length && p[i] == '{' && (close = System.Array.IndexOf(p, '}', i)) >= 0
                         && Quantifier.IsMatch(new string(p, i + 1, close - i - 1)))
                {
                    quant = new string(p, i, close - i + 1); i = close + 1;
                }
                items.Add(new PatternItem.Grp(inner, quant));
            }
            else if (c == '<' && (close = System.Array.IndexOf(p, '>', i)) >= 0)
            {
                items.Add(new PatternItem.Tok(new string(p, i + 1, close - i - 1))); i = close + 1;
            }
            else if (c == '\\' && i + 1 < p.Length)
            {
                items.Add(new PatternItem.Lit(p[i + 1].ToString())); i += 2;
            }
            else if (c == '[' && (close = System.Array.IndexOf(p, ']', i)) >= 0)
            {
                items.Add(new PatternItem.Lit(new string(p, i, close - i + 1))); i = close + 1;
            }
            else
            {
                items.Add(new PatternItem.Lit(c.ToString())); i += 1;
            }
        }
        alts.Add(items);
        return (alts, i);
    }

    public static bool HasToken(List<PatternItem> items, string name) => items.Any(item => item switch
    {
        PatternItem.Tok t => t.Name == name,
        PatternItem.Grp g => g.Alts.Any(a => HasToken(a, name)),
        _ => false,
    });

    /// The literal text of a group's items, its subgroups' included (sheet.py `_words_of`).
    public static string LiteralWords(List<PatternItem> items) => string.Concat(items.Select(item => item switch
    {
        PatternItem.Lit l => l.Text,
        PatternItem.Tok => "\0",
        PatternItem.Grp g => LiteralWords(g.Alts.SelectMany(a => a).ToList()),
        _ => "",
    }));

    /// The meta-names the texts use, each that sheet.json session.means explains, in its order (sheet.py `metas_of`).
    public static List<string> Metas(List<string> texts)
    {
        var used = new HashSet<string>();
        foreach (var t in texts) foreach (Match m in Capitals.Matches(t)) used.Add(m.Value);
        return SheetFormat.Shared.Means.Keys.Where(used.Contains).ToList();
    }

    public static bool HasCapitalW(string form) => Capitals.Matches(form).Any(m => m.Value == "W");

    public static (bool Ok, int Value) Repeat(string pattern)
    {
        var m = Repeats.Match(pattern);
        return m.Success && int.TryParse(m.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? (true, n) : (false, 0);
    }

    public static int? RowOf(string one)
    {
        var m = RowAddress.Match(one);
        return m.Success && int.TryParse(m.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var r) ? r : null;
    }

    // MARK: - Sizes and shapes of a test's value

    /// How many cells a value draws (sheet.py `cells`): a text at the top is its characters, a list its leaves.
    public static int? ValueCells(JSONValue v, bool top = true)
    {
        switch (v)
        {
            case JSONValue.String s:
                return top ? CueScalars.Count(s.Value) : 1;
            case JSONValue.Array a:
                {
                    var total = 0;
                    foreach (var x in a.Value)
                    {
                        if (ValueCells(x, top: false) is not { } n) return null;
                        total += n;
                    }
                    return total;
                }
            case JSONValue.Object:
                return null;
            default:
                return 1;
        }
    }

    /// A value cut to at most `most` cells (sheet.py `smaller`).
    public static JSONValue? SmallerValue(JSONValue v, int most)
    {
        if (v is JSONValue.String s)
        {
            var cut = CueScalars.Prefix(s.Value, most);
            return cut.Length == 0 ? null : new JSONValue.String(cut);
        }
        if (v is not JSONValue.Array array || array.Value.Count == 0) return null;
        var items = array.Value;
        if (items.All(IsScalar)) return new JSONValue.Array(items.Take(most).ToList());
        var kept = new List<JSONValue>();
        var total = 0;
        foreach (var row in items)
        {
            if (ValueCells(row, top: false) is not { } n || total + n > most) break;
            kept.Add(row);
            total += n;
        }
        return kept.Count == 0 ? null : new JSONValue.Array(kept);
    }

    public static bool IsNumberValue(JSONValue v) => v is JSONValue.Int or JSONValue.Double;

    public static bool IsFlat(JSONValue v) => v is JSONValue.Array a && a.Value.Count > 0 && a.Value.All(IsScalar);

    /// The address of one part of the figure a view draws a value as, or nil when that view would draw nothing of it (sheet.py
    /// `family_address`).
    public static string? FamilyAddress((string Word, string Form, string? Alias, string? Type) view, JSONValue value, string fid)
    {
        var items = value.ArrayValue ?? [];
        switch (view.Form)
        {
            case "chart":
                if (view.Alias == "pairs")
                {
                    var ok = items.Count > 0 && items.All(pair =>
                    {
                        if (pair.ArrayValue is not { Count: 2 } ends || !ends.All(IsNumberValue) || ends[0].DoubleValue is not { } a || ends[1].DoubleValue is not { } b) return false;
                        return a <= b;
                    });
                    return ok ? $"{fid}.0" : null;
                }
                return IsFlat(value) && items.All(IsNumberValue) ? (items.Count > 1 ? "1" : "0") : null;
            case "grid":
                if (view.Alias == "binary")
                {
                    var ok = IsFlat(value) && items.All(v =>
                    {
                        if (!IsNumberValue(v) || v.DoubleValue is not { } d) return false;
                        return d == Math.Truncate(d) && d >= 0;
                    });
                    return ok ? "0/0" : null;
                }
                if (view.Alias is null && items.Count > 0 && items.All(IsFlat)) return "0/0";
                return null;
            case "row":
                if (view.Alias is null && view.Type == "list" && IsFlat(value)) return items.Count > 1 ? "1" : "0";
                return null;
            default:
                return null;
        }
    }
}

// MARK: - One session

/// sheet.py's `Session`, step for step: the verbs, the names, one worked line per verb, and the text.
file sealed class SheetSession
{
    private readonly SheetFormat format = SheetFormat.Shared;
    private readonly JSONValue f;
    private readonly string room;
    private readonly SheetWhen when;
    /// build.walk: a walkthrough's words for roles and own names.
    private readonly bool walks;
    private readonly JSONValue? has;
    private readonly bool viewsRight;
    /// What a teach part may need (`formats/sheet.json` session.forms.needs): the verbs, what the question has, the rights the
    /// room takes, and grid when a passed input or a table is drawn as a grid.
    private readonly HashSet<string> flags;
    public List<string> Verbs { get; }
    public Dictionary<string, string> Lines { get; } = [];
    private readonly List<string> skipped = [];
    /// build.worked: the lines after the verbs' own, one for each other way to draw the input, and one of the learner's own names.
    private List<string> families = [];
    private List<string> owned = [];

    private readonly JSONValue? menu;
    /// facts.runs: the runs the page can put up, in their order.
    private readonly List<JSONValue> runs;
    private List<JSONValue>? data;
    private List<JSONValue>? put;
    private readonly List<string> pictures;
    /// build.worked: an interview's see of a test whose input is over the room's cells.
    private bool big;

    public SheetSession(SessionSheet sheet)
    {
        room = RawEnum.Of(sheet.Room);
        // build.menu: a room that shows no answers lists each figure's example groups alone.
        var takes = SheetFormat.Shared.Takes;
        var facts = sheet.Facts.Json;
        if (!(takes.GetValueOrDefault("answers")?.Contains(room) ?? false) && facts is JSONValue.Object all)
        {
            var copy = new Dictionary<string, JSONValue>(all.Value)
            {
                ["figures"] = new JSONValue.Array(InterviewMenu(facts["figures"]?.ArrayValue ?? [])),
            };
            facts = new JSONValue.Object(copy);
        }
        f = facts;
        when = sheet.When;
        walks = sheet.Walks;
        has = facts["has"];
        var rights = new HashSet<string>();
        foreach (var (verb, rooms) in SheetFormat.Shared.Rights)
        {
            if (!rooms.TryGetValue(room, out var needs)) continue;
            if (needs.Count == 0 || needs.Any(n => SheetWords.Truthy(facts["has"]?[n]))) rights.Add(verb);
        }
        viewsRight = takes.GetValueOrDefault("views")?.Contains(room) ?? false;
        var allowed = sheet.Verbs.ToHashSet();
        // build.verbs: in a room with no views, a put names nothing it can read unless a parameter is passed or a table is there.
        var puttable = viewsRight || (facts["params"]?.ArrayValue ?? []).Any(p => SheetWords.Truthy(p["passed"]))
            || (facts["tables"]?.ArrayValue ?? []).Count > 0;
        // build.verbs: run and step are left out when the facts list no run (facts.runs): the page holds nothing to put up, unless
        // the caller records the learner's runs.
        // build.runs: a room without solutions lists only the wrong ideas' runs, which its host lets through.
        var solutions = takes.GetValueOrDefault("solutions")?.Contains(room) ?? false;
        var listed = (facts["runs"]?.ArrayValue ?? []).Where(r => solutions || SheetWords.Truthy(r["wrong"])).ToList();
        var walkable = listed.Count > 0 || sheet.Records;
        var figures = facts["figures"]?.ArrayValue ?? [];
        // build.verbs: an interview whose menu holds no example group has nothing for show or add.
        var showable = (takes.GetValueOrDefault("answers")?.Contains(room) ?? false) || figures.Count > 0;
        Verbs = SheetFormat.Shared.VerbOrder.Where(v =>
            rights.Contains(v) && allowed.Contains(v) && (v != "put" || puttable) && (walkable || !new[] { "run", "step", "try" }.Contains(v))
            && (showable || (v != "show" && v != "add"))).ToList();
        var flagSet = new HashSet<string>(Verbs);
        foreach (var k in SheetFormat.Shared.HasOrder) if (SheetWords.Truthy(facts["has"]?[k])) flagSet.Add(k);
        foreach (var (k, rooms) in takes) if (rooms.Contains(room)) flagSet.Add(k);
        var gridInput = (facts["params"]?.ArrayValue ?? []).Any(p => SheetWords.Truthy(p["passed"]) && p["draw"]?["form"]?.StringValue == "grid");
        if (gridInput || (facts["tables"]?.ArrayValue ?? []).Count > 0) flagSet.Add("grid");
        // build.rules: a lesson's map, the system figure diagram (formats/figure.json engine.map).
        if (flagSet.Contains("column") && figures.Any(x => x["id"]?.StringValue == "diagram" && x["nodes"] is not null)) flagSet.Add("map");
        flags = flagSet;
        menu = figures.FirstOrDefault(x => (x["parts"]?.ArrayValue?.Count ?? 0) > 1) ?? figures.FirstOrDefault();
        runs = listed;
        data = SheetWords.Truthy(facts["data"]) ? facts["data"]?.ArrayValue?.ToList() : null;
        put = SheetWords.Truthy(facts["put"]) ? facts["put"]?.ArrayValue?.ToList() : null;
        pictures = (facts["pictures"]?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToList();
        SizeForRoom();
        Work();
    }

    /// build.worked: a see whose input is over the room's cells has no line, a put's values are cut to fit, and the marks land on
    /// no figure that would never go up. In an interview every input is held to it, in a lesson an input drawn as a row.
    private void SizeForRoom()
    {
        var most = format.RoomCells(room);
        bool Held(string name) => room == "interview" || FormOf(name) == "row";
        if (data?.FirstOrDefault()?.StringValue is { } dataName && Held(dataName))
        {
            var value = ValueOf(dataName);
            var n = value is null ? null : SheetWords.ValueCells(value);
            big = n is null || n > most;
        }
        if (put?.FirstOrDefault()?.StringValue is { } putName && Held(putName))
        {
            var value = ValueOf(putName);
            var n = value is null ? null : SheetWords.ValueCells(value);
            if (n is null || n > most)
            {
                var smaller = value is null ? null : SheetWords.SmallerValue(value, most);
                var values = smaller is null ? null : SheetWords.CueValues(smaller);
                put = values is null ? null : [new JSONValue.String(putName), new JSONValue.String(values)];
            }
        }
        if (big)
        {
            var putFigure = put?.FirstOrDefault()?.StringValue?.ToLowerInvariant().Replace('_', '-');
            var dataFigure = (data?.Count ?? 0) > 1 ? data![1].StringValue : null;
            if (putFigure is null || putFigure != dataFigure) data = null;
        }
    }

    /// The form an input is drawn as: a parameter's draw, or a table's grid.
    private string? FormOf(string name)
    {
        var param = (f["params"]?.ArrayValue ?? []).FirstOrDefault(p => p["name"]?.StringValue == name);
        if (param is null) return (f["tables"]?.ArrayValue ?? []).Any(t => t["name"]?.StringValue == name) ? "grid" : null;
        return param["draw"]?["form"]?.StringValue;
    }

    /// The first example's value of an input: a parameter's argument, or a table's rows.
    private JSONValue? ValueOf(string name)
    {
        var example = f["example"];
        if (example?["args"]?.ObjectValue is { } args && args.TryGetValue(name, out var v)) return v;
        return example?["tables"]?[name]?["rows"];
    }

    /// sheet.json ownNames that name nothing of this question: its parameters, tables and figures.
    private List<string> OwnNames()
    {
        var used = new HashSet<string>();
        foreach (var p in f["params"]?.ArrayValue ?? []) if (p["name"]?.StringValue is { } n) used.Add(n.ToLowerInvariant());
        foreach (var t in f["tables"]?.ArrayValue ?? []) if (t["name"]?.StringValue is { } n) used.Add(n.ToLowerInvariant());
        foreach (var x in f["figures"]?.ArrayValue ?? []) if (x["id"]?.StringValue is { } n) used.Add(n);
        return format.OwnNames.Where(n => !used.Contains(n)).ToList();
    }

    private bool HasIt(string key) => SheetWords.Truthy(has?[key]);

    /// The menu an interview may show (`formats/sheet.json` build.menu): each figure whose first group is an example, cut to its
    /// leading example groups, with the parts no later group adds; points, cells and words to quote only when nothing is cut.
    public static List<JSONValue> InterviewMenu(List<JSONValue> figures)
    {
        var output = new List<JSONValue>();
        foreach (var x in figures)
        {
            if (x is not JSONValue.Object o) continue;
            var roles = o.Value.GetValueOrDefault("roles")?.ArrayValue ?? [];
            var kept = new List<string>();
            foreach (var triple in roles)
            {
                var items = triple.ArrayValue ?? [];
                if (items.Count != 3 || items[1].StringValue != "example" || items[0].StringValue is not { } g) break;
                kept.Add(g);
            }
            if (kept.Count == 0) continue;
            var groups = o.Value.GetValueOrDefault("groups")?.ArrayValue ?? [];
            var adds = o.Value.GetValueOrDefault("adds")?.ArrayValue ?? [];
            static string? First(JSONValue v) => v.ArrayValue?.FirstOrDefault()?.StringValue;
            var later = new HashSet<string>();
            foreach (var a in adds.Where(a => !kept.Contains(First(a) ?? "")))
            {
                foreach (var p in a.ArrayValue?.Skip(1).FirstOrDefault()?.ArrayValue ?? []) if (p.StringValue is { } s) later.Add(s);
            }
            var parts = (o.Value.GetValueOrDefault("parts")?.ArrayValue ?? []).Where(p => !later.Contains(p.StringValue ?? "")).ToList();
            var shown = parts.Select(p => p.StringValue).OfType<string>().ToHashSet();
            var cut = new Dictionary<string, JSONValue>
            {
                ["id"] = o.Value.GetValueOrDefault("id") ?? JSONValue.NullValue,
                ["parts"] = new JSONValue.Array(parts),
                ["groups"] = new JSONValue.Array(kept.Select(g => (JSONValue)new JSONValue.String(g)).ToList()),
                ["caption"] = o.Value.GetValueOrDefault("caption") ?? JSONValue.NullValue,
                ["labels"] = new JSONValue.Array((o.Value.GetValueOrDefault("labels")?.ArrayValue ?? []).Where(l => shown.Contains(First(l) ?? "")).ToList()),
                ["adds"] = new JSONValue.Array(adds.Where(a => kept.Contains(First(a) ?? "")).ToList()),
                ["roles"] = new JSONValue.Array(roles.Where(r => kept.Contains(First(r) ?? "")).ToList()),
            };
            if (kept.Count == groups.Count)
            {
                foreach (var k in new[] { "points", "cells", "quotes" }) if (o.Value.GetValueOrDefault(k) is { } v) cut[k] = v;
            }
            output.Add(new JSONValue.Object(cut));
        }
        return output;
    }

    private string Say(string key, Dictionary<string, string>? slots = null) => SheetWords.FillSlots(format.Word(key), slots ?? []);

    /// One series of a chart's points on the menu line (`formats/sheet.json` build.menu): each point with its words while they
    /// are few, else the run of addresses once and the words in order, else the address's form alone.
    private string PointSeries(string series, List<string> words)
    {
        var list = format.Joiner("list");
        if (words.Count == 0) return Say("menuPointForm", SheetWords.Slots("series", series));
        if (words.Count <= format.WordNumber("menuPointsEach"))
            return string.Join(list, words.Select((w, i) => Say("menuPart", SheetWords.Slots("id", $"{series}.{i}", "words", w))));
        return Say("menuPointRun", SheetWords.Slots(
            "first", $"{series}.0", "last", $"{series}.{words.Count - 1}",
            "words", string.Join(list, words.Select(w => Say("menuPointWords", SheetWords.Slots("words", w))))));
    }

    private string Line(string verb, Dictionary<string, string>? slots = null) => SheetWords.FillSlots(format.Line(verb), slots ?? []);

    private string Tag(string cues) => Say("tag", SheetWords.Slots("cues", cues));

    private bool Fits(string cue) => CueScalars.Count(Tag(cue)) <= format.Longest;

    private string Spoken(List<string> items)
    {
        if (items.Count == 0) return "";
        return string.Join(format.Joiner("both"), new[] { string.Join(format.Joiner("list"), items.Take(items.Count - 1)), items[^1] }.Where(s => s.Length > 0));
    }

    // -- the names this session can use

    /// The figure the marks land on, and its targets (sheet.json build.facts).
    private (string? Fid, string? One, List<string>? Pair) Target()
    {
        (string? Fid, string? One, List<string>? Pair)? fromData = null;
        if (HasIt("tests") && data is { Count: > 1 } && SheetWords.Truthy(data[1]))
        {
            fromData = (data[1].StringValue, data.Count > 2 ? data[2].StringValue : null,
                        data.Count > 3 ? data[3].ArrayValue?.Select(v => v.StringValue).OfType<string>().ToList() : null);
        }
        (string? Fid, string? One, List<string>? Pair)? fromMenu = null;
        // build.facts: only the parts show puts up, those no later group adds.
        var first = menu?["groups"]?.ArrayValue?.FirstOrDefault()?.StringValue;
        var later = new HashSet<string>();
        foreach (var add in menu?["adds"]?.ArrayValue ?? [])
        {
            var items = add.ArrayValue ?? [];
            if (items.Count != 2 || items[0].StringValue == first) continue;
            foreach (var p in items[1].ArrayValue ?? []) if (p.StringValue is { } s) later.Add(s);
        }
        var menuParts = (menu?["parts"]?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().Where(p => !later.Contains(p)).ToList();
        // In a room that shows no answers the figure is held to its example groups, so all reaches parts not on view.
        if (menu is not null && Verbs.Contains("show") && (menuParts.Count > 0 || (format.Takes.GetValueOrDefault("answers")?.Contains(room) ?? false)))
            fromMenu = (menu["id"]?.StringValue, menuParts.FirstOrDefault() ?? "all", menuParts.Count > 1 ? [menuParts[0], menuParts[1]] : null);
        var picks = new (string? Fid, string? One, List<string>? Pair)?[]
        {
            (fromData is { } d ? (d.Pair ?? []).Count > 0 : false) ? fromData : null,
            fromMenu is not null && menuParts.Count > 0 ? fromMenu : null,
            fromData, fromMenu,
        };
        foreach (var pick in picks) if (pick is { } p) return p;
        return (null, null, null);
    }

    // -- one worked line per verb

    private void Work()
    {
        var (fid, one, pair) = Target();
        var tests = (f["tests"]?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToList();
        var test = tests.FirstOrDefault();
        var otherTest = tests.Count > 1 ? tests[1] : test;
        var menuID = menu?["id"]?.StringValue;
        var figureIDs = (f["figures"]?.ArrayValue ?? []).Select(x => x["id"]?.StringValue).OfType<string>().ToHashSet();
        var sketches = format.Sketches;
        var drawn = sketches.FirstOrDefault(s => !figureIDs.Contains(s) && s != fid) ?? sketches.LastOrDefault() ?? "";
        var fidText = string.IsNullOrEmpty(fid) ? null : fid;
        var some = fidText ?? (Verbs.Contains("show") ? menuID : null);
        var wordsMost = format.Limits("words")?.Item2 ?? 0;
        string Cut(string key) => format.CueWords(key) is { } w ? CueScalars.Prefix(w, wordsMost) : "";
        var output = new Dictionary<string, string>();
        if (!string.IsNullOrEmpty(menuID))
        {
            output["show"] = Line("show", SheetWords.Slots("figure", menuID));
            // show puts up the first group: a figure of one group leaves nothing to add.
            if ((menu?["groups"]?.ArrayValue?.Count ?? 0) > 1) output["add"] = Line("add", SheetWords.Slots("figure", menuID));
        }
        if (fidText is not null && !string.IsNullOrEmpty(one))
        {
            foreach (var verb in new[] { "point", "pointer", "highlight", "cross", "callout" })
                output[verb] = Line(verb, SheetWords.Slots("figure", fidText, "one", one, "words", Cut(verb)));
            output["unmark"] = Line("unmark", SheetWords.Slots("figure", fidText));
        }
        if (fidText is not null && pair is { Count: > 1 })
        {
            output["bracket"] = Line("bracket", SheetWords.Slots("figure", fidText, "from", pair[0], "to", pair[1], "words", Cut("bracket")));
            output["arrow"] = Line("arrow", SheetWords.Slots("figure", fidText, "from", pair[0], "to", pair[1]));
        }
        // build.worked: on a grid of the data an arrow and a callout aim at whole rows, whose ends sit at the grid's edge.
        if (fidText is not null && one is not null && SheetWords.RowOf(one) is { } r && data is { Count: > 1 } && data[1].StringValue == fidText
            && data[0].StringValue is { } rowName && ValueOf(rowName)?.ArrayValue is { } rows && rows.Count > r + 1)
        {
            output["arrow"] = Line("arrow", SheetWords.Slots("figure", fidText, "from", $"{r}/*", "to", $"{r + 1}/*"));
            output["callout"] = Line("callout", SheetWords.Slots("figure", fidText, "one", format.Word("menuAll"), "words", Cut("callout")));
        }
        if (data is not null && HasIt("tests") && !big)
            output["see"] = Line("see", SheetWords.Slots("name", SheetWords.SlotText(data.FirstOrDefault())));
        if (put is not null && HasIt("tests"))
            output["put"] = Line("put", SheetWords.Slots("name", SheetWords.SlotText(put.FirstOrDefault()), "values", SheetWords.SlotText(put.Count > 1 ? put[1] : null)));
        // build.facts: run's worked line names the first of facts.runs, its solution and its test.
        if (runs.FirstOrDefault() is { } firstRun && firstRun["solution"]?.StringValue is { Length: > 0 } solution
            && firstRun["test"]?.StringValue is { Length: > 0 } runTest)
        {
            output["run"] = Line("run", SheetWords.Slots("solution", solution, "test", runTest));
            output["step"] = Line("step");
        }
        if (HasIt("tests"))
        {
            var tryPut = put is null ? null
                : Line("try", SheetWords.Slots("name", SheetWords.SlotText(put.FirstOrDefault()), "values", SheetWords.SlotText(put.Count > 1 ? put[1] : null)));
            if (room == "interview" && tryPut is not null && Fits(tryPut)) output["try"] = tryPut;
            else if (!string.IsNullOrEmpty(otherTest)) output["try"] = Line("tryTest", SheetWords.Slots("test", otherTest));
        }
        else if (f["assumptions"]?.ArrayValue?.FirstOrDefault() is { } a)
        {
            if (SheetWords.CueValues(a["value"] ?? JSONValue.NullValue) is { } vals && SheetWords.IsCueNumber(vals))
                output["try"] = Line("try", SheetWords.Slots("name", SheetWords.SlotText(a["id"]), "values", vals));
        }
        output["draw"] = Line("draw", SheetWords.Slots("words", format.CueWords("draw") ?? "", "figure", drawn));
        output["note"] = Line("note", SheetWords.Slots("words", Cut("note")));
        if (pictures.FirstOrDefault() is { } picture) output["picture"] = Line("picture", SheetWords.Slots("name", picture));
        if (!string.IsNullOrEmpty(some)) output["clear"] = Line("clear", SheetWords.Slots("figure", some));
        else output["clear"] = Line("clearAll");
        foreach (var verb in Verbs)
        {
            if (output.TryGetValue(verb, out var cue) && Fits(cue)) Lines[verb] = cue;
            else skipped.Add(verb);
        }
        families = FamilyLines().Where(Fits).ToList();
        owned = OwnLine().Where(Fits).ToList();
    }

    /// build.worked: for each form but the input's own, the first view of the question's that draws the first example's input
    /// so, as a see with a point at an address of that form.
    private List<string> FamilyLines()
    {
        if (!viewsRight || !Verbs.Contains("see") || !Verbs.Contains("point") || !HasIt("tests") || data is null
            || data.FirstOrDefault()?.StringValue is not { } name || data.Count <= 1 || data[1].StringValue is not { Length: > 0 } fid
            || ValueOf(name) is not { } value) return [];
        if (FormOf(name) is not { } own || !(own == "row" || own == "grid") || SheetWords.ValueCells(value) is not { } n || n > format.RoomCells(room)) return [];
        var done = new HashSet<string> { own, "card" };
        var output = new List<string>();
        var taken = (f["params"]?.ArrayValue ?? []).FirstOrDefault(p => p["name"]?.StringValue == name)?["views"]?.ArrayValue ?? [];
        foreach (var word in taken.Select(v => v.StringValue).OfType<string>())
        {
            var index = format.Views.FindIndex(v => v.Word == word);
            if (index < 0) continue;
            var found = format.Views[index];
            if (done.Contains(found.Form) || SheetWords.FamilyAddress(found, value, fid) is not { } at) continue;
            done.Add(found.Form);
            output.Add(string.Join(format.Joiner("cues"), new[]
            {
                Line("seeAs", SheetWords.Slots("name", name, "view", word)),
                Line("point", SheetWords.Slots("figure", fid, "one", at)),
            }));
        }
        return output;
    }

    /// build.worked: two lists of the learner's own names in one figure, from the first example's list, and a pointer at a place
    /// of the second.
    private List<string> OwnLine()
    {
        if (!viewsRight || !Verbs.Contains("put") || !Verbs.Contains("pointer") || put is null || put.FirstOrDefault()?.StringValue is not { } name
            || put.Count <= 1 || put[1].StringValue is not { } values || ValueOf(name) is not { } value || !SheetWords.IsFlat(value)
            || (value.ArrayValue?.Count ?? 0) <= 1) return [];
        var names = OwnNames();
        if (names.Count < 2) return [];
        var words = CueScalars.Prefix(format.CueWords("pointer") ?? "", format.Limits("words")?.Item2 ?? 0);
        var at = $"{names[1]}.1";
        return
        [
            string.Join(format.Joiner("cues"), new[]
            {
                Line("putTwo", SheetWords.Slots("name", names[0], "other", names[1], "values", values)),
                Line("pointer", SheetWords.Slots("figure", names[0], "one", at, "words", words)),
            }),
        ];
    }

    // -- the sheet

    public string Text()
    {
        var lineJoin = format.Joiner("lines");
        var hasKeys = format.HasOrder.Where(HasIt).ToList();
        var output = new List<string>
        {
            Say("head"),
            Say("room", SheetWords.Slots("room", room, "about", format.RoomText.GetValueOrDefault(room) ?? "")),
            Say("has", SheetWords.Slots("has", hasKeys.Count == 0 ? Say("hasNothing")
                : string.Join(format.Joiner("words"), hasKeys.Select(k => format.HasText.GetValueOrDefault(k) ?? "")))),
        };
        if (Verbs.Count == 0)
        {
            output.Add(Say("noVerbs", SheetWords.Slots("nothing", format.Nothing)));
            return string.Join(lineJoin, output) + lineJoin;
        }
        var most = format.Most.GetValueOrDefault(room == "interview" ? "interview" : "lesson");
        var (lo, hi) = format.Limits("words") ?? (0, 0);
        var request = format.Limits("request");
        var targets = string.Concat(TargetLimits().Select(t => Say("targets", SheetWords.Slots("verb", t.Item1, "count", t.Item2.ToString(CultureInfo.InvariantCulture)))));
        var marks = string.Concat(Verbs.Select(verb =>
        {
            if (!format.Typed.Contains(verb) || !format.MarkText.TryGetValue(verb, out var n) || n >= hi) return null;
            return Say("markWords", SheetWords.Slots("verb", verb, "count", n.ToString(CultureInfo.InvariantCulture)));
        }).OfType<string>());
        output.Add(Say("limits", SheetWords.Slots(
            "most", most.ToString(CultureInfo.InvariantCulture), "longest", format.Longest.ToString(CultureInfo.InvariantCulture),
            "least", lo.ToString(CultureInfo.InvariantCulture), "words", hi.ToString(CultureInfo.InvariantCulture),
            "request", Verbs.Contains("draw") ? Say("request", SheetWords.Slots(
                "least", (request?.Item1 ?? 0).ToString(CultureInfo.InvariantCulture), "most", (request?.Item2 ?? 0).ToString(CultureInfo.InvariantCulture))) : "",
            "marks", marks, "targets", targets)));
        output.Add(Say("verbs", SheetWords.Slots("verbs", string.Join(format.Joiner("list"), Verbs))));
        if (when == SheetWhen.Asked) output.Add(format.Asked);
        output.Add("");
        output.AddRange(Grammar());
        output.Add("");
        output.Add(Say("names"));
        output.AddRange(Names().Select(line => Say("name", SheetWords.Slots("line", line))));
        output.Add("");
        output.Add(Say("worked", SheetWords.Slots("views", families.Count == 0 ? "" : Say("workedViews"), "own", owned.Count == 0 ? "" : Say("workedOwn"))));
        foreach (var verb in Verbs)
        {
            if (Lines.TryGetValue(verb, out var cue)) output.Add(Tag(cue));
        }
        output.AddRange(families.Concat(owned).Select(Tag));
        var none = Verbs.Where(v => !Lines.ContainsKey(v)).ToList();
        if (none.Count > 0) output.Add(Say("noLine", SheetWords.Slots("verbs", string.Join(format.Joiner("list"), none))));
        return string.Join(lineJoin, output) + lineJoin;
    }

    /// The GRAMMAR section (`formats/sheet.json` build.grammar): each verb's form and teach, then the rules its forms need.
    private List<string> Grammar()
    {
        var v = Verbs.ToHashSet();
        var forms = Verbs.Select(verb => SessionSheet.SessionSheetForm(verb, flags)).ToList();
        var rows = new List<string>();
        for (var i = 0; i < Verbs.Count; i++)
        {
            var verb = Verbs[i];
            rows.Add(format.Teach.TryGetValue(verb, out var teach)
                ? Say("form", SheetWords.Slots("form", forms[i], "teach", format.Parts(teach, flags)))
                : Say("formBare", SheetWords.Slots("form", forms[i])));
        }
        var rules = new List<string>();
        if (forms.Any(form => form.Contains("VALS", StringComparison.Ordinal)))
        {
            var kept = format.Kept;
            var joined = kept.Count > 1
                ? string.Join(format.Joiner("or"), new[] { string.Join(format.Joiner("list"), kept.Take(kept.Count - 1)), kept[^1] })
                : kept.FirstOrDefault() ?? "";
            rules.Add(Say("values", SheetWords.Slots("kept", joined)));
        }
        if (forms.Any(SheetWords.HasCapitalW))
            rules.Add(SheetWords.FillSlots(format.Parts(format.Words["addresses"], flags), []));
        var typed = Verbs.Where(format.Typed.Contains).ToList();
        // build.numbers: the rule the room's reader holds, with or without worked numbers.
        if (typed.Count > 0) rules.Add(Say("numbers", SheetWords.Slots("verbs", Spoken(typed))) + Say(flags.Contains("worked") ? "numbersWorked" : "numbersHeld"));
        var lesson = room != "interview";
        if (lesson && v.Contains("note")) rules.Add(Say("echo"));
        if (flags.Contains("column") && v.Contains("note")) rules.Add(Say("column"));
        if (flags.Contains("map") && v.Contains("show")) rules.Add(Say("map"));
        var marking = Verbs.Where(format.MarkKinds.Contains).ToList();
        if (lesson && (marking.Count > 0 || v.Contains("note"))) rules.Add(Say("ageing", SheetWords.Slots("replies", format.Ages.ToString(CultureInfo.InvariantCulture))));
        var made = v.Overlaps(["see", "put"]) ? format.Parts(format.Words["replaceMade"], flags) : "";
        var notes = new[] { "note", "picture" }.Where(v.Contains).ToList();
        var notesText = notes.Count == 0 ? "" : Say("replaceNotes", SheetWords.Slots("verbs", string.Join(format.Joiner("either"), notes)));
        var marks = marking.Count == 0 ? "" : Say("replaceMarks");
        if (made.Length > 0 || notesText.Length > 0 || marks.Length > 0)
            rules.Add(Say("replacing", SheetWords.Slots("made", made, "notes", notesText, "marks", marks)));
        var metas = SheetWords.Metas([.. forms, .. rules]);
        var head = Say("grammar", SheetWords.Slots("metas", string.Join(format.Joiner("list"),
            metas.Select(meta => Say("meta", SheetWords.Slots("meta", meta, "means", format.Means[meta]?.String ?? ""))))));
        return [head, .. rows, .. rules];
    }

    /// build.runs: every run, ranked so the list holds for any question (each solution's first run, then each wrong idea's, then
    /// the rest, each group in the facts' order), as long as the line's runs fit runsBudget; then runsLeft.
    private List<string> RunsListed()
    {
        var firsts = new List<JSONValue>();
        var wrong = new List<JSONValue>();
        var rest = new List<JSONValue>();
        var seen = new HashSet<string>();
        foreach (var r in runs)
        {
            if (SheetWords.Truthy(r["wrong"])) wrong.Add(r);
            else if (r["solution"]?.StringValue is { } s && !seen.Contains(s)) { seen.Add(s); firsts.Add(r); }
            else rest.Add(r);
        }
        var items = format.Joiner("items");
        var budget = format.WordNumber("runsBudget");
        var output = new List<string>();
        var ranked = firsts.Concat(wrong).Concat(rest).ToList();
        for (var k = 0; k < ranked.Count; k++)
        {
            var r = ranked[k];
            var call = r["by"]?.StringValue == "call";
            var text = Say(SheetWords.Truthy(r["wrong"]) ? "runWrong" : "run", SheetWords.Slots(
                "solution", SheetWords.SlotText(r["solution"]), "test", SheetWords.SlotText(r["test"]), "steps", SheetWords.SlotText(r["steps"]),
                // A class's run is stepped by the calls the test makes, with no fn (formats/board.schema.json facts.runs).
                "by", !call ? Say("byLoop") : r["fn"] is { } fn ? Say("byCall", SheetWords.Slots("fn", SheetWords.SlotText(fn))) : Say("byOperation"),
                "shows", string.Join(format.Joiner("list"), (r["shows"]?.ArrayValue ?? []).Select(SheetWords.SlotText))));
            if (output.Count > 0 && CueScalars.Count(string.Join(items, [.. output, text])) > budget)
            {
                output.Add(Say("runsLeft", SheetWords.Slots("count", (runs.Count - k).ToString(CultureInfo.InvariantCulture))));
                break;
            }
            output.Add(text);
        }
        return output;
    }

    /// Each verb whose pattern repeats a target, with how many targets it takes.
    private List<(string, int)> TargetLimits()
    {
        var output = new List<(string, int)>();
        foreach (var verb in Verbs)
        {
            if (!format.Patterns.TryGetValue(verb, out var pattern)) continue;
            var (ok, n) = SheetWords.Repeat(pattern);
            if (ok) output.Add((verb, n + 1));
        }
        return output;
    }

    private List<string> Names()
    {
        var v = Verbs.ToHashSet();
        var list = format.Joiner("list");
        var items = format.Joiner("items");
        var wordJoin = format.Joiner("words");
        var tests = HasIt("tests");
        var @params = f["params"]?.ArrayValue ?? [];
        var passed = @params.Where(p => SheetWords.Truthy(p["passed"])).ToList();
        var tables = f["tables"]?.ArrayValue ?? [];
        var figures = f["figures"]?.ArrayValue ?? [];
        static List<string> Strings(JSONValue? value) => (value?.ArrayValue ?? []).Select(SheetWords.SlotText).ToList();
        var output = new List<string>();
        if (figures.Count > 0 && v.Overlaps(["show", "add"]))
        {
            output.Add(Say("menu"));
            // [key, value] pairs of the facts, as a lookup.
            static Dictionary<string, JSONValue> Pairs(JSONValue? value)
            {
                var lookup = new Dictionary<string, JSONValue>();
                foreach (var pair in value?.ArrayValue ?? [])
                {
                    var pairItems = pair.ArrayValue ?? [];
                    if (pairItems.Count == 2 && pairItems[0].StringValue is { } key && !lookup.ContainsKey(key)) lookup[key] = pairItems[1];
                }
                return lookup;
            }
            foreach (var x in figures)
            {
                var labels = Pairs(x["labels"]);
                var adds = Pairs(x["adds"]);
                var bits = new List<string>();
                var parts = Strings(x["parts"]);
                var groups = Strings(x["groups"]);
                if (parts.Count > 0)
                {
                    bits.Add(Say("menuParts", SheetWords.Slots("parts", string.Join(list, parts.Select(p =>
                        labels.TryGetValue(p, out var label) ? Say("menuPart", SheetWords.Slots("id", p, "words", SheetWords.SlotText(label))) : p)))));
                }
                else
                {
                    // build.menu: a figure with no part ids says how it is reached.
                    var ways = new List<string>();
                    if (x["cells"]?.IntValue is { } cells && cells > 0)
                        ways.Add(cells > 1 ? Say("menuCells", SheetWords.Slots("last", (cells - 1).ToString(CultureInfo.InvariantCulture))) : Say("menuCell"));
                    var quotes = Strings(x["quotes"]);
                    if (quotes.Count > 0) ways.Add(Say("menuQuotes", SheetWords.Slots("words", string.Join(list, quotes.Select(q => Say("menuQuote", SheetWords.Slots("words", q)))))));
                    ways.Add(Say("menuAll"));
                    var joined = ways.Count > 1
                        ? string.Join(format.Joiner("or"), new[] { string.Join(list, ways.Take(ways.Count - 1)), ways[^1] }) : ways[0];
                    bits.Add(Say("menuReach", SheetWords.Slots("ways", joined)));
                }
                var points = new List<string>();
                foreach (var pair in x["points"]?.ArrayValue ?? [])
                {
                    var pairItems = pair.ArrayValue ?? [];
                    if (pairItems.Count != 2 || pairItems[0].StringValue is not { } series) continue;
                    points.Add(PointSeries(series, Strings(pairItems[1])));
                }
                if (points.Count > 0) bits.Add(Say("menuPoints", SheetWords.Slots("points", string.Join(list, points))));
                if (groups.Count > 0)
                {
                    // build.menu: a group says its role, and its label, when the facts give the figure roles.
                    var roles = new Dictionary<string, (string Role, string? Label)>();
                    foreach (var triple in x["roles"]?.ArrayValue ?? [])
                    {
                        var tripleItems = triple.ArrayValue ?? [];
                        if (tripleItems.Count == 3 && tripleItems[0].StringValue is { } g && !roles.ContainsKey(g))
                            roles[g] = (SheetWords.SlotText(tripleItems[1]), tripleItems[2].StringValue);
                    }
                    string Group(string g)
                    {
                        if (!roles.TryGetValue(g, out var role)) return g;
                        return role.Label is { } label
                            ? Say("menuRoleLabel", SheetWords.Slots("group", g, "role", role.Role, "label", label))
                            : Say("menuRole", SheetWords.Slots("group", g, "role", role.Role));
                    }
                    bits.Add(Say("menuGroups", SheetWords.Slots("groups", string.Join(list, groups.Select(g =>
                        adds.TryGetValue(g, out var add) ? Say("menuAdds", SheetWords.Slots("group", Group(g), "parts", string.Join(list, Strings(add)))) : Group(g))))));
                }
                var caption = SheetWords.Truthy(x["caption"]) ? Say("menuCaption", SheetWords.Slots("caption", SheetWords.SlotText(x["caption"]))) : "";
                output.Add(Say("menuFigure", SheetWords.Slots(
                    "id", SheetWords.SlotText(x["id"]), "caption", caption,
                    "bits", bits.Count == 0 ? "" : Say("menuBits", SheetWords.Slots("bits", string.Join(items, bits))))));
            }
            if (figures.Any(x => (x["roles"]?.ArrayValue ?? []).Count > 0))
                output.Add(Say(format.Takes.GetValueOrDefault("answers")?.Contains(room) ?? false ? (walks ? "rolesWalk" : "roles") : "rolesHeld"));
        }
        else if (v.Overlaps(["show", "add"]))
        {
            output.Add(Say("noMenu"));
        }
        if (v.Overlaps(["see", "put", "try"]) && tests)
        {
            if (@params.Count > 0)
            {
                output.Add(Say("params", SheetWords.Slots(
                    "verbs", Spoken(new[] { "see", "put", "try" }.Where(v.Contains).ToList()),
                    "params", string.Join(list, passed.Select(p => Say("param", SheetWords.Slots(
                        "name", SheetWords.SlotText(p["name"]), "type", SheetWords.SlotText(p["type"]), "drawn", SheetWords.SlotText(p["drawn"]))))))));
                var hidden = @params.Where(p => !SheetWords.Truthy(p["passed"])).Select(p => SheetWords.SlotText(p["name"])).ToList();
                if (hidden.Count > 0) output.Add(Say("notPassed", SheetWords.Slots("names", string.Join(list, hidden))));
            }
            if (tables.Count > 0)
            {
                output.Add(Say("tables", SheetWords.Slots("tables", string.Join(items, tables.Select(t =>
                    Say("table", SheetWords.Slots("name", SheetWords.SlotText(t["name"]), "columns", string.Join(list, Strings(t["columns"])))))))));
            }
            if (f["class"] is { } k && SheetWords.Truthy(k))
            {
                string Typed(JSONValue? ps) => string.Join(list, (ps?.ArrayValue ?? []).Select(p =>
                    Say("typed", SheetWords.Slots("name", SheetWords.SlotText(p["name"]), "type", SheetWords.SlotText(p["type"])))));
                var methods = string.Join(list, (k["methods"]?.ArrayValue ?? []).Select(m =>
                {
                    var returns = m["returns"] is { } r && r is not JSONValue.Null ? Say("returns", SheetWords.Slots("returns", SheetWords.SlotText(r))) : "";
                    return Say("method", SheetWords.Slots("name", SheetWords.SlotText(m["name"]), "params", Typed(m["params"]), "returns", returns));
                }));
                output.Add(Say("class", SheetWords.Slots("name", SheetWords.SlotText(k["name"]), "constructor", Typed(k["constructor"]), "methods", methods)));
            }
            if (@params.Count > 0 || tables.Count > 0)
            {
                var made = passed.Concat(tables).Where(p => SheetWords.Truthy(p["figure"])).ToList();
                output.Add(Say("named", SheetWords.Slots("pairs", string.Join(list, made.Select(p =>
                    Say("makes", SheetWords.Slots("name", SheetWords.SlotText(p["name"]), "figure", SheetWords.SlotText(p["figure"]))))))));
            }
        }
        if (v.Contains("run") && runs.Count > 0)
        {
            // build.names: the runs line names the runs the page can put up, and only those (build.runs). It replaces the solutions
            // and wrong-ideas lines, which a session with runs never has.
            output.Add(Say("runs", SheetWords.Slots("runs", string.Join(items, RunsListed()))));
        }
        if (v.Overlaps(["run", "try"]) && tests)
            output.Add(Say("tests", SheetWords.Slots("verbs", Spoken(new[] { "run", "try" }.Where(v.Contains).ToList()), "tests", string.Join(list, Strings(f["tests"])))));
        if (HasIt("estimates") && v.Contains("try"))
        {
            output.Add(Say("assumptions", SheetWords.Slots("assumptions", string.Join(list, (f["assumptions"]?.ArrayValue ?? []).Select(a =>
                Say("assumption", SheetWords.Slots(
                    "id", SheetWords.SlotText(a["id"]), "label", SheetWords.Truthy(a["label"]) ? SheetWords.SlotText(a["label"]) : SheetWords.SlotText(a["id"]),
                    "unit", SheetWords.Truthy(a["unit"]) ? Say("unit", SheetWords.Slots("unit", SheetWords.SlotText(a["unit"]))) : "")))))));
            var formulas = f["formulas"]?.ArrayValue ?? [];
            if (formulas.Count > 0)
            {
                output.Add(Say("formulas", SheetWords.Slots("formulas", string.Join(list, formulas.Select(formula =>
                    Say("formula", SheetWords.Slots("id", SheetWords.SlotText(formula["id"]),
                        "label", SheetWords.Truthy(formula["label"]) ? SheetWords.SlotText(formula["label"]) : SheetWords.SlotText(formula["id"]))))))));
            }
        }
        var stages = f["stages"]?.ArrayValue ?? [];
        if (stages.Count > 0 && v.Overlaps(["show", "add"]))
        {
            output.Add(Say("stages", SheetWords.Slots("stages", string.Join(list, stages.Select(s =>
            {
                var pair = s.ArrayValue ?? [];
                var id = SheetWords.SlotText(pair.FirstOrDefault());
                var title = pair.Count > 1 ? pair[1] : null;
                return SheetWords.Truthy(title) ? Say("stage", SheetWords.Slots("id", id, "title", SheetWords.SlotText(title))) : id;
            })))));
        }
        if (viewsRight && v.Overlaps(["see", "put"]) && tests)
        {
            // build.names: each passed input's own views (facts params' views), then the views drawn from a run when run is a verb.
            var each = new List<string>();
            foreach (var p in passed)
            {
                var views = Strings(p["views"]);
                if (views.Count > 0) each.Add(Say("viewsOf", SheetWords.Slots("name", SheetWords.SlotText(p["name"]), "views", string.Join(wordJoin, views))));
            }
            var norun = Strings(f["views"]?["norun"]).ToHashSet();
            var ran = v.Contains("run") ? Strings(f["views"]?["run"]).Where(w => !norun.Contains(w)).ToList() : [];
            if (ran.Count > 0) each.Add(Say("viewsRun", SheetWords.Slots("views", string.Join(wordJoin, ran))));
            if (each.Count > 0) output.Add(Say("views", SheetWords.Slots("views", string.Join(items, each))));
        }
        if (v.Contains("put"))
        {
            output.Add(Say("own", SheetWords.Slots("what", Say(viewsRight ? (walks ? "ownWalk" : "ownLesson") : "ownInterview"))));
            if (viewsRight)
            {
                // build.names: a view a put can take with no input behind it reads a type, or reads values by their look (no alias,
                // no card); then the teach words of those views that have them.
                var own = format.Views.Where(view => view.Type is not null || (view.Alias is null && view.Form != "card")).ToList();
                output.Add(Say("ownViews", SheetWords.Slots("views", string.Join(wordJoin, own.Select(view => view.Word)))));
                var taught = own.Select(view => format.ViewTeach.TryGetValue(view.Word, out var t) ? Say("viewTeach", SheetWords.Slots("view", view.Word, "teach", t)) : null).OfType<string>().ToList();
                if (taught.Count > 0) output.Add(Say("viewsTeach", SheetWords.Slots("views", string.Join(items, taught))));
            }
        }
        if (v.Contains("highlight")) output.Add(Say("tones", SheetWords.Slots("tones", string.Join(wordJoin, format.Tones))));
        if (v.Contains("picture") && pictures.Count > 0) output.Add(Say("pictures", SheetWords.Slots("pictures", string.Join(list, pictures))));
        if (v.Contains("note") && v.Overlaps(["pointer", "highlight", "bracket", "cross", "arrow", "callout"])) output.Add(Say("reach"));
        return output;
    }
}
