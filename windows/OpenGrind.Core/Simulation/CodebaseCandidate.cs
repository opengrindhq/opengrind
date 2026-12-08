using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using S = OpenGrind.Core.Schema;

namespace OpenGrind.Core;

/// The two simulated candidates. Their prompts are templates that hold no question.
[JsonConverter(typeof(RawEnum<CodebasePersona>))]
public enum CodebasePersona
{
    /// Asks the assistant for whatever the phase wants, pastes what it gets, runs, repeats. Never reads code.
    [JsonStringEnumMemberName("paste-everything")] PasteEverything,
    /// Reads first, asks narrow questions, checks replies against the code, runs after each paste, writes code itself when quicker.
    Careful,
}

public static class CodebasePersonaExtensions
{
    extension(CodebasePersona persona)
    {
        /// The persona's system prompt, for a project in `language` and the caps of this run. In an Interview
        /// it also has the interviewer's part: who is there, and `say` and `talk`.
        public string SystemPrompt(CodeLanguage language, int maxPrompts, int maxRuns, bool interview = false, bool withAI = true)
        {
            var moves = PromptLibrary.Part("codebase-candidate-moves", new Dictionary<string, string>
            {
                ["MAX_PROMPTS"] = maxPrompts.ToString(CultureInfo.InvariantCulture),
                ["MAX_RUNS"] = maxRuns.ToString(CultureInfo.InvariantCulture),
                // The room's own name for its last step, as the format's word, not the template's.
                ["HAND_IN"] = $"- `{RawEnum.Of(CodebaseMove.KindType.Submit)}`: only where the task says there is one. It judges everything, once, and ends the round.",
            });
            var prompt = PromptLibrary.Part($"codebase-candidate-{RawEnum.Of(persona)}", new Dictionary<string, string>
            {
                ["MOVES"] = moves, ["LANGUAGE"] = language.DisplayName,
            });
            if (!interview) return prompt;
            return prompt + "\n\n" + PromptLibrary.Part("codebase-candidate-interview", new Dictionary<string, string>
            {
                ["ALONE"] = withAI ? "" : "\n\n" + PromptLibrary.Part("codebase-candidate-interview-alone"),
            });
        }
    }

    extension(CodebasePersona)
    {
        /// The learner `opengrind simulate --codebase --help-join` plays: stuck in an On your own
        /// room, with the teacher joined. Not a persona of checks 5 and 6, so it has no case of its own.
        public static string StuckLearnerPrompt(CodeLanguage language, int maxRuns)
        {
            var moves = PromptLibrary.Part("codebase-candidate-moves", new Dictionary<string, string>
            {
                ["MAX_PROMPTS"] = "0", ["MAX_RUNS"] = maxRuns.ToString(CultureInfo.InvariantCulture), ["HAND_IN"] = "",
            });
            return PromptLibrary.Part("codebase-candidate-stuck", new Dictionary<string, string> { ["MOVES"] = moves, ["LANGUAGE"] = language.DisplayName })
                + "\n\n" + PromptLibrary.Part("codebase-candidate-help");
        }
    }
}

/// One move of a simulated candidate in a Codebase room: a person's action, one at a time.
public sealed record CodebaseMove
{
    [JsonConverter(typeof(RawEnum<KindType>))]
    public enum KindType
    {
        Open, Edit, Ask, Paste, Run, Submit, Answer, Finish,
        /// An Interview only: say something to the interviewer and do nothing else.
        Talk,
    }

    /// How a pasted block lands in a file.
    [JsonConverter(typeof(RawEnum<PasteMode>))]
    public enum PasteMode
    {
        /// The block becomes the whole file.
        Whole,
        /// The block goes at the end of the file.
        Append,
        /// The block replaces lines `from` to `to`.
        Lines,
    }

