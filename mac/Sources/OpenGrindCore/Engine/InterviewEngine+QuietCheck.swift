import Foundation
import Synchronization

/// What a quiet check ran: the code, its language and the Build stage a run covers.
struct QuietKey: Equatable, Sendable {
    var code: String
    var language: CodeLanguage
    var stage: String?
}

/// Quiet checks (docs/mac/modules/core.md § Quiet checks). Once the candidate's code
/// has settled, the runner runs it on every test their own Run covers, hidden ones included, and
/// shows nothing. The result goes to the thinker as a fact and to the report's fact sheet. It never
/// touches what their own runs feed: `latestRun`, `testRuns`, `workRevision`, the phase guards,
/// Build's stages, the talker's state or the snapshot.
extension InterviewEngine {
    /// Interviews in coding, SQL and staged Build rounds, with a runner. A classic Build round is
    /// left out: its tests cover requirements the candidate hasn't been given.
    var quietChecksCanRun: Bool {
        settings.quietChecks.enabled && !teaching && !config.dossier.isDesign && !config.dossier.isTalk && deps.codeRunner != nil
            && (config.dossier.buildRound.map(\.staged) ?? true)
    }

    var currentQuietKey: QuietKey { QuietKey(code: code, language: language, stage: buildStage) }

    /// The code is theirs to check: not empty, not the starter, and with a line of their own (`OwnCode`).
    func worthChecking(_ text: String) -> Bool {
        guard !text.trimmed.isEmpty, text != starterCode else { return false }
        return OwnCode.count(in: text, starter: starterCode) > 0
    }

    /// The code changed: a check is due once it has stayed the same for `settleAfter`.
    func scheduleQuietCheck() {
        guard quietChecksCanRun, started, !ended else { return }
        let due = elapsed + settings.quietChecks.settleAfter
        quietDue = due
        scheduleWake(atElapsed: due)
    }

    /// Stops the quiet run in flight; whatever it returns is dropped.
    func cancelQuietCheck(_ why: String) {
        guard let task = quietTask else { return }
        task.cancel()
        quietGeneration += 1
        logGuard("cancelled a quiet check: \(why)")
    }

    /// From `evaluate()`, so never while paused or after the end.
    func checkQuietCheck() {
        guard let due = quietDue, quietTask == nil, ownRunsInFlight == 0, elapsed >= due else { return }
        let settle = settings.quietChecks.settleAfter
        if let typed = lastTypedAt, elapsed - typed < settle {
            quietDue = typed + settle
            scheduleWake(atElapsed: typed + settle)
            return
        }
        quietDue = nil
        let key = currentQuietKey
        guard quietChecksCanRun, problemRevealed, worthChecking(key.code), key != lastQuietKey, key != lastOwnRunKey,
              let runner = deps.codeRunner
        else { return }
        quietGeneration += 1
        let generation = quietGeneration
        let at = elapsed
        let dossier = runDossier(through: key.stage)
        let build = config.dossier.isBuildRound
        let signature = config.dossier.signature
        let clock = ContinuousClock.now
        quietTask = Task { [weak self] in
            let result = await Self.execute(
                runner: runner, code: key.code, language: key.language, dossier: dossier, build: build, signature: signature)
            await self?.quietFinished(generation, key: key, at: at, result: result, dossier: dossier, took: ContinuousClock.now - clock)
        }
    }

    func quietFinished(
        _ generation: Int, key: QuietKey, at: TimeInterval, result: RunResult, dossier: ProblemDossier, took: Duration
    ) {
        quietTask = nil
        let ms = Int((Double(took.components.seconds) * 1000 + Double(took.components.attoseconds) / 1e15).rounded())
        guard generation == quietGeneration, !ended else {
            logGuard("dropped a quiet check that was cancelled (it returned after \(ms) ms)")
            return
        }
        guard key == currentQuietKey else {
            logGuard("dropped a quiet check: the code changed while it ran (\(ms) ms)")
            return
        }
        guard !result.isRunnerFailure else {
            // Not a fact about the code; logged only, as `notice()` would reach the room.
            logGuard("dropped a quiet check: the runner failed (\(result.message ?? result.status.rawValue))")
            return
        }
        let check = QuietCheck(at: at, language: key.language, stage: key.stage, brief: RunBrief(result, tests: dossier.tests, in: dossier))
        quietChecks.append(check)
        lastQuietKey = key
        log(.quietCheck(check: check))
        wakeThinker(for: check)
    }

