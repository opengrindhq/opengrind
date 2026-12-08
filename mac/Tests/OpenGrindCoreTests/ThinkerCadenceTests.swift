import Foundation
import Testing
@testable import OpenGrindCore

@Suite struct ThinkerCadenceTests {
    var schedule = ThinkerSchedule()

    @Test func turnsWaitForTheIntervalExceptTheFirst() {
        var c = ThinkerCadence(schedule: schedule)
        c.request(.candidateTurn, at: 10, delay: 1)
        #expect(c.check(at: 10.5, inFlight: false, phase: .clarify, codeUnsent: false) == .wait(until: 11))
        #expect(c.check(at: 11, inFlight: false, phase: .clarify, codeUnsent: false) == .run([.candidateTurn]))
        // The next turn's run waits until 20 s after the previous run started.
        c.request(.candidateTurn, at: 15, delay: 1)
        #expect(c.check(at: 16, inFlight: false, phase: .clarify, codeUnsent: false) == .wait(until: 31))
        // Another turn meanwhile goes in the same run.
        c.request(.candidateTurn, at: 25, delay: 1)
        #expect(c.check(at: 30.9, inFlight: false, phase: .clarify, codeUnsent: false) == .wait(until: 31))
        #expect(c.check(at: 31, inFlight: false, phase: .clarify, codeUnsent: false) == .run([.candidateTurn]))
    }

    @Test func testRunsPhaseChangesAndStallsArentHeld() {
        for (reason, delay) in [(ThinkerUpdate.Reason.testRun, 0.0), (.phaseChange, 1), (.stall, 0)] {
            var c = ThinkerCadence(schedule: schedule)
            c.request(.candidateTurn, at: 10, delay: 1)
            _ = c.check(at: 11, inFlight: false, phase: .approach, codeUnsent: false)
            c.request(.candidateTurn, at: 13, delay: 1)
            #expect(c.check(at: 14, inFlight: false, phase: .approach, codeUnsent: false) == .wait(until: 31))
            c.request(reason, at: 15, delay: delay)
            // The waiting turn goes with it.
            #expect(c.check(at: 15 + delay, inFlight: false, phase: .approach, codeUnsent: false)
                == .run([.candidateTurn, reason]), "\(reason)")
        }
    }

    /// A Codebase interview's floor: every request but a stall waits for it, and they go out together.
    @Test func codebaseFloorHoldsEverythingButAStall() {
        var codebase = schedule
        codebase.codebaseInterview()
        var c = ThinkerCadence(schedule: codebase)
        c.request(.testRun, at: 10, delay: 0)
        #expect(c.check(at: 10, inFlight: false, phase: .coding, codeUnsent: false) == .run([.testRun]))
        c.request(.candidateTurn, at: 20, delay: 1)
        c.request(.testRun, at: 30, delay: 0)
        c.request(.codeChanged, at: 40, delay: 1)
        #expect(c.check(at: 41, inFlight: false, phase: .coding, codeUnsent: false) == .wait(until: 100))
        #expect(c.check(at: 100, inFlight: false, phase: .coding, codeUnsent: false) == .run([.candidateTurn, .testRun, .codeChanged]))
        // No periodic run before three minutes.
        #expect(c.check(at: 200, inFlight: false, phase: .coding, codeUnsent: false) == .idle)
        #expect(c.check(at: 280, inFlight: false, phase: .coding, codeUnsent: false) == .run([.periodic]))
        c.request(.stall, at: 290, delay: 0)
        #expect(c.check(at: 290, inFlight: false, phase: .coding, codeUnsent: false) == .run([.stall]))
    }

    @Test func oneRunInFlightAndEditsAfterQuiet() {
        var c = ThinkerCadence(schedule: schedule)
        c.request(.testRun, at: 5, delay: 0)
        #expect(c.check(at: 5, inFlight: true, phase: .coding, codeUnsent: false) == .idle)
        #expect(c.check(at: 9, inFlight: false, phase: .coding, codeUnsent: false) == .run([.testRun]))
        #expect(c.codeChanged(at: 10) == 30)
        #expect(c.check(at: 29, inFlight: false, phase: .coding, codeUnsent: true) == .idle)
        #expect(c.check(at: 30, inFlight: false, phase: .coding, codeUnsent: true) == .run([.codeChanged]))
        // Coding runs at least every 60 s.
        #expect(c.check(at: 89, inFlight: false, phase: .coding, codeUnsent: false) == .idle)
        #expect(c.check(at: 90, inFlight: false, phase: .coding, codeUnsent: false) == .run([.periodic]))
    }
}

