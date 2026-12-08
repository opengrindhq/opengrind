namespace OpenGrind.Core;

/// The live facts the talker gets on each turn, rendered into the turn-scoped system
/// message. Everything here changes from turn to turn, which is why it is not in
/// the cached system prompt.
public sealed record TalkerTurnState
{
    public double Elapsed { get; set; }
    public double TotalDuration { get; set; }
    public Phase Phase { get; set; }
    public double PhaseElapsed { get; set; }
    public double PhaseBudget { get; set; }
    public CodeLanguage Language { get; set; }
    public string Code { get; set; }
    public double? CodeEditedAgo { get; set; }
    public RunResult? LastRun { get; set; }
    public double? LastRunAgo { get; set; }
    public int HintLevelGiven { get; set; }
    public int HintLevels { get; set; }
    public Notebook? Notebook { get; set; }
    public double? NotebookAge { get; set; }
    /// Answers given on the fly that the dossier doesn't cover, to keep later answers consistent.
    public List<Notebook.NewClarification> Clarifications { get; set; }
    /// What the engine wants from this turn ("Deliver the 10-minute warning.").
    public List<string> Directives { get; set; }
    /// Whether `[NEED_THINKER]` may be used on this turn.
    public bool StallAvailable { get; set; }
    /// Lines of the candidate's own code, beyond the starter's scaffolding; null counts every non-blank line.
    public int? LinesWritten { get; set; }
    /// Interview time of the last test run.
    public double? LastRunAt { get; set; }
    /// The notes were written from the latest code and test run. When they weren't, their
    /// ready lines are left out and the notes are marked as older than the work.
    public bool NotebookCurrent { get; set; } = true;
    /// Whether the notes' "A hint is due" line is shown. The engine sets it only when it directs
    /// that hint on this turn: when it holds a hint back, the output filter blocks it, so the notes mustn't invite it.
    public bool ShowsDueHint { get; set; } = true;
    /// A phase move the engine would refuse right now, and why (`PhaseGuards.note`).
    public string? MoveNote { get; set; }
    /// The language the interview started in, set once the candidate has switched the editor:
    /// the system prompt still names it, and this turn's state says which language is current.
    public CodeLanguage? StartedIn { get; set; }
    /// The candidate is drawing on the whiteboard and its picture hasn't settled: seconds since
    /// the last stroke. Null when they aren't.
    public double? DrawingAgo { get; set; }
    /// Learn: no clock and no budgets, so the state says how long it has run and nothing more.
    public bool Untimed { get; set; } = false;
    /// The page's report of what is on the board (`InterviewEngine.cueBoardLine`), to mark rather than redraw.
    public string? BoardDrawings { get; set; }
    /// Drawings of theirs that didn't reach the board, with why, for a teacher to fix.
    public List<string> DrawingProblems { get; set; } = [];
    /// Marks of theirs the board took off to make room for a newer one, with which and why: told as a refusal is.
    /// What the board did with the voice's tags beyond what they asked.
    public List<string> BoardNews { get; set; } = [];
    /// System design has no code and no tests: what they have is the board.
    public SessionFormat Format { get; set; } = SessionFormat.Coding;
    /// The kind of system design round, for its phase names.
    public DesignRound Round { get; set; } = DesignRound.Hld;
    /// System design: seconds since they last drew; null when they haven't.
    public double? DrewAgo { get; set; }
    /// A Build round: which stage is open and what a run covers.
    public string? BuildStageLine { get; set; }
    /// A Codebase Interview: the open phases, their probes and traps, what they fixed and the work log in brief.
    public List<string> CodebaseLines { get; set; } = [];
    /// Drops a line of the background notes that would give a held-back word away (a Codebase Interview's bugs).
    public Func<string, bool>? DropsNoteLine { get; set; }
    /// The line about the learner's own run of the last test run (`formats/sheet.json` yours): what their code
    /// returned or stopped at against what the test expects, or why no run came. Null when nothing is recorded.
    public string? Yours { get; set; }
    /// Help: whether the learner has opened the solution, which frees the teacher to walk through it.
    public string? SolutionLine { get; set; }
    /// A walkthrough: where the lesson is, its step's material, and the step that comes next (`InterviewEngine.LessonLine`).
    public string? LessonLine { get; set; }
    /// A Socratic lesson or help: what they asked of the teacher for the rest of the session ("just teach me", "do the math"),
    /// one line each (`InterviewEngine.LostStanding`).
    public List<string> Standing { get; set; } = [];

