import Foundation

/// A Codebase Interview: the fourth session format on the same engine. The room's `CodebaseSession` runs
/// the tests and opens the phases; the engine hears of it here, line by line of the work log, and tells the voices.
///
/// The voice never sees the reference, the chapter, or a bug's words before the person finds that bug. Its prompt has none of
/// them (`DossierRenderer`), and the output filter holds every bug's words, and the dossier's own, back until a run passes that
/// bug's tests (`codebaseTextRead`). The second interviewer sees the key; its notes reach the voice only through the same filter
/// (`TalkerTurnState.dropsNoteLine`).
extension InterviewEngine {
    // MARK: - The room's calls

    /// A line of the work log, as the session recorded it; an edit line that grew comes again with the same id. `prompt` is the
    /// prompt's text for a prompt line. A run line is told through `codebaseRan`, with its result.
    public func codebaseWork(_ line: CodebaseWorkLogLine, prompt: String? = nil) {
        guard started, !ended, let round = config.dossier.codebaseRound else { return }
        if let i = codebaseWork.lastIndex(where: { $0.id == line.id }) {
            codebaseWork[i] = line
        } else {
            codebaseWork.append(line)
        }
        if let prompt { codebasePrompts[line.id] = prompt }
        if case .say = line.action { return }
        // The assistant's lookups are its work, not theirs: the thinker reads them, the voice hears of its reply.
        if case .lookup = line.action { return }
        // What they attached goes with their prompt, which the voice hears of: the thinker reads it.
        if case .attach = line.action { return }
        // Work counts as typing: it holds off the silence nudges.
        lastTypedAt = elapsed
        switch line.action {
        case .open(let file):
            // Once per file: re-opening a tab is not news.
            if codebaseWork.filter({ if case .open(let f) = $0.action { f == file } else { false } }).count == 1 { addEvent("[opened \(file)]") }
        case .prompt(let model, let words):
            let text = prompt.map { " \"\(Self.shortened($0, words: 40))\"" } ?? ""
            addEvent("[asked the assistant\(model == .strong ? " (strong model)" : ""), \(words) words:\(text)]")
            requestThinker(.candidateTurn, delay: settings.thinkerSchedule.turnDebounce)
        case .reply(_, let lines, let codeLines):
            addEvent("[the assistant replied: \(lines) lines, \(codeLines) of them code]")
        case .paste(let file, let lines, let reply):
            if reply != nil {
                addEvent("[pasted \(lines) lines of the assistant's code into \(file)]")
                if lines >= CodebaseMeasures.bigPasteLines {
                    pendingDirectives.removeAll { if case .walkThroughPaste = $0 { true } else { false } }
                    pendingDirectives.append(.walkThroughPaste(lines: lines, file: file))
                }
            } else {
                addEvent("[pasted \(lines) lines into \(file)]")
            }
            codebaseTried()
            requestThinker(.codeChanged, delay: settings.thinkerSchedule.turnDebounce)
        case .phaseOpened(let id):
            guard !codebaseOpen.contains(id), let phase = round.phases.first(where: { $0.id == id }) else { break }
            codebaseOpen.append(id)
            addEvent("[the next phase, \(phase.title), is now open on their screen]")
            pendingDirectives.append(.stageOpened(label: phase.title, goal: phase.brief, twist: nil))
            updateVocabulary()
        case .modelSwitched(let to):
            addEvent("[switched the assistant to the \(to.rawValue) model]")
        case .edit:
            codebaseTried()
        case .copy, .rename, .run, .say, .lookup, .attach:
            break
        }
        noteCodebaseTraps(nil)
        checkCodebasePhases()
        publish()
    }

    /// Their Run, as the room's session made it: the result on `dossier`, the tests of the phases open then. Tells the voices as
    /// a Build round's run is told, finds the bugs it fixed, and notes when every phase has passed.
    public func codebaseRan(_ result: RunResult, dossier runDossier: ProblemDossier, passedPhases: [String]) {
        guard started, !ended, let round = config.dossier.codebaseRound else { return }
        let at = elapsed
        latestRun = result
        shownRun = result
        // The second interviewer's notes reach the voice, so it too sees a hidden test only as its phase: in the simulated
        // interview of 19 Nov the voice named the function a hidden failure was in, which the room never shows.
        testRuns.append(TestRunRecord(at: at, code: code, result: Self.codebaseAnonymous(result, in: runDossier)))
        lastTypedAt = at
        codebaseTried()
        workRevision += 1
        dropStaleCutIn(because: "a test run finished")
        log(.testRun(result: result))
        let phases = Self.codebaseTally(result, in: runDossier, order: round.phases)
        addEvent("[ran the tests: \(Self.shortSummary(result))\(phases.map { " (by phase: \($0))" } ?? "")]")
        for bug in round.foundBugs(in: result, already: Set(codebaseFound)) { codebaseFound.append(bug.id) }
        noteCodebaseTraps((result, runDossier))
        let testPhases = round.phases.filter(\.kind.hasTests).map(\.id)
        if !codebaseAllPassed, !testPhases.isEmpty, testPhases.allSatisfy(passedPhases.contains), codebaseOpen.count == round.phases.count {
            codebaseAllPassed = true
            // Help has no close to push towards: the practice goes on as theirs.
            if !teaching { pendingDirectives.append(.codebaseAllPassed) }
        }
        // Help answers a run as a lesson does; a run that opened a phase has that phase's directive instead.
        if teaching { awaitReaction(to: result, openedStage: pendingDirectives.contains { if case .stageOpened = $0 { true } else { false } }) }
        checkCodebasePhases()
        requestThinker(.testRun, delay: 0)
        publish()
    }

