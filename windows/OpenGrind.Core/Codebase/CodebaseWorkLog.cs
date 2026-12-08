using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Which of the assistant's two models answered: the fast one, or the strong one on request. Never a model id.
[JsonConverter(typeof(RawEnum<CodebaseAssistantModel>))]
public enum CodebaseAssistantModel { Fast, Strong }

/// One action in a Codebase session, as `formats/worklog.schema.json` has it.
public abstract record CodebaseAction
{
    [JsonConverter(typeof(RawEnum<Speaker>))]
    public enum Speaker { Candidate, Interviewer }

    public sealed record Open(string File) : CodebaseAction;
    public sealed record Say(Speaker Who, string Text) : CodebaseAction;
    public sealed record Prompt(CodebaseAssistantModel Model, int Words) : CodebaseAction;
    public sealed record Reply(int Prompt, int Lines, int CodeLines) : CodebaseAction { public new int Prompt { get; init; } = Prompt; }
    public sealed record Copy(int Reply, int Block, int Lines) : CodebaseAction { public new int Reply { get; init; } = Reply; }
    /// `Reply` is the reply whose code block the paste matches; null when it matches none.
    public sealed record Paste(string File, int Lines, int? Reply) : CodebaseAction { public new int? Reply { get; init; } = Reply; }
    public sealed record Edit(string File, int Added, int Removed) : CodebaseAction;
    /// A file renamed or moved, its text as it was.
    public sealed record Rename(string File, string To) : CodebaseAction;
    public sealed record Run(string Phase, int Passed, int Of) : CodebaseAction;
    public sealed record PhaseOpened(string Phase) : CodebaseAction;
    public sealed record ModelSwitched(CodebaseAssistantModel To) : CodebaseAction;
    /// The assistant looked something up while it answered `Prompt`: a search's pattern or a read file's path, and how many
    /// matches or lines it got back.
    public sealed record Lookup(int Prompt, CodebaseLookup.Tool Tool, string Target, int Results) : CodebaseAction
    {
        public new int Prompt { get; init; } = Prompt;
    }
    /// The person attached something to `Prompt`: a file or some of its lines (its path), or a failing test (its name), and how
    /// many of the file's lines went.
    public sealed record Attach(int Prompt, CodebaseAttached.KindType What, string Target, int Lines) : CodebaseAction
    {
        public new int Prompt { get; init; } = Prompt;
    }

    public string Kind => this switch
    {
        Open => "open",
        Say => "say",
        Prompt => "prompt",
        Reply => "reply",
        Copy => "copy",
        Paste => "paste",
        Edit => "edit",
        Rename => "rename",
        Run => "run",
        PhaseOpened => "phase-opened",
        ModelSwitched => "model-switched",
        Lookup => "lookup",
        Attach => "attach",
        _ => throw new InvalidOperationException(),
    };
}

/// One line of the work log: code's record, never a model's. In JSON the action's fields sit beside `id`, `at` and `kind`.
[JsonConverter(typeof(Coding))]
public sealed record CodebaseWorkLogLine
{
    /// From 1, with no gap.
    public int Id { get; set; }
    /// Milliseconds since the session started; never goes back.
    public int At { get; set; }
    public CodebaseAction Action { get; set; }
    /// A run's failed tests by cause; null on any other line and on a run that passed everything. A hidden test is counted here,
    /// never named.
    public CodebaseFailures? Failed { get; set; }

    public CodebaseWorkLogLine(int id, int at, CodebaseAction action, CodebaseFailures? failed = null)
    {
        Id = id; At = at; Action = action; Failed = failed;
    }

    public sealed class Coding : JsonConverter<CodebaseWorkLogLine>
    {
        public override void Write(Utf8JsonWriter w, CodebaseWorkLogLine value, JsonSerializerOptions o)
        {
            void F<T>(string key, T v) => SwiftEnum.Field(w, key, v, o);
            w.WriteStartObject();
            F("id", value.Id);
            F("at", value.At);
            F("kind", value.Action.Kind);
            switch (value.Action)
            {
                case CodebaseAction.Open a: F("file", a.File); break;
                case CodebaseAction.Say a: F("who", a.Who); F("text", a.Text); break;
                case CodebaseAction.Prompt a: F("model", a.Model); F("words", a.Words); break;
                case CodebaseAction.Reply a: F("prompt", a.Prompt); F("lines", a.Lines); F("codeLines", a.CodeLines); break;
                case CodebaseAction.Copy a: F("reply", a.Reply); F("block", a.Block); F("lines", a.Lines); break;
                case CodebaseAction.Paste a:
                    F("file", a.File); F("lines", a.Lines);
                    // Required, and null when the paste matches nothing the assistant wrote.
                    if (a.Reply is { } reply) F("reply", reply); else w.WriteNull("reply");
                    break;
                case CodebaseAction.Edit a: F("file", a.File); F("added", a.Added); F("removed", a.Removed); break;
                case CodebaseAction.Rename a: F("file", a.File); F("to", a.To); break;
                case CodebaseAction.Run a:
                    F("phase", a.Phase); F("passed", a.Passed); F("of", a.Of);
                    if (value.Failed is { IsEmpty: false } failed) F("failed", failed);
                    break;
                case CodebaseAction.PhaseOpened a: F("phase", a.Phase); break;
                case CodebaseAction.ModelSwitched a: F("to", a.To); break;
                case CodebaseAction.Lookup a: F("prompt", a.Prompt); F("tool", a.Tool); F("target", a.Target); F("results", a.Results); break;
                case CodebaseAction.Attach a: F("prompt", a.Prompt); F("what", a.What); F("target", a.Target); F("lines", a.Lines); break;
            }
            w.WriteEndObject();
        }

