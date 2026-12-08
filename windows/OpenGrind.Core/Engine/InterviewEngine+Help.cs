namespace OpenGrind.Core;

/// Help: the teacher joins a practice attempt partway, from the config's `HelpSeed`, and leaves when the room
/// ends the session. Learn's engine with help's differences: it joins at the stage the work shows, starts its hint ladder from the
/// hints already shown and tells the room each hint it gives, holds the solution, the technique and the board's answers back
/// until the solution is shown (`formats/cues.json` reading.help), and records a failing last run for `run yours` at the join.
public sealed partial class InterviewEngine
{
    /// Until the solution is shown, help holds back what a lesson would give: the whole solution, the technique's words and the
    /// board's answers.
    internal bool HelpHoldsBack => Config.IsHelp && !SolutionIsShown;

    /// The output filter for the session as it stands: an interview's locked words while help holds back, else a lesson's none.
    ///
    /// Swift's static `outputFilter(config:solutionShown:settings:)`: in C# a member named `OutputFilter` is the field.
    internal static OutputFilter OutputFilterFor(InterviewConfig config, bool solutionShown, OutputFilter.Settings settings) =>
        config.IsLearning && !(config.IsHelp && !solutionShown)
            ? new OutputFilter([], config.Dossier.Hints, settings)
            : new OutputFilter(config.Dossier, settings);

    // MARK: - The room's calls

    /// The room's hook for the one hint ladder: called with the new level each time the teacher gives a hint (its line was heard,
    /// or the second mentor's notes say it was given), so the room's footer moves on. Never called for a level the room told
    /// (`hintShown`). The observer runs on the engine's actor; hop to the main actor yourself.
    public Task SetHintObserver(Action<int>? observer) => Actor.Run(() => { HintObserver = observer; });

    /// The learner opened a hint in the room: the ladder goes on from it, the words it says are no longer held back, and the
    /// models hear of it.
    public Task HintShown(int level) => Actor.Run(() =>
    {
        var rung = Math.Min(level, HintLevels);
        if (!Started || Ended || rung <= HintLevelGiven) return;
        HintLevelGiven = rung;
        AddEvent($"[they opened hint {rung} themselves]");
        WorkRevision += 1;
        Publish();
    });

    /// The learner showed the solution in the room: from now on the teacher may walk through it, the technique's words are free,
    /// and the board is a lesson's (`formats/cues.json` rights.rooms.help).
    public Task SolutionShown() => Actor.Run(() =>
    {
        if (!Started || Ended || !Config.IsHelp || SolutionIsShown) return;
        SolutionIsShown = true;
        OutputFilter = OutputFilterFor(Config, solutionShown: true, settings: OutputFilter.FilterSettings);
        AddEvent("[they opened the solution]");
        WorkRevision += 1;
        RequestThinker(ThinkerUpdate.Reason.BoardChanged, delay: Settings.ThinkerSchedule.TurnDebounce);
        Publish();
    });

    /// Whether the solution has been shown, at the join or since.
    public Task<bool> HelpSolutionShown => Actor.Run(() => SolutionIsShown);

    // MARK: - Joining

    /// The help session's start in place of the intro: the code, the last run and the stage from the attempt, and the run to
    /// record for `run yours` when the last run failed on the code still in the editor.
    internal TestRunRecord? JoinAttempt()
    {
        if (Config.Help is not { } seed) return null;
        Code = CodebaseReply.Normalized(seed.Code);
        CodeLinesWritten = OwnCode.Count(Code, seed.Starter ?? StarterCode);
        // A Build attempt opens at its own stage: the stages before it are behind them, passed or skipped.
        if (Config.Dossier.BuildRound?.Staged == true && seed.Build?.Stage is { } stage && Config.Dossier.Build is { } blueprint
            && blueprint.Stages.Any(s => s.Id == stage))
        {
            BuildStage = stage;
            var through = blueprint.StageIDs(stage);
            BuildStagePassed = through.Count >= 2 ? through[^2] : null;
        }
        if (Code.Length > 0) SnapshotCode();
        if (seed.Codebase is { } work) JoinCodebase(work, seed.Runs, seed.OpenSeconds);
        ProblemRevealed = true;
        if (seed.Runs.Count > 0)
        {
            var last = seed.Runs[^1];
            LatestRun = last.Result;
            ShownRun = last.Result;
            SeedRunAt = last.At - seed.OpenSeconds;
        }
        JoinBoardState(seed.Drawn, seed.OpenSeconds);
        var joined = seed.JoinStage(StarterCode);
        SetPhase(joined, reason: "help joined their attempt");
        Conversation.Add("[you join their practice attempt: they asked for help]");
        if (!RecordsRuns || seed.LastRunOfCodeNow is not { } run || run.Result.PassedEveryTest || run.Result.Language != Language) return null;
        return run;
    }

