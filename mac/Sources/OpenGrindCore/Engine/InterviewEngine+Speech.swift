import Foundation

/// Ears and mouth: speech-input events, end of turn, speculative starts, barge-in, and
/// playback events.
extension InterviewEngine {
    // MARK: - Ears

    func handleInput(_ raw: SpeechInputEvent) {
        if case .level(let level) = raw {
            noteInputLevel(level)
            return
        }
        // The log keeps what the recogniser heard; everything else reads big-O as notation
        // ("time complexity is often" → O(n), "what would each add cost?" "n login" → n log n:
        // ComplexityPhrases, given the interviewer's last line).
        log(.speechInput(event: raw))
        if case .roomMeasured(let measurement) = raw {
            room = measurement
            roomSettled()
            publish()
            return
        }
        let event: SpeechInputEvent = switch raw {
        case .transcript(let text, let start, let end): .transcript(text: rewriteHeard(text), start: start, end: end)
        case .partial(let text, let at): .partial(text: rewriteHeard(text), at: at)
        default: raw
        }
        guard started, !ended else { return }
        guard pausedAt == nil else {
            finishPausedTurn(event)
            return
        }
        switch event {
        case .speechStarted(let at):
            speechStarted(at: at)
        case .partial(let text, let at):
            if turn == nil { speechStarted(at: at) }
            turn?.partial = text
            lastCandidateSpokeAt = elapsed
            if turn?.overlap == true { evaluateBargeIn() }
        case .paused(let at):
            paused(at: at)
        case .resumed(let at):
            guard var t = turn else { speechStarted(at: at); break }
            t.speaking = true
            t.pauseAt = nil
            t.score = nil
            turn = t
            lastCandidateSpokeAt = elapsed
            if let r = run, r.speculative, !r.isEarlyCarryOn { cancelRun(r, restore: false) }
        case .turnScore(let probability, _):
            guard var t = turn, !t.speaking else { break }
            t.score = probability
            turn = t
            maybeStartSpeculative()
            evaluate()
        case .transcript(let text, _, let end):
            guard var t = turn else { break }
            t.decoded = text
            t.decodedEnd = end
            turn = t
            if let r = run, r.speculative, !r.isEarlyCarryOn, r.turnText != text.trimmed { cancelRun(r, restore: false) }
            maybeStartSpeculative()
            evaluate()
        case .problem(let message):
            notice(.speechProblem, message)
        case .evidence(let evidence):
            turn?.evidence = evidence
        case .level, .roomMeasured:
            break
        }
        publish()
    }

    /// With the interview paused, the turn it caught may still finish: its words up to the next
    /// silence were said to the interviewer. Nothing is decided until `resume()`.
    func finishPausedTurn(_ event: SpeechInputEvent) {
        guard var t = turn, !pausedWork.turnSealed else { return }
        switch event {
        case .partial(let text, _):
            t.partial = text
        case .paused(let at):
            t.speaking = false
            t.pauseAt = at
            t.pauseDetectedAt = now
            t.score = nil
        case .turnScore(let probability, _):
            t.score = probability
        case .evidence(let evidence):
            t.evidence = evidence
        case .transcript(let text, _, let end):
            t.decoded = text
            t.decodedEnd = end
            if t.speaking {
                t.speaking = false
                t.pauseAt = end
                t.pauseDetectedAt = now
            }
            pausedWork.turnSealed = true
        case .speechStarted, .resumed:
            pausedWork.turnSealed = true
        case .problem, .level, .roomMeasured:
            break
        }
        turn = t
    }

    /// What the candidate said with big-O written as notation, read against the interviewer's
    /// last line (an answer to "what would each add cost?" is about complexity).
    func rewriteHeard(_ text: String) -> String {
        let question = transcript.last { $0.speaker == .interviewer && !$0.text.isEmpty }?.text
        return ComplexityPhrases.rewrite(text, after: question)
    }