    [JsonRequired] public KindType Kind { get; set; }
    /// open, edit, paste: the file.
    public string? File { get; set; }
    /// ask: the prompt. edit: the new text (the whole file, or what replaces `find`). answer: the answer.
    public string? Text { get; set; }
    /// edit: the stretch of the file that `text` replaces; without it `text` is the whole file.
    public string? Find { get; set; }
    /// paste: which code block of the newest reply, from 1.
    public int? Block { get; set; }
    public PasteMode? Mode { get; set; }
    public int? From { get; set; }
    public int? To { get; set; }
    /// answer: the explain question's id.
    public string? Question { get; set; }
    /// One line on why, for the record.
    public string? Note { get; set; }
    /// An Interview: what they say aloud to the interviewer before the move.
    public string? Say { get; set; }

    public CodebaseMove(
        KindType kind, string? file = null, string? text = null, string? find = null, int? block = null, PasteMode? mode = null,
        int? @from = null, int? to = null, string? question = null, string? note = null)
    {
        Kind = kind; File = file; Text = text; Find = find; Block = block; Mode = mode;
        From = @from; To = to; Question = question; Note = note;
    }

    [JsonConstructor] internal CodebaseMove() { }

    public static JSONValue Schema { get; } = S.Object([
        ("move", S.Enumeration(KindType.Practice.Select(RawEnum.Of), "The one thing you do now.")),
        ("file", S.Nullable(S.String("open, edit, paste: the file's path."))),
        ("text", S.Nullable(S.String("ask: your message to the assistant. edit: the new text. answer: your answer."))),
        ("find", S.Nullable(S.String("edit: the exact stretch of the file to replace with text; null to replace the whole file."))),
        ("block", S.Nullable(S.Integer("paste: the number of the code block in the newest reply, from 1."))),
        ("mode", S.Nullable(S.Enumeration(["whole", "append", "lines"], "paste: whole file, append, or replace lines from to to."))),
        ("from", S.Nullable(S.Integer("paste with mode lines: the first line to replace."))),
        ("to", S.Nullable(S.Integer("paste with mode lines: the last line to replace."))),
        ("question", S.Nullable(S.String("answer: the question's id."))),
        ("note", S.String("One short line: why this move.")),
    ]);

    /// An Interview's move: the same, with `talk` and what is said aloud.
    public static JSONValue InterviewSchema { get; } = S.Object([
        ("say", S.Nullable(S.String("What you say aloud to the interviewer now, before the move; null to say nothing."))),
        ("move", S.Enumeration(RawEnum.AllCases<KindType>().Select(RawEnum.Of), "The one thing you do now; talk when you only speak.")),
        ("file", S.Nullable(S.String("open, edit, paste: the file's path."))),
        ("text", S.Nullable(S.String("ask: your message to the assistant. edit: the new text. answer: your answer."))),
        ("find", S.Nullable(S.String("edit: the exact stretch of the file to replace with text; null to replace the whole file."))),
        ("block", S.Nullable(S.Integer("paste: the number of the code block in the newest reply, from 1."))),
        ("mode", S.Nullable(S.Enumeration(["whole", "append", "lines"], "paste: whole file, append, or replace lines from to to."))),
        ("from", S.Nullable(S.Integer("paste with mode lines: the first line to replace."))),
        ("to", S.Nullable(S.Integer("paste with mode lines: the last line to replace."))),
        ("question", S.Nullable(S.String("answer: the question's id."))),
        ("note", S.String("One short line: why this move.")),
    ]);

