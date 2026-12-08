namespace OpenGrind.Core;

/// Help in a Codebase room: Learn's teacher joins an On your own practice at the work as it stands, in the
/// room's own right panel, as the Interview's interviewer does. The room runs the tests and opens the phases; the engine hears of it
/// line by line, as in an Interview.
///
/// Held back as in an Interview: each bug's words and the dossier's own, and every phase not open. A bug's words unlock once a run
/// passes its tests, once the person says them, or once the teacher's hint ladder for that bug reaches its last step. The ladder
/// climbs one step at a time, each only after the person has tried since the step before and the teacher has given that step
/// (`takeLadder`). Nothing unlocks a locked
/// phase, and nothing gives the fix: the solution is on the question's page, never in the room.
public sealed partial class InterviewEngine
{
    /// The ladder's steps: 1 the evidence (the failing example, what came back), 2 the part of the project to follow it through,
    /// 3 what goes wrong there, in words. The fix itself is theirs at every step.
    internal const int CodebaseLadderTop = 3;

    /// This session is help in a Codebase room.
    internal bool CodebaseHelps => Config.IsHelp && Config.Dossier.IsCodebaseRound;

    /// The room's work before the join: the work log as it was, the phases open, and the bugs its runs found. The log's times are
    /// the room's, from its own start; the engine's clock starts at the join, `openSeconds` later.
    internal void JoinCodebase(HelpSeed.CodebaseWork work, List<TestRunRecord> runs, double openSeconds)
    {
        if (Config.Dossier.CodebaseRound is not { } round) return;
        CodebaseOffset = openSeconds;
        CodebaseWorkLines = [.. work.Log];
        // The thinker reads the work before the join in its prompt (`codebase-help-attempt.md`), not again as new lines.
        CodebaseWorkToldThinker = work.Log.Count;
        var open = work.Open.ToHashSet();
        var ordered = round.Phases.Select(p => p.Id).Where(open.Contains).ToList();
        if (ordered.Count > 0) CodebaseOpen = ordered;
        foreach (var run in runs)
        {
            foreach (var bug in round.FoundBugs(run.Result, already: CodebaseFound.ToHashSet())) CodebaseFound.Add(bug.Id);
        }
        NoteCodebaseTraps(null);
        UpdateVocabulary();
    }

    /// Where a bug stands on its ladder.
    internal sealed record LadderStanding
    {
        public int Step { get; set; }
        /// How many transcript entries there were when the step was taken.
        public int Lines { get; set; }
        /// The words of the notes that asked for the step (the summary and the ready lines): the teacher's line that gave it uses them.
        public HashSet<string> Asked { get; set; }
        /// They ran or changed the code since the step.
        public bool Tried { get; set; } = false;

        public LadderStanding(int step, int lines, HashSet<string> asked, bool tried = false)
        {
            Step = step; Lines = lines; Asked = asked; Tried = tried;
        }
    }

    /// Their word count that makes a turn more than "ok", "yes" or "go on".
    internal const int LadderSubstantialWords = 6;
    /// The words a teacher's line must share with the notes to count as giving the step they asked for.
    internal const int LadderSharedWords = 2;

    /// The second mentor's ladder from its newest notebook. One bug climbs at a time: another starts only once the one climbing has
    /// reached the top or been found. A step moves up by one at most, and only once the learner has tried since the step before
    /// (a run, an edit, or a turn of real substance) and the teacher's finished line since then is the one that gave that step, by
    /// the notes that asked for it. A step past the next is taken as the next; a bug not planted, found already or in a locked
    /// phase is ignored. `asked` is the notes' text; the newest notebook's by default.
    internal void TakeLadder(List<Notebook.LadderStep> steps, string? asked = null)
    {
        if (!CodebaseHelps || Config.Dossier.CodebaseRound is not { } round) return;
        foreach (var wanted in steps)
        {
            if (round.Bugs.FirstOrDefault(b => b.Id == wanted.Bug) is not { } bug || !CodebaseOpen.Contains(bug.Phase)
                || CodebaseFound.Contains(bug.Id)) continue;
            var now = CodebaseLadder.GetValueOrDefault(bug.Id);
            var step = now?.Step ?? 0;
            if (!(wanted.Step > step && step < CodebaseLadderTop)) continue;
            if (CodebaseClimbing is { } climbing && climbing != bug.Id)
            {
                LogGuard($"held {bug.Id} off its ladder: {climbing} is still climbing");
                continue;
            }
            if (now is not null && !TriedSince(now))
            {
                LogGuard($"held {bug.Id} at step {step} of its ladder: they have not tried since that step (no run, edit or real turn)");
                continue;
            }
            if (now is not null && !GaveStep(now))
            {
                LogGuard($"held {bug.Id} at step {step} of its ladder: no line of the teacher's since that step gave it");
                continue;
            }
            if (wanted.Step > step + 1) LogGuard($"took {bug.Id} to step {step + 1} of its ladder, not {wanted.Step}: one step at a time");
            CodebaseLadder[bug.Id] = new LadderStanding(step: step + 1, lines: Transcript.Count, asked: LadderWords(asked ?? NotesText));
            if (step + 1 == CodebaseLadderTop) UpdateVocabulary();
        }
    }