    /// The microphone level for the room's meter. Not logged (it arrives ~15 times a second and
    /// says nothing a replay needs). A level-only change publishes at most every
    /// `inputLevelInterval`; any other event's snapshot carries the latest level anyway.
    func noteInputLevel(_ level: Float) {
        guard started, !ended else { return }
        inputLevel = min(1, max(0, level.isFinite ? level : 0))
        guard now - lastLevelPublishAt >= settings.inputLevelInterval else { return }
        lastLevelPublishAt = now
        publish()
    }

    func speechStarted(at: TimeInterval) {
        lastCandidateSpokeAt = elapsed
        candidateSounds += 1
        if var t = turn {
            // A new onset inside a paused turn is a resumption.
            t.speaking = true
            t.pauseAt = nil
            t.score = nil
            turn = t
            if let r = run, r.speculative, !r.isEarlyCarryOn { cancelRun(r, restore: false) }
            return
        }
        let interviewerTalking = utterance.map { !$0.stopRequested } ?? false
        turn = CandidateTurn(startedAt: at, overlap: interviewerTalking)
        if interviewerTalking {
            evaluateBargeIn()
        } else if let r = run, !r.speculative {
            // They kept talking after we declared end of turn, before any reply was heard.
            if r.trigger == .candidateTurn { replyOwed = r.latency }
            cancelRun(r, restore: true)
            log(.bargeIn(outcome: "falseEndOfTurn", heard: ""))
        }
    }

    func paused(at: TimeInterval) {
        guard var t = turn else { return }
        t.speaking = false
        t.pauseAt = at
        t.pauseDetectedAt = now
        t.score = nil
        turn = t
        evaluate()
    }

    /// The candidate paused while the interviewer is still talking: either it was real
    /// speech (take over) or a backchannel/echo to forget. Run by every `evaluate` while the
    /// paused turn is still over the line, so it sees the re-decode when that arrives.
    ///
    /// The streaming recogniser gives no partial for most short phrases, and the pause comes
    /// before the re-decode: committing the turn then threw a short answer away (seen 2 Nov).
    /// Without words to decide on, the turn waits for its re-decode; one with too few to stop the
    /// line stays a turn, judged when the line ends.
    func resolveOverlapAtPause(_ t: CandidateTurn, _ u: Utterance) {
        let decoded = t.hasFreshTranscript(tolerance: settings.transcriptTolerance)
        let text = t.bestText(tolerance: settings.transcriptTolerance)
        let line = u.displayText + " " + u.spokenText
        let decision = settings.bargeIn.decide(
            route: settings.outputRoute, speechDuration: (t.pauseAt ?? now) - t.startedAt, partial: text, interviewerLine: line)
        switch decision {
        case .takeOver:
            // The line's echo through the speakers: words only the re-decode heard, and unsure
            // ones. It used to stop the line and be dropped as echo a moment later (12 Nov: up to
            // four stops a minute, each followed by the cut sentence said again).
            if decoded, let reason = settings.echoFilter.overLineReason(route: settings.outputRoute, evidence: t.evidence) {
                turn = nil
                sendInput(.commitTurn)
                dropFragment(t, text: text, reason: reason)
                log(.bargeIn(outcome: BargeInPolicy.Decision.echo.rawValue, heard: text))
                return
            }
            // The re-decode is the first look at the words, and noise that became words has no
            // partial: the noise filter judges it as it would a finished turn before it stops the line.
            if decoded, case .noise(let reason) = fragmentVerdict(t, text: text) {
                turn = nil
                sendInput(.commitTurn)
                dropFragment(t, text: text, reason: reason)
            } else {
                takeOver()
            }
        case .keepListening:
            // Not decisive yet: wait for the re-decode, and keep what it hears if it hears anything.
            // Only a re-decode with no words at all is a turn of nothing.
            guard decoded, text.isEmpty else { return }
            fallthrough
        case .backchannel, .echo:
            turn = nil
            sendInput(.commitTurn)
            log(.bargeIn(outcome: decision.rawValue, heard: text))
        }
    }