    /// Reads a model's reply, leniently: the JSON object may sit in a code fence or after a sentence, a number may be a string,
    /// and a reply that only talks (`say`) is a message to the assistant. Null when there is no move in it.
    public static CodebaseMove? Parse(string reply)
    {
        if ((JsonObject(reply) ?? ToolCallObject(reply)) is not { } @object) return null;
        string? Str(string key)
        {
            if (!@object.TryGetValue(key, out var v)) return null;
            var s = v.StringValue ?? v.IntValue?.ToString(CultureInfo.InvariantCulture);
            if (s is null) return null;
            // "Leave unused fields null" sometimes comes back as the word in quotes; read it as left out.
            return s.Length == 0 || s == "null" ? null : s;
        }
        int? Num(string key)
        {
            if (!@object.TryGetValue(key, out var v)) return null;
            if (v.IntValue is { } i) return (int)Math.Clamp(i, int.MinValue, int.MaxValue);
            return v.StringValue is { } text
                && long.TryParse(SwiftSubstrings.TrimmingWhitespaces(text), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed)
                ? (int)Math.Clamp(parsed, int.MinValue, int.MaxValue) : null;
        }
        var word = (Str("move") ?? Str("kind") ?? Str("action"))?.ToLowerInvariant();
        if (word is null)
        {
            if (Str("say") is not { } say) return null;
            return new CodebaseMove(KindType.Ask, text: say, note: "said something");
        }
        if (RawEnum.Parse<KindType>(word) is not { } kind) return null;
        var move = new CodebaseMove(
            kind, file: Str("file"),
            text: @object.GetValueOrDefault("text")?.StringValue is { } t ? ((t.Length == 0 && kind != KindType.Edit) || t == "null" ? null : t) : null,
            find: Str("find"), block: Num("block"), mode: RawEnum.Parse<PasteMode>(Str("mode")), @from: Num("from"), to: Num("to"),
            question: Str("question"), note: Str("note"));
        move.Say = Str("say");
        return move;
    }

    /// The first JSON object in the reply that holds a move, or failing that the span from the first brace to the last. A model
    /// that writes a stray tag before its move, or a second object after it, still has its move read.
    private static Dictionary<string, JSONValue>? JsonObject(string reply)
    {
        var chars = Characters.Of(reply);
        var i = 0;
        while (i < chars.Count)
        {
            if (chars[i] != "{") { i += 1; continue; }
            int depth = 0, j = i;
            bool inString = false, escaped = false;
            while (j < chars.Count)
            {
                var c = chars[j];
                if (inString)
                {
                    if (escaped) escaped = false; else if (c == "\\") escaped = true; else if (c == "\"") inString = false;
                }
                else if (c == "\"") inString = true;
                else if (c == "{") depth += 1;
                else if (c == "}") { depth -= 1; if (depth == 0) break; }
                j += 1;
            }
            if (depth == 0 && j < chars.Count && TryObject(string.Concat(chars.Skip(i).Take(j - i + 1))) is { } @object
                && (@object.ContainsKey("move") || @object.ContainsKey("kind") || @object.ContainsKey("action") || @object.ContainsKey("say")))
                return @object;
            i += 1;
        }
        var start = chars.IndexOf("{");
        var end = chars.LastIndexOf("}");
        if (start < 0 || end < 0 || start >= end) return null;
        return TryObject(string.Concat(chars.Skip(start).Take(end - start + 1)));
    }

    /// `(try? JSONValue.parse(text))?.objectValue`.
    private static Dictionary<string, JSONValue>? TryObject(string text)
    {
        try { return JSONValue.Parse(text).ObjectValue; }
        catch (Exception) { return null; }
    }

    private static readonly Regex InvokePattern = new(@"<invoke name=""[a-z_]+"">");
    private static readonly Regex ParameterPattern = new(@"<parameter name=""[a-z_]+"">");

    /// A model told to answer in JSON sometimes writes a tool call instead, such as
    /// `<invoke name="edit"><parameter name="file">a.py</parameter>...</invoke>`. Its name is the move and its parameters the fields.
    private static Dictionary<string, JSONValue>? ToolCallObject(string reply)
    {
        static string Name(string tag, string prefix) => tag.Replace(prefix, "").Replace("\">", "");
        var head = InvokePattern.Match(reply);
        if (!head.Success) return null;
        var @object = new Dictionary<string, JSONValue> { ["move"] = Name(head.Value, "<invoke name=\"") };
        var rest = head.Index + head.Length;
        while (true)
        {
            var open = ParameterPattern.Match(reply, rest);
            if (!open.Success) break;
            var body = open.Index + open.Length;
            var close = reply.IndexOf("</parameter>", body, StringComparison.Ordinal);
            if (close < 0) break;
            @object[Name(open.Value, "<parameter name=\"")] = reply[body..close];
            rest = close + "</parameter>".Length;
        }
        return @object;
    }