    /// The bug on its way up the ladder: started, not at the top, not found.
    internal string? CodebaseClimbing =>
        CodebaseLadder.Where(p => p.Value.Step < CodebaseLadderTop && !CodebaseFound.Contains(p.Key)).Select(p => p.Key).FirstOrDefault();

    /// They ran or changed the code, or said something of substance, since the step was taken.
    private bool TriedSince(LadderStanding standing) =>
        standing.Tried || Transcript.Skip(standing.Lines).Any(e =>
            e.Speaker == Speaker.Candidate && WhitespaceWordCount(e.Text) >= LadderSubstantialWords);

    /// A line the teacher finished, begun after the step was taken, that shares words with the notes that asked for it: "Go on."
    /// and the like don't give a step.
    private bool GaveStep(LadderStanding standing) =>
        Transcript.Skip(standing.Lines).Any(e =>
            e.Speaker == Speaker.Interviewer && e.End is not null
            && LadderWords(e.Text).Intersect(standing.Asked).Count() >= LadderSharedWords);

    /// The notes' summary and ready lines, as the next step's asking.
    private string NotesText
    {
        get
        {
            if (Notebook is not { } notebook) return "";
            return string.Join(" ", new[] { notebook.Summary }.Concat(notebook.Playbook.Select(p => p.Say)));
        }
    }

    /// The words of four letters or more that carry something, cut to five letters so "expect" meets "expected".
    internal static HashSet<string> LadderWords(string text)
    {
        HashSet<string> plain = ["what", "that", "this", "with", "they", "them", "then", "have", "from", "your", "does", "there", "about",
                                 "would", "could", "when", "into", "which", "where", "were", "been", "just", "like", "some", "here"];
        var words = new List<string>();
        var current = new List<string>();
        void Flush()
        {
            if (current.Count > 0) words.Add(string.Concat(current));
            current.Clear();
        }
        foreach (var c in Characters.Of(text.ToLowerInvariant()))
        {
            if (Characters.IsLetter(c) || Characters.IsNumber(c)) current.Add(c); else Flush();
        }
        Flush();
        return words.Where(w => Characters.Count(w) >= 4 && !plain.Contains(w)).Select(w => Characters.Prefix(w, 5)).ToHashSet();
    }

    /// Told by the room: they ran or changed the code, which counts as a try for every bug on its way up.
    internal void CodebaseTried()
    {
        foreach (var standing in CodebaseLadder.Values) standing.Tried = true;
    }

    /// The bugs whose words the teacher's ladder has reached.
    internal List<string> CodebaseLadderTopped =>
        CodebaseLadder.Where(p => p.Value.Step >= CodebaseLadderTop).Select(p => p.Key).Order(StringComparer.Ordinal).ToList();

    /// The second mentor's lines about the bugs in help: each bug of the open phases not yet found, with its step.
    internal List<string> CodebaseHelpBugLines()
    {
        if (Config.Dossier.CodebaseRound is not { } round) return [];
        var left = round.Bugs.Where(b => !CodebaseFound.Contains(b.Id) && CodebaseOpen.Contains(b.Phase)).ToList();
        if (left.Count == 0) return ["Bugs not found yet: none in the open phases."];
        var steps = left.Select(bug =>
        {
            var step = CodebaseLadder.GetValueOrDefault(bug.Id)?.Step ?? 0;
            return $"{bug.Id} (" + (step == 0 ? "ladder not started" : $"ladder at step {step} of {CodebaseLadderTop}") + ")";
        });
        return ["Bugs not found yet: " + string.Join(", ", steps)
            + $". A bug's words stay held back until they find it, say them, or its ladder reaches step {CodebaseLadderTop}."];
    }
}