    // MARK: - End of turn

    func evaluateTurnEnd() {
        guard let t = turn, !t.speaking, !t.overlap, let pauseAt = t.pauseAt else { return }
        // Push-to-talk: while the key is held a pause is only a pause; the release ends the turn.
        if settings.pushToTalk && talkHeld && !t.released { return }
        let silence = now - pauseAt
        let text = t.decoded ?? t.partial
        let required = t.released ? 0 : settings.turnPolicy.requiredSilence(score: t.score, text: text, phase: phase)
        if silence < required {
            scheduleWake(at: pauseAt + required)
            return
        }
        // Prefer the accurate re-decode; wait a little for it before falling back to the partial.
        if !t.hasFreshTranscript(tolerance: settings.transcriptTolerance) && silence < required + settings.transcriptWait {
            scheduleWake(at: pauseAt + required + settings.transcriptWait)
            return
        }
        declareEndOfTurn(t)
    }

    func declareEndOfTurn(_ t: CandidateTurn) {
        turn = nil
        sendInput(.commitTurn)
        let text = t.bestText(tolerance: settings.transcriptTolerance)
        let pauseAt = t.pauseAt ?? now
        // The empty, listening-noise, echo and noise branches keep an early carry-on: on speakers every echo tail would
        // otherwise drop the next stretch the lesson had already asked for.
        guard !text.isEmpty else {
            if let r = run, r.speculative, !r.isEarlyCarryOn { cancelRun(r, restore: false) }
            goOnAfterFalseCut(t)
            return
        }
        // A listening noise that started over the interviewer's line isn't a turn.
        if t.beganDuringInterviewer && settings.bargeIn.isBackchannel(text) {
            if let r = run, r.speculative, !r.isEarlyCarryOn { cancelRun(r, restore: false) }
            log(.bargeIn(outcome: "backchannel", heard: text))
            goOnAfterFalseCut(t)
            return
        }
        // The interviewer's own voice back through the speakers, ending as its line ended.
        if utterance == nil, let reason = settings.echoFilter.echoReason(
            route: settings.outputRoute, beganDuringLine: t.beganDuringInterviewer,
            endedAfterLine: elapsed(at: pauseAt) - lastInterviewerLineEnd, text: text, evidence: t.evidence,
            line: lastInterviewerLine) {
            if let r = run, r.speculative, !r.isEarlyCarryOn { cancelRun(r, restore: false) }
            dropFragment(t, text: text, reason: reason)
            goOnAfterFalseCut(t)
            return
        }
        switch fragmentVerdict(t, text: text) {
        case .turn:
            break
        case .noise(let reason):
            if let r = run, r.speculative, !r.isEarlyCarryOn { cancelRun(r, restore: false) }
            dropFragment(t, text: text, reason: reason)
            goOnAfterFalseCut(t)
            return
        case .unclear(let reason):
            // A word that may answer the question just asked: the talker hears it as unclear,
            // to answer or check ("Seven?"), instead of waiting for an answer it was given.
            if let r = run { cancelRun(r, restore: false) }
            dropFragment(t, text: text, reason: reason + ", passed on as unclear")
            lastCandidateSpokeAt = elapsed(at: pauseAt)
            var latency = TurnLatency(trigger: RunTrigger.candidateTurn.rawValue)
            latency.speechEndedAt = pauseAt
            latency.pauseDetectedAt = t.pauseDetectedAt
            latency.endOfTurnAt = now
            startRun(trigger: .candidateTurn, events: ["[possibly said: \"\(text)\" (unclear)]"], latency: latency)
            return
        }
        if let voice = t.evidence?.meanVoice, text.spokenWords.count > settings.noiseFilter.maxWords {
            sessionVoices.append(voice)
            if sessionVoices.count > 25 { sessionVoices.removeFirst(sessionVoices.count - 25) }
        }
        appendTranscript(TranscriptEntry(speaker: .candidate, text: text, start: elapsed(at: t.startedAt), end: elapsed(at: pauseAt)))
        lastCandidateSpokeAt = elapsed(at: pauseAt)
        noteThinkingTimeRequest(text)
        // A walkthrough, or a stepped lesson's explanation: "okay" or "got it" in the gap is listening, not a turn. Nothing is asked; the lesson goes on after
        // the beat, with the next stretch it may already have asked for.
        if carryingOn && settings.bargeIn.isBackchannel(text) && !settings.turnPolicy.asksForThinkingTime(text) {
            if let r = run, !r.isEarlyCarryOn { cancelRun(r, restore: false) }
            log(.bargeIn(outcome: "backchannel", heard: text))
            // Its first sound cancelled an answer still being written to their question (`speechStarted`): answer it now.
            if replyOwed != nil { answerOwedReply() }
            return
        }
        // Words of theirs: what they say now replaces a step they picked and haven't heard yet.
        walk?.pickedPending = nil
        stepAnswerHeard(text)

        // Reuse the speculative request only if it answers this exact text under the same
        // directives and the same "Not yet:" line (it was computed with this turn counted, but
        // an edit since may have changed what the guards would accept).
        if var r = run, r.speculative, r.turnText == text,
           directiveKey(r.directives) == directiveKey(directivesForTurn(extra: directives(forTurn: text)
                + lostDirectives(lostState(forTurn: text)))),
           r.moveNote == phaseGuards.note(phaseFacts()) {
            r.speculative = false
            r.latency.endOfTurnAt = now
            run = r
            commitSpeculative()
        } else {
            if let r = run { cancelRun(r, restore: false) }
            var latency = TurnLatency(trigger: RunTrigger.candidateTurn.rawValue)
            latency.speechEndedAt = pauseAt
            latency.pauseDetectedAt = t.pauseDetectedAt
            latency.endOfTurnAt = now
            startRun(trigger: .candidateTurn, extra: text, latency: latency)
        }
        requestThinker(.candidateTurn, delay: settings.thinkerSchedule.turnDebounce)
    }

