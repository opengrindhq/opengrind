using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// The drawer's prompt: the app's `Resources/Prompts/drawer.md` filled with the drawer's session sheet, the
/// outline of its reply, the format's rules and the minimal replies the budget leaves room for. Rendered from `SheetFacts` and
/// the bundled copies of formats/figure.schema.json, figure.json, cues.json and drawer.json alone, byte for byte the same as
/// mac/tools/board-bench/sheet.py's `drawer_prompt`; the conformance files under jobs/verify/conformance/sheets/drawer prove it.
///
/// The minimal replies are not searched for here: the search's judge is the format's whole figure check, which only the
/// reference holds. formats/drawer.json keeps what it finds for each room and each way values reach a figure.
public static class DrawerPrompt
{
    /// What the whole drawer instruction may cost, in tokens, and how they are counted without a tokenizer (sheet.py's
    /// DRAWER_TOKENS and CHARACTERS_PER_TOKEN). Characters are Unicode scalars, as Python's `len` counts them.
    public const int Tokens = 2500;
    public const int CharactersPerToken = 4;

    public abstract class Failure : Exception
    {
        private Failure(string message) : base(message) { }

        public sealed class Format(string why) : Failure($"drawer prompt: {why}");
    }

    /// The filled template: the sheet, the shape with as many minimal replies as the budget leaves room for (the first always),
    /// the request and the numbers the learner said.
    public static string Text(SheetFacts facts, BoardRoom room, string request, string said)
    {
        var format = DrawerFormat.Load();
        var template = PromptLibrary.Template("drawer");
        var baseValues = new Dictionary<string, string> { ["SHEET"] = DrawerSheet(facts, room), ["REQUEST"] = request, ["SAID"] = said };
        string Fill(string shapeText)
        {
            var values = new Dictionary<string, string>(baseValues) { ["SHAPE"] = shapeText };
            return PromptLibrary.Render(template, "drawer", values);
        }
        var channel = Channel(facts.Has);
        var head = format.Outline(format.Refused(room, channel).ToHashSet()) + format.Rules();
        var shown = new List<string>();
        foreach (var reply in format.Replies(room, channel))
        {
            if (shown.Count > 0 && CueScalars.Count(Fill(Shape(head, [.. shown, reply]))) > Tokens * CharactersPerToken) break;
            shown.Add(reply);
        }
        return Fill(Shape(head, shown));
    }

    private static string Shape(string head, List<string> shown)
    {
        if (shown.Count == 0) return head;
        return head + "MINIMAL REPLIES, made by code, that the check passes here. Each value is a meta-token, the name of its field or "
            + "kind: put yours in its place.\n" + string.Concat(shown.Select(s => s + "\n"));
    }

    /// How values reach a figure for a question like this (`formats/figure.json` numbers.channels).
    public static string Channel(BoardHas has) => has.Tests ? "tests" : has.Estimates ? "estimates" : "neither";

    /// The drawer's session sheet, from the question's facts alone.
    public static string DrawerSheet(SheetFacts facts, BoardRoom room)
    {
        var format = DrawerFormat.Load();
        var has = facts.Has;
        var output = new List<string> { "SESSION SHEET. Made by code for this question and this room." };
        output.Add($"Room: {RawEnum.Of(room)}. {format.Cues["rights"]?["rooms"]?[RawEnum.Of(room)]?.String ?? ""}");
        if (!CueReader.Rights(room, has).Contains("draw"))
        {
            output.Add("The drawer is never asked in this room.");
            return string.Join("\n", output) + "\n";
        }
        output.Add("Values: " + (format.Figure["numbers"]?["channels"]?[Channel(has)]?.String ?? ""));
        var json = facts.Json;
        var estimates = (json["assumptions"]?.ArrayValue ?? []).Concat(json["formulas"]?.ArrayValue ?? []).ToList();
        if (has.Estimates && estimates.Count > 0)
        {
            output.Add("Estimates you may bind, each as one placeholder: " + string.Join(", ", estimates.Select(e =>
            {
                var id = e["id"]?.StringValue ?? "";
                var label = e["label"]?.StringValue ?? "";
                return "{{" + id + "}}" + $" ({(label.Length == 0 ? id : label)})";
            })) + ".");
        }
        else
        {
            output.Add("Estimates you may bind: none.");
        }
        var nets = (json["figures"]?.ArrayValue ?? []).Where(f => (f["nodes"]?.ArrayValue ?? []).Count > 0).ToList();
        if (nets.Count > 0)
        {
            output.Add("Figures of this question, for of: a node or an actor with of and an id takes that node's words. "
                + string.Join("; ", nets.Select(f =>
                    $"{f["id"]?.StringValue ?? ""} has " + string.Join(" ", (f["nodes"]?.ArrayValue ?? []).Select(n => n.StringValue).OfType<string>()))) + ".");
        }
        else
        {
            output.Add("Figures of this question, for of: none.");
        }
        var library = (json["pictures"]?.ArrayValue ?? []).Select(p => p.StringValue).OfType<string>().ToList();
        output.Add("Pictures from the library that this question's own text names, for a picture item, a node or a sketch's pic: "
            + (library.Count == 0 ? "none" : string.Join(" ", library)) + ". Any other box is drawn plain.");
        return string.Join("\n", output) + "\n";
    }