    /// The move in a few words, for the record and the candidate's own list of what it did.
    [JsonIgnore]
    public string Summary
    {
        get
        {
            static string Short(string? s, int n = 60)
            {
                var one = (s ?? "").Replace("\n", " ");
                return Characters.Count(one) > n ? Characters.Prefix(one, n) + "..." : one;
            }
            return Kind switch
            {
                KindType.Open => $"open {File ?? "?"}",
                KindType.Edit => $"edit {File ?? "?"}{(Find is null ? " (whole file)" : "")}",
                KindType.Ask => $"ask: {Short(Text)}",
                KindType.Paste => $"paste block {Block ?? 0} into {File ?? "?"} ({RawEnum.Of(Mode ?? PasteMode.Whole)}{(Mode == PasteMode.Lines ? $" {From ?? 0}-{To ?? 0}" : "")})",
                KindType.Run => "run",
                KindType.Submit => "submit",
                KindType.Answer => $"answer {Question ?? "?"}",
                KindType.Finish => "finish",
                KindType.Talk => "talk",
                _ => throw new InvalidOperationException(),
            };
        }
    }
}

public static class CodebaseMoveKindExtensions
{
    extension(CodebaseMove.KindType)
    {
        /// The moves of a practice room, where nobody listens.
        public static List<CodebaseMove.KindType> Practice =>
        [
            CodebaseMove.KindType.Open, CodebaseMove.KindType.Edit, CodebaseMove.KindType.Ask, CodebaseMove.KindType.Paste,
            CodebaseMove.KindType.Run, CodebaseMove.KindType.Submit, CodebaseMove.KindType.Answer, CodebaseMove.KindType.Finish,
        ];
    }
}

/// What a simulated candidate is shown each move: what a person in the room sees, as text. The brief and the open phases' briefs,
/// the files (the open ones in full, with line numbers), the names of the example tests, the last run, the chat and the
/// candidate's own list of what it just did. Nothing the room holds back.
public static class CodebaseCandidateScreen
{
    /// One recorded move for the list the candidate sees.
    public sealed record Done(string Move, string Result);

    /// The most files' lines and results the screen prints, as a window would hold them.
    internal const int ResultChars = 1_800;

