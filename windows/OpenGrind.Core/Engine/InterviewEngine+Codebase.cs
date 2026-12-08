namespace OpenGrind.Core;

/// A Codebase Interview: the fourth session format on the shared engine. The room's `CodebaseSession` runs
/// the tests and opens the phases; the engine hears of it here, line by line of the work log, and tells the voices.
///
/// The voice never sees the reference, the chapter, or a bug's words before the person finds that bug. Its prompt has none of
/// them (`DossierRenderer`), and the output filter holds every bug's words, and the dossier's own, back until a run passes that
/// bug's tests (`CodebaseTextRead`). The second interviewer sees the key; its notes reach the voice only through the same filter
/// (`TalkerTurnState.DropsNoteLine`).
public sealed partial class InterviewEngine
{
    // MARK: - The room's calls

    /// A line of the work log, as the session recorded it; an edit line that grew comes again with the same id. `prompt` is the
    /// prompt's text for a prompt line. A run line is told through `CodebaseRan`, with its result.
    public Task CodebaseWork(CodebaseWorkLogLine line, string? prompt = null) => Actor.Run(() =>
    {
        if (!Started || Ended || Config.Dossier.CodebaseRound is not { } round) return;
        var i = CodebaseWorkLines.FindLastIndex(l => l.Id == line.Id);
        if (i >= 0)
            CodebaseWorkLines[i] = line;
        else
            CodebaseWorkLines.Add(line);
        if (prompt is not null) CodebasePrompts[line.Id] = prompt;
        if (line.Action is CodebaseAction.Say) return;
        // The assistant's lookups are its work, not theirs: the thinker reads them, the voice hears of its reply.
        if (line.Action is CodebaseAction.Lookup) return;
        // What they attached goes with their prompt, which the voice hears of: the thinker reads it.
        if (line.Action is CodebaseAction.Attach) return;
        // Work counts as typing: it holds off the silence nudges.
        LastTypedAt = Elapsed;
        switch (line.Action)
        {
            case CodebaseAction.Open open:
                // Once per file: re-opening a tab is not news.
                if (CodebaseWorkLines.Count(l => l.Action is CodebaseAction.Open o && o.File == open.File) == 1) AddEvent($"[opened {open.File}]");
                break;
            case CodebaseAction.Prompt asked:
            {
                var text = prompt is null ? "" : $" \"{Shortened(prompt, 40)}\"";
                AddEvent($"[asked the assistant{(asked.Model == CodebaseAssistantModel.Strong ? " (strong model)" : "")}, {asked.Words} words:{text}]");
                RequestThinker(ThinkerUpdate.Reason.CandidateTurn, Settings.ThinkerSchedule.TurnDebounce);
                break;
            }
            case CodebaseAction.Reply reply:
                AddEvent($"[the assistant replied: {reply.Lines} lines, {reply.CodeLines} of them code]");
                break;
            case CodebaseAction.Paste paste:
                if (paste.Reply is not null)
                {
                    AddEvent($"[pasted {paste.Lines} lines of the assistant's code into {paste.File}]");
                    if (paste.Lines >= CodebaseMeasures.BigPasteLines)
                    {
                        PendingDirectives.RemoveAll(d => d is Directive.WalkThroughPaste);
                        PendingDirectives.Add(new Directive.WalkThroughPaste(paste.Lines, paste.File));
                    }
                }
                else
                {
                    AddEvent($"[pasted {paste.Lines} lines into {paste.File}]");
                }
                CodebaseTried();
                RequestThinker(ThinkerUpdate.Reason.CodeChanged, Settings.ThinkerSchedule.TurnDebounce);
                break;
            case CodebaseAction.PhaseOpened opened:
            {
                if (CodebaseOpen.Contains(opened.Phase) || round.Phases.FirstOrDefault(p => p.Id == opened.Phase) is not { } phase) break;
                CodebaseOpen.Add(opened.Phase);
                AddEvent($"[the next phase, {phase.Title}, is now open on their screen]");
                PendingDirectives.Add(new Directive.StageOpened(phase.Title, phase.Brief, null));
                UpdateVocabulary();
                break;
            }
            case CodebaseAction.ModelSwitched switched:
                AddEvent($"[switched the assistant to the {RawEnum.Of(switched.To)} model]");
                break;
            case CodebaseAction.Edit:
                CodebaseTried();
                break;
            case CodebaseAction.Copy or CodebaseAction.Rename or CodebaseAction.Run or CodebaseAction.Say or CodebaseAction.Lookup or CodebaseAction.Attach:
                break;
        }
        NoteCodebaseTraps(null);
        CheckCodebasePhases();
        Publish();
    });