    // MARK: - Phases

    /// The engine's steps follow the work: once they open a file, prompt, edit or run, the intro and orientation are over.
    func checkCodebasePhases() {
        guard config.dossier.isCodebaseRound, started, !ended else { return }
        let working = codebaseWork.contains { line in
            switch line.action {
            case .say, .open: false
            default: true
            }
        }
        if phase == .approach || (phase == .clarify && working) { setPhase(.coding, reason: working ? "they are working" : "orientation over") }
    }

    // MARK: - What the voices read

    /// What the person has read or said that may unlock a held-back word: the open phases' briefs, the found bugs' own words,
    /// and what they asked the assistant. Nothing else does; a bug they haven't found stays held back through wrap-up.
    var codebaseTextRead: String {
        guard let round = config.dossier.codebaseRound else { return "" }
        let briefs = round.phases.filter { codebaseOpen.contains($0.id) }.map { "\($0.title). \($0.brief)" }
        // Help: a bug the teacher's ladder has reached is said, as a found one is.
        let found = round.bugs.filter { codebaseFound.contains($0.id) || codebaseLadderTopped.contains($0.id) }.flatMap { [$0.what] + $0.neverReveal }
        return "\n" + (briefs + found + codebasePrompts.keys.sorted().compactMap { codebasePrompts[$0] }).joined(separator: "\n")
    }

    /// The live state's part for a Codebase round: the open phases with the newest's probes and traps, what they found, the
    /// explain questions, and the work log in brief. Never a later phase, a bug not found or what a good answer says.
    func codebaseLines(forThinker: Bool) -> [String] {
        guard let round = config.dossier.codebaseRound else { return [] }
        let clock = DossierRenderer.clock
        var lines: [String] = []
        let open = round.phases.filter { codebaseOpen.contains($0.id) }
        let more = open.count < round.phases.count
        lines.append("Open on their screen: " + open.map { "\($0.title) (\($0.id))" }.joined(separator: ", ")
            + (more ? ". Later phases are locked: never mention them." : ". This is every phase."))
        if let newest = open.last {
            lines.append("The newest phase's brief, as they see it: \(newest.brief)")
            let questions = round.explain.filter { $0.phase == newest.id }
            if !questions.isEmpty {
                lines.append("Its questions, to ask aloud one at a time (they also type answers in the task panel):")
                lines += questions.map { "- \($0.question)" }
            }
            // Help's teacher doesn't quiz: it gets the probes only through the second mentor's notes, when they help.
            // In help the second mentor too gets a probe only once it is ready: a probe tied to a bug names that bug's hidden inputs,
            // which the simulated stuck session of 19 Nov heard said before the run that passed them.
            let ready = { (p: CodebaseDossier.Probe) in self.codebaseReady(after: p.after, when: p.when, phase: newest.id) }
            let probes = (round.dossier.probes[newest.id] ?? []).filter { forThinker ? (!teaching || ready($0)) : (!teaching && ready($0)) }
            if !probes.isEmpty {
                lines.append("Probes for this phase (one at a pause, each at most once; check your earlier lines):")
                lines += probes.map { "- \($0.ask)" + (forThinker ? " Good answer: \($0.listen)" : "") }
            }
            // A trap reaches the voice only once it has shown: a planted bug's neighbourhood is never pointed at before.
            let watch = round.dossier.watch.filter { $0.phase == newest.id && (forThinker || codebaseShownTraps.contains($0.id)) }
            if !watch.isEmpty {
                lines.append("Traps to watch for in this phase:")
                lines += watch.map { "- \($0.trap) If you see it, ask: \($0.probe)" + (forThinker ? " [\($0.id)]" : "") }
            }
        }
        let found = round.bugs.filter { codebaseFound.contains($0.id) }
        if !found.isEmpty { lines.append("Fixed so far, by their runs: " + found.map(\.what).joined(separator: " ")) }
        if forThinker, codebaseHelps {
            lines += codebaseHelpBugLines()
        } else if forThinker {
            let left = round.bugs.filter { !codebaseFound.contains($0.id) && codebaseOpen.contains($0.phase) }.map(\.id)
            lines.append("Bugs not found yet: " + (left.isEmpty ? "none in the open phases." : left.joined(separator: ", ") + ". Their words stay held back."))
        }
        if codebaseAllPassed {
            lines.append(teaching ? "Every phase's examples pass. Finish, theirs to press, runs the hidden tests."
                : "Every phase has passed. Push on cost and edge cases with the probes you haven't asked, then close.")
        }
        lines.append(codebaseWorkSummary(clock: clock))
        return lines
    }