    /// A result the thinker hasn't seen wakes it only when it changes the picture at a coarse
    /// grain (it now runs, now fails, now passes every test, or a test that passed fails), on code
    /// it has already been sent; otherwise the next run carries it. Never while paused, and
    /// never for a timeout, which may be the Mac and not the code. `ThinkerCadence` keeps it
    /// `minTurnInterval` after the previous run.
    func wakeThinker(for check: QuietCheck) {
        guard settings.thinkerSchedule.enabled, pausedAt == nil, thinkerCodeSent == code else { return }
        let brief = check.brief
        guard brief.coarse != .unknown else { return }
        if let told = thinkerToldBrief, told.coarse != .unknown {
            let regression = !Set(brief.failingIDs).isDisjoint(with: told.passingIDs)
            guard brief.coarse != told.coarse || regression else { return }
        }
        requestThinker(.quietCheck, delay: 0)
    }

    /// The quiet check the thinker is shown on this run: the latest, when no run of theirs is newer
    /// and it is in the language they use now.
    func quietCheckForThinker() -> QuietCheckNote? {
        guard let last = quietChecks.last, last.language == language, last.at > (testRuns.last?.at ?? -.infinity) else { return nil }
        return QuietCheckNote(
            check: last, ofCurrentCode: lastQuietKey == currentQuietKey,
            examples: Set(config.dossier.tests.filter(\.visible).map(\.id)))
    }

    /// The check of the code as it stood at the end, for the report's fact sheet. Allowed after
    /// `end()`. `finalCode` is the editor's text at the end (the engine may have ended before
    /// the last edit reached it). Nothing runs again when the latest check or the candidate's own
    /// latest run already ran that code. A run that hasn't returned within `finalTimeout` of real
    /// time is abandoned and nothing is recorded; cancelling the calling task does the same.
    ///
    /// - Returns: every check, the final one last; nil when this interview has no quiet checks.
    public func finalQuietCheck(code finalCode: String?) async -> [QuietCheck]? {
        guard quietChecksCanRun, started, let runner = deps.codeRunner else { return nil }
        if quietChecks.last?.isFinal == true { return quietChecks }
        let key = QuietKey(code: finalCode ?? code, language: language, stage: buildStage)
        let at = endedAt ?? elapsed
        guard worthChecking(key.code) else { return quietChecks }
        let dossier = runDossier(through: key.stage)
        if key == lastOwnRunKey, let run = lastOwnRunResult {
            record(QuietCheck(at: at, final: true, fromTheirRun: true, language: key.language, stage: key.stage,
                              brief: RunBrief(run, tests: dossier.tests, in: dossier)))
            return quietChecks
        }
        if key == lastQuietKey, let last = quietChecks.last {
            record(QuietCheck(at: at, final: true, language: key.language, stage: key.stage, brief: last.brief))
            return quietChecks
        }
        let build = config.dossier.isBuildRound
        let signature = config.dossier.signature
        let work = Task {
            await Self.execute(runner: runner, code: key.code, language: key.language, dossier: dossier, build: build, signature: signature)
        }
        let limit = settings.quietChecks.finalTimeout
        let answer = FirstAnswer<RunResult>()
        let finisher = Task { answer.give(await work.value) }
        let timer = Task {
            try? await Task.sleep(for: .seconds(limit))
            answer.give(nil)
        }
        let result = await withTaskCancellationHandler {
            await withCheckedContinuation { (continuation: CheckedContinuation<RunResult?, Never>) in answer.wait(continuation) }
        } onCancel: {
            answer.give(nil)
        }
        timer.cancel()
        _ = finisher
        guard let result else {
            work.cancel()
            logGuard("gave up the final quiet check: no result within \(Int(limit)) s, or the session stopped waiting")
            return quietChecks
        }
        guard !result.isRunnerFailure else {
            logGuard("dropped the final quiet check: the runner failed (\(result.message ?? result.status.rawValue))")
            return quietChecks
        }
        record(QuietCheck(at: at, final: true, language: key.language, stage: key.stage, brief: RunBrief(result, tests: dossier.tests, in: dossier)))
        return quietChecks
    }

    private func record(_ check: QuietCheck) {
        quietChecks.append(check)
        log(.quietCheck(check: check))
    }
}

/// The first of several answers, given once to whoever waits; later ones are ignored.
final class FirstAnswer<Value: Sendable>: Sendable {
    private let state = Mutex<(given: Bool, value: Value?, waiter: CheckedContinuation<Value?, Never>?)>((false, nil, nil))

    func wait(_ continuation: CheckedContinuation<Value?, Never>) {
        let ready = state.withLock { s -> (Bool, Value?) in
            if s.given { return (true, s.value) }
            s.waiter = continuation
            return (false, nil)
        }
        if ready.0 { continuation.resume(returning: ready.1) }
    }

    func give(_ value: Value?) {
        let waiter = state.withLock { s -> CheckedContinuation<Value?, Never>? in
            guard !s.given else { return nil }
            s.given = true
            s.value = value
            defer { s.waiter = nil }
            return s.waiter
        }
        waiter?.resume(returning: value)
    }
}