    /// Their Run, as the room's session made it: the result on `dossier`, the tests of the phases open then. Tells the voices as
    /// a Build round's run is told, finds the bugs it fixed, and notes when every phase has passed.
    public Task CodebaseRan(RunResult result, ProblemDossier runDossier, List<string> passedPhases) => Actor.Run(() =>
    {
        if (!Started || Ended || Config.Dossier.CodebaseRound is not { } round) return;
        var at = Elapsed;
        LatestRun = result;
        ShownRun = result;
        // The second interviewer's notes reach the voice, so it too sees a hidden test only as its phase: in the simulated
        // interview of 19 Nov the voice named the function a hidden failure was in, which the room never shows.
        TestRuns.Add(new TestRunRecord(at, Code, CodebaseAnonymous(result, runDossier)));
        LastTypedAt = at;
        CodebaseTried();
        WorkRevision += 1;
        DropStaleCutIn("a test run finished");
        Log(new SessionEvent.KindType.TestRun(result));
        var phases = CodebaseTally(result, runDossier, round.Phases);
        AddEvent($"[ran the tests: {ShortSummary(result)}{(phases is null ? "" : $" (by phase: {phases})")}]");
        foreach (var bug in round.FoundBugs(result, CodebaseFound.ToHashSet())) CodebaseFound.Add(bug.Id);
        NoteCodebaseTraps((result, runDossier));
        var testPhases = round.Phases.Where(p => p.Kind.HasTests).Select(p => p.Id).ToList();
        if (!CodebaseAllPassed && testPhases.Count > 0 && testPhases.All(passedPhases.Contains) && CodebaseOpen.Count == round.Phases.Count)
        {
            CodebaseAllPassed = true;
            // Help has no close to push towards: the practice goes on as theirs.
            if (!Teaching) PendingDirectives.Add(new Directive.CodebaseAllPassed());
        }
        // Help answers a run as a lesson does; a run that opened a phase has that phase's directive instead.
        if (Teaching) AwaitReaction(result, PendingDirectives.Any(d => d is Directive.StageOpened));
        CheckCodebasePhases();
        RequestThinker(ThinkerUpdate.Reason.TestRun, 0);
        Publish();
    });

    // MARK: - Phases

    /// The engine's steps follow the work: once they open a file, prompt, edit or run, the intro and orientation are over.
    internal void CheckCodebasePhases()
    {
        if (!Config.Dossier.IsCodebaseRound || !Started || Ended) return;
        var working = CodebaseWorkLines.Any(line => line.Action is not (CodebaseAction.Say or CodebaseAction.Open));
        if (Phase == Phase.Approach || (Phase == Phase.Clarify && working)) SetPhase(Phase.Coding, working ? "they are working" : "orientation over");
    }

    // MARK: - What the voices read

    /// What the person has read or said that may unlock a held-back word: the open phases' briefs, the found bugs' own words,
    /// and what they asked the assistant. Nothing else does; a bug they haven't found stays held back through wrap-up.
    internal string CodebaseTextRead
    {
        get
        {
            if (Config.Dossier.CodebaseRound is not { } round) return "";
            var briefs = round.Phases.Where(p => CodebaseOpen.Contains(p.Id)).Select(p => $"{p.Title}. {p.Brief}");
            // Help: a bug the teacher's ladder has reached is said, as a found one is.
            var found = round.Bugs.Where(b => CodebaseFound.Contains(b.Id) || CodebaseLadderTopped.Contains(b.Id))
                .SelectMany(b => new[] { b.What }.Concat(b.NeverReveal));
            var prompts = CodebasePrompts.Keys.Order().Select(key => CodebasePrompts[key]);
            return "\n" + string.Join("\n", briefs.Concat(found).Concat(prompts));
        }
    }

