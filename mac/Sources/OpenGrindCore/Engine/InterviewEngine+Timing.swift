import Foundation

/// The engine's clock-driven rules: the tick, precise wake-ups, time limits, phase budgets,
/// silence nudges, cut-ins and backchannels.
extension InterviewEngine {
    // MARK: - Tick and wake-ups

    /// Ticks on a fixed grid from the start (every `tickInterval`). If the clock jumps past
    /// several grid points, one tick runs at the new time and the grid resumes after it.
    func startTicking() {
        let clock = deps.clock
        let interval = settings.tickInterval
        let origin = startClock
        tickTask = Task { [weak self] in
            var next = origin + interval
            while !Task.isCancelled {
                do { try await clock.sleep(until: next) } catch { return }
                guard let self else { return }
                // Schedule from the time the tick saw, not a later reading: if the clock moved
                // on meanwhile, the next sleep returns at once and that time gets its own tick.
                let tickedAt = await self.tick()
                next = origin + ((tickedAt - origin) / interval + 1e-9).rounded(.down) * interval + interval
            }
        }
    }

    /// Runs the timing rules; returns the clock time it ran at.
    @discardableResult
    func tick() -> TimeInterval {
        let at = now
        lastTickClock = at
        evaluate()
        return at
    }

    /// Re-runs `evaluate()` at an exact engine-clock time (end of turn, breath pause, ...),
    /// so those rules don't wait for the next tick.
    func scheduleWake(at clockTime: TimeInterval) {
        guard !ended, clockTime > now else { return }
        let key = Int64((clockTime * 1000).rounded(.up))
        guard wakeTasks[key] == nil else { return }
        let clock = deps.clock
        wakeTasks[key] = Task { [weak self] in
            do { try await clock.sleep(until: clockTime) } catch { return }
            await self?.wake(key)
        }
    }

    func scheduleWake(atElapsed t: TimeInterval) {
        scheduleWake(at: startClock + pausedTotal + t)
    }

    func wake(_ key: Int64) {
        wakeTasks[key] = nil
        evaluate()
    }

    /// Every timing rule, in priority order. Idempotent: safe to call at any moment.
    func evaluate() {
        guard started, !ended, pausedAt == nil else { return }
        if let until = roomWaitUntil, now >= until { roomSettled() }
        checkTimeLimits()
        checkPhaseBudget()
        if turn?.overlap == true { evaluateBargeIn() }
        checkCutIn()
        evaluateTurnEnd()
        maybeBackchannel()
        checkStall()
        askForOwedIntro()
        checkCarryOn()
        checkProactive()
        checkSilence()
        checkThinkerSchedule()
        checkQuietCheck()
        if !code.isEmpty, let last = codeTimeline.last, last.code != code, elapsed - last.at >= 10 { snapshotCode() }
        publish()
    }

    // MARK: - Time limits and budgets

    func checkTimeLimits() {
        guard phase >= .clarify, !teaching else { return }
        let left = remaining
        let t = timeLimits
        if left <= t.warnAt && !limits.warned && phase < .coding {
            limits.warned = true
            pendingDirectives.append(.timeWarning(left: Directive.minutesLeft(t.warnAt)))
        }
        if left <= t.forceFollowUpsAt && !limits.forcedFollowUps && phase < .followUps {
            limits.forcedFollowUps = true
            setPhase(.followUps, reason: "\(DossierRenderer.clock(t.forceFollowUpsAt)) left")
            pendingDirectives.removeAll(where: \.isTimeWarning)
            pendingDirectives.append(.movedToFollowUps(left: Directive.minutesLeft(t.forceFollowUpsAt)))
        }
        if left <= budget(.wrapUp) && !limits.forcedWrapUp && phase < .wrapUp {
            limits.forcedWrapUp = true
            setPhase(.wrapUp, reason: "wrap-up time")
            pendingDirectives.removeAll { $0.isTimeWarning || $0.isMovedToFollowUps }
            pendingDirectives.append(.movedToWrapUp)
        }
        if left <= 0 && limits.timeUpAt == nil {
            limits.timeUpAt = elapsed
            pendingDirectives = [.timeUp]
        }
        if let upAt = limits.timeUpAt, elapsed - upAt >= t.timeUpGrace, !limits.endScheduled {
            limits.endScheduled = true
            Task { await self.end(reason: .timeUp) }
        }
    }

    /// Clarify needs no spoken transition: when its budget is spent the engine moves on.
    ///
    /// Learn has no budget. Its first stage (the problem understood, an example by hand) ends
    /// when the thinker says so, or once the learner has said twice the words an approach needs
    /// (`PhaseGuardSettings.minApproachWords`): a restatement and the start of an idea, in their
    /// own words. The move only names the stage; nothing is said.
    func checkPhaseBudget() {
        checkBuildPhases()
        // A lesson on an outline has its stage follow the lesson's step (`moveCursor`), not the learner's words.
        guard phase == .clarify, !stepping else { return }
        if teaching {
            if progress.approachWords >= 2 * settings.phaseGuards.minApproachWords {
                setPhase(.approach, reason: "the learner has talked it through")
            }
        } else if phaseElapsed > budget(.clarify) {
            setPhase(.approach, reason: "clarify budget spent")
        }
    }