    public static string Render(CodebaseSession session, List<string> opened, List<Done> done, int promptsLeft, int runsLeft)
    {
        var @out = new List<string>();
        // The room's Submit button, said in words: without it an assessment's candidate pressed Finish, and nothing was judged.
        var handIn = session.Format.Submits
            ? "\n\nThis round ends with Submit: it runs every test once, hidden ones included, and that verdict is final. Finish submits first if you haven't."
            : "";
        @out.Add($"# Where you are\n\nYou have {promptsLeft} prompts and {runsLeft} runs left.{handIn}");

        @out.Add("# The task\n\n" + CodebaseAssistantPrompt.Brief(session.Question, session.Progress.Open));
        var phaseLines = session.Phases.Select(phase =>
        {
            var state = session.Progress.Open.Contains(phase) ? (session.Progress.IsDone(phase) ? "done" : "open") : "locked";
            return $"- {phase.Title}: {state}";
        });
        @out.Add("# Phases\n\n" + string.Join("\n", phaseLines));

        var questions = session.OpenQuestions;
        if (questions.Count > 0)
        {
            var lines = questions.Select(q =>
                $"- {q.Id}{(session.Progress.Answers.ContainsKey(q.Id) ? " (answered)" : "")}: {q.Question}");
            @out.Add("# Questions to answer\n\n" + string.Join("\n", lines));
        }

        // An app task's visible test files are read-only in the room, as they are here.
        var readOnly = session.ReadOnly;
        var files = session.Project.Files.Keys.Order(StringComparer.Ordinal).Select(path =>
            $"{path} ({CodebaseReply.Lines(session.Project.Files.GetValueOrDefault(path) ?? "").Length} lines){(readOnly.Contains(path) ? ", read-only test file" : "")}{(opened.Contains(path) ? ", open" : "")}");
        var lead = session.Framework is { } framework ? $"The app runs in {framework.Title}; Run runs the read-only test files.\n" : $"The harness file is {session.Project.Entry}.\n";
        @out.Add("# Files\n\n" + lead + string.Join("\n", files.Select(f => "- " + f)));
        foreach (var path in opened.Where(p => session.Project.Files.ContainsKey(p)))
        {
            var numbered = string.Join("\n", (session.Project.Files.GetValueOrDefault(path) ?? "").Split('\n').Select((line, i) => $"{i + 1}| {line}"));
            @out.Add($"## {path}\n\n```\n{numbered}\n```");
        }

        var tests = session.VisibleTests.Select(t => t.Id).ToList();
        @out.Add("# Example tests (names only)\n\n" + (tests.Count == 0 ? "none" : string.Join(", ", tests)));

        @out.Add("# The last run\n\n" + (session.LastRun is { } last ? Describe(last) : "You haven't run the tests yet."));

        if (session.Chat.Count > 0)
        {
            var chat = session.Chat.Select((turn, index) =>
            {
                var newest = index >= session.Chat.Count - 2;
                var reply = turn.State is CodebaseChatTurn.StateType.Done ? (newest ? NumberedBlocks(turn.Reply.Text) : Brief(turn.Reply.Text, 500)) : "(no answer)";
                // The lookups as the room shows them: one line each, never what they returned.
                var looked = turn.Lookups.Count == 0 ? "" : "(" + string.Join("; ", turn.Lookups.Select(l => l.Summary)) + ")\n";
                return $"You: {Brief(turn.Prompt, newest ? 1_500 : 300)}\n\nAssistant: {looked}{reply}";
            });
            @out.Add("# The chat\n\n" + string.Join("\n\n---\n\n", chat));
        }

        if (done.Count > 0)
        {
            var recent = done.Skip(Math.Max(0, done.Count - 12)).Select((d, i) => $"{i + 1}. {d.Move} -> {Brief(d.Result, 400)}");
            @out.Add("# What you just did\n\n" + string.Join("\n", recent));
        }
        return string.Join("\n\n", @out);
    }

    /// A run of the round as the output under the editor shows it: tests per phase, a failing example's input and what came out,
    /// a large test by its number with its verdict and time, printed output. A run of the round has no hidden test to show.
    public static string Describe(CodebaseRun run)
    {
        if (run.Report is { } report) return Describe(run, report);
        var result = run.Result;
        var lines = new List<string>();
        if (!result.Status.RanTests)
        {
            lines.Add($"The tests did not run: {RawEnum.Of(result.Status)}. {Brief(result.Message ?? "", 900)}");
            return string.Join("\n", lines);
        }
        var byID = new Dictionary<string, TestCase>();
        foreach (var t in run.Dossier.Tests) byID.TryAdd(t.Id, t);
        bool IsLarge(string id) => byID.TryGetValue(id, out var t) && t.IsLarge;
        foreach (var tally in run.Result.PhaseTallies(run.Dossier).OrderBy(t => t.Stage, StringComparer.Ordinal))
            lines.Add($"{tally.Stage}: {tally.Passed} of {tally.Total} pass");
        // Numbered within its phase, as the room numbers them; never by id, which names what it checks.
        var numbers = new Dictionary<string, int>();
        foreach (var c in result.TestedCases.Where(c => IsLarge(c.TestID)))
        {
            var test = byID.GetValueOrDefault(c.TestID);
            var phase = test?.Stage ?? "";
            numbers[phase] = numbers.GetValueOrDefault(phase) + 1;
            var limit = test?.TimeMs?.Milliseconds(result.Language) is { } ms ? $" of {SwiftFormat.Fixed1(ms / 1000.0)} s" : "";
            var time = c.Outcome == CaseResult.OutcomeType.Timeout ? "ran out of time" : $"{SwiftFormat.Fixed1(c.TimeMs / 1000)} s{limit}";
            lines.Add($"{phase}: large test {numbers[phase]} {(c.Passed ? "passes" : "fails")}, {time}");
        }
        var failed = result.Cases.Where(c => !c.Passed).ToList();
        var shown = failed.Where(c => c.Visible && !IsLarge(c.TestID)).ToList();
        foreach (var c in shown.Take(6))
        {
            var line = $"FAIL {c.TestID}";
            if (c.Error is { Length: > 0 } error) line += $"\n  error: {Brief(error, 400)}";
            line += $"\n  input: {Brief(string.Join(" ", c.Args.Select(a => a.CompactText)), 300)}";
            line += $"\n  expected: {Brief(c.Expected.CompactText, 200)}";
            if (c.Actual is { } actual) line += $"\n  got: {Brief(actual.CompactText, 200)}";
            lines.Add(line);
        }
        if (shown.Count > 6) lines.Add($"... and {shown.Count - 6} more example tests fail");
        if (failed.Count == 0) lines.Add("Everything run passes.");
        // The examples' printing only, as the room's: a held-back test's printing could carry its input.
        var printed = result.Cases.Where(c => c.Visible && !IsLarge(c.TestID)).Select(c => c.Stdout);
        if (printed.FirstOrDefault(p => p.Length > 0) is { } output) lines.Add($"Printed: {Brief(output, 300)}");
        return Brief(string.Join("\n", lines), ResultChars);
    }