    public TalkerTurnState(
        double elapsed, double totalDuration, Phase phase, double phaseElapsed,
        double phaseBudget, CodeLanguage language, string code = "", double? codeEditedAgo = null,
        RunResult? lastRun = null, double? lastRunAgo = null, int hintLevelGiven = 0, int hintLevels = 0,
        Notebook? notebook = null, double? notebookAge = null, List<Notebook.NewClarification>? clarifications = null,
        List<string>? directives = null, bool stallAvailable = true)
    {
        Elapsed = elapsed; TotalDuration = totalDuration; Phase = phase; PhaseElapsed = phaseElapsed;
        PhaseBudget = phaseBudget; Language = language; Code = code; CodeEditedAgo = codeEditedAgo;
        LastRun = lastRun; LastRunAgo = lastRunAgo; HintLevelGiven = hintLevelGiven;
        HintLevels = hintLevels; Notebook = notebook; NotebookAge = notebookAge;
        Clarifications = clarifications ?? []; Directives = directives ?? []; StallAvailable = stallAvailable;
    }

    /// `RunResult.passedEveryTest`, whose Swift lives in Engine/PhaseGuards.swift (not ported yet): every test ran and passed.
    private static bool PassedEveryTest(RunResult run) =>
        run.Status == RunResult.StatusType.Passed && run.Cases.Count > 0 && run.PassedCount == run.Cases.Count;