    /// Directives the engine adds to any talker turn, from the current state.
    func computedDirectives(includeCutIn: Bool) -> [Directive] {
        var d: [Directive] = []
        // The effective budget: the engine never says "move on" while it would refuse the move.
        if !teaching, [.approach, .coding, .testing, .followUps].contains(phase) && phaseElapsed > phaseBudget {
            d.append(.overBudget(phase))
        }
        // A lesson on an outline has no hint ladder before the code: its steps teach the idea.
        if !stepping, let n = notebook, notebookCoversLatestRun, n.hint.due, let level = n.hint.nextLevel, level > hintLevelGiven,
           hintAllowed(level) {
            d.append(.hint(level: level, wording: n.hint.wording))
        }
        if includeCutIn, let c = pendingCutIn, cutInAllowed(c, turnLength: nil) {
            d.append(.cutIn(reason: c.reason, line: c.line, openerSaid: false))
        }
        if let reaction = runReactionDirective { d.append(reaction) }
        return d
    }

    /// Demanding interviewers hold back levels above 2 until the time warning (the last 10
    /// minutes of 45, scaled).
    func hintAllowed(_ level: Int) -> Bool {
        guard phase > .intro else { return false }
        if config.strictness == .demanding && level > 2 && remaining > timeLimits.warnAt { return false }
        return true
    }

    // MARK: - Openings, silence, nudges

    /// Nobody is talking or about to: a moment the interviewer may speak unprompted.
    var isOpening: Bool {
        guard turn == nil, run == nil, utterance == nil, stall == nil, phase >= .clarify, phase < .ended else { return false }
        let s = settings.cutIn.openingSilence
        return elapsed - lastCandidateSpokeAt >= s && elapsed - lastInterviewerLineEnd >= s
    }

    /// Time directives and silent-candidate cut-ins don't wait for the candidate to speak.
    func checkProactive() {
        guard isOpening else { return }
        checkRunReaction()
        guard run == nil else { return }
        // If the talker let a time directive pass with [WAIT], retry, but not every tick.
        if pendingDirectives.contains(where: \.isOneShot) && elapsed - lastProactiveAt >= settings.cutIn.proactiveRetry {
            lastProactiveAt = elapsed
            startRun(trigger: .timeCheck, events: ["[clock: \(DossierRenderer.clock(max(0, remaining))) left]"])
            return
        }
        if let c = pendingCutIn, cutInAllowed(c, turnLength: nil) {
            pendingCutIn = nil
            lastCutInAt = elapsed
            log(.cutIn(reason: c.reason, line: c.line))
            startRun(trigger: .cutIn, directives: [.cutIn(reason: c.reason, line: c.line, openerSaid: false)])
        }
    }

    func checkSilence() {
        // A walkthrough's silence, or a stepped lesson's in a step's explanation, is the learner listening: the lesson carries
        // on (`checkCarryOn`) rather than nudge. A stepped lesson's question that waits is the lost switch's (below).
        guard isOpening, !carryingOn else { return }
        // After a teacher's question in a Socratic lesson: a long silence is a sign it was lost, and a held lesson waits.
        if lostSilenceHolds() { return }
        let s = settings.silence
        // A nudge the talker answered with [WAIT] still counts as the last nudge. Drawing on the
        // whiteboard is working, in any phase: people sketch while they explain an approach. A reply
        // being written in the reply box is talking, not silence.
        var anchor = max(lastCandidateSpokeAt, lastInterviewerLineEnd, thinkingPauseUntil, lastNudgeAt, lastDrewAt ?? 0, lastDraftedAt ?? 0)
        let afterNudge = lastLineWasNudge || lastNudgeAt > max(lastCandidateSpokeAt, lastInterviewerLineEnd)
        let threshold: TimeInterval
        let suggestion: String
        switch phase {
        case .clarify, .approach, .followUps:
            threshold = afterNudge ? s.repeatNudgeAfter : s.discussionNudgeAfter
            suggestion = settings.lines.discussionNudge
        case .coding:
            anchor = max(anchor, lastTypedAt ?? 0)
            threshold = s.codingNudgeAfter
            suggestion = settings.lines.codingNudge
        case .testing:
            anchor = max(anchor, lastTypedAt ?? 0)
            threshold = afterNudge ? max(s.repeatNudgeAfter, s.testingNudgeAfter) : s.testingNudgeAfter
            suggestion = settings.lines.testingNudge
        case .wrapUp:
            threshold = s.wrapUpNudgeAfter
            // A speakable line, not an instruction: the nudge directive offers it as an example,
            // and a small talker said "If they have no questions, thank them and close with"
            // out loud (found by `opengrind simulate`). The tag at the start is talker.md's rule.
            suggestion = ControlTag.end.literal + " " + settings.lines.closing
        default:
            return
        }
        let quiet = elapsed - anchor
        guard quiet >= threshold else { return }
        let seconds = Int(quiet.rounded())
        let event = config.dossier.isDesign && (phase == .coding || phase == .testing)
            ? "[no drawing or talking for \(DossierRenderer.clock(Double(seconds)))]"
            : phase == .coding || phase == .testing
            ? "[no typing or talking for \(DossierRenderer.clock(Double(seconds)))]"
            : "[silent for \(seconds) s]"
        let lostNudge = lostNudge()
        if lostNudge == .hold { return }
        log(.nudge(situation: phase.rawValue))
        lastNudgeAt = elapsed
        startRun(trigger: .nudge, events: [event], directives: lostNudge == .answer ? [.answerYourQuestion] : [.nudge(suggestion: suggestion)],
                 isNudge: true)
    }