@Suite(.serialized) struct EngineThinkerCadenceTests {
    @Test func aTurnWaitsForTheIntervalAndATestRunDoesnt() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true)
        try await h.startThroughIntro()
        try await h.typed("Can the list be empty?", replies: "No, there's at least one value.")
        try await h.advance(by: 1.25)
        try await eventually("the first turn's run, at once") { h.thinker.requestCount == 1 }
        try await eventually { await h.engine.thinkerTask == nil }

        try await h.typed("And can k be negative?", replies: "No, k is at least zero.")
        try await h.advance(by: 10, step: 0.5)
        await settle()  // quiet: no thinker run before 20 s
        #expect(h.thinker.requestCount == 1, "a turn's run waits until 20 s after the previous run")
        try await h.advance(by: 10, step: 0.5)
        try await eventually("20 s after the first") { h.thinker.requestCount == 2 }
        try await eventually { await h.engine.thinkerTask == nil }

        await h.engine.codeChanged(Fixtures.solution)
        await h.engine.runTests()
        try await eventually("a test run's, at once") { h.thinker.requestCount == 3 }
    }
}

/// The measurement behind `ThinkerSchedule.minTurnInterval` (docs/mac/modules/core.md § The thinker's
/// cadence): the first recorded interview's thinker triggers (RecordedInterview1Thinker.swift) replayed
/// through `ThinkerCadence` on the engine's tick, each run taking the session's median 6.3 s, and
/// priced with a token model fitted to the session's own 67 calls. No API involved.
@Suite struct ThinkerCadenceReplayTests {
    typealias Session = RecordedInterview1

    struct Triggers {
        var turns: [TimeInterval]
        var codes: [(at: TimeInterval, characters: Int)]
        var tests: [TimeInterval]
        var phases: [(at: TimeInterval, to: Phase)]
        var lines: [(at: TimeInterval, characters: Int)]
        var end: TimeInterval

        static let session = Triggers(
            turns: Session.candidateTurns, codes: Session.codeSnapshots, tests: Session.testRuns,
            phases: Session.phaseChanges, lines: Session.finishedLines, end: Session.end)

        /// The session played back to back until `minutes` have passed: an interview of that
        /// length at the session's pace.
        func repeated(toMinutes minutes: Double) -> Triggers {
            let total = minutes * 60
            var out = Triggers(turns: [], codes: [], tests: [], phases: [], lines: [], end: total)
            var offset = 0.0
            while offset < total {
                out.turns += turns.map { $0 + offset }.filter { $0 <= total }
                out.codes += codes.map { ($0.at + offset, $0.characters) }.filter { $0.0 <= total }
                out.tests += tests.map { $0 + offset }.filter { $0 <= total }
                out.phases += phases.map { ($0.at + offset, $0.to) }.filter { $0.0 <= total }
                out.lines += lines.map { ($0.at + offset, $0.characters) }.filter { $0.0 <= total }
                offset += end
            }
            return out
        }
    }

    static let runSeconds: TimeInterval = {
        let s = Session.thinkerRuns.map(\.seconds).sorted()
        return (s[s.count / 2 - 1] + s[s.count / 2]) / 2
    }()

