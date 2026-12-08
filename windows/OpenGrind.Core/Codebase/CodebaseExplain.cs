using System.Globalization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// The task column's two tabs while a question has explain questions: the brief, and the questions (after the explain step,
/// "Your answers").
public enum CodebaseTaskTab
{
    Brief,
    Questions,
}

/// Some lines of one file of the project, 1-based and inclusive: an answer's citation, the editor's selection, what a prompt to the
/// assistant is about.
public sealed record CodebaseLines
{
    public string Path { get; init; }
    public int First { get; init; }
    public int Last { get; init; }

    public CodebaseLines(string path, int first, int last)
    {
        Path = path;
        First = Math.Min(first, last);
        Last = Math.Max(first, last);
    }

    /// The file's name as its tab shows it.
    public string Name => Path.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? Path;

    /// "zone.py 40–43", or "zone.py 21" for one line: how an answer cites them.
    public string Reference => First == Last ? $"{Name} {First}" : $"{Name} {First}–{Last}";

    /// "lines 40–43", or "line 21".
    public string Span => First == Last ? $"line {First}" : $"lines {First}–{Last}";
}

/// The explain step's words and rules: what the task column says while answers are due, how answers count, and citations, which
/// are text in an answer. Plain functions of the progress and the typed text, so each is tested without a room.
public static class CodebaseExplain
{
    // MARK: - Answers

    /// The text on screen for each question: the draft where one is typed, else the saved answer.
    public static Dictionary<string, string> Texts(Dictionary<string, string> saved, Dictionary<string, string> drafts)
    {
        var texts = new Dictionary<string, string>(saved);
        foreach (var (id, draft) in drafts) texts[id] = draft;
        return texts;
    }

    /// The questions, in order, whose text isn't blank.
    public static List<string> Answered(List<string> ids, Dictionary<string, string> texts) =>
        ids.Where(id => (texts.GetValueOrDefault(id) ?? "").Trim().Length > 0).ToList();

    /// Whether the explain step still waits for its answers: the newest open phase is an explain phase that isn't done. Submit
    /// saves them, which opens the next phase (or finishes the step, when it is the last).
    public static bool IsDue(CodebaseProgress progress) =>
        progress.Current is { Kind: CodebasePhaseKind.Explain } current && !progress.IsDone(current);

    /// The card that is open: the one chosen while it is still asked; else, while answers are due, the first with no text, or the
    /// first. Once the answers are in, none is open until one is chosen.
    public static string? OpenQuestion(string? chosen, List<string> ids, HashSet<string> answered, bool due)
    {
        if (chosen is not null && ids.Contains(chosen)) return chosen;
        if (!due) return null;
        return ids.FirstOrDefault(id => !answered.Contains(id)) ?? ids.FirstOrDefault();
    }

    /// The next question with no text after `id`, coming round to the start; null when every other one has text.
    public static string? NextUnanswered(string id, List<string> ids, HashSet<string> answered)
    {
        var index = ids.IndexOf(id);
        if (index < 0) return ids.FirstOrDefault(q => !answered.Contains(q));
        var rest = ids.Skip(index + 1).Concat(ids.Take(index));
        return rest.FirstOrDefault(q => !answered.Contains(q));
    }

    /// Next question: the next one with no text, else the one after this; null on the last when every other one has text.
    public static string? Next(string id, List<string> ids, HashSet<string> answered)
    {
        if (NextUnanswered(id, ids, answered) is { } open) return open;
        var index = ids.IndexOf(id);
        return index >= 0 && index + 1 < ids.Count ? ids[index + 1] : null;
    }

    // MARK: - The tabs

    /// The tab on screen: the one chosen, until a phase opens after it was chosen; then The brief, which the new phase's brief leads.
    public static CodebaseTaskTab Tab(CodebaseTaskTab chosen, int chosenAt, int openNow) => chosenAt == openNow ? chosen : CodebaseTaskTab.Brief;

