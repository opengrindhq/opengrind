import Foundation
import Testing
@testable import OpenGrindCore

/// A proposed schedule for the thinker, measured on the first recorded interview before anything is
/// built. Dialogue phases keep today's rule; in a working phase (`.coding`: coding, building, the
/// high-level design) the thinker no longer runs 20 s after the last edit or at least every
/// minute, and wakes only on a test run, a phase change, a stall, a candidate turn that asks a
/// direct question or says they are done, a settled board, and a heartbeat (`codingPeriod`, here
/// 2 minutes since the previous run). Same replay, token model and history as
/// `ThinkerCadenceReplayTests` and `ThinkerHistoryReplayTests` (log + latest notebook).
///
/// Not replayed: stalls (the session had none) and a "quiet run" whose result changed (it doesn't
/// exist yet); `quietEvery` stands in for it as one extra run every so often in a working phase.
@Suite struct ThinkerWakeReplayTests {
    typealias Replay = ThinkerCadenceReplayTests
    typealias Session = RecordedInterview1

    struct Proposal {
        var heartbeat: TimeInterval = 120
        /// Edits outside a working phase still run the thinker after 20 s of quiet, as today.
        var editsInDialogue = true
        /// One extra run this often in a working phase (sensitivity for the quiet run).
        var quietEvery: TimeInterval?
        var working: Set<Phase> = [.coding]
    }

    /// The session's triggers, plus which candidate turns wake the thinker in a working phase and
    /// when the candidate's drawing settled on the whiteboard.
    struct Wake {
        var t: Replay.Triggers
        var waking: [TimeInterval]
        var boards: [TimeInterval] = []

        func repeated(toMinutes minutes: Double) -> Wake {
            let total = minutes * 60
            var out = Wake(t: t.repeated(toMinutes: minutes), waking: [], boards: [])
            var offset = 0.0
            while offset < total {
                out.waking += waking.map { $0 + offset }.filter { $0 <= total }
                out.boards += boards.map { $0 + offset }.filter { $0 <= total }
                offset += t.end
            }
            return out
        }
    }

    /// The coding-phase turns of the session that ask the interviewer a direct question or say the
    /// code is done (classified by hand from its transcript: two questions to the interviewer, one
    /// "it works"). The other 20 of its 23 coding-phase turns were answers, acknowledgements and
    /// narration of the code being written.
    static let wakingTurns: [TimeInterval] = [348.32, 513.42, 518.78]

    static let session = Wake(t: .session, waking: wakingTurns)

