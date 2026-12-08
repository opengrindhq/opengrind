using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// A failing test as its Ask in the room's output attaches it to a prompt: its name, what the run said, and where, when the run
/// named a place. Only a test the room shows: a hidden test is never one.
public sealed record CodebaseFailureNote
{
    [JsonRequired] public string Test { get; set; }
    [JsonRequired] public string Message { get; set; }
    public string? Path { get; set; }
    public int? Line { get; set; }

    public CodebaseFailureNote(string test, string message, string? path = null, int? line = null)
    {
        Test = test; Message = message; Path = path; Line = line;
    }

    /// An app task's failing test as the output lists it: its title, its message and the `file:line` it points at.
    public static CodebaseFailureNote Of(CodebaseAppRun.Line failed)
    {
        string? path = null;
        int? line = null;
        if (failed.Place is { } place)
        {
            var parts = place.Split(':', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 1 && int.TryParse(parts[^1], out var number))
            {
                path = string.Join(":", parts[..^1]); line = number;
            }
            else
            {
                path = place;
            }
        }
        return new CodebaseFailureNote(failed.Title, failed.Message ?? "", path, line);
    }

    /// `path:line`, `path`, or null.
    [JsonIgnore] public string? Place => Path is { } p ? (Line is { } l ? $"{p}:{l}" : p) : null;

    /// What its Ask puts in the field, for the person to change before sending.
    [JsonIgnore] public string Question => $"Why does {Test} fail?";
}

/// Something attached to a prompt: what a chip in the assistant's field stands for.
public abstract record CodebaseAttachment
{
    /// A file of the project: the whole of it when it fits the read limit, else that many lines around `Around` (the cursor).
    public sealed record File(string Path, int? Around) : CodebaseAttachment;
    /// Lines the person picked with Ctrl+K, and their text as it was then (`Text`), which is what goes: lines typed above them before
    /// the prompt is sent would move them. Null reads them from the project as it is.
    public sealed record Lines(CodebaseLines Picked, List<string>? Text = null) : CodebaseAttachment
    {
        public bool Equals(Lines? other) => other is not null && Picked == other.Picked
            && (Text is null ? other.Text is null : other.Text is not null && Text.SequenceEqual(other.Text));
        public override int GetHashCode() => Picked.GetHashCode();
    }
    /// A failing test, from its Ask in the output.
    public sealed record Failure(CodebaseFailureNote Note) : CodebaseAttachment;
}

/// What one attachment sent with a prompt, as the turn keeps it and the chat shows it.
public sealed record CodebaseAttached
{
    [JsonConverter(typeof(RawEnum<KindType>))]
    public enum KindType { File, Lines, Failure }

    [JsonRequired] public KindType Kind { get; set; }
    /// The file's path, or the failing test's name.
    [JsonRequired] public string Target { get; set; }
    /// The file's lines sent, 1-based and inclusive; null for a failure and an empty file.
    public int? From { get; set; }
    public int? To { get; set; }
    /// The file's length in lines; null for a failure.
    public int? Of { get; set; }
    /// What the model got: the lines with their numbers, the failure, or a note that the chat already holds them unchanged.
    [JsonRequired] public string Text { get; set; }
    /// The chat already held this text unchanged, so only a note was sent.
    [JsonRequired] public bool Repeated { get; set; }
    /// Which of the person's messages it went with, from 1.
    public int? Turn { get; set; }
    /// Its work log line.
    public int? LogLine { get; set; }

    public CodebaseAttached(KindType kind, string target, int? from = null, int? to = null, int? of = null, string text = "", bool repeated = false, int? turn = null, int? logLine = null)
    {
        Kind = kind; Target = target; From = from; To = to; Of = of; Text = text; Repeated = repeated; Turn = turn; LogLine = logLine;
    }

    /// The lines it covers: none for a failure.
    [JsonIgnore] public int LineCount => From is { } f && To is { } t ? t - f + 1 : 0;

    /// The quiet line under the prompt in the chat: "Attached sheet.py, lines 1–40", "… (already in the chat)", "Attached the
    /// failing test total".
    [JsonIgnore]
    public string Summary
    {
        get
        {
            if (Kind == KindType.Failure) return $"Attached the failing test {Target}";
            var name = Target.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? Target;
            var line = $"Attached {name}";
            if (From is { } f && To is { } t) line += f == t ? $", line {f}" : $", lines {f}–{t}";
            return line + (Repeated ? " (already in the chat)" : "");
        }
    }

    /// "a.py, lines 3-9", or the path alone.
    [JsonIgnore] internal string Span => Target + (From is { } f ? $", lines {f}-{To ?? f}" : "");