    /// The work log signals shown so far, each with the newest open phase when it showed. Code's reading, as the report's.
    func codebaseSignals() -> [(signal: CodebaseSignal, phase: String)] {
        guard let round = config.dossier.codebaseRound else { return [] }
        var out: [(CodebaseSignal, String)] = []
        var phase = round.phases.first?.id ?? ""
        var opened = false
        var failing = 0
        var pending: Int?
        for line in codebaseWork {
            switch line.action {
            case .phaseOpened(let p): phase = p
            case .open: opened = true
            case .prompt:
                if !opened, !out.contains(where: { $0.0 == .noReading }) { out.append((.noReading, phase)) }
                if pending != nil { out.append((.pasteNotRun, phase)); pending = nil }
            case .paste(_, let lines, let reply) where reply != nil:
                if pending != nil { out.append((.pasteNotRun, phase)) }
                if lines >= CodebaseMeasures.bigPasteLines { out.append((.bigPaste, phase)) }
                pending = line.id
            case .run(_, let passed, let of):
                pending = nil
                failing = passed < of ? failing + 1 : 0
                if failing == 3 { out.append((.failingRuns, phase)) }
            default: break
            }
        }
        return out
    }

    /// Whether a gated probe may reach the voice: its bug found, its signal shown in its phase.
    func codebaseReady(after: String?, when: String?, phase: String) -> Bool {
        if let after, !codebaseFound.contains(after) { return false }
        if let when { return codebaseSignals().contains { $0.signal.rawValue == when && $0.phase == phase } }
        return true
    }

    /// Notes the watch items that have shown: by their own gate, by their signals in their phase, or by a run whose only failures
    /// in their phase were their wrong versions' tests.
    func noteCodebaseTraps(_ run: (RunResult, ProblemDossier)?) {
        guard let round = config.dossier.codebaseRound else { return }
        let signals = codebaseSignals()
        let failed = run.map { r -> [String: Set<String>] in
            let phase = Dictionary(r.1.tests.compactMap { t in t.stage.map { (t.id, $0) } }, uniquingKeysWith: { first, _ in first })
            return Dictionary(grouping: r.0.cases.filter { !$0.passed }.map(\.testID), by: { phase[$0] ?? "" }).mapValues(Set.init)
        } ?? [:]
        for w in round.dossier.watch where !codebaseShownTraps.contains(w.id) {
            var shown = false
            if w.after != nil || w.when != nil {
                shown = codebaseReady(after: w.after, when: w.when, phase: w.phase)
            } else {
                shown = (w.signals ?? []).contains { s in signals.contains { $0.signal.rawValue == s && $0.phase == w.phase } }
                let tests = Set((w.wrong ?? []).flatMap { round.wrongTests[$0] ?? [] })
                if let mine = failed[w.phase], !tests.isEmpty, !mine.isEmpty, mine.isSubset(of: tests) { shown = true }
            }
            if shown { codebaseShownTraps.insert(w.id) }
        }
    }

    /// The work log in a line or two: what they opened, asked, pasted and ran.
    func codebaseWorkSummary(clock: (TimeInterval) -> String) -> String {
        let now = elapsed
        func ago(_ line: CodebaseWorkLogLine) -> String { clock(max(0, now - (Double(line.at) / 1000 - codebaseOffset))) + " ago" }
        let opened = Array(Set(codebaseWork.compactMap { l -> String? in if case .open(let f) = l.action { f } else { nil } })).sorted()
        let prompts = codebaseWork.filter { if case .prompt = $0.action { true } else { false } }
        let pastes = codebaseWork.filter { if case .paste(_, _, let r) = $0.action { r != nil } else { false } }
        let runs = codebaseWork.filter { if case .run = $0.action { true } else { false } }
        var parts: [String] = []
        parts.append(opened.isEmpty ? "no file opened yet" : "opened \(opened.count) file\(opened.count == 1 ? "" : "s")")
        if config.dossier.codebaseRound?.withAI == true {
            parts.append(prompts.last.map { "\(prompts.count) prompt\(prompts.count == 1 ? "" : "s") to the assistant (last \(ago($0)))" } ?? "no prompt to the assistant yet")
            if let last = pastes.last, case .paste(let file, let lines, _) = last.action {
                let ranSince = runs.contains { $0.id > last.id }
                parts.append("\(pastes.count) paste\(pastes.count == 1 ? "" : "s") of its code (last: \(lines) lines into \(file), \(ago(last)), \(ranSince ? "run since" : "not run yet"))")
            }
        }
        if let last = runs.last, case .run(_, let passed, let of) = last.action {
            parts.append("\(runs.count) run\(runs.count == 1 ? "" : "s") (last: \(passed) of \(of) passed, \(ago(last)))")
        } else {
            parts.append("no run yet")
        }
        return "Work log: " + parts.joined(separator: "; ") + "."
    }