    /// Starts the talker at a confident pause on the re-decoded text. Nothing is spoken
    /// until end of turn; if the candidate resumes, the request is cancelled.
    func maybeStartSpeculative() {
        guard settings.speculativeStart, let t = turn, !t.speaking, !t.overlap, let pauseAt = t.pauseAt,
              t.hasFreshTranscript(tolerance: settings.transcriptTolerance), let text = t.decoded?.trimmed,
              utterance == nil, stall == nil, !(settings.pushToTalk && talkHeld), fragmentVerdict(t, text: text) == .turn,
              settings.turnPolicy.shouldStartSpeculatively(score: t.score, text: text, phase: phase)
        else { return }
        if let r = run {
            // An early carry-on stays until end of turn says whether this was words.
            guard r.speculative, !r.isEarlyCarryOn, r.turnText != text else { return }
            cancelRun(r, restore: false)
        }
        var latency = TurnLatency(trigger: RunTrigger.candidateTurn.rawValue, speculative: true)
        latency.speechEndedAt = pauseAt
        latency.pauseDetectedAt = t.pauseDetectedAt
        startRun(trigger: .candidateTurn, extra: text, speculative: true, latency: latency)
    }

    func directiveKey(_ directives: [Directive]) -> [String] { directives.map(\.text) }

    /// Whether this turn is words, noise, or unclear (`NoiseFilter`), judged on the evidence that
    /// came with its fresh transcript and on what was just asked. Push-to-talk turns always
    /// count: holding the key says it was meant.
    func fragmentVerdict(_ t: CandidateTurn, text: String) -> FragmentVerdict {
        guard !settings.pushToTalk, t.hasFreshTranscript(tolerance: settings.transcriptTolerance) else { return .turn }
        let context = FragmentContext(answersQuestion: answersQuestion(t), sessionVoices: sessionVoices)
        return settings.noiseFilter.verdict(text: text, evidence: t.evidence, context: context)
    }