    /// "Let me think" pauses the silence timers.
    func noteThinkingTimeRequest(_ text: String) {
        if settings.turnPolicy.asksForThinkingTime(text) {
            thinkingPauseUntil = max(thinkingPauseUntil, elapsed + settings.silence.thinkingTimePause)
        }
    }

    /// Directives that follow from the candidate's words themselves. Derived from the text
    /// (not from state set at end of turn) so a speculative request gets the same ones.
    func directives(forTurn text: String?) -> [Directive] {
        guard let text else { return [] }
        // Their words came before the opening was heard: answer them, then open.
        let first: [Directive] = introOwed && !config.isHelp && !text.trimmed.isEmpty ? [.answerBeforeOpening] : []
        // Nothing to think about before the opening: the reply opens.
        if !first.isEmpty { return first + drawDirective(forTurn: text) }
        if settings.turnPolicy.asksForThinkingTime(text) { return first + [.thinkingTime] }
        if settings.turnPolicy.endsMidThought(text) { return first + [.midThought] }
        return first + drawDirective(forTurn: text)
    }

    /// Learn's nudge to teach at the board: when they ask to see something, or when the last
    /// replies explained without drawing (not while they code: the board waits for their pause).
    /// A question with no board data draws nothing, so it is never nudged.
    func drawDirective(forTurn text: String) -> [Directive] {
        guard teaching, config.usesCues, config.drawingPolicy.isTeaching else { return [] }
        if BoardDrawingPolicy.asksForADrawing(text) { return [.draw(asked: true)] }
        // In system design there's no code to wait for: the high-level design is when it draws most.
        let quiet: [Phase] = config.dossier.isDesign ? [.intro, .wrapUp] : [.intro, .coding, .wrapUp]
        guard !quiet.contains(phase), repliesWithoutDrawing >= settings.drawNudgeAfter else { return [] }
        return [.draw(asked: false)]
    }

    // MARK: - Cut-ins

    /// The engine-side gate on a cut-in, whatever the thinker thinks.
    func cutInAllowed(_ c: CutInCandidate, turnLength: TimeInterval?) -> Bool {
        let s = settings.cutIn
        guard c.reason != .none, elapsed - lastCutInAt >= s.minInterval else { return false }
        // A learner on a wrong road learns most by testing it, and there is no clock to run
        // out: only a misread problem is worth interrupting, and only before they code it.
        if teaching {
            return c.reason == .misunderstanding && c.confidence >= s.minConfidence && [.clarify, .approach].contains(phase)
                && latestRun?.passedEveryTest != true
        }
        if c.reason != .timeLimit && c.confidence < s.minConfidence { return false }
        // Code that passes every test (hidden ones too) answers the problem that was asked with
        // an approach that works, whatever the notes say.
        let provenRight = latestRun?.passedEveryTest == true
        switch c.reason {
        case .misunderstanding:
            guard [.clarify, .approach, .coding].contains(phase), !provenRight else { return false }
            return phase != .coding || c.confidence >= s.codingMisunderstandingConfidence
        case .wrongApproach:
            return phase == .approach && phaseElapsed > budget(.approach) && !provenRight
        case .rambling:
            return [.clarify, .approach].contains(phase) && (turnLength ?? 0) >= s.ramblingTurnLength
        case .timeLimit:
            return true
        case .none:
            return false
        }
    }

    /// A time-limit cut-in exists while a time directive waits and the candidate holds the floor.
    var timeLimitCutIn: CutInCandidate? {
        let urgent = pendingDirectives.contains { $0.isMovedToFollowUps || $0 == .movedToWrapUp || $0 == .timeUp }
        return urgent ? CutInCandidate(reason: .timeLimit, line: nil, confidence: 1) : nil
    }

