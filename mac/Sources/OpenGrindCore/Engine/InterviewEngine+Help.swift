import Foundation

/// Help: the teacher joins a practice attempt partway, from the config's `HelpSeed`, and leaves when the room
/// ends the session. Learn's engine with help's differences: it joins at the stage the work shows, starts its hint ladder from the
/// hints already shown and tells the room each hint it gives, holds the solution, the technique and the board's answers back
/// until the solution is shown (`formats/cues.json` reading.help), and records a failing last run for `run yours` at the join.
extension InterviewEngine {
    /// Until the solution is shown, help holds back what a lesson would give: the whole solution, the technique's words and the
    /// board's answers.
    var helpHoldsBack: Bool { config.isHelp && !solutionIsShown }

    /// The output filter for the session as it stands: an interview's locked words while help holds back, else a lesson's none.
    static func outputFilter(config: InterviewConfig, solutionShown: Bool, settings: OutputFilter.Settings) -> OutputFilter {
        config.isLearning && !(config.isHelp && !solutionShown)
            ? OutputFilter(neverReveal: [], hints: config.dossier.hints, settings: settings)
            : OutputFilter(dossier: config.dossier, settings: settings)
    }

    // MARK: - The room's calls

    /// The room's hook for the one hint ladder: called with the new level each time the teacher gives a hint (its line was heard,
    /// or the second mentor's notes say it was given), so the room's footer moves on. Never called for a level the room told
    /// (`hintShown`). The observer runs on the engine's actor; hop to the main actor yourself.
    public func setHintObserver(_ observer: (@Sendable (Int) -> Void)?) { hintObserver = observer }

    /// The learner opened a hint in the room: the ladder goes on from it, the words it says are no longer held back, and the
    /// models hear of it.
    public func hintShown(level rung: Int) {
        let level = min(rung, hintLevels)
        guard started, !ended, level > hintLevelGiven else { return }
        hintLevelGiven = level
        addEvent("[they opened hint \(level) themselves]")
        workRevision += 1
        publish()
    }

    /// The learner showed the solution in the room: from now on the teacher may walk through it, the technique's words are free,
    /// and the board is a lesson's (`formats/cues.json` rights.rooms.help).
    public func solutionShown() {
        guard started, !ended, config.isHelp, !solutionIsShown else { return }
        solutionIsShown = true
        outputFilter = Self.outputFilter(config: config, solutionShown: true, settings: outputFilter.settings)
        addEvent("[they opened the solution]")
        workRevision += 1
        requestThinker(.boardChanged, delay: settings.thinkerSchedule.turnDebounce)
        publish()
    }

    /// Whether the solution has been shown, at the join or since.
    public var helpSolutionShown: Bool { solutionIsShown }

    // MARK: - Joining

    /// The help session's start in place of the intro: the code, the last run and the stage from the attempt, and the run to
    /// record for `run yours` when the last run failed on the code still in the editor.
    func joinAttempt() -> TestRunRecord? {
        guard let seed = config.help else { return nil }
        code = CodebaseReply.normalized(seed.code)
        codeLinesWritten = OwnCode.count(in: code, starter: seed.starter ?? starterCode)
        // A Build attempt opens at its own stage: the stages before it are behind them, passed or skipped.
        if config.dossier.buildRound?.staged == true, let stage = seed.build?.stage, let blueprint = config.dossier.build,
           blueprint.stages.contains(where: { $0.id == stage }) {
            buildStage = stage
            buildStagePassed = blueprint.stageIDs(through: stage).dropLast().last
        }
        if !code.isEmpty { snapshotCode() }
        if let work = seed.codebase { joinCodebase(work, runs: seed.runs, openSeconds: seed.openSeconds) }
        problemRevealed = true
        if let last = seed.runs.last {
            latestRun = last.result
            shownRun = last.result
            seedRunAt = last.at - seed.openSeconds
        }
        joinBoardState(drawn: seed.drawn, openSeconds: seed.openSeconds)
        let stage = seed.joinStage(starter: starterCode)
        setPhase(stage, reason: "help joined their attempt")
        conversation.add("[you join their practice attempt: they asked for help]")
        guard recordsRuns, let run = seed.lastRunOfCodeNow, !run.result.passedEveryTest, run.result.language == language else { return nil }
        return run
    }