    /// The live state's part for a Codebase round: the open phases with the newest's probes and traps, what they found, the
    /// explain questions, and the work log in brief. Never a later phase, a bug not found or what a good answer says.
    internal List<string> CodebaseLines(bool forThinker)
    {
        if (Config.Dossier.CodebaseRound is not { } round) return [];
        Func<double, string> clock = DossierRenderer.Clock;
        var lines = new List<string>();
        var open = round.Phases.Where(p => CodebaseOpen.Contains(p.Id)).ToList();
        var more = open.Count < round.Phases.Count;
        lines.Add("Open on their screen: " + string.Join(", ", open.Select(p => $"{p.Title} ({p.Id})"))
            + (more ? ". Later phases are locked: never mention them." : ". This is every phase."));
        if (open.Count > 0)
        {
            var newest = open[^1];
            lines.Add($"The newest phase's brief, as they see it: {newest.Brief}");
            var questions = round.Explain.Where(q => q.Phase == newest.Id).ToList();
            if (questions.Count > 0)
            {
                lines.Add("Its questions, to ask aloud one at a time (they also type answers in the task panel):");
                lines.AddRange(questions.Select(q => $"- {q.Question}"));
            }
            // Help's teacher doesn't quiz: it gets the probes only through the second mentor's notes, when they help.
            // In help the second mentor too gets a probe only once it is ready: a probe tied to a bug names that bug's hidden inputs,
            // which the simulated stuck session of 19 Nov heard said before the run that passed them.
            bool ready(CodebaseDossier.Probe p) => CodebaseReady(p.After, p.When, newest.Id);
            var probes = (round.Dossier.Probes.GetValueOrDefault(newest.Id) ?? [])
                .Where(p => forThinker ? (!Teaching || ready(p)) : (!Teaching && ready(p))).ToList();
            if (probes.Count > 0)
            {
                lines.Add("Probes for this phase (one at a pause, each at most once; check your earlier lines):");
                lines.AddRange(probes.Select(p => $"- {p.Ask}" + (forThinker ? $" Good answer: {p.Listen}" : "")));
            }
            // A trap reaches the voice only once it has shown: a planted bug's neighbourhood is never pointed at before.
            var watch = round.Dossier.Watch.Where(w => w.Phase == newest.Id && (forThinker || CodebaseShownTraps.Contains(w.Id))).ToList();
            if (watch.Count > 0)
            {
                lines.Add("Traps to watch for in this phase:");
                lines.AddRange(watch.Select(w => $"- {w.Trap} If you see it, ask: {w.Probe}" + (forThinker ? $" [{w.Id}]" : "")));
            }
        }
        var found = round.Bugs.Where(b => CodebaseFound.Contains(b.Id)).ToList();
        if (found.Count > 0) lines.Add("Fixed so far, by their runs: " + string.Join(" ", found.Select(b => b.What)));
        if (forThinker && CodebaseHelps)
        {
            lines.AddRange(CodebaseHelpBugLines());
        }
        else if (forThinker)
        {
            var left = round.Bugs.Where(b => !CodebaseFound.Contains(b.Id) && CodebaseOpen.Contains(b.Phase)).Select(b => b.Id).ToList();
            lines.Add("Bugs not found yet: " + (left.Count == 0 ? "none in the open phases." : string.Join(", ", left) + ". Their words stay held back."));
        }
        if (CodebaseAllPassed)
        {
            lines.Add(Teaching ? "Every phase's examples pass. Finish, theirs to press, runs the hidden tests."
                : "Every phase has passed. Push on cost and edge cases with the probes you haven't asked, then close.");
        }
        lines.Add(CodebaseWorkSummary(clock));
        return lines;
    }

    /// The work log signals shown so far, each with the newest open phase when it showed. Code's reading, as the report's.
    internal List<(CodebaseSignal Signal, string Phase)> CodebaseSignals()
    {
        if (Config.Dossier.CodebaseRound is not { } round) return [];
        var found = new List<(CodebaseSignal Signal, string Phase)>();
        var phase = round.Phases.Count > 0 ? round.Phases[0].Id : "";
        var opened = false;
        var failing = 0;
        int? pending = null;
        foreach (var line in CodebaseWorkLines)
        {
            switch (line.Action)
            {
                case CodebaseAction.PhaseOpened p:
                    phase = p.Phase;
                    break;
                case CodebaseAction.Open:
                    opened = true;
                    break;
                case CodebaseAction.Prompt:
                    if (!opened && !found.Any(s => s.Signal == CodebaseSignal.NoReading)) found.Add((CodebaseSignal.NoReading, phase));
                    if (pending is not null) { found.Add((CodebaseSignal.PasteNotRun, phase)); pending = null; }
                    break;
                case CodebaseAction.Paste paste when paste.Reply is not null:
                    if (pending is not null) found.Add((CodebaseSignal.PasteNotRun, phase));
                    if (paste.Lines >= CodebaseMeasures.BigPasteLines) found.Add((CodebaseSignal.BigPaste, phase));
                    pending = line.Id;
                    break;
                case CodebaseAction.Run run:
                    pending = null;
                    failing = run.Passed < run.Of ? failing + 1 : 0;
                    if (failing == 3) found.Add((CodebaseSignal.FailingRuns, phase));
                    break;
            }
        }
        return found;
    }