    /// The turn began within `NoiseFilter.answerWindow` of an interviewer's line that ended in a
    /// question, with nothing said since and not over a line.
    func answersQuestion(_ t: CandidateTurn) -> Bool {
        guard utterance == nil, !t.beganDuringInterviewer,
              let last = transcript.last(where: { $0.speaker != .event }), last.speaker == .interviewer
        else { return false }
        let line = last.text.trimmingCharacters(in: .whitespacesAndNewlines.union(CharacterSet(charactersIn: "\"'”’)")))
        return line.hasSuffix("?") && elapsed(at: t.startedAt) - (last.end ?? last.start) <= settings.noiseFilter.answerWindow
    }

    /// The speech that cancelled a reply as a false end of turn came to nothing: answer the
    /// words before it, which are pending in the conversation. Without this they waited for
    /// the next real turn (a recorded Learn session: "can you show it to me on
    /// board", then a dropped "Okay.", then 20 s of silence until "Hello, are you there?").
    ///
    /// With no reply owed, an opening nobody heard is: it is asked for again (`askForOwedIntro`).
    func answerOwedReply() {
        guard let owed = replyOwed else {
            askForOwedIntro()
            return
        }
        guard run == nil, utterance == nil else { return }
        replyOwed = nil
        var latency = TurnLatency(trigger: RunTrigger.candidateTurn.rawValue)
        latency.speechEndedAt = owed.speechEndedAt
        latency.pauseDetectedAt = owed.pauseDetectedAt
        latency.endOfTurnAt = now
        startRun(trigger: .candidateTurn, directives: drawDirective(forTurn: conversation.pending.joined(separator: " ")), latency: latency)
    }

    /// A turn that stopped the interviewer's line has turned out not to be speech: echo, noise,
    /// a listening noise or nothing. The interviewer carries on from the sentence it was cut in,
    /// instead of waiting in silence for words that never came. On speakers in a recorded Learn
    /// session, seven of eight stops were the line's own echo, and each left the room
    /// silent until the learner spoke ("Why do you pause?"). Not again within `falseCutGap`, so
    /// a room whose echo keeps cutting the line can't loop; then it waits, as before.
    func goOnAfterFalseCut(_ t: CandidateTurn) {
        guard t.cutTheLine, replyOwed == nil, run == nil, utterance == nil, stall == nil, pausedAt == nil,
              elapsed - lastFalseCutGoOn >= Self.falseCutGap
        else {
            answerOwedReply()
            return
        }
        lastFalseCutGoOn = elapsed
        conversation.withdraw(Self.cutsInMark)
        log(.bargeIn(outcome: "falseCut", heard: ""))
        startRun(trigger: .afterFalseCut, directives: [.finishFalselyCutLine])
    }

    static let falseCutGap: TimeInterval = 10
    /// What a take-over puts in the conversation after the cut line.
    static let cutsInMark = "[cuts in]"

    func dropFragment(_ t: CandidateTurn, text: String, reason: String) {
        droppedFragments.append(DroppedFragment(at: elapsed(at: t.startedAt), text: text, reason: reason, evidence: t.evidence!))
        if droppedFragments.count > 20 { droppedFragments.removeFirst(droppedFragments.count - 20) }
        log(.fragmentDropped(text: text, reason: reason))
    }

    // MARK: - Push-to-talk

    /// The talk key (or the room's hold button) went down or up. Up ends the turn as soon as
    /// its text is in: no silence to wait out, no turn score to wait for. Only with
    /// `EngineSettings.pushToTalk`; the session gates the microphone itself.
    public func setTalkHeld(_ held: Bool) {
        guard settings.pushToTalk, held != talkHeld else { return }
        talkHeld = held
        guard started, !ended, var t = turn else { return }
        if held {
            // Pressed again before the turn went out: it carries on.
            t.released = false
        } else {
            t.released = true
            if t.speaking {
                t.speaking = false
                t.pauseAt = now
                t.pauseDetectedAt = now
                t.score = nil
            }
        }
        turn = t
        evaluate()
    }

