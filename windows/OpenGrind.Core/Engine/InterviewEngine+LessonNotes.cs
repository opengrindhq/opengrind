using System.Globalization;

namespace OpenGrind.Core;

/// A notes fallback call not landed yet: the step its line goes under (from 0), and whether its line was heard (null while it
/// plays).
internal sealed record NoteAsk
{
    public int? Step { get; set; }
    public bool? Heard { get; set; }

    public NoteAsk(int? step, bool? heard = null) { Step = step; Heard = heard; }
}

/// Say it, write it: in a lesson each teaching reply leaves its point on the board as one short line in the notes column, a
/// note with no name (`formats/cues.json` verbs.note). The teacher writes it in its reply. When a reply that explains wrote
/// none, the app writes one: a small call to the talker's own model at low effort with the reply's words, asked as the reply
/// finishes streaming, so it runs while the line plays and never holds up speech. Its line goes up through the cue path, as the
/// teacher's would, as soon as it lands: while the line plays, as the sentence being heard comes; after it, at once.
public sealed partial class InterviewEngine
{
    /// A lesson whose board takes notes: Learn (walkthrough or Socratic, not help) with board data.
    internal bool WritesLessonNotes => Settings.LessonNotes.Enabled && Config.Purpose == SessionPurpose.Learn && Config.UsesCues;

    /// The words of a note with no name, which goes to the notes column; null for any other cue.
    internal static string? ColumnNoteWords(Cue cue)
    {
        if (cue.Verb != "note" || cue.Args.ContainsKey("named")) return null;
        return cue.Args.TryGetValue("words", out var words) ? words.StringValue : null;
    }

    /// A reply finished streaming: when it explains (its sentences that aren't questions hold `MinWords` words), its note is
    /// logged, or the fallback is asked for one. The opening (a greeting and the problem), the goodbye, a reply that ends the
    /// lesson and a stock line write nothing.
    internal void AskLessonNote(TalkerRun r)
    {
        if (!WritesLessonNotes || Utterance is not { } u || r.UtteranceID != u.Id || r.CarriesIntro || r.EndRequested
            || r.Directives.Any(d => d is Directive.CloseLesson))
            return;
        var explained = u.Chunks.Where(c => !EndsOnAQuestion(c.Display)).ToList();
        if (explained.Sum(c => c.Spoken.SpokenWords.Count) < Settings.LessonNotes.MinWords) return;
        var step = u.Step ?? Walk?.Current;
        if (ColumnNote(u) is { } note)
        {
            Log(new SessionEvent.KindType.LessonNote(step + 1, "teacher", note));
            return;
        }
        // A stretch of the code walk points at its lines in the editor: the code is its note, and one is optional there.
        if (PointsAtCode(u)) return;
        var said = string.Join(" ", explained.Select(c => c.Display));
        var title = step is { } i && Walk is { } w && i >= 0 && i < w.Outline.Steps.Count ? w.Outline.Steps[i].Title : null;
        var n = Settings.LessonNotes;
        string system, message;
        try
        {
            system = PromptLibrary.Part("lesson-note", new Dictionary<string, string>
            {
                ["MOST_WORDS"] = n.MostWords.ToString(CultureInfo.InvariantCulture), ["MOST_CHARACTERS"] = NoteMost.ToString(CultureInfo.InvariantCulture),
            });
            message = PromptLibrary.Part("lesson-note-said", new Dictionary<string, string>
            {
                ["STEP"] = title ?? NoStepTitle, ["SAID"] = said,
                ["WRITTEN"] = string.Join("\n", StepNoteLines(step).TakeLast(NotesShown).Select(l => "- " + l)),
            });
        }
        catch (Exception)
        {
            return;
        }
        var request = new ChatRequest(Settings.TalkerModel, [new SystemBlock(system)], [ChatMessage.User(message)], n.MaxTokens,
                                      ChatRequest.PurposeType.LessonNote, thinking: ThinkingMode.Disabled, effort: n.Effort);
        NoteAsks[u.Id] = new NoteAsk(step);
        var model = Deps.Talker;
        var id = u.Id;
        Actor.Spawn(async () =>
        {
            (ChatCompletion? Completion, Exception? Error) result;
            try { result = (await model.Complete(request), null); } catch (Exception error) { result = (null, error); }
            LessonNoteLanded(id, said, result);
        });
    }

    /// The first note with no name among a line's drawings: what the teacher wrote for the notes column. A note whose sentence the
    /// length cap cut is not among them, so its stretch gets the fallback's.
    internal static string? ColumnNote(Utterance u)
    {
        foreach (var chunk in u.Chunks)
            foreach (var placed in chunk.Drawings)
                if (placed.Drawing is BoardDrawing.CuesCase cues && cues.Tag.Cues.Select(ColumnNoteWords).FirstOrDefault(w => w is not null) is { } words)
                    return words;
        return null;
    }

    /// Whether a line names lines of the code with a `[CODE …]` tag.
    internal static bool PointsAtCode(Utterance u) =>
        u.Chunks.Any(chunk => chunk.Drawings.Any(placed => placed.Drawing is BoardDrawing.CodeCase));