    /// Whether a gated probe may reach the voice: its bug found, its signal shown in its phase.
    internal bool CodebaseReady(string? after, string? when, string phase)
    {
        if (after is not null && !CodebaseFound.Contains(after)) return false;
        if (when is not null) return CodebaseSignals().Any(s => RawEnum.Of(s.Signal) == when && s.Phase == phase);
        return true;
    }

    /// Notes the watch items that have shown: by their own gate, by their signals in their phase, or by a run whose only failures
    /// in their phase were their wrong versions' tests.
    internal void NoteCodebaseTraps((RunResult, ProblemDossier)? run)
    {
        if (Config.Dossier.CodebaseRound is not { } round) return;
        var signals = CodebaseSignals();
        var failed = new Dictionary<string, HashSet<string>>();
        if (run is { } ran)
        {
            var phaseOfTest = new Dictionary<string, string>();
            foreach (var t in ran.Item2.Tests) if (t.Stage is { } stage) phaseOfTest.TryAdd(t.Id, stage);
            foreach (var c in ran.Item1.Cases.Where(c => !c.Passed))
            {
                var key = phaseOfTest.GetValueOrDefault(c.TestID) ?? "";
                if (!failed.TryGetValue(key, out var set)) failed[key] = set = [];
                set.Add(c.TestID);
            }
        }
        foreach (var w in round.Dossier.Watch)
        {
            if (CodebaseShownTraps.Contains(w.Id)) continue;
            var shown = false;
            if (w.After is not null || w.When is not null)
            {
                shown = CodebaseReady(w.After, w.When, w.Phase);
            }
            else
            {
                shown = (w.Signals ?? []).Any(s => signals.Any(x => RawEnum.Of(x.Signal) == s && x.Phase == w.Phase));
                var tests = (w.Wrong ?? []).SelectMany(v => round.WrongTests.GetValueOrDefault(v) ?? []).ToHashSet();
                if (failed.TryGetValue(w.Phase, out var mine) && tests.Count > 0 && mine.Count > 0 && mine.IsSubsetOf(tests)) shown = true;
            }
            if (shown) CodebaseShownTraps.Add(w.Id);
        }
    }

    /// The work log in a line or two: what they opened, asked, pasted and ran.
    internal string CodebaseWorkSummary(Func<double, string> clock)
    {
        var now = Elapsed;
        string ago(CodebaseWorkLogLine line) => clock(Math.Max(0, now - ((double)line.At / 1000 - CodebaseOffset))) + " ago";
        var opened = CodebaseWorkLines.Select(l => l.Action is CodebaseAction.Open o ? o.File : null).OfType<string>()
            .Distinct().Order(StringComparer.Ordinal).ToList();
        var prompts = CodebaseWorkLines.Where(l => l.Action is CodebaseAction.Prompt).ToList();
        var pastes = CodebaseWorkLines.Where(l => l.Action is CodebaseAction.Paste { Reply: not null }).ToList();
        var runs = CodebaseWorkLines.Where(l => l.Action is CodebaseAction.Run).ToList();
        var parts = new List<string>();
        parts.Add(opened.Count == 0 ? "no file opened yet" : $"opened {opened.Count} file{(opened.Count == 1 ? "" : "s")}");
        if (Config.Dossier.CodebaseRound?.WithAI == true)
        {
            parts.Add(prompts.Count > 0
                ? $"{prompts.Count} prompt{(prompts.Count == 1 ? "" : "s")} to the assistant (last {ago(prompts[^1])})"
                : "no prompt to the assistant yet");
            if (pastes.Count > 0 && pastes[^1].Action is CodebaseAction.Paste lastPaste)
            {
                var last = pastes[^1];
                var ranSince = runs.Any(r => r.Id > last.Id);
                parts.Add($"{pastes.Count} paste{(pastes.Count == 1 ? "" : "s")} of its code (last: {lastPaste.Lines} lines into {lastPaste.File}, {ago(last)}, {(ranSince ? "run since" : "not run yet")})");
            }
        }
        if (runs.Count > 0 && runs[^1].Action is CodebaseAction.Run lastRun)
            parts.Add($"{runs.Count} run{(runs.Count == 1 ? "" : "s")} (last: {lastRun.Passed} of {lastRun.Of} passed, {ago(runs[^1])})");
        else
            parts.Add("no run yet");
        return "Work log: " + string.Join("; ", parts) + ".";
    }