        public override CodebaseWorkLogLine Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions o)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("work log line: expected an object");
            int I(string key) => SwiftEnum.Get<int>(c, key, o);
            string S(string key) => SwiftEnum.Get<string>(c, key, o);
            var id = I("id");
            var at = I("at");
            var kind = S("kind");
            CodebaseFailures? failed = null;
            CodebaseAction action = kind switch
            {
                "open" => new CodebaseAction.Open(S("file")),
                "say" => new CodebaseAction.Say(SwiftEnum.Get<CodebaseAction.Speaker>(c, "who", o), S("text")),
                "prompt" => new CodebaseAction.Prompt(SwiftEnum.Get<CodebaseAssistantModel>(c, "model", o), I("words")),
                "reply" => new CodebaseAction.Reply(I("prompt"), I("lines"), I("codeLines")),
                "copy" => new CodebaseAction.Copy(I("reply"), I("block"), I("lines")),
                "paste" => new CodebaseAction.Paste(S("file"), I("lines"), SwiftEnum.OptionalValue<int>(c, "reply", o)),
                "edit" => new CodebaseAction.Edit(S("file"), I("added"), I("removed")),
                "rename" => new CodebaseAction.Rename(S("file"), S("to")),
                "run" => new CodebaseAction.Run(S("phase"), I("passed"), I("of")),
                "phase-opened" => new CodebaseAction.PhaseOpened(S("phase")),
                "model-switched" => new CodebaseAction.ModelSwitched(SwiftEnum.Get<CodebaseAssistantModel>(c, "to", o)),
                "lookup" => new CodebaseAction.Lookup(I("prompt"), SwiftEnum.Get<CodebaseLookup.Tool>(c, "tool", o), S("target"), I("results")),
                "attach" => new CodebaseAction.Attach(I("prompt"), SwiftEnum.Get<CodebaseAttached.KindType>(c, "what", o), S("target"), I("lines")),
                _ => throw new JsonException($"unknown kind {kind}"),
            };
            if (kind == "run") failed = SwiftEnum.Optional<CodebaseFailures>(c, "failed", o);
            return new CodebaseWorkLogLine(id, at, action, failed);
        }
    }
}

/// The work log as it is recorded: numbered lines, times into the session that never go back, and typing gathered into one edit
/// line per stretch.
public sealed record CodebaseWorkLog
{
    public List<CodebaseWorkLogLine> Lines { get; private set; } = [];
    /// When the last edit line was last added to, so the next keystrokes in the same file join it.
    private int? lastEditAt;

    /// Typing in one file joins the edit line before it unless this long passed since the last keystroke.
    public const int EditPauseMs = 10_000;

    public CodebaseWorkLog() { }

    public CodebaseWorkLog(List<CodebaseWorkLogLine> lines) { Lines = lines; }

    /// Adds a line `at` seconds into the session; returns its id.
    public int Record(CodebaseAction action, double at, CodebaseFailures? failed = null)
    {
        var ms = Math.Max((int)Math.Round(at * 1000, MidpointRounding.AwayFromZero), Lines.Count > 0 ? Lines[^1].At : 0);
        if (action is CodebaseAction.Edit edit && Lines.Count > 0 && Lines[^1] is { Action: CodebaseAction.Edit lastEdit } last
            && lastEdit.File == edit.File && lastEditAt is { } previous && ms - previous <= EditPauseMs)
        {
            Lines[^1] = last with { Action = new CodebaseAction.Edit(edit.File, lastEdit.Added + edit.Added, lastEdit.Removed + edit.Removed) };
            lastEditAt = ms;
            return last.Id;
        }
        var id = (Lines.Count > 0 ? Lines[^1].Id : 0) + 1;
        Lines.Add(new CodebaseWorkLogLine(id, ms, action, failed));
        lastEditAt = action is CodebaseAction.Edit ? ms : null;
        return id;
    }

    /// A reply that was carried on after it was cut short: its line's counts now cover all of it. Its id and time stay.
    internal void ExtendReply(int id, int lines, int codeLines)
    {
        var i = Lines.FindIndex(l => l.Id == id);
        if (i < 0 || Lines[i].Action is not CodebaseAction.Reply reply) return;
        Lines[i] = Lines[i] with { Action = new CodebaseAction.Reply(reply.Prompt, lines, codeLines) };
    }

    /// One JSON object per line, as the attempt saves it.
    public string JsonLines()
    {
        var sb = new StringBuilder();
        foreach (var line in Lines) sb.Append(JSONValue.SortedCompactText(line, CoreJson.Default.CodebaseWorkLogLine)).Append('\n');
        return sb.ToString();
    }

    public static CodebaseWorkLog Parse(string jsonLines) =>
        new(jsonLines.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => JsonSerializer.Deserialize(line, CoreJson.Default.CodebaseWorkLogLine) ?? throw new JsonException("null line"))
            .ToList());

    /// Lines added and removed going from `old` to `new`, counted by whole lines: the shortest edit, as Swift's `difference(from:)`
    /// finds it.
    public static (int Added, int Removed) LineChanges(string from, string to)
    {
        var a = from.Split('\n');
        var b = to.Split('\n');
        // Longest common subsequence by rows; added = b - lcs, removed = a - lcs.
        var previous = new int[b.Length + 1];
        var current = new int[b.Length + 1];
        for (var i = 1; i <= a.Length; i++)
        {
            for (var j = 1; j <= b.Length; j++)
                current[j] = a[i - 1] == b[j - 1] ? previous[j - 1] + 1 : Math.Max(previous[j], current[j - 1]);
            (previous, current) = (current, previous);
        }
        var common = previous[b.Length];
        return (b.Length - common, a.Length - common);
    }
}