    /// The step's lines the call is shown, the newest, so it doesn't write one again. A judged lesson's opening wrote 30.
    internal const int NotesShown = 12;

    /// The column's lines under step `step` (from 0; null outside a walkthrough), in order.
    internal List<string> StepNoteLines(int? step) => LessonNoteLines.Where(l => l.Step == step).Select(l => l.Text).ToList();

    /// A line the column already holds, compared as words: case, spacing and closing punctuation never count. A judged lesson's
    /// column had 12 of its 85 lines twice.
    internal bool ColumnHolds(string line)
    {
        var key = LineKey(line);
        return LessonNoteLines.Any(l => LineKey(l.Text) == key);
    }

    internal static string LineKey(string line)
    {
        var key = string.Join(" ", line.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        int start = 0, end = key.Length;
        while (start < end && (char.IsPunctuation(key[start]) || char.IsWhiteSpace(key[start]))) start++;
        while (end > start && (char.IsPunctuation(key[end - 1]) || char.IsWhiteSpace(key[end - 1]))) end--;
        return key[start..end];
    }

    /// What the call is told for a lesson with no set steps.
    internal const string NoStepTitle = "(a lesson without set steps)";

    /// A line was heard, some of it or none: a call for its note learns whether to put it up.
    internal void LessonLineEnded(Guid id, bool heard)
    {
        if (!NoteAsks.TryGetValue(id, out var ask)) return;
        ask.Heard = heard;
    }

    /// The fallback answered: its line goes up through the cue reader with the reply's words given, as the teacher's own
    /// note would, unless the line was cut before a word of it was heard. Logged as a model call and as the reply's note.
    /// `result` is Swift's `Result<ChatCompletion, Error>`: the completion, or the error.
    internal void LessonNoteLanded(Guid id, string said, (ChatCompletion? Completion, Exception? Error) result)
    {
        if (!NoteAsks.Remove(id, out var ask)) return;
        var number = ask.Step + 1;
        if (result.Completion is not { } completion)
        {
            Log(new SessionEvent.KindType.LessonNote(number, "failed", null));
            return;
        }
        Usage.Record(completion.Usage, completion.Model, ChatRequest.PurposeType.LessonNote);
        Log(new SessionEvent.KindType.ModelCall(ChatRequest.PurposeType.LessonNote, completion.Model, completion.Usage,
                                                completion.StopReason, completion.TimeToFirstToken, completion.TotalTime));
        if (Ended) return;
        // An answer cut off at the token limit with no closed note tag is reasoning that never reached its line.
        var cut = completion.StopReason == ChatCompletion.StopReasonType.MaxTokens && !completion.Text.Contains(NoteClose, StringComparison.Ordinal);
        if (cut || NoteLine(completion.Text) is not { } line)
        {
            var none = SaysNone(completion.Text);
            if (!none) LogGuard($"the notes fallback's answer is no line for the board: {completion.Text}");
            Log(new SessionEvent.KindType.LessonNote(number, none ? "none" : "failed", null));
            return;
        }
        if (ask.Heard == false)
        {
            Log(new SessionEvent.KindType.LessonNote(number, "unheard", line));
            return;
        }
        if (ColumnHolds(line))
        {
            Log(new SessionEvent.KindType.LessonNote(number, "repeat", line));
            return;
        }
        // No sentence: a line summing up the reply is mostly its words, which the echo check is there to refuse.
        var inner = $"{BoardDrawing.TagWord} note \"{line}\"";
        var read = ReadCues(inner, "", new CueCounts(), alsoSaid: [said]);
        if (read.Drops.Count > 0 || read.Tag is not { } tag || tag.Cues.Count == 0)
        {
            var why = string.Join("; ", read.Drops.Select(d => $"{RawEnum.Of(d.Code)}: {d.Hint}"));
            LogGuard($"the notes fallback's line was refused ({why}): {line}");
            Log(new SessionEvent.KindType.CuesRead($"[{inner}]", [], read.Drops));
            Log(new SessionEvent.KindType.LessonNote(number, "failed", line));
            return;
        }
        Log(new SessionEvent.KindType.CuesRead(tag.Text, tag.Cues.Select(c => c.Text).ToList(), []));
        Log(new SessionEvent.KindType.LessonNote(number, "fallback", line));
        if (Utterance is { } u && u.Id == id)
        {
            // Into the sentence being heard, so it goes up as that sentence comes (at once if it is already sounding).
            var heard = u.HeardSpoken.SpokenWords.Count;
            int k = u.Chunks.Count - 1, before = 0;
            for (var i = 0; i < u.Chunks.Count; i++)
            {
                var words = u.Chunks[i].Spoken.SpokenWords.Count;
                if (heard < before + words) { k = i; break; }
                before += words;
            }
            if (k < 0) return;
            u.Chunks[k].Drawings = [.. u.Chunks[k].Drawings, new PlacedDrawing(new BoardDrawing.CuesCase(tag), 0)];
            Utterance = u;
            ShowDueDrawings();
        }
        else
        {
            Put(new BoardDrawing.CuesCase(tag));
        }
        Publish();
    }

    /// The fallback's answer as a line for the board: its first line without quotes, brackets or a closing full stop, 2 to
    /// 12 words and at most `NoteMost` characters; null for "none", for a line about the rules (a judged lesson's fallback
    /// answered "Need sum with working, ≤8 words, ≤60 chars"), or anything else.
    internal static string? NoteLine(string answer) => NoteCandidates(answer).Select(CleanNote).FirstOrDefault(l => l is not null);

    /// What the answer offers as its line, best first: the last `<note>…</note>` it holds, else its lines from the last up. A
    /// judged lesson's writer had reasoned aloud first ("Under 8 words …"), and its first line was the reasoning.
    internal static List<string> NoteCandidates(string answer)
    {
        var open = answer.LastIndexOf(NoteOpen, StringComparison.Ordinal);
        if (open >= 0)
        {
            var start = open + NoteOpen.Length;
            var close = answer.IndexOf(NoteClose, start, StringComparison.Ordinal);
            if (close >= 0) return [answer[start..close].Trim()];
        }
        var lines = answer.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries).ToList();
        lines.Reverse();
        return lines;
    }