    /// When the thinker would have started, and why, as the engine drives `ThinkerCadence`:
    /// requests at the triggers' times, a check on every tick, one run in flight.
    static func replay(_ t: Triggers, _ schedule: ThinkerSchedule) -> [(at: TimeInterval, reasons: [ThinkerUpdate.Reason])] {
        enum Kind { case turn, code, test, phase(Phase) }
        var events: [(at: TimeInterval, kind: Kind)] = t.turns.map { ($0, .turn) } + t.codes.map { ($0.at, .code) }
            + t.tests.map { ($0, .test) } + t.phases.map { ($0.at, .phase($0.to)) }
        events = events.enumerated().sorted { ($0.element.at, $0.offset) < ($1.element.at, $1.offset) }.map(\.element)
        var cadence = ThinkerCadence(schedule: schedule)
        var phase = Phase.clarify
        var codeVersion = 0, codeSent = 0
        var busyUntil: TimeInterval?
        var runs: [(at: TimeInterval, reasons: [ThinkerUpdate.Reason])] = []
        func check(_ now: TimeInterval) {
            if let b = busyUntil, now >= b { busyUntil = nil }
            let decision = cadence.check(at: now, inFlight: busyUntil != nil, phase: phase, codeUnsent: codeVersion != codeSent)
            if case .run(let reasons) = decision {
                runs.append((now, reasons))
                busyUntil = now + runSeconds
                codeSent = codeVersion
            }
        }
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
                    cadence.request(.candidateTurn, at: e.at, delay: schedule.turnDebounce)
                case .code:
                    codeVersion += 1
                    _ = cadence.codeChanged(at: e.at)
                case .test:
                    cadence.request(.testRun, at: e.at, delay: 0)
                    check(e.at)
                case .phase(let p):
                    phase = p
                    if [.coding, .testing, .followUps].contains(p) {
                        cadence.request(.phaseChange, at: e.at, delay: schedule.turnDebounce)
                    }
                }
            }
            check(now)
            i += 1
        }
        return runs
    }

    /// The thinker's tokens, fitted to the session. Its history is append-only, so each call reads
    /// everything before it from the cache and writes its own update plus the previous notebook
    /// (kept with its thinking). The update is a fixed `header` plus the lines finished and the
    /// code changed since the previous call.
    struct TokenModel {
        var firstWrite: Double
        var output: Double
        var header: Double

        static func content(_ t: Triggers, after a: TimeInterval, through b: TimeInterval) -> Double {
            let lines = t.lines.filter { $0.at > a && $0.at <= b }.reduce(0) { $0 + Double($1.characters) } / 4
            let code = t.codes.last { $0.at > a && $0.at <= b }.map { Double($0.characters) / 3.5 } ?? 0
            return lines + code
        }

        static let fitted: TokenModel = {
            let runs = Session.thinkerRuns
            let n = Double(runs.count)
            let output = Double(runs.map(\.output).reduce(0, +)) / n
            let firstWrite = Double(runs[0].cacheWrite)
            let writes = Double(runs.map(\.cacheWrite).reduce(0, +))
            let content = zip(runs, runs.dropFirst()).reduce(0.0) {
                $0 + Self.content(.session, after: $1.0.start, through: $1.1.start)
            }
            return TokenModel(firstWrite: firstWrite, output: output,
                              header: (writes - firstWrite - (n - 1) * output - content) / (n - 1))
        }()

        struct Estimate {
            var usd: Double
            var cacheRead: Double
            var finalContext: Double
            /// Calls whose prompt is over 100K tokens (counted, not repriced, as `UsageLedger` does).
            /// Only Haiku 5.5 is priced higher there: the pricing page of 30 Oct 2026 gives Sonnet
            /// 5.5 one rate across its 1M window. Still a measure of how large the prompt gets.
            var overStandardTier: Int
            /// Tokens written to the cache, sent uncached and generated (filled in by `HistoryModel`).
            var cacheWrite = 0.0, uncached = 0.0, output = 0.0
        }

        func estimate(_ starts: [TimeInterval], _ t: Triggers) -> Estimate {
            let price = SessionPrices.sonnet
            var context = 0.0, read = 0.0, write = 0.0, over = 0
            for (i, s) in starts.enumerated() {
                let w = i == 0 ? firstWrite : output + header + Self.content(t, after: starts[i - 1], through: s)
                if context + w + 4 > Double(Pricing.standardContextLimit) { over += 1 }
                read += context
                write += w
                context += w
            }
            let n = Double(starts.count)
            let usd = (read * price.cacheReadMultiplier + write * price.cacheWriteMultiplier + 4 * n) * price.inputPerMTok / 1e6
                + n * output * price.outputPerMTok / 1e6
            return Estimate(usd: usd, cacheRead: read, finalContext: context, overStandardTier: over)
        }
    }

    /// What each design for the thinker's history would send per run (amendment of
    /// 30 Oct 2026), from the fitted pieces above plus the session's own notebooks
    /// (`RecordedInterview1.notebooks`). Prose is 4 characters a token and code 3.5, as above.
    struct HistoryModel {
        enum Design: Hashable, CustomStringConvertible {
            /// Before: one conversation, every reply replayed with its thinking.
            case replayed
            /// (b) One conversation, every reply replayed as its text, the thinking dropped.
            case textOnly
            /// (b) One conversation, every earlier reply replayed as its summary; the latest
            /// notebook in full after the breakpoint.
            case summaries
            /// (c) As before until a prompt would pass `at` tokens, then a fresh conversation
            /// whose first message is the log so far, the latest notebook and the code.
            case compacted(at: Double)
            /// (a) Chosen: no conversation. The cached log, then the state with the latest notebook.
            case stateless

            var description: String {
                switch self {
                case .replayed: "replayed, with thinking (before)"
                case .textOnly: "(b) replies replayed without thinking"
                case .summaries: "(b) replies replayed as summaries"
                case .compacted(let at): "(c) compacted past \(Int(at / 1000))K"
                case .stateless: "(a) stateless: log + latest notebook"
                }
            }
        }

        var fitted: TokenModel
        /// From output = thinking + characters / charactersPerToken over the session's 67 replies.
        var charactersPerToken: Double
        var thinking: Double
        /// A notebook replayed as text; carried forward without its evidence and clarifications;
        /// its summary alone.
        var text: Double
        var carried: Double
        var summary: Double
        /// Evidence and clarifications as log lines, per second of interview.
        var notesPerSecond: Double
        /// The system prompt: the first call's write less its update.
        var system: Double

        /// "[12:34] Interviewer: " in front of each logged line, and a log block's heading.
        static let perLine = 5.0
        static let blockHeading = 9.0
        /// "[0:42] Evidence you recorded (communication, positive): " and " Quote: \"…\"".
        static let noteLabelCharacters = 65.0

        static let session: HistoryModel = {
            let fitted = TokenModel.fitted
            let pairs = zip(Session.thinkerRuns.map { Double($0.output) }, Session.notebooks.map { Double($0.characters) })
            let n = Double(Session.notebooks.count)
            let meanOut = pairs.reduce(0) { $0 + $1.0 } / n, meanChars = pairs.reduce(0) { $0 + $1.1 } / n
            let slope = pairs.reduce(0) { $0 + ($1.1 - meanChars) * ($1.0 - meanOut) }
                / pairs.reduce(0) { $0 + ($1.1 - meanChars) * ($1.1 - meanChars) }
            let rate = 1 / slope
            func mean(_ f: ((characters: Int, withoutNotes: Int, notes: Int, noteCharacters: Int, summary: Int)) -> Int) -> Double {
                Double(Session.notebooks.map(f).reduce(0, +)) / n
            }
            let notes = Session.notebooks.reduce(0.0) {
                $0 + Double($1.noteCharacters) + Double($1.notes) * noteLabelCharacters
            }
            let firstUpdate = fitted.header + TokenModel.content(.session, after: -.infinity, through: Session.thinkerRuns[0].start)
            return HistoryModel(
                fitted: fitted, charactersPerToken: rate, thinking: meanOut - meanChars / rate,
                text: mean(\.characters) / rate, carried: mean(\.withoutNotes) / rate, summary: mean(\.summary) / 4,
                notesPerSecond: notes / Session.end, system: fitted.firstWrite - firstUpdate)
        }()

        /// What the stateless log gains between two runs: the lines finished, and the notes of the
        /// notebook written in between (none before the first run).
        func logged(_ t: Triggers, after a: TimeInterval, through b: TimeInterval) -> Double {
            let lines = t.lines.filter { $0.at > a && $0.at <= b }
            let notes = a.isFinite ? notesPerSecond * (b - a) / 4 : 0
            let text = lines.reduce(0) { $0 + Double($1.characters) } / 4 + Self.perLine * Double(lines.count) + notes
            return text > 0 ? text + Self.blockHeading : 0
        }

        static func code(_ t: Triggers, at s: TimeInterval) -> Double {
            t.codes.last { $0.at <= s }.map { Double($0.characters) / 3.5 } ?? 0
        }

        /// - Parameter outputScale: for the stateless thinker re-deriving reasoning it can no longer read.
        func estimate(
            _ design: Design, _ starts: [TimeInterval], _ t: Triggers, price: ModelPricing, outputScale: Double = 1
        ) -> TokenModel.Estimate {
            var read = 0.0, write = 0.0, input = 0.0, output = 0.0, over = 0, prompt = 0.0
            var context = 0.0  // a conversation's cached tokens, system prompt included
            var log = 0.0      // the interview log, as the stateless thinker keeps it
            for (i, s) in starts.enumerated() {
                let previous = i == 0 ? -Double.infinity : starts[i - 1]
                let content = TokenModel.content(t, after: previous, through: s)
                let added = logged(t, after: previous, through: s)
                log += added
                let code = Self.code(t, at: s)
                switch design {
                case .replayed, .textOnly, .summaries:
                    let reply = design == .replayed ? fitted.output : design == .textOnly ? text : summary
                    let w = i == 0 ? fitted.firstWrite : reply + fitted.header + content
                    let state = design == .summaries && i > 0 ? carried : 0
                    read += context
                    write += w
                    input += 4 + state
                    context += w
                    prompt = context + 4 + state
                case .compacted(let limit):
                    var w = i == 0 ? fitted.firstWrite : fitted.output + fitted.header + content
                    if i > 0 && context + w + 4 > limit {
                        // The system prompt is still cached; the seed is written once.
                        context = system
                        w = log + carried + code + fitted.header
                    }
                    read += context
                    write += w
                    input += 4
                    context += w
                    prompt = context + 4
                case .stateless:
                    let state = fitted.header + code + (i == 0 ? 0 : carried)
                    if i == 0 { write += system + added } else { read += system + log - added; write += added }
                    input += state
                    prompt = system + log + state
                }
                output += fitted.output * (design == .stateless ? outputScale : 1)
                if prompt > Double(Pricing.standardContextLimit) { over += 1 }
            }
            let usd = (read * price.cacheReadMultiplier + write * price.cacheWriteMultiplier + input) * price.inputPerMTok / 1e6
                + output * price.outputPerMTok / 1e6
            return TokenModel.Estimate(usd: usd, cacheRead: read, finalContext: prompt, overStandardTier: over,
                                       cacheWrite: write, uncached: input, output: output)
        }
    }

    /// Sonnet 5.5's cache reads at 0.05× input, as the pricing page has them on 30 Oct 2026;
    /// `Pricing` and the bundled API guide say 0.1×.
    static let pricingPage = ModelPricing(inputPerMTok: 2, outputPerMTok: 10, cacheReadMultiplier: 0.05, cacheWriteMultiplier: 1.25)

    /// For each candidate turn, seconds until a notebook that has seen it is ready.
    static func notesLag(_ starts: [TimeInterval], _ turns: [TimeInterval]) -> [TimeInterval] {
        turns.compactMap { t in starts.first { $0 >= t }.map { $0 + runSeconds - t } }
    }

    /// When the talker answers each candidate turn, how long ago the oldest earlier turn its latest
    /// notebook hasn't seen ended (0 when it has seen them all).
    static func unseen(_ starts: [TimeInterval], _ turns: [TimeInterval]) -> [TimeInterval] {
        turns.enumerated().compactMap { k, t in
            guard let seen = starts.last(where: { $0 + runSeconds <= t }) else { return nil }
            return turns[..<k].first { $0 > seen }.map { t - $0 } ?? 0
        }
    }

    static func percentile(_ xs: [TimeInterval], _ p: Double) -> TimeInterval {
        let s = xs.sorted()
        return s[min(s.count - 1, Int(Double(s.count) * p))]
    }

    @Test func theReplayReproducesTheSession() {
        var before = ThinkerSchedule()
        before.minTurnInterval = 0
        let runs = Self.replay(.session, before)
        #expect(runs.count == 66, "the session made 67 calls")
        let real = Session.thinkerRuns.map(\.start)
        #expect(zip(runs.prefix(20), real).allSatisfy { abs($0.at - $1) < 1 }, "the first 20 starts within a second")

        // The session's own bill, and the token model on its own call times.
        let price = SessionPrices.sonnet
        let bill = Session.thinkerRuns.reduce(0.0) { sum, r in
            sum + (Double(r.cacheRead) * price.cacheReadMultiplier + Double(r.cacheWrite) * price.cacheWriteMultiplier + 4)
                * price.inputPerMTok / 1e6 + Double(r.output) * price.outputPerMTok / 1e6
        }
        #expect(abs(bill - 1.387) < 0.001)
        let model = TokenModel.fitted
        let modelled = model.estimate(real, .session)
        let realRead = Double(Session.thinkerRuns.map(\.cacheRead).reduce(0, +))
        #expect(abs(modelled.cacheRead / realRead - 1) < 0.02)
        #expect(abs(modelled.usd - bill) < 0.02)
        #expect(model.header > 100 && model.header < 300, "\(model.header)")
    }

    /// 20 s: the knee. Below it the cost falls slowly; above it the notes the talker answers from
    /// fall a second turn behind much more often (docs/mac/modules/core.md has the table).
    @Test func aTwentySecondIntervalHalvesTheThinkersCost() {
        var before = ThinkerSchedule()
        before.minTurnInterval = 0
        let after = ThinkerSchedule()
        #expect(after.minTurnInterval == 20)
        let model = TokenModel.fitted

        let session = Self.replay(.session, after)
        #expect(session.count == 41)
        // Test runs, phase changes and the first turn still go at once.
        #expect(session.first.map { abs($0.at - (Session.candidateTurns[0] + 1)) < 0.3 } == true)
        let test = Session.testRuns[0]
        #expect(session.contains { $0.reasons.contains(.testRun) && abs($0.at - test) < 0.3 })

        // A 45-minute interview at this session's pace.
        let long = Triggers.session.repeated(toMinutes: 45)
        let was = model.estimate(Self.replay(long, before).map(\.at), long)
        let now = model.estimate(Self.replay(long, after).map(\.at), long)
        #expect(Self.replay(long, before).count == 203 && Self.replay(long, after).count == 128)
        #expect(abs(was.usd - 7.13) < 0.01 && abs(now.usd - 3.52) < 0.01, "\(was.usd) → \(now.usd)")
        #expect(was.overStandardTier > 100 && now.overStandardTier < 50, "\(was.overStandardTier) → \(now.overStandardTier)")

        // How stale the talker's notes get.
        let starts = session.map(\.at)
        let lag = Self.notesLag(starts, Session.candidateTurns)
        #expect(lag.max()! < 27, "a turn is in the notes within \(lag.max()!) s")
        let behind = Self.unseen(starts, Session.candidateTurns)
        #expect(Self.percentile(behind, 0.9) < 14 && behind.max()! < 19)
    }

    /// The table in docs/mac/modules/core.md.
    @Test func intervalTable() {
        let model = TokenModel.fitted
        let long = Triggers.session.repeated(toMinutes: 45)
        for interval in [0.0, 10, 15, 20, 25, 30, 45, 60] {
            var s = ThinkerSchedule()
            s.minTurnInterval = interval
            let starts = Self.replay(.session, s).map(\.at)
            let longRuns = Self.replay(long, s).map(\.at)
            let e = model.estimate(longRuns, long)
            let lag = Self.notesLag(starts, Session.candidateTurns)
            let behind = Self.unseen(starts, Session.candidateTurns)
            let stateless = HistoryModel.session.estimate(.stateless, longRuns, long, price: SessionPrices.sonnet)
            print(String(format: "interval %2.0f s: session %2d runs, $%.2f | 45 min %3d runs, $%.2f, final context %3.0fK, %3d over 100K"
                         + " | turn in notes median %4.1f max %4.1f s | unseen at reply p90 %4.1f max %4.1f s | stateless 45 min $%.2f",
                         interval, starts.count, model.estimate(starts, .session).usd, longRuns.count, e.usd,
                         e.finalContext / 1000, e.overStandardTier, Self.percentile(lag, 0.5), lag.max()!,
                         Self.percentile(behind, 0.9), behind.max()!, stateless.usd))
        }
    }
}