    /// The new work log lines for the thinker, once each.
    internal List<(double At, string Line)> CodebaseWorkForThinker()
    {
        if (!Config.Dossier.IsCodebaseRound) return [];
        var fresh = CodebaseWorkLines.Skip(CodebaseWorkToldThinker).ToList();
        CodebaseWorkToldThinker = CodebaseWorkLines.Count;
        var told = new List<(double At, string Line)>();
        foreach (var l in fresh)
        {
            string text;
            switch (l.Action)
            {
                case CodebaseAction.Say: continue;
                case CodebaseAction.Open a: text = $"opened {a.File}"; break;
                case CodebaseAction.Prompt a:
                    text = $"prompt ({RawEnum.Of(a.Model)}, {a.Words} words): {CodebasePrompts.GetValueOrDefault(l.Id) ?? ""}";
                    break;
                case CodebaseAction.Reply a: text = $"reply to {a.Prompt}: {a.Lines} lines, {a.CodeLines} of code"; break;
                case CodebaseAction.Copy a: text = $"copied block {a.Block + 1} of reply {a.Reply}, {a.Lines} lines"; break;
                case CodebaseAction.Paste a:
                    text = $"pasted {a.Lines} lines into {a.File}" + (a.Reply is { } reply ? $" from reply {reply}" : ", not the assistant's");
                    break;
                case CodebaseAction.Edit a: text = $"edited {a.File}: +{a.Added} -{a.Removed}"; break;
                case CodebaseAction.Rename a: text = $"renamed {a.File} to {a.To}"; break;
                case CodebaseAction.Run a:
                    // Why the rest failed, as the room tells the person: a wrong answer is never read as a speed problem.
                    text = $"ran (newest phase {a.Phase}): {a.Passed}/{a.Of} passed" + (l.Failed is { } failed ? $"; failed: {failed.Text}" : "");
                    break;
                case CodebaseAction.PhaseOpened a: text = $"phase opened: {a.Phase}"; break;
                case CodebaseAction.ModelSwitched a: text = $"switched the assistant to {RawEnum.Of(a.To)}"; break;
                case CodebaseAction.Lookup a:
                    text = $"for prompt {a.Prompt}, {CodebaseLookup.Compact(a.Tool, a.Target, a.Results)}";
                    break;
                case CodebaseAction.Attach a:
                    text = $"for prompt {a.Prompt}, {CodebaseAttached.Compact(a.What, a.Target, a.Lines)}";
                    break;
                default: continue;
            }
            told.Add((Math.Max(0, (double)l.At / 1000 - CodebaseOffset), $"Work {l.Id}: {text}"));
        }
        return told;
    }

    /// A run as the voice reads it: only the examples' cases, as the room shows them. A hidden test's id names the edge it checks.
    internal RunResult? CodebaseShownRun(RunResult? result)
    {
        if (!Config.Dossier.IsCodebaseRound || result is not { } shown) return result;
        return shown with { Cases = shown.Cases.Where(c => c.Visible).ToList() };
    }

    /// A run with every hidden test's id, values and output taken out: "a hidden test of fix", passed or failed.
    public static RunResult CodebaseAnonymous(RunResult result, ProblemDossier @in)
    {
        var phase = new Dictionary<string, string>();
        foreach (var t in @in.Tests) if (t.Stage is { } stage) phase.TryAdd(t.Id, stage);
        // A copy of the cases: the run the caller holds keeps its own.
        var @out = result with { Cases = result.Cases.Select(c => c with { }).ToList() };
        var n = new Dictionary<string, int>();
        foreach (var c in @out.Cases)
        {
            if (c.Visible) continue;
            var p = phase.GetValueOrDefault(c.TestID) ?? "?";
            n[p] = n.GetValueOrDefault(p) + 1;
            c.TestID = $"a hidden test of {p} ({n[p]})";
            c.Args = [];
            c.Expected = JSONValue.NullValue;
            c.Actual = null;
            c.Error = c.Error is null ? null : "an error";
            c.Stdout = "";
        }
        return @out;
    }

    /// "fix 18/22, build 4/9", in the question's order.
    internal static string? CodebaseTally(RunResult result, ProblemDossier @in, List<CodebasePhase> order)
    {
        var tallies = new Dictionary<string, BuildStageTally>();
        foreach (var tally in result.PhaseTallies(@in)) tallies.TryAdd(tally.Stage, tally);
        var parts = order.Select(p => tallies.TryGetValue(p.Id, out var t) ? $"{p.Title} {t.Passed}/{t.Total}" : null).OfType<string>().ToList();
        return parts.Count == 0 ? null : string.Join(", ", parts);
    }

    internal static string Shortened(string text, int words)
    {
        var all = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return all.Length <= words ? string.Join(" ", all) : string.Join(" ", all.Take(words)) + " …";
    }
}