    // MARK: - Barge-in

    func evaluateBargeIn() {
        guard let t = turn, t.overlap, let u = utterance, !u.stopRequested else { return }
        // A reply that is read (the person talks, nothing is spoken) is never cut by speech: it is on screen in a second or two,
        // nobody is interrupted, and a half-shown reply is worth nothing. Their words become their turn when it finishes.
        guard deps.speechOutput != nil else { return }
        if u.audibleAt == nil {
            abandonUnheardReply()
            return
        }
        // Holding the talk key over the interviewer is asking for the floor, not an echo.
        if settings.pushToTalk {
            takeOver()
            return
        }
        if !t.speaking && t.pauseAt != nil {
            resolveOverlapAtPause(t, u)
            return
        }
        let decision = settings.bargeIn.decide(
            route: settings.outputRoute, speechDuration: now - t.startedAt, partial: t.liveText,
            interviewerLine: u.displayText + " " + u.spokenText)
        if decision == .takeOver { takeOver() }
    }

    /// The candidate started talking after end of turn but before the reply was audible:
    /// the end of turn was premature. Drop the reply without a trace and keep their words.
    func abandonUnheardReply() {
        guard let u = utterance else { return }
        if let r = run, r.utteranceID == u.id { cancelRun(r, restore: false) }
        utterance = nil
        u.continuation?.finish()
        if let output = deps.speechOutput { Task { await output.stop(id: u.id) } }
        sendInput(.interviewerSpeaking(false))
        transcript.removeAll { $0.id == u.transcriptID }
        if let p = u.prepared { conversation.restore(p) }
        // Nobody heard the opening: it is still owed, and the reply to their words carries it (`introOwed`).
        if var t = turn { t.overlap = false; turn = t }
        log(.bargeIn(outcome: "beforeAudio", heard: turn?.liveText ?? ""))
    }

    /// The candidate takes the floor: stop the line now; history gets only what was heard.
    func takeOver() {
        guard var u = utterance, !u.stopRequested else { return }
        u.stopRequested = true
        utterance = u
        if let r = run, r.utteranceID == u.id { cancelRun(r, restore: false) }
        if var t = turn { t.overlap = false; t.cutTheLine = true; turn = t }
        // Pending content follows the interviewer's (truncated) line in history.
        conversation.add(Self.cutsInMark)
        log(.bargeIn(outcome: "takeOver", heard: turn?.liveText ?? ""))
        if let output = deps.speechOutput {
            sendInput(.interviewerSpeaking(false))
            Task { await output.stop(id: u.id) }
        } else {
            finalizeUtterance(heardSpoken: u.heardSpoken, completed: false)
        }
    }

    // MARK: - Mouth

    func handlePlayback(_ event: PlaybackEvent) {
        switch event {
        case .started(let id, _):
            if backchannelIDs.contains(id) { return }
            log(.playback(event: event))
            guard var u = utterance, u.id == id, u.audibleAt == nil else { return }
            u.audibleAt = now
            utterance = u
            if let r = run, r.utteranceID == id {
                run?.latency.firstAudioAt = now
                latestLatency = run?.latency
            } else {
                utterance?.latency?.firstAudioAt = now
                latestLatency = utterance?.latency
            }
            if u.isIntro { problemRevealed = true }
            walkLineSounded(u)
            showDueDrawings()
        case .progress(let id, let heard, _):
            guard utterance?.id == id else { return }
            utterance?.heardSpoken = heard
            showDueDrawings()
        case .finished(let id, let heard, let completed, _):
            if backchannelIDs.remove(id) != nil { return }
            log(.playback(event: event))
            guard let u = utterance, u.id == id else { return }
            finalizeUtterance(heardSpoken: heard, completed: completed && !u.stopRequested, endedByMouth: true)
        }
        publish()
    }
}