/// The measurement behind what the thinker is sent (amendment of 30 Oct 2026; the table
/// in docs/mac/modules/core.md § What the thinker is sent): the same replay at the 20 s cadence,
/// priced for each history design.
@Suite struct ThinkerHistoryReplayTests {
    typealias Replay = ThinkerCadenceReplayTests
    typealias Model = ThinkerCadenceReplayTests.HistoryModel

    static func starts(_ t: Replay.Triggers) -> [TimeInterval] { Replay.replay(t, ThinkerSchedule()).map(\.at) }

    /// Each replayed reply is mostly notebook, not thinking: dropping only the thinking would
    /// shrink what the history grows by each run by about an eighth.
    @Test func repliesAreMostlyNotebook() {
        let m = Model.session
        #expect(abs(m.charactersPerToken - 3.0) < 0.1, "\(m.charactersPerToken)")
        #expect(abs(m.thinking - 137) < 5, "\(m.thinking)")
        #expect(abs(m.text - 725) < 10 && abs(m.carried - 620) < 10, "\(m.text) \(m.carried)")
        #expect(abs(m.system - 10_920) < 50, "\(m.system)")
    }

    @Test func theStatelessThinkerCostsLinearly() {
        let m = Model.session
        let price = SessionPrices.sonnet
        let long = Replay.Triggers.session.repeated(toMinutes: 45)
        let starts = Self.starts(long)
        #expect(starts.count == 128)

        // The design model reproduces the fitted one for the old history.
        let before = m.estimate(.replayed, starts, long, price: price)
        #expect(abs(before.usd - Replay.TokenModel.fitted.estimate(starts, long).usd) < 1e-9)
        #expect(abs(before.usd - 3.52) < 0.01 && before.overStandardTier == 46)

        let after = m.estimate(.stateless, starts, long, price: price)
        #expect(abs(after.usd - 1.95) < 0.01, "\(after.usd)")
        #expect(after.overStandardTier == 0 && after.finalContext < 35_000, "\(after.finalContext)")
        // Still below the old cost if the thinker, without its earlier reasoning, wrote over twice as much.
        #expect(m.estimate(.stateless, starts, long, price: price, outputScale: 2.4).usd < before.usd)

        // Twice the interview costs a little over twice as much (the log it reads grows); before,
        // three times as much.
        let double = Replay.Triggers.session.repeated(toMinutes: 90)
        let doubleStarts = Self.starts(double)
        let ratioAfter = m.estimate(.stateless, doubleStarts, double, price: price).usd / after.usd
        let ratioBefore = m.estimate(.replayed, doubleStarts, double, price: price).usd / before.usd
        #expect(ratioAfter < 2.35 && ratioBefore > 3, "\(ratioAfter) \(ratioBefore)")

        // Cheaper than every other design considered, at either length.
        for d: Model.Design in [.textOnly, .summaries, .compacted(at: 60_000), .compacted(at: 30_000)] {
            #expect(m.estimate(d, starts, long, price: price).usd > after.usd, "\(d)")
            #expect(m.estimate(d, doubleStarts, double, price: price).usd > after.usd * ratioAfter, "\(d)")
        }
    }