    /// A system design page's drawing is the board's first state, known before the first request goes out: the room's picture of
    /// it (`setJoinBoard`) rides with that request, and the seed's word that something was drawn counts as drawing even when no
    /// picture came. Without this the first turn's live state said "nothing is on the whiteboard yet" over a drawing, for the
    /// page's picture reaches the engine through the room's queue, after Start has made the first request. The strokes were
    /// drawn some time in the attempt, so they are dated to the page's opening.
    private func joinBoardState(drawn: Bool?, openSeconds: TimeInterval) {
        guard config.dossier.isDesign else { return }
        let picture = joinBoard.flatMap { $0.isEmpty ? nil : $0 }
        guard drawn == true || picture != nil else { return }
        lastDrewAt = -openSeconds
        guard let picture else { return }
        board = picture
        boardAt = -openSeconds
        boardRevision += 1
        log(.boardChanged(width: picture.width, height: picture.height, elementCount: picture.elementCount, hash: picture.hash, byCandidate: true))
        attachBoardForTalker()
    }

    /// The picture of the drawing a system design page had when help was asked for, given before `start()` so the first request
    /// carries it. The room's queue gives the same picture again afterwards, which the engine finds unchanged.
    public func setJoinBoard(_ snapshot: BoardSnapshot?) { joinBoard = snapshot }

    /// The session's last code run: its own, or else the attempt's last run before the join (`HelpSeed.runs`), which the engine
    /// doesn't re-record in `testRuns` (the thinker and the report would count it twice). What `try ... yours`, the phase guards'
    /// failing-code check and the talker's state read as the last run.
    var lastRunRecord: TestRunRecord? { testRuns.last ?? config.help?.runs.last }

    /// A Build run that opens the next stage: every test of the stages open passed in one run. In help, a stage the attempt
    /// skipped doesn't hold the next shut, as in the practice room (`BuildProgress.record`).
    func passesBuildGate(_ result: RunResult) -> Bool {
        let skipped = Set(config.help?.build?.skipped ?? [])
        guard config.isHelp, !skipped.isEmpty else { return result.passedEveryTest && !result.cases.isEmpty }
        let dossier = runDossier(through: buildStage)
        guard !dossier.tests.isEmpty, result.testedCases.count == dossier.tests.count else { return false }
        return result.stageTallies(in: dossier).allSatisfy { skipped.contains($0.stage) || $0.passed == $0.total }
    }

    /// Raises the hint ladder to `rung` (at most the ladder's top) because the teacher gave it, and tells the room.
    func teacherGaveHint(_ rung: Int) {
        let level = min(rung, hintLevels)
        guard level > hintLevelGiven else { return }
        hintLevelGiven = level
        if config.isHelp { hintObserver?(level) }
    }

    /// The live state's line about the solution in help; nil in any other session.
    var solutionLine: String? {
        guard config.isHelp else { return nil }
        // A card's answer is its solution, shown by Reveal; a story has none.
        switch config.dossier.format {
        case .card:
            return solutionIsShown
                ? "The card's answer: they have revealed it. Go over any key point they missed."
                : "The card's answer: hidden. Don't read it out; Reveal shows it."
        case .story: return nil
        // A Codebase room has no solution to open: the fixes are theirs, and the written solution is on the question's page.
        case .codebase:
            return "The solution: not in this room. Never give a fix or write code; the question's page has the written solution once they leave."
        default: break
        }
        // The session sheet was made for the help room and stays as it was (the system prompt is cached), so what the board
        // opens once the solution is shown is said here, in a line made by code (`formats/sheet.json` session.opened).
        let opened = solutionIsShown ? helpBoardOpened.map { " " + $0 } ?? "" : ""
        return solutionIsShown
            ? "Solution: they have opened it. Walk through it as they like." + opened
            : "Solution: not opened. Don't give it or name its technique; "
            + (config.dossier.isDesign ? "it is on the question's page." : "the solution button has it.")
    }