    public string Render(int maxCodeLines = 120, int maxCodeChars = 6000)
    {
        Func<double, string> clock = DossierRenderer.Clock;
        var lines = new List<string> { "Live state for this turn only (the candidate can't see it)." };
        var remaining = TotalDuration - Elapsed;
        if (Untimed)
        {
            lines.Add($"Clock: {clock(Elapsed)} into the session. There is no time limit.");
        }
        else
        {
            lines.Add($"Clock: {clock(Elapsed)} elapsed, {clock(Math.Max(0, remaining))} left of {clock(TotalDuration)}.");
        }
        var phaseLine = (Untimed ? "Stage: " : "Phase: ") + Phase.Name(Format, Round).ToLowerInvariant();
        if (Untimed)
        {
            phaseLine += $", {clock(PhaseElapsed)} in.";
        }
        else if (PhaseBudget > 0)
        {
            phaseLine += PhaseElapsed > PhaseBudget
                ? $", over its {clock(PhaseBudget)} budget by {clock(PhaseElapsed - PhaseBudget)}."
                : $", {clock(PhaseElapsed)} into a {clock(PhaseBudget)} budget.";
        }
        else
        {
            phaseLine += ".";
        }
        lines.Add(phaseLine);
        if (LessonLine is { } lessonLine) lines.Add(lessonLine);
        lines.AddRange(Standing);
        lines.Add(WorkSoFar);
        if (BuildStageLine is { } buildStageLine) lines.Add(buildStageLine);
        lines.AddRange(CodebaseLines);
        if (MoveNote is { } moveNote) lines.Add(moveNote);

        if (StartedIn is { } startedIn && startedIn != Language)
        {
            lines.Add($"Language: {Language.DisplayName} now. They switched the editor from {startedIn.DisplayName}, "
                + "the language named at the top; each language keeps its own draft.");
        }
        if (Format == SessionFormat.SystemDesign || Format == SessionFormat.Card)
        {
            // Nothing about code: "Work so far" has already said what the board holds, or that a card is talk only.
        }
        else if (Format == SessionFormat.Story)
        {
            if (Code.Trimmed.Length > 0) lines.Add("Their story as it stands, field by field:\n" + Code.Trimmed);
        }
        else if (Code.Trimmed.Length == 0)
        {
            lines.Add("Code: the editor is empty.");
        }
        else
        {
            var count = Code.Split('\n').Length;
            var edited = CodeEditedAgo is { } ago ? $", last edited {clock(ago)} ago" : "";
            if (Format.IsProject)
            {
                // A project: each file under its === path === line, numbered as its own editor tab numbers it.
                lines.Add($"Their project ({Language.DisplayName}{edited}), each file under its === path === line:");
                lines.Add(NumberedExcerpt(Code, maxCodeLines * 2, maxCodeChars * 2));
            }
            else
            {
                lines.Add($"Code ({Language.DisplayName}, {count} lines{edited}):");
                lines.Add(NumberedExcerpt(Code, maxCodeLines, maxCodeChars));
            }
        }
        if (DrawingAgo is { } drawingAgo)
        {
            lines.Add($"Whiteboard: they're drawing right now (last stroke {clock(drawingAgo)} ago). Say nothing about "
                + "the drawing until its picture arrives.");
        }
        if (BoardDrawings is { } boardDrawings) lines.Add(boardDrawings);
        if (DrawingProblems.Count > 0 && LessonLine is not null)
        {
            // A walkthrough: the teacher talks most of the time, and a spoken repair cost a whole stretch that said the last
            // one again (round one of the walkthrough simulations: up to six a lesson).
            lines.Add("These drawings of yours did NOT reach the board:");
            lines.AddRange(DrawingProblems.Select(p => $"- {p}"));
            lines.Add("If one still helps, draw it again, fixed, inside your next stretch as it goes on with the lesson. Never "
                + "say a drawing failed, didn't land or didn't show unless they ask where it is, never explain the tag, and never repeat "
                + "what they already heard.");
        }
        else if (DrawingProblems.Count > 0)
        {
            lines.Add("These drawings of yours did NOT reach the board, so they can't see them:");
            lines.AddRange(DrawingProblems.Select(p => $"- {p}"));
            // Not "don't mention the mistake" (20 Nov, the built app): a teacher told that, who had said "I'm sketching it now",
            // was asked where the sketch was and moved on without saying it never came.
            lines.Add("If you still need one, draw it again, fixed, in this reply. If you said it was up or on its way, or they ask "
                + "about it, first say in a few words that it didn't come. Never talk as if it were there, and never explain the tag.");
        }
        if (BoardNews.Count > 0)
        {
            lines.Add("What the board did with your drawings beyond what you asked:");
            lines.AddRange(BoardNews.Select(n => $"- {n}"));
            lines.Add("Talk about the board as it is now, and draw again only what you still need.");
        }
        // The failing cases; a clean run is already said in full by "Work so far".
        if (LastRun is { } failing && !PassedEveryTest(failing))
        {
            var ago = LastRunAgo is { } a ? $" ({clock(a)} ago)" : "";
            lines.Add($"Last test run{ago}: {failing.Summary}");
        }
        if (LastRun is { } run) lines.AddRange(run.DebugPrintLines(maxCases: 2, maxCharactersPerCase: 300));
        if (Yours is { } yours) lines.Add(yours);
        if (HintLevels > 0)
        {
            lines.Add(HintLevelGiven > 0 ? $"Hints given: up to level {HintLevelGiven} of {HintLevels}." : "Hints given: none yet.");
        }
        if (SolutionLine is { } solutionLine) lines.Add(solutionLine);
        if (Notebook is { } notebook)
        {
            var age = NotebookAge is { } n ? $", {clock(n)} old" : "";
            lines.Add(NotebookCurrent
                ? $"Background notes (your own analysis{age}; may be a turn behind):"
                : $"Background notes (your own analysis{age}, from before their latest edit or test run: where they "
                    + "disagree with \"Work so far\", trust \"Work so far\"):");
            lines.AddRange(NotebookLines(notebook, Phase, NotebookCurrent, ShowsDueHint)
                .Where(line => DropsNoteLine is not { } drops || !drops(line))
                .Select(line => "  " + line));
        }
        if (Clarifications.Count > 0)
        {
            lines.Add("Answers you already gave beyond the problem notes (stay consistent):");
            lines.AddRange(Clarifications.Select(c => $"  - {c.Question} -> {c.Answer}"));
        }
        lines.Add(StallAvailable ? "[NEED_THINKER] is available if you truly need a moment."
                                 : "[NEED_THINKER] is not available on this turn.");
        if (Directives.Count > 0)
        {
            lines.Add("Directives (do these now):");
            lines.AddRange(Directives.Select(d => $"- {d}"));
        }
        return string.Join("\n", lines);
    }