    /// Interrupts the candidate at a breath pause inside their turn.
    func checkCutIn() {
        guard let t = turn, !t.speaking, !t.overlap, let pauseAt = t.pauseAt, utterance == nil, run == nil else { return }
        let turnLength = pauseAt - t.startedAt
        guard let c = timeLimitCutIn ?? pendingCutIn, cutInAllowed(c, turnLength: turnLength) else { return }
        let minimum = c.reason == .timeLimit ? settings.cutIn.timeLimitTurnLength : settings.cutIn.minTurnLength
        guard turnLength >= minimum else { return }
        let silence = now - pauseAt
        let breath = settings.cutIn.breathPause
        if silence < breath {
            scheduleWake(at: pauseAt + breath)
            return
        }
        if !t.hasFreshTranscript(tolerance: settings.transcriptTolerance) && silence < breath + settings.transcriptWait {
            scheduleWake(at: pauseAt + breath + settings.transcriptWait)
            return
        }
        deliverCutIn(c, turn: t)
    }

    func deliverCutIn(_ c: CutInCandidate, turn t: CandidateTurn) {
        turn = nil
        sendInput(.commitTurn)
        let text = t.bestText(tolerance: settings.transcriptTolerance)
        if !text.isEmpty {
            appendTranscript(TranscriptEntry(speaker: .candidate, text: text, start: elapsed(at: t.startedAt),
                                             end: elapsed(at: t.pauseAt ?? now)))
        }
        lastCandidateSpokeAt = elapsed(at: t.pauseAt ?? now)
        if c.reason != .timeLimit { pendingCutIn = nil }
        lastCutInAt = elapsed
        log(.cutIn(reason: c.reason, line: c.line))
        var latency = TurnLatency(trigger: RunTrigger.cutIn.rawValue)
        latency.speechEndedAt = t.pauseAt
        latency.pauseDetectedAt = t.pauseDetectedAt
        latency.endOfTurnAt = now
        startRun(trigger: .cutIn, extra: text.isEmpty ? nil : text,
                 directives: [.cutIn(reason: c.reason, line: c.line, openerSaid: true)],
                 opener: settings.lines.cutInOpener, latency: latency)
        requestThinker(.candidateTurn, delay: settings.thinkerSchedule.turnDebounce)
    }

    // MARK: - Backchannels

    /// One "Okay." or "I see." (taking turns) in a long explanation, at a low-score pause, at
    /// most every 20 s.
    func maybeBackchannel() {
        let b = settings.backchannel, lines = settings.lines.backchannels
        guard b.enabled, !lines.isEmpty, let output = deps.speechOutput, b.phases.contains(phase), var t = turn, !t.speaking,
              !t.overlap, let pauseAt = t.pauseAt, t.backchannelledAt != pauseAt, let score = t.score, score < b.maxScore,
              utterance == nil, run == nil, pauseAt - t.startedAt >= b.minTurnLength,
              elapsed - lastBackchannelAt >= b.minInterval
        else { return }
        let silence = now - pauseAt
        let required = settings.turnPolicy.requiredSilence(score: score, text: t.liveText, phase: phase)
        guard silence < required else { return }
        if silence < b.delayAfterPause {
            scheduleWake(at: pauseAt + b.delayAfterPause)
            return
        }
        t.backchannelledAt = pauseAt
        turn = t
        lastBackchannelAt = elapsed
        let line = lines[backchannelsSaid % lines.count]
        backchannelsSaid += 1
        let id = UUID()
        backchannelIDs.insert(id)
        let (stream, continuation) = AsyncStream.makeStream(of: String.self)
        continuation.yield(normalizer.normalize(line))
        continuation.finish()
        Task { await output.speak(id: id, chunks: stream) }
        log(.backchannel)
    }

    // MARK: - Stall

    func checkStall() {
        guard let s = stall, s.lineFinished else { return }
        if turn != nil {
            // They started talking again; their new turn gets the fresh notebook anyway.
            stall = nil
            return
        }
        let thinkerAnswered = notebooksReceived > s.notebooksAtStart || thinkerFailures > s.failuresAtStart
        guard thinkerAnswered || elapsed - s.startedAt >= settings.stall.timeout else {
            scheduleWake(atElapsed: s.startedAt + settings.stall.timeout)
            return
        }
        stall = nil
        guard run == nil, utterance == nil else { return }
        startRun(trigger: .stallFollowUp, events: ["[waits for your answer]"], directives: [.answerAfterStall])
    }

    var stallAvailable: Bool {
        settings.thinkerSchedule.enabled && elapsed - lastStallAt >= settings.stall.minInterval
    }
}