    /// `Replay.replay`, plus the whiteboard and the proposal. `proposal == nil` is today's schedule.
    static func replay(_ w: Wake, _ proposal: Proposal?) -> [(at: TimeInterval, reasons: [ThinkerUpdate.Reason])] {
        enum Kind { case turn, code, test, phase(Phase), board, quiet }
        let t = w.t
        var schedule = ThinkerSchedule()
        if let p = proposal { schedule.codingPeriod = p.heartbeat }
        var events: [(at: TimeInterval, kind: Kind)] = t.turns.map { ($0, .turn) } + t.codes.map { ($0.at, .code) }
            + t.tests.map { ($0, .test) } + t.phases.map { ($0.at, .phase($0.to)) } + w.boards.map { ($0, .board) }
        if let p = proposal, let every = p.quietEvery {
            for (i, mark) in t.phases.enumerated() where p.working.contains(mark.to) {
                let until = i + 1 < t.phases.count ? t.phases[i + 1].at : t.end
                var at = mark.at + every
                while at < until { events.append((at, .quiet)); at += every }
            }
        }
        events = events.enumerated().sorted { ($0.element.at, $0.offset) < ($1.element.at, $1.offset) }.map(\.element)
        let waking = Set(w.waking)
        var cadence = ThinkerCadence(schedule: schedule)
        var phase = Phase.clarify
        var codeVersion = 0, codeSent = 0, boardVersion = 0, boardSent = 0
        var busyUntil: TimeInterval?
        var runs: [(at: TimeInterval, reasons: [ThinkerUpdate.Reason])] = []
        func check(_ now: TimeInterval) {
            if let b = busyUntil, now >= b { busyUntil = nil }
            let decision = cadence.check(at: now, inFlight: busyUntil != nil, phase: phase,
                                         codeUnsent: codeVersion != codeSent, boardUnsent: boardVersion != boardSent)
            if case .run(let reasons) = decision {
                runs.append((now, reasons))
                busyUntil = now + Replay.runSeconds
                codeSent = codeVersion
                boardSent = boardVersion
            }
        }
        let working = { (p: Proposal) in p.working.contains(phase) }
        let tick = EngineSettings().tickInterval
        var next = 0
        var i = 0
        while Double(i) * tick <= t.end {
            let now = Double(i) * tick
            while next < events.count && events[next].at <= now {
                let e = events[next]
                next += 1
                switch e.kind {
                case .turn:
                    if let p = proposal, working(p), !waking.contains(e.at) { break }
                    cadence.request(.candidateTurn, at: e.at, delay: schedule.turnDebounce)
                case .code:
                    codeVersion += 1
                    if let p = proposal, working(p) || !p.editsInDialogue { break }
                    _ = cadence.codeChanged(at: e.at)
                case .test:
                    cadence.request(.testRun, at: e.at, delay: 0)
                    check(e.at)
                case .phase(let p):
                    phase = p
                    if [.coding, .testing, .followUps].contains(p) {
                        cadence.request(.phaseChange, at: e.at, delay: schedule.turnDebounce)
                    }
                case .board:
                    boardVersion += 1
                    _ = cadence.boardChanged(at: e.at)
                case .quiet:
                    cadence.request(.codeChanged, at: e.at, delay: 0)
                }
            }
            check(now)
            i += 1
        }
        return runs
    }

    struct Row {
        var runs: Int, usd: Double, longRuns: Int, longUSD: Double
        var lagMedian: Double, lagMax: Double, unseenP90: Double, unseenMax: Double
        var workingLagMedian: Double, workingLagMax: Double
    }

    /// The figures of the tables in docs/mac/modules/core.md § The thinker's cadence, under the
    /// chosen history (log + latest notebook, `HistoryModel.stateless`).
    static func row(_ w: Wake, _ p: Proposal?, outputScale: Double = 1) -> Row {
        let m = Replay.HistoryModel.session
        let price = SessionPrices.sonnet
        let starts = replay(w, p).map(\.at)
        let long = w.repeated(toMinutes: 45)
        let longStarts = replay(long, p).map(\.at)
        let turns = w.t.turns
        let lag = Replay.notesLag(starts, turns)
        let behind = Replay.unseen(starts, turns)
        let (from, to) = (w.t.phases.first { $0.to == .coding }!.at, w.t.phases.first { $0.to > .coding }!.at)
        let workingLag = Replay.notesLag(starts, turns).enumerated().filter { k, _ in turns[k] > from && turns[k] < to }.map(\.element)
        return Row(
            runs: starts.count, usd: m.estimate(.stateless, starts, w.t, price: price, outputScale: outputScale).usd,
            longRuns: longStarts.count, longUSD: m.estimate(.stateless, longStarts, long.t, price: price, outputScale: outputScale).usd,
            lagMedian: Replay.percentile(lag, 0.5), lagMax: lag.max()!,
            unseenP90: Replay.percentile(behind, 0.9), unseenMax: behind.max()!,
            workingLagMedian: Replay.percentile(workingLag, 0.5), workingLagMax: workingLag.max()!)
    }

    @Test func todayIsReproduced() {
        // Without the whiteboard, this replay is `Replay.replay`.
        let mine = Self.replay(Self.session, nil).map(\.at)
        #expect(mine == Replay.replay(.session, ThinkerSchedule()).map(\.at))
        let r = Self.row(Self.session, nil)
        #expect(r.runs == 41 && r.longRuns == 128)
        #expect(abs(r.usd - 0.58) < 0.005 && abs(r.longUSD - 1.95) < 0.005, "\(r.usd) \(r.longUSD)")
    }