    /// What history keeps of this state once the turn is said: the clock, the phase, "Work so far", the open Codebase phases'
    /// titles and the directives. The rest is only ever true for its own turn, and a Codebase round's state
    /// kept whole added about 2,400 tokens to every later prompt.
    public string RenderForHistory()
    {
        var full = Render().Split('\n');
        var lines = new List<string> { "Live state of that turn, kept short (the newest live state is whole)." };
        lines.AddRange(full.Skip(1).Take(3));
        // A Codebase round's open phases, by title: never a brief, a probe, a trap or a bug.
        if (CodebaseLines.Count > 0 && CodebaseLines[0].StartsWith("Open on their screen: ", StringComparison.Ordinal)) lines.Add(CodebaseLines[0]);
        // The directives come last in the state.
        var i = Array.LastIndexOf(full, "Directives (do these now):");
        if (Directives.Count > 0 && i >= 0)
        {
            lines.Add("Directives of that turn:");
            lines.AddRange(full.Skip(i + 1));
        }
        return string.Join("\n", lines);
    }

    /// One plain sentence about the editor and the last run, placed right under the clock so it
    /// can't be missed: a small talker once said "go ahead and write the code" with passing code
    /// on screen, the run result buried under the code listing.
    internal string WorkSoFar
    {
        get
        {
            Func<double, string> clock = DossierRenderer.Clock;
            if (Format == SessionFormat.Card) return "Work so far: a card is answered aloud; there is nothing to write.";
            if (Format == SessionFormat.Story)
            {
                if (Code.Trimmed.Length == 0) return "Work so far: their story's fields are empty.";
                return "Work so far: their story as written is below" + (CodeEditedAgo is { } e ? $" (last edit {clock(e)} ago)." : ".");
            }
            if (Format == SessionFormat.SystemDesign)
            {
                if (DrewAgo is not { } drewAgo) return "Work so far: nothing is on the whiteboard yet.";
                return $"Work so far: they have drawn on the whiteboard (last stroke {clock(drewAgo)} ago); the newest picture shows it.";
            }
            var s = "Work so far: ";
            var written = LinesWritten ?? Code.Split('\n', StringSplitOptions.RemoveEmptyEntries).Count(l => l.Trimmed.Length > 0);
            if (Code.Trimmed.Length == 0)
            {
                s += "the editor is empty";
            }
            else if (written == 0)
            {
                s += "nothing written yet beyond the starter code";
            }
            else
            {
                s += $"they have written {written} line{(written == 1 ? "" : "s")} of code";
                if (CodeEditedAgo is { } ago) s += $" (last edit {clock(ago)} ago)";
            }
            if (LastRun is not { } run) return s + "; no test run yet.";
            s += "; the last run";
            if (LastRunAt is { } at) s += $", at {clock(at)},";
            s += " " + Outcome(run);
            if (CodeEditedAgo is { } edited && LastRunAgo is { } ran && edited < ran)
            {
                s += ", and they have edited the code since.";
            }
            else
            {
                s += ".";
            }
            return s;
        }
    }

    internal static string Outcome(RunResult run)
    {
        var counts = $"{run.PassedCount} of {run.Cases.Count}";
        return run.Status switch
        {
            RunResult.StatusType.Passed or RunResult.StatusType.Failed => $"passed {counts} tests" + (PassedEveryTest(run) ? " (all of them)" : ""),
            RunResult.StatusType.CompileError => new RunWording(run).Verb,
            RunResult.StatusType.RuntimeError => $"hit a runtime error ({counts} tests passed)",
            RunResult.StatusType.Timeout => $"timed out ({counts} tests passed before that)",
            RunResult.StatusType.MemoryLimit => "ran out of memory",
            RunResult.StatusType.Unavailable or RunResult.StatusType.InternalError => "couldn't run (a problem with the runner, not their code)",
            _ => throw new ArgumentOutOfRangeException(nameof(run)),
        };
    }