    /// A system design page's drawing is the board's first state, known before the first request goes out: the room's picture of
    /// it (`setJoinBoard`) rides with that request, and the seed's word that something was drawn counts as drawing even when no
    /// picture came. Without this the first turn's live state said "nothing is on the whiteboard yet" over a drawing, for the
    /// page's picture reaches the engine through the room's queue, after Start has made the first request. The strokes were
    /// drawn some time in the attempt, so they are dated to the page's opening.
    private void JoinBoardState(bool? drawn, double openSeconds)
    {
        if (!Config.Dossier.IsDesign) return;
        var picture = JoinBoard is { } given && !given.IsEmpty ? given : null;
        if (!(drawn == true || picture is not null)) return;
        LastDrewAt = -openSeconds;
        if (picture is null) return;
        Board = picture;
        BoardAt = -openSeconds;
        BoardRevision += 1;
        Log(new SessionEvent.KindType.BoardChanged(picture.Width, picture.Height, picture.ElementCount, picture.Hash, ByCandidate: true));
        AttachBoardForTalker();
    }

    /// The picture of the drawing a system design page had when help was asked for, given before `start()` so the first request
    /// carries it. The room's queue gives the same picture again afterwards, which the engine finds unchanged.
    public Task SetJoinBoard(BoardSnapshot? snapshot) => Actor.Run(() => { JoinBoard = snapshot; });

    /// The session's last code run: its own, or else the attempt's last run before the join (`HelpSeed.runs`), which the engine
    /// doesn't re-record in `testRuns` (the thinker and the report would count it twice). What `try ... yours`, the phase guards'
    /// failing-code check and the talker's state read as the last run.
    internal TestRunRecord? LastRunRecord => TestRuns.Count > 0 ? TestRuns[^1] : Config.Help?.Runs.LastOrDefault();

    /// A Build run that opens the next stage: every test of the stages open passed in one run. In help, a stage the attempt
    /// skipped doesn't hold the next shut, as in the practice room (`BuildProgress.record`).
    internal bool PassesBuildGate(RunResult result)
    {
        var skipped = (Config.Help?.Build?.Skipped ?? []).ToHashSet();
        if (!Config.IsHelp || skipped.Count == 0) return result.PassedEveryTest && result.Cases.Count > 0;
        var dossier = RunDossier(through: BuildStage);
        if (dossier.Tests.Count == 0 || result.TestedCases.Count != dossier.Tests.Count) return false;
        return result.StageTallies(dossier).All(t => skipped.Contains(t.Stage) || t.Passed == t.Total);
    }

    /// Raises the hint ladder to `rung` (at most the ladder's top) because the teacher gave it, and tells the room.
    internal void TeacherGaveHint(int rung)
    {
        var level = Math.Min(rung, HintLevels);
        if (level <= HintLevelGiven) return;
        HintLevelGiven = level;
        if (Config.IsHelp) HintObserver?.Invoke(level);
    }

    /// The live state's line about the solution in help; nil in any other session.
    internal string? SolutionLine
    {
        get
        {
            if (!Config.IsHelp) return null;
            // A card's answer is its solution, shown by Reveal; a story has none.
            switch (Config.Dossier.Format)
            {
                case SessionFormat.Card:
                    return SolutionIsShown
                        ? "The card's answer: they have revealed it. Go over any key point they missed."
                        : "The card's answer: hidden. Don't read it out; Reveal shows it.";
                case SessionFormat.Story: return null;
                // A Codebase room has no solution to open: the fixes are theirs, and the written solution is on the question's page.
                case SessionFormat.Codebase:
                    return "The solution: not in this room. Never give a fix or write code; the question's page has the written solution once they leave.";
            }
            // The session sheet was made for the help room and stays as it was (the system prompt is cached), so what the board
            // opens once the solution is shown is said here, in a line made by code (`formats/sheet.json` session.opened).
            var opened = SolutionIsShown ? (HelpBoardOpened is { } line ? " " + line : "") : "";
            return SolutionIsShown
                ? "Solution: they have opened it. Walk through it as they like." + opened
                : "Solution: not opened. Don't give it or name its technique; "
                  + (Config.Dossier.IsDesign ? "it is on the question's page." : "the solution button has it.");
        }
    }