    @Test func theProposalOnTheFirstInterview() {
        let r = Self.row(Self.session, Proposal())
        #expect(r.runs == 32 && r.longRuns == 101, "\(r.runs) \(r.longRuns)")
        #expect(abs(r.usd - 0.46) < 0.005 && abs(r.longUSD - 1.56) < 0.005, "\(r.usd) \(r.longUSD)")
    }

    /// The numbers reported for the proposal (printed; run with `--filter ThinkerWakeReplayTests`).
    @Test func proposalTable() {
        let coding = Self.session.t.turns.filter { $0 > 271.66 && $0 < 532.52 }
        var all = Self.session
        all.waking = coding
        var none = Self.session
        none.waking = []
        var noDialogueEdits = Proposal()
        noDialogueEdits.editsInDialogue = false
        var rows: [(String, Wake, Proposal?)] = [
            ("today (20 s)", Self.session, nil),
            ("proposal: 3 waking turns", Self.session, Proposal()),
            ("proposal: no coding turn wakes", none, Proposal()),
            ("proposal: every coding turn wakes", all, Proposal()),
            ("proposal, no edit runs anywhere", Self.session, noDialogueEdits),
        ]
        for n in [1.0, 2, 5] {
            var p = Proposal()
            p.quietEvery = n * 60
            rows.append((String(format: "proposal + quiet run every %.0f min", n), Self.session, p))
        }
        for (name, w, p) in rows {
            let r = Self.row(w, p)
            print(String(format: "%-38@ session %2d runs $%.3f | 45 min %3d runs $%.3f | turn in notes median %4.1f max %5.1f s"
                         + " (coding turns: median %5.1f max %5.1f) | unseen at reply p90 %4.1f max %5.1f s",
                         name as NSString, r.runs, r.usd, r.longRuns, r.longUSD, r.lagMedian, r.lagMax,
                         r.workingLagMedian, r.workingLagMax, r.unseenP90, r.unseenMax))
        }
        // Where the runs go: by the phase they start in, and why.
        for (name, p) in [("today", nil), ("proposal", Proposal())] as [(String, Proposal?)] {
            let runs = Self.replay(Self.session, p)
            let inCoding = runs.filter { $0.at > 271.66 && $0.at < 532.52 }
            var why: [String: Int] = [:]
            for r in inCoding { for reason in r.reasons { why[reason.rawValue, default: 0] += 1 } }
            print("\(name): \(runs.count) runs, \(inCoding.count) in coding, reasons there \(why.sorted { $0.key < $1.key })")
        }
        // Patch notes on top: output = thinking + notebook, the notebook part scaled by the share
        // of its characters a section-level patch writes (measured outside the repo).
        let m = Replay.HistoryModel.session
        for written in [1.0, 0.905, 0.863, 0.774] {
            let scale = (m.thinking + m.text * written) / (m.thinking + m.text)
            let today = Self.row(Self.session, nil, outputScale: scale)
            let proposal = Self.row(Self.session, Proposal(), outputScale: scale)
            print(String(format: "patch writes %.1f%% of the notebook (output ×%.3f): 45 min today $%.3f, with the proposal $%.3f",
                         written * 100, scale, today.longUSD, proposal.longUSD))
        }
        let e = m.estimate(.stateless, Self.replay(Self.session.repeated(toMinutes: 45), nil).map(\.at),
                           Self.session.repeated(toMinutes: 45).t, price: SessionPrices.sonnet)
        print(String(format: "today 45 min output $%.3f of $%.3f; thinking %.0f + notebook %.0f tokens a run", e.output * 10 / 1e6, e.usd, m.thinking, m.text))
    }
}

/// The same comparison on saved sessions, read at run time and never copied: runs only with
/// `OPENGRIND_THINKER_SESSIONS` pointing at a sessions folder, and `OPENGRIND_THINKER_SESSION`
/// naming the folders to replay (comma-separated). A candidate turn wakes the thinker in a working
/// phase if it ends in a question mark or says the code is done; a board change counts as the
/// candidate's unless the interviewer drew in the 3 s before it.
@Suite struct ThinkerWakeSavedSessionTests {
    typealias Replay = ThinkerCadenceReplayTests
    typealias Wake = ThinkerWakeReplayTests