    /// The SHAPE section: the outline, the format's rules, and the minimal replies shown (each one line of compact JSON).
    public static string ShapeText(List<string>? shown = null, HashSet<string>? hidden = null) =>
        Shape(OutlineText(hidden) + RulesText(), shown ?? []);

    /// The outline of the drawer's reply, made from formats/figure.schema.json's drawn. hidden: the reply's own fields this
    /// session refuses a drawer outright, left out with all that only they reach.
    public static string OutlineText(HashSet<string>? hidden = null) => DrawerFormat.Load().Outline(hidden ?? []);

    /// What the outline can't say, from formats/figure.json: what each mark takes, the address grammar and the sketch's.
    public static string RulesText() => DrawerFormat.Load().Rules();

    /// The minimal reply of a form in a room and channel, as compact JSON, or null when no figure of that form passes there.
    public static string? MinimalInstance(string form, BoardRoom room, string channel)
    {
        var format = DrawerFormat.Load();
        var found = format.ReplyValues(room, channel).FirstOrDefault(v => v["form"]?.String == form);
        return found is null ? null : DrawerFormat.PythonJSON(found);
    }

    /// The minimal replies this room and question allow, in the order of the forms, as compact JSON.
    public static List<string> AllowedInstances(BoardRoom room, SheetFacts facts) => DrawerFormat.Load().Replies(room, Channel(facts.Has));

    /// The reply's own fields this room and question refuse a drawer outright, sorted.
    public static List<string> RefusedFields(BoardRoom room, SheetFacts facts) => DrawerFormat.Load().Refused(room, Channel(facts.Has));
}

// MARK: - The format files