    /// The table in docs/mac/modules/core.md.
    @Test func designTable() {
        let m = Model.session
        let list = SessionPrices.sonnet
        let session = Replay.Triggers.session
        let long = session.repeated(toMinutes: 45), double = session.repeated(toMinutes: 90)
        let starts = Self.starts(session), longStarts = Self.starts(long), doubleStarts = Self.starts(double)
        let designs: [Model.Design] = [.replayed, .textOnly, .summaries, .compacted(at: 60_000), .compacted(at: 30_000), .stateless]
        for d in designs {
            let e = m.estimate(d, longStarts, long, price: list)
            print(String(format: "%-40@ session $%.2f | 45 min $%.2f (cache reads at 0.05×: $%.2f), final %3.0fK, %2d over 100K | 90 min $%.2f",
                         d.description as NSString, m.estimate(d, starts, session, price: list).usd, e.usd,
                         m.estimate(d, longStarts, long, price: Replay.pricingPage).usd, e.finalContext / 1000,
                         e.overStandardTier, m.estimate(d, doubleStarts, double, price: list).usd))
        }
        for scale in [1.0, 1.25, 1.5] {
            print(String(format: "stateless, output ×%.2f: 45 min $%.2f", scale,
                         m.estimate(.stateless, longStarts, long, price: list, outputScale: scale).usd))
        }
        let e = m.estimate(.stateless, longStarts, long, price: list)
        let perToken = list.inputPerMTok / 1e6
        let systemReads = m.system * Double(longStarts.count - 1)
        print(String(format: "stateless 45 min: system reads $%.2f, log reads $%.2f, state $%.2f, writes $%.2f, output $%.2f; log %.1fK, notes %.1fK",
                     systemReads * list.cacheReadMultiplier * perToken,
                     (e.cacheRead - systemReads) * list.cacheReadMultiplier * perToken, e.uncached * perToken,
                     e.cacheWrite * list.cacheWriteMultiplier * perToken, e.output * list.outputPerMTok / 1e6,
                     (e.cacheWrite - m.system) / 1000, m.notesPerSecond * 2700 / 4 / 1000))
    }
}

/// The table the session's own bill and the documented replays used (Sonnet cache reads at
/// 0.1×, before `Pricing` was corrected to the pricing page): the replays reproduce the
/// session's recorded $1.387 with it, and their before/after figures stay comparable.
enum SessionPrices {
    static let sonnet = ModelPricing(inputPerMTok: 2, outputPerMTok: 10, cacheReadMultiplier: 0.1, cacheWriteMultiplier: 1.25)
}