    static let doneWords = ["should work", "i'm done", "i am done", "that's it", "finished", "done coding", "it's done", "this works"]

    struct Loaded {
        var wake: Wake.Wake
        var allBoards: [TimeInterval]
        var runStarts: [TimeInterval]
        var thinkerUSD: Double
        var thinkerOutput: Double
    }

    static func load(_ dir: URL) throws -> Loaded {
        let text = try String(contentsOf: dir.appendingPathComponent("events.jsonl"), encoding: .utf8)
        var turns: [TimeInterval] = [], waking: [TimeInterval] = [], codes: [(at: TimeInterval, characters: Int)] = []
        var tests: [TimeInterval] = [], phases: [(at: TimeInterval, to: Phase)] = [], lines: [(at: TimeInterval, characters: Int)] = []
        var boards: [TimeInterval] = [], allBoards: [TimeInterval] = [], drew: [TimeInterval] = []
        var starts: [TimeInterval] = [], usd = 0.0, output = 0.0, end = 0.0
        var phase = Phase.notStarted
        let price = SessionPrices.sonnet
        for line in text.split(separator: "\n") {
            guard let e = try? JSONSerialization.jsonObject(with: Data(line.utf8)) as? [String: Any],
                  let t = e["t"] as? Double, let kind = e["kind"] as? [String: Any], let (name, body) = kind.first else { continue }
            let b = body as? [String: Any] ?? [:]
            end = max(end, t)
            switch name {
            case "transcript":
                let entry = b["entry"] as? [String: Any] ?? [:]
                let said = entry["text"] as? String ?? ""
                lines.append((t, said.count))
                if entry["speaker"] as? String == "candidate" {
                    turns.append(t)
                    let lower = said.lowercased()
                    if phase == .coding && (said.trimmingCharacters(in: .whitespaces).hasSuffix("?") || doneWords.contains { lower.contains($0) }) {
                        waking.append(t)
                    }
                }
            case "code": codes.append((t, (b["text"] as? String ?? "").count))
            case "testRun": tests.append(t)
            case "phaseChanged":
                if let to = (b["to"] as? String).flatMap(Phase.init(rawValue:)), to != .intro, to != .ended {
                    phases.append((t, to)); phase = to
                }
            case "interviewerDrew": drew.append(t)
            case "boardChanged":
                allBoards.append(t)
                if !drew.contains(where: { $0 <= t && t - $0 < 3 }) { boards.append(t) }
            case "modelCall" where b["purpose"] as? String == "thinker":
                let u = b["usage"] as? [String: Any] ?? [:]
                func n(_ k: String) -> Double { Double(u[k] as? Int ?? 0) }
                starts.append(t - (b["totalTime"] as? Double ?? 0))
                usd += (n("cacheReadTokens") * price.cacheReadMultiplier + n("cacheWriteTokens") * price.cacheWriteMultiplier
                        + n("inputTokens")) * price.inputPerMTok / 1e6 + n("outputTokens") * price.outputPerMTok / 1e6
                output += n("outputTokens")
            default: break
            }
        }
        let triggers = Replay.Triggers(turns: turns, codes: codes, tests: tests, phases: phases, lines: lines, end: end)
        return Loaded(wake: .init(t: triggers, waking: waking, boards: boards), allBoards: allBoards,
                      runStarts: starts, thinkerUSD: usd, thinkerOutput: output)
    }

    static var root: String? { ProcessInfo.processInfo.environment["OPENGRIND_THINKER_SESSIONS"] }