    /// What the board opens once the solution is shown, against the help sheet this session was given; nil when the sheet was a
    /// lesson's from the start or nothing more opens.
    internal string? HelpBoardOpened
    {
        get
        {
            if (!Config.IsHelp || CueRights.SolutionShown(Config)) return null;
            return TalkerPrompt.OpenedLine(Config);
        }
    }

    // MARK: - The board (reading.help)

    /// `formats/cues.json` reading.help for one kept cue: the hint a cue is withheld with, or nil.
    internal string? HelpWithholds(string cue)
    {
        if (!HelpHoldsBack) return null;
        var space = cue.IndexOf(' ');
        var verb = space < 0 ? cue : cue[..space];
        var args = CueReader.Args(verb, cue);
        var facts = Config.Board?.Facts;
        var open = new HashSet<string> { "yours" };
        foreach (var run in facts?["runs"]?.ArrayValue ?? [])
        {
            if (run["wrong"]?.BoolValue == true && run["solution"]?.StringValue is { } id) open.Add(id);
        }
        const string after = "; their own run (run yours) or a wrong idea may go up";
        switch (verb)
        {
            case "run":
            {
                var words = cue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (words.Length <= 1 || open.Contains(words[1])) return null;
                return "until they open the solution, help shows no run of a solution" + after;
            }
            case "try":
                if (BoardReportLatest?.Run?.Solution is not { } on || !open.Contains(on))
                {
                    return "until they open the solution, a try runs only on their own run or a wrong idea's, on the board first" + after;
                }
                return null;
            case "show" or "add":
            {
                if ((args.GetValueOrDefault("figure")?.StringValue ?? (verb == "add" ? BoardReportLatest?.Focus : null)) is not { } figure
                    || (facts?["figures"]?.ArrayValue ?? []).FirstOrDefault(e => e["id"]?.StringValue == figure) is not { } entry) return null;
                var groups = (entry["groups"]?.ArrayValue ?? []).Select(g => g.StringValue).OfType<string>().ToList();
                var examples = ExampleGroups(entry);
                List<string> reaches;
                if (verb == "show")
                {
                    reaches = args.GetValueOrDefault("upto")?.StringValue switch
                    {
                        null => groups.Take(1).ToList(),
                        "all" => groups,
                        var group => GroupsThrough(group, groups),
                    };
                }
                else if (args.GetValueOrDefault("group")?.StringValue is { } group)
                {
                    reaches = GroupsThrough(group, groups);
                }
                else if (args.ContainsKey("part"))
                {
                    reaches = examples.Count == 0 ? groups.Take(1).ToList() : [];
                }
                else
                {
                    var shown = BoardReportLatest?.Figures.LastOrDefault(f => f.Id == figure);
                    var next = shown?.Groups.FirstOrDefault(g => !g.Shown)?.Id ?? (shown is null ? groups.FirstOrDefault() : null);
                    reaches = next is null ? [] : [next];
                }
                if (reaches.FirstOrDefault(r => !examples.Contains(r)) is not { } held) return null;
                return $"until they open the solution, help shows only a figure's example groups, and {figure}:{held} comes after them";
            }
            default:
                return null;
        }
    }

    /// The groups up to and including `group`, or all of them when it isn't one (a cue naming a group the figure lacks); none for
    /// a figure with no groups.
    internal static List<string> GroupsThrough(string group, List<string> groups)
    {
        if (groups.Count == 0) return [];
        var index = groups.IndexOf(group);
        return groups.Take((index >= 0 ? index : groups.Count - 1) + 1).ToList();
    }

    /// A menu figure's example groups: its leading groups whose role is example (`formats/figure.json` reveal.role), as an
    /// interview's menu keeps them (`SessionSheet` build.menu).
    internal static HashSet<string> ExampleGroups(JSONValue figure)
    {
        var kept = new HashSet<string>();
        foreach (var triple in figure["roles"]?.ArrayValue ?? [])
        {
            var items = triple.ArrayValue ?? [];
            if (items.Count != 3 || items[1].StringValue != "example" || items[0].StringValue is not { } group) break;
            kept.Add(group);
        }
        return kept;
    }
}