    /// The wrapper the answer is asked to put its line in (`lesson-note.md`).
    internal const string NoteOpen = "<note>";
    internal const string NoteClose = "</note>";

    /// One candidate as a line for the board, or null.
    internal static string? CleanNote(string candidate)
    {
        var line = candidate;
        line = line.Replace("\"", "").Replace("[", "").Replace("]", "").Replace("`", "");
        line = line.Trim();
        if (line.StartsWith("- ", StringComparison.Ordinal)) line = line[2..];
        while (line.EndsWith('.')) line = line[..^1];
        line = line.Trim();
        var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        if (line.ToLowerInvariant() == "none" || words < 2 || words > 12 || new StringInfo(line).LengthInTextElements > NoteMost || EchoesRules(line)) return null;
        return line;
    }

    /// A line that talks about its own length or the rules it was given, not about the lesson.
    internal static bool EchoesRules(string line)
    {
        var l = line.ToLowerInvariant();
        if (new[] { "≤", "<=", "char", "word limit", "notes column", "final answer" }.Any(w => l.Contains(w, StringComparison.Ordinal))) return true;
        return System.Text.RegularExpressions.Regex.IsMatch(l, @"\b\d+\s*words?\b");
    }

    /// The most characters a note's text holds: `formats/figure.json`'s words token.
    internal const int NoteMost = 60;

    /// The fallback answered that nothing is worth a line.
    internal static bool SaysNone(string answer) =>
        NoteCandidates(answer).FirstOrDefault(c => c.Trim().Length > 0) is { } last
        && last.Trim().Trim(['.', '!', '?', ',', ';', ':', '"', '\'', '`']).Trim().ToLowerInvariant() == "none";

    /// A drawing went on the board: its notes with no name are the notes column's lines, kept with the step being heard.
    internal void CollectLessonNotes(BoardDrawing drawing)
    {
        if (Config.Purpose != SessionPurpose.Learn || drawing is not BoardDrawing.CuesCase cues) return;
        var step = Utterance?.Step ?? Walk?.Current;
        foreach (var cue in cues.Tag.Cues)
        {
            if (ColumnNoteWords(cue) is not { } words) continue;
            // As the page's column keeps it (`formats/figure.json` engine.column): a line the step's group holds already, or the
            // line just before, is that note again, case, spacing and closing marks aside.
            var key = SameNote(words);
            if ((LessonNoteLines.Count > 0 && SameNote(LessonNoteLines[^1].Text) == key)
                || LessonNoteLines.Any(l => l.Step == step && SameNote(l.Text) == key)) continue;
            LessonNoteLines.Add((step, words));
        }
    }

    /// A column line as a repeat is compared: lowercased, its spaces one, its closing marks off.
    internal static string SameNote(string line)
    {
        var folded = System.Text.RegularExpressions.Regex.Replace(line.ToLowerInvariant(), @"\s+", " ");
        return System.Text.RegularExpressions.Regex.Replace(folded, @"[\s.,;:!?…]+$", "").Trim();
    }

    /// The notes column for the summary: the lines grouped by the step they went up in, in order; a lesson without steps is
    /// one group with no title. Null when no note went up.
    internal List<LessonNotes>? LessonNotesForReport
    {
        get
        {
            if (LessonNoteLines.Count == 0) return null;
            var groups = new List<LessonNotes>();
            foreach (var (step, text) in LessonNoteLines)
            {
                var number = step + 1;
                if (groups.Count > 0 && groups[^1].Step == number)
                {
                    groups[^1].Lines.Add(text);
                }
                else
                {
                    var title = step is { } i && Walk is { } w && i >= 0 && i < w.Outline.Steps.Count ? w.Outline.Steps[i].Title : null;
                    groups.Add(new LessonNotes(number, title, [text]));
                }
            }
            return groups;
        }
    }
}