    /// "The brief"; "Questions 1/3" while the answers are due, then "Your answers 3/3".
    public static string TabTitle(CodebaseTaskTab tab, int answered, int total, bool due) => tab switch
    {
        CodebaseTaskTab.Brief => "The brief",
        _ => $"{(due ? "Questions" : "Your answers")} {answered}/{total}",
    };

    // MARK: - The step

    /// Where the explain step sits in the round, from the progress: its number, how many steps there are, the phase after it, and
    /// whether Run opens with that one.
    public sealed record StepType
    {
        public int Number { get; init; }
        public int Count { get; init; }
        public CodebasePhase? Next { get; init; }
        /// The next phase has tests and none is open yet: Submit opens Run too.
        public bool OpensRun { get; init; }
        /// "about 10 min": the step's pace in this format, when the question gives one.
        public string? Minutes { get; init; }

        public StepType(int number, int count, CodebasePhase? next, bool opensRun, string? minutes)
        {
            Number = number; Count = count; Next = next; OpensRun = opensRun; Minutes = minutes;
        }
    }

    /// The explain step being worked on; null when the newest open phase isn't one.
    public static StepType? Step(CodebaseProgress progress)
    {
        if (progress.Current is not { Kind: CodebasePhaseKind.Explain } current) return null;
        var index = progress.Phases.FindIndex(p => p.Id == current.Id);
        if (index < 0) return null;
        var next = index + 1 < progress.Phases.Count ? progress.Phases[index + 1] : null;
        var opensRun = next?.Kind.HasTests == true && progress.OpenTestPhases.Count == 0;
        var minutes = current.Minutes?.TryGetValue(progress.Format.Id, out var value) == true ? $"about {Minutes(value)} min" : null;
        return new StepType(index + 1, progress.Phases.Count, next, opensRun, minutes);
    }

    internal static string Minutes(double value) =>
        value == Math.Round(value) ? ((int)value).ToString(CultureInfo.InvariantCulture) : value.ToString("0.0", CultureInfo.InvariantCulture);

    /// What Submit opens: "step 2 and Run", "step 2", or null when the step is the round's last.
    internal static string? Opening(StepType step) => step.Next is null ? null : $"step {step.Number + 1}" + (step.OpensRun ? " and Run" : "");

    /// The banner over the questions while they are due: "Step 1 of 3: answer these to go on." and what Submit opens.
    public static (string Lead, string Body) Banner(StepType step, int questions)
    {
        var lead = $"Step {step.Number} of {step.Count}: answer {(questions == 1 ? "this" : "these")} to go on.";
        var submitting = questions switch
        {
            1 => "Submitting your answer",
            2 => "Submitting both",
            _ => $"Submitting all {NumberWords.Cardinal(questions) ?? questions.ToString(CultureInfo.InvariantCulture)}",
        };
        var opens = Opening(step) is { } what ? $"opens {what}" : "ends this step";
        return (lead, $"Say what the code does now, in your own words. {submitting} {opens}.");
    }

    /// The filled button under the questions: "Submit answers and open step 2".
    public static string SubmitTitle(StepType? step, int questions)
    {
        var submit = questions == 1 ? "Submit answer" : "Submit answers";
        if (step is null || step.Next is null) return submit;
        return $"{submit} and open step {step.Number + 1}";
    }

    /// "1 of 3 answered".
    public static string ProgressLine(int answered, int total) => $"{answered} of {total} answered";

    /// The line under Submit: how many are left while the answers are due, then that they are in.
    public static string Footnote(int left, bool due)
    {
        if (!due) return "Your answers are in. You can still change one and save it.";
        const string change = "You can still change an answer after this.";
        if (left <= 0) return change;
        return $"{(NumberWords.Cardinal(left) ?? left.ToString(CultureInfo.InvariantCulture)).CapitalizingFirstLetter()} more to go. {change}";
    }