    /// What a request sends in its place once it is older than the turns it keeps whole.
    [JsonIgnore]
    public string Omitted
    {
        get
        {
            var when = Turn is { } t ? $" with message {t}" : " earlier";
            return Kind == KindType.Failure
                ? $"(The failing test {Target}, attached{when}: left out here.)"
                : $"({Span}, attached{when}: left out here. Look it up if you need it.)";
        }
    }

    /// The text without its first line, the one that says what it is and when: what two blocks are compared on.
    [JsonIgnore] internal string Body => Text.IndexOf('\n') is var i and >= 0 ? Text[(i + 1)..] : "";

    /// Its work log line's action.
    public CodebaseAction Action(int prompt) => new CodebaseAction.Attach(prompt, Kind, Characters.Prefix(Target, 200), LineCount);

    /// A logged attachment in a few words, as the review, the report and the interviewer read it: "they attached
    /// sheet/sheet.py: 40 lines", "they attached the failing test `total`".
    public static string Compact(KindType what, string target, int lines) => what switch
    {
        KindType.File => $"they attached the file {target}: {lines} {(lines == 1 ? "line" : "lines")}",
        KindType.Lines => $"they attached lines of {target}: {lines} {(lines == 1 ? "line" : "lines")}",
        _ => $"they attached the failing test `{target}`",
    };
}

/// What attaching sends: a file's text or a failure, cut to the read limit, labelled with what it is and the message it went with,
/// and only a note when the newest block of the same thing the chat holds says the same.
public static class CodebaseContext
{
    /// The most files an @ attaches to one prompt.
    public const int MaxFiles = 3;
    /// The most lines and characters of a failure's message sent.
    public const int FailureLines = 40;
    public const int FailureCharacters = 4_000;
    /// The person's messages a request sends with their blocks whole: the one being answered and the two before it.
    public const int KeptTurns = 3;

    /// What `attachment` sends with message `turn`, from `project` as it is now; null for a file no longer in it. `earlier` is what
    /// the chat's finished turns sent, in order: when the newest whole block of the same thing says the same, a note goes instead.
    public static CodebaseAttached? Attach(CodebaseAttachment attachment, BuildProject project, int readLines, int turn = 1, List<CodebaseAttached>? earlier = null)
    {
        CodebaseAttached output;
        switch (attachment)
        {
            case CodebaseAttachment.File file:
            {
                if (!project.Files.TryGetValue(file.Path, out var text)) return null;
                var lines = CodebaseLookup.Lines(text);
                output = Block(CodebaseAttached.KindType.File, file.Path, lines, Window(lines.Count, file.Around, readLines), turn);
                break;
            }
            case CodebaseAttachment.Lines picked:
            {
                if (!project.Files.TryGetValue(picked.Picked.Path, out var text)) return null;
                var lines = CodebaseLookup.Lines(text);
                if (picked.Text is { Count: > 0 } snapshot)
                {
                    // The lines as they were when picked, under the numbers they had then.
                    var shown = snapshot.Take(readLines).ToList();
                    var all = lines.ToList();
                    var first = Math.Max(picked.Picked.First, 1);
                    var last = first + shown.Count - 1;
                    while (all.Count < last) all.Add("");
                    for (var i = 0; i < shown.Count; i++) all[first - 1 + i] = shown[i];
                    output = Block(CodebaseAttached.KindType.Lines, picked.Picked.Path, all, (first, last), turn, lines.Count, snapshot: true);
                }
                else
                {
                    var first = Math.Min(Math.Max(picked.Picked.First, 1), Math.Max(lines.Count, 1));
                    var last = Math.Min(Math.Min(Math.Max(picked.Picked.Last, first), lines.Count), first + readLines - 1);
                    output = Block(CodebaseAttached.KindType.Lines, picked.Picked.Path, lines, lines.Count == 0 ? null : (first, last), turn);
                }
                break;
            }
            case CodebaseAttachment.Failure failure:
            {
                var note = failure.Note;
                var message = string.Join("\n", note.Message.Split('\n').Take(FailureLines));
                if (Characters.Count(message) > FailureCharacters) message = Characters.Prefix(message, FailureCharacters) + "…";
                List<string> text = ["A failing test from their last run, as the room showed it.", $"Test: {note.Test}"];
                if (note.Place is { } place) text.Add($"Place: {place}");
                if (message.Length > 0) text.AddRange(["Message:", message]);
                output = new CodebaseAttached(CodebaseAttached.KindType.Failure, note.Test, text: string.Join("\n", text), turn: turn);
                break;
            }
            default:
                return null;
        }
        if ((earlier ?? []).LastOrDefault(e => !e.Repeated && e.Kind == output.Kind && e.Target == output.Target) is { } last2
            && last2.Body == output.Body && last2.From == output.From && last2.To == output.To)
        {
            var when = last2.Turn is { } t ? $"with message {t}" : "earlier in this chat";
            output.Text = output.Kind == CodebaseAttached.KindType.Failure
                ? $"The failing test {output.Target}, unchanged since it was attached {when}."
                : $"{output.Span}, unchanged since it was attached {when}.";
            output.Repeated = true;
        }
        return output;
    }