    /// What the board opens once the solution is shown, against the help sheet this session was given; nil when the sheet was a
    /// lesson's from the start or nothing more opens.
    var helpBoardOpened: String? {
        guard config.isHelp, !CueRights.solutionShown(config) else { return nil }
        return TalkerPrompt.openedLine(config)
    }

    // MARK: - The board (reading.help)

    /// `formats/cues.json` reading.help for one kept cue: the hint a cue is withheld with, or nil.
    func helpWithholds(_ cue: String) -> String? {
        guard helpHoldsBack else { return nil }
        let verb = String(cue.prefix { $0 != " " })
        let args = CueReader.args(verb: verb, cue: cue)
        let facts = config.board?.facts
        var open: Set<String> = ["yours"]
        for run in facts?["runs"]?.arrayValue ?? [] where run["wrong"]?.boolValue == true {
            if let id = run["solution"]?.stringValue { open.insert(id) }
        }
        let after = "; their own run (run yours) or a wrong idea may go up"
        switch verb {
        case "run":
            let words = cue.split(separator: " ").map(String.init)
            guard words.count > 1, !open.contains(words[1]) else { return nil }
            return "until they open the solution, help shows no run of a solution" + after
        case "try":
            guard let on = boardReportLatest?.run?.solution, open.contains(on) else {
                return "until they open the solution, a try runs only on their own run or a wrong idea's, on the board first" + after
            }
            return nil
        case "show", "add":
            guard let figure = args["figure"]?.stringValue ?? (verb == "add" ? boardReportLatest?.focus : nil),
                  let entry = (facts?["figures"]?.arrayValue ?? []).first(where: { $0["id"]?.stringValue == figure }) else { return nil }
            let groups = (entry["groups"]?.arrayValue ?? []).compactMap(\.stringValue)
            let examples = Self.exampleGroups(entry)
            let reaches: [String]
            if verb == "show" {
                switch args["upto"]?.stringValue {
                case nil: reaches = Array(groups.prefix(1))
                case "all": reaches = groups
                case let group?: reaches = Self.groupsThrough(group, in: groups)
                }
            } else if let group = args["group"]?.stringValue {
                reaches = Self.groupsThrough(group, in: groups)
            } else if args["part"] != nil {
                reaches = examples.isEmpty ? groups.prefix(1).map { $0 } : []
            } else {
                let shown = boardReportLatest?.figures.last(where: { $0.id == figure })
                let next = shown?.groups.first(where: { !$0.shown })?.id ?? (shown == nil ? groups.first : nil)
                reaches = next.map { [$0] } ?? []
            }
            guard let held = reaches.first(where: { !examples.contains($0) }) else { return nil }
            return "until they open the solution, help shows only a figure's example groups, and \(figure):\(held) comes after them"
        default:
            return nil
        }
    }

    /// The groups up to and including `group`, or all of them when it isn't one (a cue naming a group the figure lacks); none for
    /// a figure with no groups.
    static func groupsThrough(_ group: String, in groups: [String]) -> [String] {
        guard !groups.isEmpty else { return [] }
        return Array(groups.prefix(through: groups.firstIndex(of: group) ?? groups.count - 1))
    }

    /// A menu figure's example groups: its leading groups whose role is example (`formats/figure.json` reveal.role), as an
    /// interview's menu keeps them (`SessionSheet` build.menu).
    static func exampleGroups(_ figure: JSONValue) -> Set<String> {
        var kept = Set<String>()
        for triple in figure["roles"]?.arrayValue ?? [] {
            let items = triple.arrayValue ?? []
            guard items.count == 3, items[1].stringValue == "example", let group = items[0].stringValue else { break }
            kept.insert(group)
        }
        return kept
    }
}