    /// The card at the end of the brief while the answers are due: "Next: 3 questions about zone.py and registry.py", and what
    /// answering them opens.
    public static (string Title, string Line) NextCard(StepType step, int questions, List<string> files)
    {
        var count = $"{questions} question{(questions == 1 ? "" : "s")}";
        var title = files.Count == 0 ? $"Next: {count}" : $"Next: {count} about {Listed(files)}";
        var opens = Opening(step) is { } what ? $"open {what}" : "finish this step";
        return (title, $"Answer {(questions == 1 ? "it" : "them")} to {opens}. The brief stays one click away.");
    }

    /// "a", "a and b", "a, b and c".
    internal static string Listed(List<string> names) =>
        names.Count > 1 ? string.Join(", ", names.SkipLast(1)) + " and " + names[^1] : names.FirstOrDefault() ?? "";

    /// The project's files a text names, by the name their tab shows, in the order the text first names them.
    public static List<string> FilesNamed(string text, IEnumerable<string> files)
    {
        var names = files.Select(path => new CodebaseLines(path, 1, 1).Name).ToHashSet();
        var found = new List<(int At, string Name)>();
        foreach (var name in names)
        {
            var match = Regex.Match(text, @"(?<![\w./-])" + Regex.Escape(name) + @"(?!\w)");
            if (match.Success) found.Add((match.Index, name));
        }
        return found.OrderBy(f => f.At).ThenBy(f => f.Name, StringComparer.Ordinal).Select(f => f.Name).ToList();
    }

    // MARK: - Citations

    /// A file's name or path, a space, and a line or a range with an en dash (a hyphen typed by hand counts too).
    private static readonly Regex citation = new(@"(?<![\w./-])([\w./-]+\.\w+)[ \t]+(\d+)(?:[–-](\d+))?(?!\d)", RegexOptions.CultureInvariant);

    /// The citations in an answer, in order and once each: `zone.py 40–43`, `zone.py 21`, or the file's path in place of its name.
    /// Only the project's files count; a name two files share is the first of them by path.
    public static List<CodebaseLines> Citations(string text, IEnumerable<string> files)
    {
        var all = files.ToList();
        var byName = new Dictionary<string, string>();
        foreach (var path in all.Order(StringComparer.Ordinal)) byName.TryAdd(new CodebaseLines(path, 1, 1).Name, path);
        var paths = all.ToHashSet();
        var found = new List<CodebaseLines>();
        foreach (Match match in citation.Matches(text))
        {
            var file = match.Groups[1].Value;
            var path = paths.Contains(file) ? file : byName.GetValueOrDefault(file);
            if (path is null || !int.TryParse(match.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var first) || first <= 0) continue;
            var last = first;
            if (match.Groups[3].Success && (!int.TryParse(match.Groups[3].Value, NumberStyles.None, CultureInfo.InvariantCulture, out last) || last <= 0)) continue;
            var lines = new CodebaseLines(path, first, last);
            if (!found.Contains(lines)) found.Add(lines);
        }
        return found;
    }

    /// The answer with a citation added at its end, after a space (none after a space or line break already there).
    public static string Cite(CodebaseLines lines, string answer)
    {
        if (answer.Length == 0) return lines.Reference;
        return answer + (char.IsWhiteSpace(answer[^1]) ? "" : " ") + lines.Reference;
    }

    // MARK: - Selected lines

    /// The row under the code while lines are selected: "Lines 40–43 of zone.py selected".
    public static string SelectionLine(CodebaseLines lines) =>
        (lines.First == lines.Last ? $"Line {lines.First}" : $"Lines {lines.First}–{lines.Last}") + $" of {lines.Name} selected";

    /// A prompt with lines attached, as the assistant gets it: "About zones/zone.py lines 40–43: …". It reads them with its own lookup,
    /// as it reads anything, so the path is what it needs.
    public static string Prompt(string text, CodebaseLines? about) => about is null ? text : $"About {about.Path} {about.Span}: {text}";
}