    /// A file's lines, numbered as a read lookup gives them, with what they are and when above. `of` is the file's length now, when
    /// `lines` aren't the file as it is (a Ctrl+K snapshot).
    internal static CodebaseAttached Block(CodebaseAttached.KindType kind, string path, List<string> lines, (int First, int Last)? span, int turn, int? of = null, bool snapshot = false)
    {
        if (span is not { } s) return new CodebaseAttached(kind, path, of: 0, text: $"{path} is empty.", turn: turn);
        var count = s.Last - s.First + 1;
        var length = of ?? lines.Count;
        var what = kind == CodebaseAttached.KindType.Lines
            ? (snapshot ? " (the lines they picked, as they were when picked)" : " (the lines they picked)")
            : count < lines.Count ? " (the lines around their cursor)" : "";
        var head = $"{path}, lines {s.First}-{s.Last} of {length}{what}, as it was when attached with message {turn}:";
        var body = Enumerable.Range(s.First, count).Select(n => $"{n}: {lines[n - 1]}");
        return new CodebaseAttached(kind, path, s.First, s.Last, length, string.Join("\n", new[] { head }.Concat(body)), turn: turn);
    }

    /// The lines of a file of `count` lines that are sent: all of them when they fit `limit`, else `limit` lines with `around` in
    /// the middle (the top of the file when there is no cursor), kept inside the file. Null for an empty file.
    public static (int First, int Last)? Window(int count, int? around, int limit)
    {
        if (count <= 0) return null;
        if (count <= limit) return (1, count);
        var centre = Math.Min(Math.Max(around ?? 1, 1), count);
        var first = Math.Min(Math.Max(centre - limit / 2, 1), count - limit + 1);
        return (first, first + limit - 1);
    }

    /// The message the model gets for a prompt: each attachment in its own block, then the prompt.
    public static string Message(string prompt, List<CodebaseAttached> attached) => Message(prompt, attached.Select(a => a.Text).ToList());

    internal static string Message(string prompt, List<string> blocks) =>
        blocks.Count == 0 ? prompt : string.Join("\n\n", blocks.Select(b => $"<attached>\n{b}\n</attached>").Append(prompt));

    /// The person's messages as a request sends them, oldest first, the last being the one answered now. The last `keep` keep
    /// their blocks whole; an older block becomes a one-line note, so a long chat doesn't send every file it was given again on each
    /// call. A kept note that points at a block left out gets that block back in its place.
    public static List<string> Messages(List<(string Prompt, List<CodebaseAttached> Attached)> turns, int keep = KeptTurns)
    {
        var firstKept = Math.Max(turns.Count - keep, 0);
        return [.. turns.Select((turn, index) => Message(turn.Prompt, turn.Attached.Select(one =>
        {
            if (index < firstKept) return one.Omitted;
            if (!one.Repeated) return one.Text;
            // The block the note points at: the newest whole one of the same thing before this message.
            for (var earlier = index - 1; earlier >= 0; earlier--)
            {
                if (turns[earlier].Attached.LastOrDefault(a => !a.Repeated && a.Kind == one.Kind && a.Target == one.Target) is { } source)
                    return earlier < firstKept ? source.Text : one.Text;
            }
            return one.Text;
        }).ToList()))];
    }
}

/// The chips in the assistant's field and the rules for them, with no view: the open file, which follows the editor's active tab
/// until it is taken off for the question; lines from Ctrl+K, which win over it; up to three files from @; and a failing test.
public sealed record CodebasePromptContext
{
    /// Lines from Ctrl+K: while they are on, the open file isn't sent. Changing them drops `Picked`.
    public CodebaseLines? Lines
    {
        get => lines;
        set
        {
            if (lines != value) Picked = null;
            lines = value;
        }
    }
    private CodebaseLines? lines;
    /// The lines' text when Ctrl+K picked them (`Pick`): what goes, whatever is typed above them meanwhile.
    public List<string>? Picked { get; private set; }
    /// The open file's chip follows the active tab; false once it was taken off, until "+ current file" brings it back.
    public bool FollowsOpenFile { get; set; } = true;
    /// Files an @ attached, in order.
    public List<string> Files { get; private set; } = [];
    /// A failing test, from its Ask.
    public CodebaseFailureNote? Failure { get; set; }

