import Foundation

/// Learn's answer to a code run. A mentor reacts to a run: on a full pass a short word and
/// the lesson's next step, on a failure a pointer to what failed, or their own run put up on the board when the page holds it. The engine asks for that reply at the first opening after the run is told, unless the learner is writing a
/// reply or has gone back to their code; then it rides on their next turn instead. An interview watches runs in silence.
extension InterviewEngine {
    struct RunReaction: Equatable {
        /// Which code run this answers: each run told gets the next number (`runReactionsMade`).
        var id: Int
        /// When the run was told.
        var at: TimeInterval
        var passed: Bool
        /// The engine has asked for the reply once by itself; it is not asked for again.
        var asked = false
    }

    /// How long after the last edit to an unsent reply the learner still counts as writing one. The room reports an edit at most
    /// every 5 s (`draftActivity`).
    static let draftingFor: TimeInterval = 6

    /// A code run was told to the models: a lesson owes it a reply. A run that opened a Build stage has its own directive, and a
    /// run that never ran owes nothing.
    func awaitReaction(to result: RunResult, openedStage: Bool) {
        // A newer run of theirs is already under way: this one is old news by the time anyone could answer it.
        guard teaching, !result.isRunnerFailure, !openedStage, ownRunsInFlight == 0 else {
            runReaction = nil
            return
        }
        runReactionsMade += 1
        runReaction = RunReaction(id: runReactionsMade, at: elapsed, passed: result.passedEveryTest)
    }

    /// The directive a turn carries while the run is unanswered: their own run is offered while the page holds one of this code
    /// run's that no report has shown on the board.
    var runReactionDirective: Directive? {
        guard let r = runReaction else { return nil }
        if r.passed { return .ranTests(passed: true, yours: false, run: r.id) }
        return .ranTests(passed: false, yours: yoursHeld != nil && yoursShownGeneration != yoursGeneration, run: r.id)
    }

    /// At an opening after an unanswered run, the teacher answers it, once. Not while they write a reply (that turn will carry
    /// it) and not once they are back in their code since the run.
    func checkRunReaction() {
        guard var r = runReaction, !r.asked, isOpening else { return }
        if let drafted = lastDraftedAt, elapsed - drafted < Self.draftingFor { return }
        if let typed = lastTypedAt, typed > r.at { return }
        r.asked = true
        runReaction = r
        lastProactiveAt = elapsed
        startRun(trigger: .afterRun)
    }

    /// A reply that carried the run's directive was heard, or answered `[WAIT]`: that run is answered. A later run's reaction stays.
    func runAnswered(by directives: [Directive]) {
        guard let current = runReaction?.id else { return }
        for case .ranTests(_, _, let run) in directives where run == current { runReaction = nil }
    }

    /// A new run of theirs started: the reaction to the one before is superseded, and a reply to it that hasn't said a word yet is
    /// dropped, so the teacher never speaks about the old run while the new one runs. The new run brings its own when it is told.
    func supersedeRunReaction() {
        runReaction = nil
        if let r = run, r.trigger == .afterRun, r.utteranceID == nil { cancelRun(r, restore: !r.speculative) }
    }

    /// A page report: a run of theirs on the board is seen.
    func noteYoursShown(_ report: BoardReport) {
        if let run = report.run, run.solution == "yours" { yoursShownGeneration = yoursGeneration }
    }

    /// Their code changed away from the code the page's run of theirs came from: the page lets go of it and takes it off the
    /// board, and the models stop hearing of it. A recording still in flight is dropped when it lands.
    func forgetYours(because reason: String) {
        yoursCode = nil
        yoursGeneration += 1
        yoursLine = nil
        yoursHeld = nil
        guard let page = boardPage else { return }
        logGuard("the learner's run let go: " + reason)
        onYoursChain { [weak self] in
            let answer = await page(.forget)
            if let report = answer?.report { await self?.boardReport(report) }
        }
    }
}