    @Test(.enabled(if: root != nil)) func savedSessions() throws {
        let root = URL(fileURLWithPath: Self.root!)
        // The extraction reproduces the fixture from the first interview's log.
        if let first = try? Self.load(root.appendingPathComponent("2026-10-30-0516-best-time-to-buy-and-sell-stock-a4b7e0")) {
            let t = first.wake.t
            #expect(t.turns.count == RecordedInterview1.candidateTurns.count)
            print("first interview: turns \(t.turns.count) vs \(RecordedInterview1.candidateTurns.count), max turn error",
                  zip(t.turns, RecordedInterview1.candidateTurns).map { abs($0 - $1) }.max() ?? -1,
                  "| lines \(t.lines.count) vs \(RecordedInterview1.finishedLines.count) | codes \(t.codes.count) vs \(RecordedInterview1.codeSnapshots.count)",
                  "| waking \(first.wake.waking) vs \(ThinkerWakeReplayTests.wakingTurns)")
        }
        let names = (ProcessInfo.processInfo.environment["OPENGRIND_THINKER_SESSION"] ?? "").split(separator: ",").map(String.init)
        for name in names {
            let s = try Self.load(root.appendingPathComponent(name))
            let w = s.wake
            var allBoards = w
            allBoards.boards = s.allBoards
            let today = Wake.replay(w, nil).count
            let todayAllBoards = Wake.replay(allBoards, nil).count
            let proposal = Wake.replay(w, Wake.Proposal()).count
            var none = w
            none.waking = []
            var all = w
            if let from = w.t.phases.first(where: { $0.to == .coding })?.at {
                let to = w.t.phases.first { $0.to > .coding }?.at ?? w.t.end
                all.waking = w.t.turns.filter { $0 > from && $0 < to }
            }
            let lower = Wake.replay(none, Wake.Proposal()).count, upper = Wake.replay(all, Wake.Proposal()).count
            var rows = ""
            for n in [1.0, 2, 5] {
                var p = Wake.Proposal()
                p.quietEvery = n * 60
                rows += String(format: " quiet/%.0fmin %d", n, Wake.replay(w, p).count)
            }
            let perRun = s.thinkerUSD / Double(s.runStarts.count)
            // 45 minutes at this session's pace, and how long a working-phase turn waits for notes.
            let long = w.repeated(toMinutes: 45)
            let longToday = Wake.replay(long, nil).count, longProposal = Wake.replay(long, Wake.Proposal()).count
            if let from = w.t.phases.first(where: { $0.to == .coding })?.at {
                let to = w.t.phases.first { $0.to > .coding }?.at ?? w.t.end
                let turns = w.t.turns
                func lag(_ p: Wake.Proposal?) -> (Double, Double) {
                    let l = Replay.notesLag(Wake.replay(w, p).map(\.at), turns).enumerated()
                        .filter { k, _ in turns[k] > from && turns[k] < to }.map(\.element)
                    return l.isEmpty ? (.nan, .nan) : (Replay.percentile(l, 0.5), l.max()!)
                }
                let (a, b) = lag(nil), (c, d) = lag(Wake.Proposal())
                print(String(format: "%@: 45 min today %d runs ($%.3f at the real cost a run), proposal %d ($%.3f) | working-phase turn in notes: today median %.1f max %.1f s, proposal median %.1f max %.1f s",
                             name as NSString, longToday, perRun * Double(longToday), longProposal, perRun * Double(longProposal), a, b, c, d))
            }
            let codingSeconds: Double = {
                guard let from = w.t.phases.first(where: { $0.to == .coding })?.at else { return 0 }
                return (w.t.phases.first { $0.to > .coding }?.at ?? w.t.end) - from
            }()
            print(String(format: "%@: %.1f min (working phase %.1f min), %d candidate turns (%d waking in it), %d boards (%d the candidate's) | real %d runs $%.3f ($%.4f a run)"
                         + " | replay today %d (all boards %d) | proposal %d (no turn wakes %d, every working turn %d)%@"
                         + " | at the real cost a run: today $%.3f, proposal $%.3f",
                         name as NSString, w.t.end / 60, codingSeconds / 60, w.t.turns.count, w.waking.count, s.allBoards.count, w.boards.count,
                         s.runStarts.count, s.thinkerUSD, perRun, today, todayAllBoards, proposal, lower, upper, rows as NSString,
                         perRun * Double(today), perRun * Double(proposal)))
        }
    }
}