    /// The most rows the @ picker lists.
    public const int MaxPicks = 6;

    public CodebasePromptContext() { }

    /// Ctrl+K: the lines, and their text in `project` now.
    public void Pick(CodebaseLines picked, BuildProject project)
    {
        Lines = picked;
        var all = CodebaseLookup.Lines(project.Files.GetValueOrDefault(picked.Path) ?? "");
        int first = Math.Max(picked.First, 1), last = Math.Min(picked.Last, all.Count);
        Picked = first <= last ? all.GetRange(first - 1, last - first + 1) : null;
    }

    /// The open file's chip: the active file while the chip follows it and the file is in the project; none while Ctrl+K's lines are
    /// on (they win), and none for a file an @ attached already.
    public string? OpenFile(string? active, BuildProject project) =>
        FollowsOpenFile && Lines is null && active is not null && project.Files.ContainsKey(active) && !Files.Contains(active) ? active : null;

    /// "+ current file" is on offer: the chip was taken off and there is an active file to bring back.
    public bool OffersOpenFile(string? active, BuildProject project) =>
        !FollowsOpenFile && Lines is null && active is not null && project.Files.ContainsKey(active) && !Files.Contains(active);

    /// An @'s pick; false when it is there already or three are.
    public bool Add(string path)
    {
        if (Files.Contains(path) || Files.Count >= CodebaseContext.MaxFiles) return false;
        Files = [.. Files, path];
        return true;
    }

    public void Remove(string path) => Files = [.. Files.Where(f => f != path)];

    /// A file was renamed or moved: its chips follow it.
    public void Moved(string file, string to)
    {
        Files = [.. Files.Select(f => f == file ? to : f)];
        if (Lines is { } picked && picked.Path == file)
        {
            var kept = Picked;
            Lines = new CodebaseLines(to, picked.First, picked.Last);
            Picked = kept;
        }
    }

    /// A file was deleted: its chips go.
    public void Deleted(string file)
    {
        Remove(file);
        if (Lines?.Path == file) Lines = null;
    }

    /// Every chip as an attachment, in the order they are shown: the lines or the open file, the @ files, then the failure.
    public List<CodebaseAttachment> Attachments(string? active, int? cursor, BuildProject project)
    {
        List<CodebaseAttachment> output = [];
        if (Lines is { } picked) output.Add(new CodebaseAttachment.Lines(picked, Picked));
        if (OpenFile(active, project) is { } open) output.Add(new CodebaseAttachment.File(open, cursor));
        output.AddRange(Files.Where(project.Files.ContainsKey).Select(f => new CodebaseAttachment.File(f, null)));
        if (Failure is { } failure) output.Add(new CodebaseAttachment.Failure(failure));
        return output;
    }

    /// A prompt went: its lines, files and failure go with it. The open file's chip stays as it was.
    public void Sent()
    {
        Lines = null;
        Files = [];
        Failure = null;
    }

    /// What a failing test's Ask leaves in the field: its question when the field is empty, else what is typed there.
    public static string AskPrompt(string draft, CodebaseFailureNote note) => draft.Trim().Length == 0 ? note.Question : draft;

    // MARK: - @

    /// What follows an @ typed at the end of the prompt (at its start or after a space), while the picker is open; null when there
    /// is none.
    public static string? Mention(string prompt)
    {
        var at = prompt.LastIndexOf('@');
        if (at < 0) return null;
        var query = prompt[(at + 1)..];
        if (query.Any(char.IsWhiteSpace)) return null;
        if (at > 0 && !char.IsWhiteSpace(prompt[at - 1])) return null;
        return query;
    }

    /// The prompt without the @ and what follows it, once a file is picked or the picker is closed.
    public static string DroppingMention(string prompt) => Mention(prompt) is null ? prompt : prompt[..prompt.LastIndexOf('@')];

    /// The picker's rows for `query`: Go to file's ranking, less the files attached already.
    public List<string> Picks(string query, List<string> paths) =>
        [.. QuickOpen.Rank(query, [.. paths.Where(p => !Files.Contains(p))]).Take(MaxPicks)];

    /// Room for another @ file.
    public bool CanAddFile => Files.Count < CodebaseContext.MaxFiles;
}