file sealed class DrawerFormat
{
    public List<(string, SheetJSON)> Defs { get; }
    public SheetJSON Drawn { get; }
    public SheetJSON Figure { get; }
    public SheetJSON Cues { get; }
    public SheetJSON Drawer { get; }
    public List<string> FormWords { get; }
    public List<string> NamedTexts { get; }

    private static readonly Lazy<DrawerFormat> Shared = new(() => new DrawerFormat(
        SheetJSON.Parse(BoardFormats.Data("figure.schema")), SheetJSON.Parse(BoardFormats.Data("figure")),
        SheetJSON.Parse(BoardFormats.Data("cues")), SheetJSON.Parse(BoardFormats.Data("drawer"))));

    public static DrawerFormat Load() => Shared.Value;

    public DrawerFormat(SheetJSON schema, SheetJSON figure, SheetJSON cues, SheetJSON drawer)
    {
        if (schema["$defs"] is not { } defs || defs["drawn"] is not { } drawn) throw new DrawerPrompt.Failure.Format("figure.schema.json has no $defs.drawn");
        Defs = defs.Pairs;
        Drawn = drawn;
        Figure = figure;
        Cues = cues;
        Drawer = drawer;
        FormWords = drawn["properties"]?["form"]?["enum"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? [];
        NamedTexts = Defs.Where(d => d.Item2["type"]?.String == "string").Select(d => d.Item1).ToList();
    }

    public SheetJSON Def(string name)
    {
        var found = Defs.Where(d => d.Item1 == name).Select(d => d.Item2).FirstOrDefault();
        return found ?? throw new DrawerPrompt.Failure.Format($"no $defs.{name}");
    }

    // MARK: Replies

    public SheetJSON ChannelOf(BoardRoom room, string channel) =>
        Drawer["rooms"]?[RawEnum.Of(room)]?[channel] ?? throw new DrawerPrompt.Failure.Format($"drawer.json has no rooms.{RawEnum.Of(room)}.{channel}");

    public List<SheetJSON> ReplyValues(BoardRoom room, string channel) => ChannelOf(room, channel)["replies"]?.Array ?? [];

    public List<string> Replies(BoardRoom room, string channel) => ReplyValues(room, channel).Select(PythonJSON).ToList();

    public List<string> Refused(BoardRoom room, string channel) =>
        ChannelOf(room, channel)["refused"]?.Array.Select(v => v.String).OfType<string>().ToList() ?? [];

    // MARK: Outline

    public string Kind(SheetJSON node, List<string> used)
    {
        if (RefName(node) is { } reference)
        {
            used.Add(reference);
            return Meta(reference);
        }
        if (node["enum"] is { } values) return string.Join("|", values.Array.Select(PythonStr));
        var type = node["type"];
        if (type?.String == "array" && node["items"] is { } items) return "[" + Kind(items, used) + "]";
        if (type?.String == "object" && node["properties"] is not null) return Object(node, used);
        // A map by name (a group's given): its keys' kind, then the values a given holds.
        if (type?.String == "object") return "{" + (node["propertyNames"] is { } names ? Kind(names, used) : "TEXT") + ": NUMBER|TEXT|[NUMBER]|[TEXT]}";
        if (type is not null && type.Array.Count == 2 && type.Array.Select(t => t.String).SequenceEqual(["string", "null"])) return "TEXT|null";
        switch (type?.String)
        {
            case "string": return "TEXT" + (node["pattern"]?.String is { } pattern ? $" matching {pattern}" : "");
            case "integer": return "WHOLE";
            case "number": return "NUMBER";
            case "boolean": return "true|false";
            default: throw new DrawerPrompt.Failure.Format("a schema node of no kind the outline knows");
        }
    }

    public string Object(SheetJSON node, List<string> used, List<string>? body = null, HashSet<string>? hidden = null)
    {
        body ??= [];
        hidden ??= [];
        var required = (node["required"]?.Array.Select(v => v.String).OfType<string>() ?? []).ToHashSet();
        var parts = new List<string>();
        var folded = false;
        foreach (var (key, sub) in node["properties"]?.Pairs ?? [])
        {
            // drawer false: a field only a writer's figure sets, so the drawer isn't told of it.
            if (sub["drawer"] is SheetJSON.Bool { Value: false } || hidden.Contains(key)) continue;
            if (body.Contains(key))
            {
                if (!folded)
                {
                    parts.Add("FORM: BODY");
                    folded = true;
                }
                continue;
            }
            parts.Add($"{key}{(required.Contains(key) ? "" : "?")}: " + Kind(sub, used));
        }
        return "{" + string.Join(", ", parts) + "}";
    }

    public string Outline(HashSet<string> hidden)
    {
        var used = new List<string>();
        var done = new HashSet<string>();
        var forms = string.Join("|", FormWords);
        var lines = new List<string>
        {
            "OUTLINE of the reply, made by code from the schema. A key with ? may be left out, every other key must be "
                + "there, and no other key is taken. A|B is one of them, [X] a list of X, and a word in small letters is written as it stands.",
            "REPLY: " + Object(Drawn, used, FormWords, hidden).Replace("form: " + forms, "form: FORM", StringComparison.Ordinal),
            "FORM: " + forms + ". No other word is a form. The reply holds one body, under the form's word as its key: "
                + "the outline below in capitals, ROW for row and so on.",
        };
        var bodyNames = FormWords.Select(w => Drawn["properties"]?[w] is { } p ? RefName(p) : null).OfType<string>().ToList();
        var queue = new List<string>(bodyNames);
        queue.AddRange(used);
        while (queue.Count > 0)
        {
            var name = queue[0];
            queue.RemoveAt(0);
            if (done.Contains(name) || NamedTexts.Contains(name)) continue;
            done.Add(name);
            var mine = new List<string>();
            var node = Def(name);
            // Where the reply may give no values, a group may change none either (its given).
            lines.Add($"{Meta(name)}: " + (node["type"]?.String == "object" ? Object(node, mine, hidden: new HashSet<string>(hidden.Where(h => h == "given"))) : Kind(node, mine)));
            queue.AddRange(mine.Where(m => !done.Contains(m)));
        }
        var reached = DrawerWords.WordRuns(string.Join("\n", lines));
        foreach (var name in NamedTexts)
        {
            if (!reached.Contains(Meta(name))) continue;
            var about = Def(name)["description"]?.String ?? "A text.";
            lines.Add($"{Meta(name)}: " + DrawerWords.UnseenFile.Replace(FirstSentence(about), ""));
        }
        var words = DrawerWords.WordRuns(string.Join("\n", lines));
        var plain = new[] { ("TEXT", "words"), ("WHOLE", "a whole number"), ("NUMBER", "a number") };
        lines.Add(string.Join(" ", plain.Where(p => p.Item1 == "TEXT" || words.Contains(p.Item1)).Select(p => $"{p.Item1}: {p.Item2}.")));
        return string.Join("\n", lines) + "\n";
    }

    // MARK: Rules

    public string Rules()
    {
        var lines = new List<string>();
        var marks = (Figure["marks"]?.Pairs ?? []).Where(p => p.Item2 is SheetJSON.Object && p.Item2["targets"] is not null).ToList();
        lines.Add("MARKS: " + string.Join("; ", marks.Select(mark =>
        {
            var (key, v) = mark;
            var targets = v["targets"]?.NumberText ?? "";
            var s = $"{key} takes {targets} target{(double.TryParse(targets, NumberStyles.Float, CultureInfo.InvariantCulture, out var count) && count > 1 ? "s" : "")}";
            if (DrawerWords.Truthy(v["to"])) s += " and a to";
            if (DrawerWords.Truthy(v["text"]))
                s += $", text ≤{v["text"]?.NumberText ?? ""}" + (DrawerWords.Truthy(v["needsText"]) ? " and required" : "");
            else
                s += ", no text";
            return s;
        })) + ".");
        var address = Figure["address"];
        var about = address?["about"]?.String ?? "";
        var cut = about.IndexOf(". ", StringComparison.Ordinal);
        if (cut < 0) throw new DrawerPrompt.Failure.Format("figure.json address.about has one sentence");
        var grammar = "ADDRESS GRAMMAR: " + FirstSentence(about[(cut + 2)..]) + " ";
        grammar += string.Join(" ", (address?["targets"]?.Pairs ?? []).Select(pair =>
        {
            var (name, value) = pair;
            if (value.String is not { } text || DrawerWords.ElsewhereOnly.IsMatch(text)) return null;
            var sentence = FirstSentence(text);
            var colon = text.IndexOf(": ", StringComparison.Ordinal);
            var head = colon >= 0 ? text[..colon] : text;
            var shortest = CueScalars.Count(head) < CueScalars.Count(sentence) ? head : sentence;
            while (shortest.EndsWith('.')) shortest = shortest[..^1];
            return $"{name}: {shortest}.";
        }).OfType<string>());
        lines.Add(grammar);
        var sketch = Figure["sketch"];
        lines.Add($"SKETCH: the canvas is {sketch?["canvas"]?.String ?? ""} Shapes: {sketch?["reads"]?.String ?? ""}");
        return string.Join("\n", lines) + "\n";
    }

    // MARK: Helpers

    public static string? RefName(SheetJSON node)
    {
        if (node["$ref"]?.String is not { } reference) return null;
        return reference.Split('/').Last();
    }

    /// A schema name as a meta-name in capitals: treeNode is TREE_NODE.
    public static string Meta(string name)
    {
        var output = new StringBuilder();
        int? previous = null;
        foreach (var c in CueScalars.Of(name))
        {
            if (previous is { } p && (p is >= 'a' and <= 'z' || p is >= '0' and <= '9') && c is >= 'A' and <= 'Z') output.Append('_');
            output.Append(CueScalars.String(c));
            previous = c;
        }
        return output.ToString().ToUpperInvariant();
    }

    /// The text up to the first ". ", its dot kept.
    public static string FirstSentence(string text)
    {
        var at = text.IndexOf(". ", StringComparison.Ordinal);
        return at < 0 ? text : text[..(at + 1)];
    }

    /// Python's `str` of a JSON scalar in a closed list.
    public static string PythonStr(SheetJSON v) => v switch
    {
        SheetJSON.Null => "None",
        SheetJSON.Bool b => b.Value ? "True" : "False",
        SheetJSON.Number n => n.Text,
        SheetJSON.StringCase s => s.Value,
        _ => PythonJSON(v),
    };

    /// Python's `json.dumps(value, separators=(",", ":"))`: keys in written order, every character past ASCII escaped.
    public static string PythonJSON(SheetJSON v) => v switch
    {
        SheetJSON.Null => "null",
        SheetJSON.Bool b => b.Value ? "true" : "false",
        SheetJSON.Number n => n.Text,
        SheetJSON.StringCase s => PythonString(s.Value),
        SheetJSON.ArrayCase a => "[" + string.Join(",", a.Items.Select(PythonJSON)) + "]",
        SheetJSON.Object o => "{" + string.Join(",", o.Members.Select(m => PythonString(m.Key) + ":" + PythonJSON(m.Value))) + "}",
        _ => throw new InvalidOperationException(),
    };

    private static string PythonString(string s)
    {
        var output = new StringBuilder("\"");
        static string Hex(int value) => "\\u" + value.ToString("x", CultureInfo.InvariantCulture).PadLeft(4, '0');
        foreach (var c in CueScalars.Of(s))
        {
            switch (c)
            {
                case '"': output.Append("\\\""); break;
                case '\\': output.Append("\\\\"); break;
                case '\n': output.Append("\\n"); break;
                case '\r': output.Append("\\r"); break;
                case '\t': output.Append("\\t"); break;
                case 8: output.Append("\\b"); break;
                case 12: output.Append("\\f"); break;
                default:
                    if (c >= 0x20 && c <= 0x7e)
                    {
                        output.Append((char)c);
                    }
                    else if (c > 0xFFFF)
                    {
                        var v = c - 0x10000;
                        output.Append(Hex(0xD800 + (v >> 10))).Append(Hex(0xDC00 + (v & 0x3FF)));
                    }
                    else
                    {
                        output.Append(Hex(c));
                    }
                    break;
            }
        }
        return output.Append('"').ToString();
    }
}

// MARK: - Python's text rules

file static class DrawerWords
{
    /// A description's pointer to a file the drawer never sees, and an address target kept for a stored figure or a cue.
    public static readonly Regex UnseenFile = Rx.Make("\\s+in (?:formats/)?[a-z-]+\\.json\\b");
    public static readonly Regex ElsewhereOnly = Rx.Make("\\AIn an? [^:]+ only:");

    /// The words of a text that are whole runs of capitals and underscores starting with a capital: what Python's
    /// `\b[A-Z][A-Z_]+\b` finds.
    public static HashSet<string> WordRuns(string text)
    {
        static bool IsWord(int c) => c == '_' || CueScalars.IsAlphabetic(c) || CueScalars.HasNumericType(c);
        var output = new HashSet<string>();
        var run = new List<int>();
        void Close()
        {
            if (run.Count >= 2 && run[0] is >= 'A' and <= 'Z' && run.All(c => c is >= 'A' and <= 'Z' || c == '_')) output.Add(CueScalars.String(run));
            run.Clear();
        }
        foreach (var c in CueScalars.Of(text))
        {
            if (IsWord(c)) run.Add(c);
            else Close();
        }
        Close();
        return output;
    }

    public static bool Truthy(SheetJSON? v) => v switch
    {
        null or SheetJSON.Null => false,
        SheetJSON.Bool b => b.Value,
        SheetJSON.Number n => double.TryParse(n.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) && d != 0,
        SheetJSON.StringCase s => s.Value.Length > 0,
        SheetJSON.ArrayCase a => a.Items.Count > 0,
        SheetJSON.Object o => o.Members.Count > 0,
        _ => false,
    };
}