    /// An app task's run as the room's output lists it: the headline and the run's seconds, then the compile errors, what stopped
    /// the run, each failing test with its message and `file:line`, and the passing ones, each with what it printed. Only the
    /// visible tests are named.
    internal static string Describe(CodebaseRun app, AppReport report)
    {
        var run = app;
        var visible = run.Dossier.Tests.Where(t => t.Visible).ToList();
        var lines = CodebaseAppRun.Output(report, visible, run.Result.Language);
        var passed = lines.Count(l => l.Kind == CodebaseAppRun.Line.KindType.Passed);
        var @out = new List<string> { $"{CodebaseAppRun.Headline(run.Result.Status, passed, visible.Count)} ({SwiftFormat.Fixed1(run.Result.WallTimeMs / 1000)} s)" };
        foreach (var line in lines)
        {
            switch (line.Kind)
            {
                case CodebaseAppRun.Line.KindType.Compile or CodebaseAppRun.Line.KindType.Stopped: @out.Add(Brief(line.Title, 600)); break;
                case CodebaseAppRun.Line.KindType.Failed:
                    var text = $"FAIL {line.Title}" + (line.Place is { } place ? $" at {place}" : "");
                    if (line.Message is { Length: > 0 } message) text += $"\n  {Brief(message, 400)}";
                    @out.Add(text);
                    break;
                case CodebaseAppRun.Line.KindType.Passed: @out.Add($"pass {line.Title}"); break;
            }
            if (line.Output is { } printed) @out.Add($"  printed: {Brief(printed, 300)}");
        }
        return Brief(string.Join("\n", @out), ResultChars);
    }

    /// Adds "[code block N]" before each fenced block of a reply, so a paste can name one.
    public static string NumberedBlocks(string text)
    {
        var @out = new List<string>();
        var inBlock = false;
        var count = 0;
        foreach (var line in text.Split('\n'))
        {
            var fence = SwiftSubstrings.TrimmingWhitespaces(line).StartsWith("```", StringComparison.Ordinal);
            if (fence && !inBlock) { count += 1; @out.Add($"[code block {count}]"); }
            if (fence) inBlock = !inBlock;
            @out.Add(line);
        }
        return string.Join("\n", @out);
    }

    public static string Brief(string text, int limit)
    {
        var t = text.Trimmed;
        return Characters.Count(t) > limit ? Characters.Prefix(t, limit) + " ..." : t;
    }
}