    internal static List<string> NotebookLines(Notebook n, Phase phase, bool readyLines = true, bool dueHint = true)
    {
        var output = new List<string>();
        if (n.Summary.Trimmed.Length > 0) output.Add($"Summary: {n.Summary.Trimmed}");
        if (n.Understanding.Level != Notebook.UnderstandingType.LevelType.Unknown)
        {
            output.Add($"Understanding: {RawEnum.Of(n.Understanding.Level)}. {n.Understanding.Evidence.Trimmed}".Trimmed);
        }
        if (n.Approach.Correctness != Notebook.ApproachAssessment.CorrectnessType.None || n.Approach.Description.Length > 0)
        {
            var s = $"Approach: {n.Approach.Description.Trimmed} [{n.Approach.Current}] - {RawEnum.Of(n.Approach.Correctness)}";
            if (n.Approach.TimeComplexity is { } t) s += $"; time {t}";
            if (n.Approach.SpaceComplexity is { } sp) s += $", space {sp}";
            if (n.Approach.Concerns.Count > 0) s += ". Concerns: " + string.Join("; ", n.Approach.Concerns);
            output.Add(s);
        }
        if (n.CodeReview.Bugs.Count > 0)
        {
            var caveat = phase == Phase.Coding ? " (don't raise these while they're coding)" : "";
            output.Add($"Code issues{caveat}:");
            output.AddRange(n.CodeReview.Bugs.Select(b =>
            {
                var line = b.Line is { } l ? $"line {l}, " : "";
                var exposed = b.ExposedBy is { } x ? $" Exposed by: {x}" : "";
                return $"  - {line}{RawEnum.Of(b.Severity)}: {b.Description}{exposed}";
            }));
        }
        if (n.CodeReview.MissingEdgeCases.Count > 0)
        {
            output.Add("Edge cases not handled yet: " + string.Join("; ", n.CodeReview.MissingEdgeCases));
        }
        if (dueHint && n.Hint.Due && n.Hint.NextLevel is { } level)
        {
            output.Add($"A hint is due (level {level})" + (n.Hint.Wording is { } w ? $": {w}" : "."));
        }
        if (n.PhaseAdvice.MoveTo is { } move)
        {
            output.Add($"Suggested next: {move.DisplayName.ToLowerInvariant()}. {n.PhaseAdvice.Reason.Trimmed}".Trimmed);
        }
        if (readyLines && n.Playbook.Count > 0)
        {
            output.Add("Ready lines (use or adapt one when it fits; don't force them):");
            output.AddRange(n.Playbook.Select(p => $"  - If {p.Condition.Trimmed}: \"{p.Say.Trimmed}\""));
        }
        return output;
    }

    /// Code with line numbers. Over the limits, keeps the top third and bottom two thirds
    /// (where the candidate is usually working) and marks what was skipped.
    public static string NumberedExcerpt(string code, int maxLines, int maxChars) =>
        string.Join("\n", NumberedLines(code, maxLines, maxChars).Select(l => l.Rendered));

    /// The excerpt line by line, each with what it shows: what the report's citations are
    /// resolved against, so a cited line is always one the report model was shown.
    public static List<ListingLine> NumberedLines(string code, int maxLines, int maxChars)
    {
        if (BuildProjectText.IsProject(code)) return BuildProjectText.NumberedLines(code, maxLines, maxChars);
        var all = code.Split('\n');
        var width = all.Length.ToString().Length;
        ListingLine Numbered(int i)
        {
            var n = (i + 1).ToString();
            return new ListingLine(i + 1, null, all[i], new string(' ', width - n.Length) + n + "| " + all[i]);
        }
        var keep = Enumerable.Range(0, all.Length).ToList();
        if (all.Length > maxLines)
        {
            var head = maxLines / 3;
            keep = Enumerable.Range(0, head).Concat(Enumerable.Range(all.Length - (maxLines - head), maxLines - head)).ToList();
        }
        while (keep.Count > 4 && keep.Sum(i => Characters.Count(all[i]) + width + 3) > maxChars)
        {
            keep.RemoveAt(keep.Count / 3);
        }
        var output = new List<ListingLine>();
        int? previous = null;
        foreach (var i in keep)
        {
            if (previous is { } p && i > p + 1) output.Add(new ListingLine($"   ... ({i - p - 1} lines omitted) ..."));
            output.Add(Numbered(i));
            previous = i;
        }
        return output;
    }
}

/// One line of a numbered code listing as it is printed: a line of code with its number (and its
/// file, in a project), or a header or marker with neither.
public sealed record ListingLine
{
    public int? Number { get; set; }
    public string? Path { get; set; }
    /// The code itself, without the number in front; empty for a header or marker.
    public string Text { get; set; }
    public string Rendered { get; set; }

    internal ListingLine(int number, string? path, string text, string rendered)
    {
        Number = number; Path = path; Text = text; Rendered = rendered;
    }

    internal ListingLine(string marker)
    {
        Number = null; Path = null; Text = ""; Rendered = marker;
    }
}