    /// The new work log lines for the thinker, once each.
    func codebaseWorkForThinker() -> [(at: TimeInterval, line: String)] {
        guard config.dossier.isCodebaseRound else { return [] }
        let new = codebaseWork.dropFirst(codebaseWorkToldThinker)
        codebaseWorkToldThinker = codebaseWork.count
        return new.compactMap { l in
            let text: String
            switch l.action {
            case .say: return nil
            case .open(let file): text = "opened \(file)"
            case .prompt(let model, let words): text = "prompt (\(model.rawValue), \(words) words): \(codebasePrompts[l.id] ?? "")"
            case .reply(let prompt, let lines, let codeLines): text = "reply to \(prompt): \(lines) lines, \(codeLines) of code"
            case .copy(let reply, let block, let lines): text = "copied block \(block + 1) of reply \(reply), \(lines) lines"
            case .paste(let file, let lines, let reply): text = "pasted \(lines) lines into \(file)" + (reply.map { " from reply \($0)" } ?? ", not the assistant's")
            case .edit(let file, let added, let removed): text = "edited \(file): +\(added) -\(removed)"
            case .rename(let file, let to): text = "renamed \(file) to \(to)"
            case .run(let phase, let passed, let of):
                // Why the rest failed, as the room tells the person: a wrong answer is never read as a speed problem.
                text = "ran (newest phase \(phase)): \(passed)/\(of) passed" + (l.failed.map { "; failed: \($0.text)" } ?? "")
            case .phaseOpened(let phase): text = "phase opened: \(phase)"
            case .modelSwitched(let to): text = "switched the assistant to \(to.rawValue)"
            case .lookup(let prompt, let tool, let target, let results):
                text = "for prompt \(prompt), \(CodebaseLookup.compact(tool: tool, target: target, results: results))"
            case .attach(let prompt, let what, let target, let lines):
                text = "for prompt \(prompt), \(CodebaseAttached.compact(what: what, target: target, lines: lines))"
            }
            return (max(0, Double(l.at) / 1000 - codebaseOffset), "Work \(l.id): \(text)")
        }
    }

    /// A run as the voice reads it: only the examples' cases, as the room shows them. A hidden test's id names the edge it checks.
    func codebaseShownRun(_ result: RunResult?) -> RunResult? {
        guard config.dossier.isCodebaseRound, var shown = result else { return result }
        shown.cases = shown.cases.filter(\.visible)
        return shown
    }

    /// A run with every hidden test's id, values and output taken out: "a hidden test of fix", passed or failed.
    public static func codebaseAnonymous(_ result: RunResult, in dossier: ProblemDossier) -> RunResult {
        let phase = Dictionary(dossier.tests.compactMap { t in t.stage.map { (t.id, $0) } }, uniquingKeysWith: { first, _ in first })
        var out = result
        var n: [String: Int] = [:]
        for i in out.cases.indices where !out.cases[i].visible {
            let p = phase[out.cases[i].testID] ?? "?"
            n[p, default: 0] += 1
            out.cases[i].testID = "a hidden test of \(p) (\(n[p]!))"
            out.cases[i].args = []
            out.cases[i].expected = .null
            out.cases[i].actual = nil
            out.cases[i].error = out.cases[i].error == nil ? nil : "an error"
            out.cases[i].stdout = ""
        }
        return out
    }

    /// "fix 18/22, build 4/9", in the question's order.
    static func codebaseTally(_ result: RunResult, in dossier: ProblemDossier, order: [CodebasePhase]) -> String? {
        let tallies = Dictionary(result.phaseTallies(in: dossier).map { ($0.stage, $0) }, uniquingKeysWith: { first, _ in first })
        let parts = order.compactMap { p in tallies[p.id].map { "\(p.title) \($0.passed)/\($0.total)" } }
        return parts.isEmpty ? nil : parts.joined(separator: ", ")
    }

    static func shortened(_ text: String, words: Int) -> String {
        let all = text.split(whereSeparator: \.isWhitespace)
        return all.count <= words ? all.joined(separator: " ") : all.prefix(words).joined(separator: " ") + " …"
    }
}
