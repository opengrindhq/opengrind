import Foundation

/// Talker turns: building the request, streaming and parsing the reply, filtering and
/// speaking it sentence by sentence, and committing what was heard to history.
extension InterviewEngine {
    // MARK: - Starting a turn

    /// Starts a talker request. Only one exists at a time: a new one cancels the old.
    ///
    /// - Parameters:
    ///   - extra: the candidate turn being answered; it joins history only when committed.
    ///   - events: bracketed events to add first (`[silent for 45 s]`).
    ///   - opener: a stock line to speak immediately, before the model answers (cut-ins).
    ///   - retryOf: the tag a refused reply started with, when this run asks again.
    func startRun(
        trigger: RunTrigger, extra: String? = nil, events: [String] = [], directives runDirectives: [Directive] = [],
        speculative: Bool = false, opener: String? = nil, latency: TurnLatency? = nil, isNudge: Bool = false,
        retryOf: ControlTag? = nil
    ) {
        guard started, !ended else { return }
        startingRun = true
        if let u = utterance {
            // Should not happen (callers check), but never let two lines overlap.
            if !u.stopRequested, let output = deps.speechOutput { Task { await output.stop(id: u.id) } }
            finalizeUtterance(heardSpoken: u.heardSpoken, completed: false)
        }
        if let r = run { cancelRun(r, restore: r.utteranceID == nil && !r.speculative) }
        startingRun = false
        if !speculative {
            forgetPreflightsNotHeld()
            // Any request the engine makes now is what Go on asked for, or replaces it.
            walk?.goOnNow = false
        }
        // Any reply sent now carries the pending words a false end of turn left owed.
        if !speculative { replyOwed = nil }
        for event in events { addEvent(event) }

        // Until the intro has been heard, whatever is said next is the intro (`introOwed`).
        let carriesIntro = trigger == .intro || introOwed
        if carriesIntro && !speculative {
            introAskedAtSound = candidateSounds
            // `openingUnplayed` describes the latest line of the opening only.
            openingUnplayed = false
        }
        // A Socratic lesson's lost switch and backstop, with the turn being answered counted (`InterviewEngine+Lost.swift`).
        let lostNow = lostState(forTurn: extra)
        let directives = directivesForTurn(extra: runDirectives + directives(forTurn: extra) + lostDirectives(lostNow, given: runDirectives),
                                           includeCutIn: trigger != .cutIn)
        // Every other request's turn is already in the transcript; a speculative one's isn't yet.
        let state = turnState(directives: directives, pendingTurn: speculative ? extra : nil)
        // A Codebase interview's history keeps each state short (help keeps its ladder and notes whole): kept whole, the project in it grew every later prompt.
        let prepared = conversation.prepare(
            state: state.render(), historyState: Self.holdsHands(config) ? state.renderForHistory() : nil, extra: extra)
        var request = talkerPrompt.request(
            messages: prepared.messages, model: settings.talkerModel, maxTokens: settings.talkerMaxTokens,
            effort: settings.talkerEffort, thinking: settings.talkerThinking)
        if !talkerSeesImages { request = request.replacingImages(with: Self.pictureUnseen) }

        runGeneration += 1
        let generation = runGeneration
        var lat = latency ?? TurnLatency(trigger: trigger.rawValue)
        lat.speculative = speculative
        lat.requestSentAt = now
        var r = TalkerRun(
            generation: generation, trigger: trigger, speculative: speculative, turnText: extra?.trimmed,
            prepared: prepared, directives: directives,
            filter: outputFilter.session(context: filterContext(directives: directives)), latency: lat)
        r.opener = opener
        r.carriesIntro = carriesIntro
        if walking {
            // A short turn of theirs ("So it's the cache, right?") gets a short answer; a reply that opens a step lifts it.
            if trigger == .candidateTurn || trigger == .typed, let turn = extra?.trimmed, !turn.isEmpty,
               turn.spokenWords.count <= settings.outputFilter.shortTurnWords {
                r.filter.shortAnswer = true
            }
            r.holdsClosingQuestion = trigger == .carryOn
        } else if trigger == .carryOn, stepCarriesOn {
            // A stepped lesson's stretch of explanation asks nothing; one that opens the next step may end on its question.
            r.holdsClosingQuestion = true
        }
        if lostApplies && lostNow.on {
            // While they're lost, a question that ends the reply isn't said.
            r.holdsClosingQuestion = true
            r.cutsClosingQuestion = true
        }
        r.isNudge = isNudge
        r.retryOf = retryOf
        r.moveNote = state.moveNote
        r.repetition = repetitionGuard(for: trigger, opener: opener, turnText: extra)
        r.askedAtWork = workRevision
        r.askedAtBoard = boardRevision
        r.toldOutOfRange = walk?.outOfRange
        // A written step's part of the map, held while its question waited: lit by the first reply after the answer was taken.
        if trigger != .pickedStep, let i = walk?.current, writtenAnswerTaken(at: i) { r.mapLight = unlitPart(at: i) }
        run = r
        lastTalkerRequestAt = elapsed
        // The note is said once; a speculative request only uses it if it's committed.
        if !speculative { repeatNoteDue = false }
        let model = deps.talker
        run?.task = Task { [weak self] in
            guard let self else { return }
            await InterviewEngine.streamTalker(model: model, request: request, generation: generation, engine: self)
        }
        if let opener { appendChunk(opener) }
        publish()
    }

    /// The directives for a turn: the caller's, pending one-shots, and the engine's own.
    func directivesForTurn(extra: [Directive] = [], includeCutIn: Bool = true) -> [Directive] {
        var all: [Directive] = introOwed ? [introDirective] : []
        // Words of theirs before the opening was heard: answer them, then open (`directives(forTurn:)` adds it for a turn being answered).
        if introOwed && !config.isHelp && transcript.contains(where: { $0.speaker == .candidate }) { all.append(.answerBeforeOpening) }
        for d in extra + pendingDirectives + computedDirectives(includeCutIn: includeCutIn) where !all.contains(d) {
            all.append(d)
        }
        // Not while they ask for a moment ("Sorry, one second"): the okay is all that reply says, and the opening is
        // finished when they're back.
        if openingCut && phase <= .clarify && !all.contains(.finishFalselyCutLine) && !all.contains(.finishCutLine)
            && !all.contains(.thinkingTime) {
            all.append(.finishCutOpening)
        }
        // A cut-in directive from the caller supersedes the computed one.
        if all.contains(where: { if case .cutIn(_, _, true) = $0 { true } else { false } }) {
            all.removeAll { if case .cutIn(_, _, false) = $0 { true } else { false } }
        }
        if repeatNoteDue && !all.contains(.repeatedLine) { all.append(.repeatedLine) }
        return all
    }

    func turnState(directives: [Directive], pendingTurn: String? = nil) -> TalkerTurnState {
        let facts = phaseFacts(pendingTurn: pendingTurn)
        var state = TalkerTurnState(
            elapsed: elapsed, totalDuration: totalSeconds, phase: phase, phaseElapsed: phaseElapsed,
            phaseBudget: phaseGuards.effectiveBudget(facts), language: language, code: code,
            codeEditedAgo: lastTypedAt.map { elapsed - $0 }, lastRun: latestRun,
            lastRunAgo: testRuns.last.map { elapsed - $0.at } ?? seedRunAt.map { elapsed - $0 }, hintLevelGiven: hintLevelGiven, hintLevels: hintLevels,
            notebook: notebook, notebookAge: notebookAt.map { elapsed - $0 }, clarifications: clarifications,
            directives: directives.map { $0.text(for: config.dossier.format, round: config.dossier.designRound) }, stallAvailable: stallAvailable)
        state.format = config.dossier.format
        state.round = config.dossier.designRound
        state.buildStageLine = buildStageLine
        if config.dossier.isCodebaseRound {
            state.codebaseLines = codebaseLines(forThinker: false)
            // The voice sees only the examples of a run, as the room shows them.
            state.lastRun = codebaseShownRun(latestRun)
            var context = filterContext(directives: [])
            context.holdsThroughWrapUp = true
            let filter = outputFilter
            let held = context
            state.dropsNoteLine = { line in filter.leaks(line, context: held) }
        }
        state.drewAgo = lastDrewAt.map { elapsed - $0 }
        state.linesWritten = codeLinesWritten
        state.startedIn = languageSwitches.isEmpty ? nil : config.language
        state.lastRunAt = testRuns.last?.at
        state.yours = yoursLineNow
        state.notebookCurrent = notebookIsCurrent
        state.showsDueHint = directives.contains { if case .hint = $0 { true } else { false } }
        state.moveNote = phaseGuards.note(facts)
        state.drawingAgo = drawingAgo
        state.untimed = teaching
        state.solutionLine = solutionLine
        state.lessonLine = lessonLine()
        state.standing = lostStanding(lostState(forTurn: pendingTurn))
        talkerReportOffered = nil
        if teaching { state.boardDrawings = teachingBoardLine() } else if config.usesCues { state.boardDrawings = cueBoardLine(forThinker: false) }
        state.drawingProblems = drawingProblems
        drawingProblemsTold = drawingTrouble.count
        state.boardNews = boardNews
        boardNewsTold = boardNews.count
        return state
    }

    /// The repetition check for a new reply: none for the intro (nothing to repeat), a line a
    /// pause or a sound that wasn't speech cut (they missed it, so saying it again is the point),
    /// a cut-in whose opener is already playing (the model only adds a question to a stock line),
    /// or a turn that asks the interviewer to say it again, where a repeat is the right answer.
    func repetitionGuard(for trigger: RunTrigger, opener: String?, turnText: String?) -> RepetitionGuard? {
        let s = settings.repetition
        // A carry-on is checked: a stretch said again is the failure to catch. A picked step is the learner asking to hear it.
        guard s.enabled, trigger != .intro, trigger != .afterPause, trigger != .afterFalseCut, trigger != .pickedStep, opener == nil
        else { return nil }
        if let turnText, s.asksForRepeat(turnText) { return nil }
        let check = RepetitionGuard(recentLines: recentLines(), minWords: s.minWords)
        return check.isEmpty ? nil : check
    }

    /// What the output filter needs for this reply. The candidate's text is their speech and
    /// the code they wrote, not the starter's lines (`OutputFilter.ownCode`).
    func filterContext(directives: [Directive]) -> OutputFilter.Context {
        var level = hintLevelGiven
        for case .hint(let l, _) in directives { level = max(level, l) }
        let said = transcript.filter { $0.speaker == .candidate }.map(\.text).joined(separator: " ")
            + "\n" + OutputFilter.ownCode(code, starter: starterCode) + buildTextRead + codebaseTextRead
        var context = OutputFilter.Context(phase: phase, hintLevelReached: level, candidateText: said, recentLines: recentLines())
        // What they said since the interviewer last spoke.
        context.lastCandidateTurn = transcript.reversed().prefix { $0.speaker != .interviewer }.filter { $0.speaker == .candidate }
            .reversed().map(\.text).joined(separator: " ")
        // Help's wrap-up still holds the technique's words back until the solution is shown.
        // A Codebase Interview holds a bug's words back through wrap-up: a bug never found is never named.
        context.holdsThroughWrapUp = helpHoldsBack || config.dossier.isCodebaseRound
        context.teaching = teaching
        context.walking = walking
        return context
    }

    /// Said when the talker answers a question put to it with [WAIT] twice.
    static let directQuestionFallback = "Your call. Go with the one you think matters most, and tell me why."

    /// The phase's neutral line, one not said in the last few lines.
    func fallbackLine() -> String {
        OutputFilter.fallbackLine(for: phase, avoiding: recentLines(), teaching: teaching, walking: walking)
    }

    /// The interviewer's last lines, as many as the repetition guard compares with.
    func recentLines() -> [String] {
        transcript.filter { $0.speaker == .interviewer && !$0.text.isEmpty }.suffix(settings.repetition.window).map(\.text)
    }

    /// Cancels a talker request. `restore` puts its candidate text back into pending
    /// content (for committed requests nobody heard an answer to).
    func cancelRun(_ r: TalkerRun, restore: Bool) {
        r.task?.cancel()
        if run?.generation == r.generation { run = nil }
        if restore { conversation.restore(r.prepared) }
    }

    // MARK: - Streaming

    /// Runs off the actor: reads the model stream, parses tags and sentences, and hands
    /// results to the engine. Stops when the engine says the reply is no longer wanted.
    static func streamTalker(model: any ChatModel, request: ChatRequest, generation: Int, engine: InterviewEngine) async {
        var parser = TalkerReplyParser()
        var sawToken = false
        do {
            for try await event in model.stream(request) {
                try Task.checkCancellation()
                switch event {
                case .firstByte:
                    await engine.talkerFirstByte(generation)
                case .textDelta(let delta):
                    let outputs = parser.feed(delta)
                    let first = !sawToken
                    sawToken = true
                    guard await engine.talkerDelta(generation, raw: delta, outputs: outputs, firstToken: first) else { return }
                case .completed(let completion):
                    await engine.talkerCompleted(generation, outputs: parser.finish(), completion: completion)
                    return
                }
            }
            try Task.checkCancellation()
            await engine.talkerFailed(generation, ChatModelError.noCompletion)
        } catch is CancellationError {
            return
        } catch {
            if Task.isCancelled { return }
            await engine.talkerFailed(generation, error)
        }
    }

    func talkerFirstByte(_ generation: Int) {
        guard run?.generation == generation else { return }
        run?.latency.firstByteAt = now
    }

    /// Returns false when the stream should stop (stale, `[WAIT]`, a stall, or a refused move).
    func talkerDelta(_ generation: Int, raw: String, outputs: [TalkerReplyParser.Output], firstToken: Bool) -> Bool {
        guard var r = run, r.generation == generation else { return false }
        if firstToken { r.latency.firstTokenAt = now }
        r.raw += raw
        run = r
        for output in outputs {
            guard let current = run, current.generation == generation else { return false }
            if current.speculative {
                run?.buffered.append(output)
                // A speculative [WAIT] needs nothing more from the model.
                if case .tag(.wait) = output, current.buffered.isEmpty { run?.waited = true }
            } else {
                apply(output)
            }
        }
        publish()
        guard let current = run, current.generation == generation else { return false }
        return !(current.waited || current.stalled || current.closedEarly)
    }

    func talkerCompleted(_ generation: Int, outputs: [TalkerReplyParser.Output], completion: ChatCompletion) {
        guard run?.generation == generation else { return }
        usage.record(completion.usage, model: completion.model, purpose: .talker)
        log(.modelCall(purpose: .talker, model: completion.model, usage: completion.usage, stopReason: completion.stopReason,
                       timeToFirstToken: completion.timeToFirstToken, totalTime: completion.totalTime))
        run?.completion = completion
        for output in outputs {
            guard let current = run, current.generation == generation else { return }
            if current.speculative { run?.buffered.append(output) } else { apply(output) }
        }
        if let current = run, current.generation == generation, !current.speculative { finishRun() }
        publish()
    }

    /// The talker failed after its client's retries (a few seconds at most, `RetryPolicy.lowLatency`).
    ///
    /// The interview pauses, clock and all, and the snapshot carries the failure for the room
    /// to explain, with Retry and Switch model; nothing is spoken in its place. There is no
    /// stock "sorry" line and no backup model: by the user's choice the app never carries on
    /// on a model nobody picked, and a line covering for a model that will fail again only
    /// delays the moment the person learns why. What the candidate said
    /// goes back into the pending turn, so `retryTalker()` asks the same thing again.
    func talkerFailed(_ generation: Int, _ error: Error) {
        guard let r = run, r.generation == generation else { return }
        let failure = ModelFailure(error, purpose: .talker, providerName: deps.talker.providerName, model: settings.talkerModel)
        log(.notice(notice: EngineNotice(
            at: elapsed, kind: .modelError, message: "The interviewer's model failed (\(failure.kind.rawValue)): \(failure.detail)")))
        if r.speculative {
            // The committed request at end of turn will ask again, and pause if it fails too.
            run = nil
            publish()
            return
        }
        var retry: (trigger: RunTrigger, directives: [Directive])?
        if r.delivered > 0 || r.stalled {
            // Part of the line was heard: keep it, and ask nothing again on retry.
            finishRun()
        } else {
            run = nil
            if let u = utterance, u.id == r.utteranceID {
                // A cut-in opener is already out; close the line on it.
                finishUtterance(actions: [])
            } else if r.directives.contains(.timeUp) {
                // Time is up anyway: close the interview on the stock line rather than pause it.
                speakStockLine(settings.lines.timeUpFallback, committing: r.prepared, actions: [.endInterview(.timeUp)])
                publish()
                return
            } else {
                conversation.restore(r.prepared)
                if r.trigger.isOwed { retry = (r.trigger, r.directives) }
            }
        }
        talkerFailure = failure
        talkerRetry = retry
        pause()
        // `talkerRetry` says what Retry asks; a line part-heard here stays as it was.
        pausedWork.ask = nil
        pausedWork.lineCut = false
    }

    /// Clears a talker failure and resumes the interview: the clock runs again and the failed
    /// request is asked again (on the talker in place now, after `replaceTalker` if the room
    /// switched model).
    public func retryTalker() {
        guard talkerFailure != nil, started, !ended else { return }
        talkerFailure = nil
        let retry = talkerRetry
        talkerRetry = nil
        // The retry asks for itself: nothing else (an owed opening) is started as the clock runs again.
        startingRun = retry != nil
        resume()
        startingRun = false
        log(.notice(notice: EngineNotice(at: elapsed, kind: .modelError, message: "Retrying the interviewer's model.")))
        if let retry {
            startRun(trigger: retry.trigger, directives: retry.directives)
        } else {
            publish()
        }
    }

    /// Puts another model in the talker's place for the rest of the interview. Takes effect
    /// on the next request; the conversation, transcript and code are untouched.
    public func replaceTalker(
        _ model: any ChatModel, modelID: String, effort: Effort?, thinking: ThinkingMode, maxTokens: Int
    ) {
        if let r = run {
            cancelRun(r, restore: r.utteranceID == nil && !r.speculative)
            // The engine dropped that request, not their sound: the new model is asked for the opening.
            if r.carriesIntro && r.utteranceID == nil { introAskedAtSound = nil }
            // A line already started ends on what was written: it plays out and is committed, and an opening nobody heard stays owed.
            if let id = r.utteranceID, utterance?.id == id, utterance?.feedDone == false { finishUtterance(actions: []) }
        }
        let sawImages = talkerSeesImages
        deps.talker = model
        settings.talkerModel = modelID
        settings.talkerEffort = effort
        settings.talkerThinking = thinking
        settings.talkerMaxTokens = maxTokens
        // A model that sees differently gets the board its own way (the picture, or the note).
        if talkerSeesImages != sawImages { attachBoardForTalker() }
        log(.notice(notice: EngineNotice(
            at: elapsed, kind: .modelError, message: "The interviewer's model is now \(modelID) (\(model.providerName)).")))
        publish()
    }

    /// What a person reads in a notice: the error's own description (`ChatModelError` and
    /// `StructuredReplyError` say what happened and what to do), else its debug text.
    static func describe(_ error: Error) -> String {
        (error as? LocalizedError)?.errorDescription ?? String(describing: error)
    }

    // MARK: - Applying the reply

    /// Commits a speculative request at end of turn: replays what it buffered.
    func commitSpeculative() {
        guard var r = run else { return }
        r.speculative = false
        r.latency.speculative = true
        replyOwed = nil
        if r.directives.contains(.repeatedLine) { repeatNoteDue = false }
        let buffered = r.buffered
        r.buffered = []
        let alreadyWaited = r.waited
        r.waited = false
        run = r
        if alreadyWaited {
            apply(.tag(.wait))
            return
        }
        for output in buffered {
            guard run?.generation == r.generation else { return }
            apply(output)
        }
        if let current = run, current.generation == r.generation, current.completion != nil { finishRun() }
    }

    func apply(_ output: TalkerReplyParser.Output) {
        guard let r = run else { return }
        switch output {
        case .tag(let tag):
            // The parser reports a tag only when it opens the reply: nothing has been said yet.
            run?.tags.append(tag)
            switch tag {
            case .wait:
                guard r.delivered == 0 && r.opener == nil && !r.stalled else { break }
                if waitAnswersADirectQuestion(r) {
                    logGuard("[WAIT] to a question for the interviewer (\"\(r.turnText ?? "")\"): asked again for an answer")
                    askAgain(r, adding: .answerDirectQuestion, retryOf: .wait)
                } else if r.retryOf == .wait, r.directives.contains(.answerDirectQuestion), config.dossier.isDesign {
                    // A design interview asked again for an answer and still [WAIT]: the candidate isn't left in silence. Three "do you want X or
                    // Y?" questions in one interview went unanswered until they asked again (13 Dec).
                    logGuard("[WAIT] again to their question: said the stock answer")
                    run?.closedEarly = true
                    appendChunk(Self.directQuestionFallback)
                    run?.delivered += 1
                    finishRun()
                } else {
                    finishWaited()
                }
            case .needThinker:
                // Not on the reply that owes the opening: its holding line would pass for the opening. Bare, it gets the stock one.
                if r.delivered == 0 && r.opener == nil && stallAvailable && !r.carriesIntro
                    && (r.trigger == .candidateTurn || r.trigger == .typed) {
                    beginStall()
                }
            case .end, .toCoding, .toTesting, .toFollowUps, .toWrapUp:
                handlePhaseRequest(tag)
            case .yourTurn:
                // The learner asked to write it, or took the teacher's offer: the reply hands over in its own words.
                if !beginYourTurn(reason: "the teacher's \(tag.literal)") {
                    logGuard("ignored \(tag.literal): no walkthrough with code to hand over, or it was handed over already")
                }
            }
        case .strayTag(let raw):
            run?.strayTags.append(raw)
        case .step(let number):
            applyStep(number)
        case .lateEnd(let raw):
            handleLateEnd(raw)
        case .board(let raw, let at):
            guard !r.waited, !r.stalled, !r.closedEarly else { return }
            // The parser gives a tag just before the sentence it sits in: it is read with that sentence.
            run?.waitingBoards.append((raw, at))
        case .sentence(let sentence):
            guard !r.waited, !r.stalled, !r.closedEarly else { return }
            acceptWaitingBoards(sentence: sentence)
            deliver(sentence)
        }
    }

    /// A `[TO_*]` or `[END]` tag opening the reply: a request the phase guards judge.
    func handlePhaseRequest(_ tag: ControlTag) {
        guard let r = run else { return }
        switch phaseGuards.verdict(for: tag, phaseFacts()) {
        case .accept:
            if tag == .end {
                run?.endRequested = true
            } else if let target = tag.targetPhase {
                setPhase(target, reason: "talker \(tag.literal)")
                run?.moved = true
            }
        case .ignore:
            break
        case .refuse(let reason):
            logGuard("refused \(tag.literal) in \(phase.rawValue): \(reason)")
            if r.opener != nil {
                // A cut-in's opener is already playing: let its question through, without the move.
                return
            }
            if r.retryOf != nil, config.dossier.isDesign, !stepping, tag == .toWrapUp {
                // A design interview's wrap-up refused twice, near its close: the retry's words stand, without the move. Said
                // as "What do you think?", the retry lost its closing question with five minutes left (13 Dec).
                return
            }
            if r.retryOf != nil {
                // Refused twice in a row: say the phase's neutral line rather than the reply,
                // which would announce the move. A stepped lesson's carries on: its refusal says not to ask
                // where to go next, and "Where would you like to go from here?" was said after it (13 Dec).
                run?.closedEarly = true
                appendChunk(stepping ? OutputFilter.fallbackLine(for: phase, avoiding: recentLines(), walking: true) : fallbackLine())
                run?.delivered += 1
                finishRun()
                return
            }
            // Nothing has been said: drop this reply and ask again, saying why. One extra
            // request on this turn, and no line that announces a move the interview won't make.
            askAgain(r, adding: stepping ? .lessonMoveRefused(tag, reason: reason) : .moveRefused(tag, stay: phase, reason: reason),
                     retryOf: tag)
        }
    }

    /// An `[END]` after the reply's first words, most often after the goodbye. The words around it
    /// are the goodbye and are said; the interview ends after them if the guards would have let
    /// an opening `[END]` through. Before this, such a tag was removed and a talker that always
    /// wrote it there never ended the interview (18 Nov: 7 goodbyes in a row, 11 minutes past
    /// wrap-up). Nothing here asks the talker again: what was said can't be unsaid.
    func handleLateEnd(_ raw: String) {
        guard let r = run, !r.waited, !r.stalled, !r.closedEarly else { return }
        if r.endRequested { return }
        if r.moved {
            // A reply that moved the interview to wrap-up ends on a question for the candidate:
            // the end comes on their answer, not on this reply.
            run?.strayTags.append(raw)
            return
        }
        if r.delivered == 0 && r.opener == nil {
            // Nothing has been said yet (what came first was cut by the filter), so it is an
            // opening tag: a refusal can still drop the reply and ask again.
            run?.tags.append(.end)
            handlePhaseRequest(.end)
            return
        }
        switch phaseGuards.verdict(for: .end, phaseFacts()) {
        case .accept:
            run?.tags.append(.end)
            run?.endRequested = true
        case .ignore:
            break
        case .refuse(let reason):
            logGuard("refused [END] in \(phase.rawValue) after words were said: \(reason); the reply stands and the interview goes on")
        }
    }

    /// A `[WAIT]` that opens the first reply to a candidate turn asking the interviewer something
    /// (`DirectQuestionSettings`). A turn asking for time to think is left alone: its directive
    /// allows `[WAIT]`.
    func waitAnswersADirectQuestion(_ r: TalkerRun) -> Bool {
        guard r.retryOf == nil, r.trigger == .candidateTurn || r.trigger == .typed, let text = r.turnText,
              !settings.turnPolicy.asksForThinkingTime(text)
        else { return false }
        return settings.directQuestions.asksTheInterviewer(text, phase: phase)
    }

    /// Drops a reply nothing of which has been said and asks the talker again for the same turn,
    /// with one more directive. The run it starts is never asked again (`retryOf`). Pending events
    /// are still pending (the first run never committed), so they go out once.
    func askAgain(_ r: TalkerRun, adding directive: Directive, retryOf tag: ControlTag) {
        cancelRun(r, restore: false)
        var latency = TurnLatency(trigger: r.trigger.rawValue)
        latency.speechEndedAt = r.latency.speechEndedAt
        latency.pauseDetectedAt = r.latency.pauseDetectedAt
        latency.endOfTurnAt = r.latency.endOfTurnAt
        let directives = r.directives.filter {
            switch $0 {
            case .moveRefused, .lessonMoveRefused: false
            default: true
            }
        } + [directive]
        startRun(trigger: r.trigger, extra: r.turnText, directives: directives, latency: latency,
                 isNudge: r.isNudge, retryOf: tag)
    }

    /// `[WAIT]`: say nothing. The candidate's words join history; no reply follows them.
    ///
    /// A walkthrough then holds until the learner speaks, types or presses Go on. A carry-on that came to nothing without
    /// a `[WAIT]` (`holds` false) is counted instead: the next one asks again, and a second holds (`noteEmptyCarryOn`).
    func finishWaited(holds: Bool = true) {
        guard let r = run else { return }
        if r.carriesIntro && !r.speculative && introOwed {
            // The opening is owed, and asking again could loop: the stock opening is said instead.
            run = nil
            r.task?.cancel()
            runAnswered(by: r.directives)
            logReply(r, spoken: nil)
            logGuard("the reply that owed the opening said nothing; said the stock opening instead")
            speakStockLine(settings.lines.introFallback, committing: r.prepared, actions: [.introDone])
            return
        }
        run?.waited = true
        runAnswered(by: r.directives)
        conversation.commit(r.prepared, interviewerSaid: nil)
        logReply(r, spoken: nil)
        r.task?.cancel()
        run = nil
        if carryingOn {
            if holds { walk?.held = true } else { noteEmptyCarryOn() }
        }
    }

    /// The reply for the session log, and what the guards removed from it.
    func logReply(_ r: TalkerRun, spoken: String?) {
        log(.talkerReply(record: TalkerReplyRecord(
            trigger: r.trigger.rawValue, tags: r.tags, raw: r.raw, spoken: spoken, dropped: r.filter.dropped,
            directives: r.directives.map { $0.text(for: config.dossier.format, round: config.dossier.designRound) }, stopReason: r.completion?.stopReason,
            step: r.stepWritten)))
        if !r.strayTags.isEmpty {
            var counts: [String: Int] = [:]
            for tag in r.strayTags { counts[tag, default: 0] += 1 }
            let list = counts.sorted { $0.value > $1.value || ($0.value == $1.value && $0.key < $1.key) }
                .map { $0.value > 1 ? "\($0.key)×\($0.value)" : $0.key }
            logGuard("removed \(r.strayTags.count) tag\(r.strayTags.count == 1 ? "" : "s") not at the start of the reply: "
                     + list.joined(separator: ", "))
        }
    }

    /// Tags after the reply's last sentence. In a lesson, when that sentence was cut for length, they go with it: a cut opening's
    /// last note ("20K page loads a second") went up alone while its number and the three before it were never said (13 Dec).
    /// An interview's follow the last sentence heard, as a tag before the cut does (round four).
    func trailingDrawings(_ finished: TalkerRun) -> [PlacedDrawing] {
        guard finished.lastCut, !finished.drawings.isEmpty, !(config.usesCues && boardRoom == .interview) else { return finished.drawings }
        for drawing in finished.drawings.map(\.drawing) {
            logGuard("dropped a board tag (its sentence was cut for length): \(drawing.tag)")
            noteDrawingProblem(drawing.tag, "not drawn: your reply ran long and the sentence it went with was cut; draw it when you say it, in a shorter reply",
                               thinker: "not drawn: the voice's reply ran long and the sentence it went with was cut; a line that carries a tag is short")
        }
        return []
    }

    /// `[NEED_THINKER]`: say the stock holding line, force a thinker run, ask again later.
    func beginStall() {
        guard run != nil else { return }
        run?.stalled = true
        lastStallAt = elapsed
        stall = StallState(startedAt: elapsed, notebooksAtStart: notebooksReceived, failuresAtStart: thinkerFailures)
        appendChunk(settings.lines.stallLine(number: stallsSaid))
        stallsSaid += 1
        requestThinker(.stall, delay: 0)
        finishRun()
    }

    func deliver(_ sentence: String) {
        guard var r = run else { return }
        let droppedBefore = r.filter.dropped.count
        guard let text = r.filter.process(sentence) else {
            if r.filter.dropped.count > droppedBefore, r.filter.dropped.last == .lengthCap { r.lastCut = true }
            // The filter session records why the sentence was dropped. Cut for length, it takes
            // the drawings tagged for it along: a picture whose words nobody hears is unexplained.
            // On 12 Nov a first reply lost eight sentences to the cap, and its diagram of
            // "retrieval", "ranker" and "rerank" still went up ("What is retrieval? What is ranker?").
            if r.filter.dropped.count > droppedBefore, r.filter.dropped.last == .lengthCap, !r.drawings.isEmpty {
                // Round four: in an interview on the new board, a tag standing between the last sentence heard and the first one
                // cut ("…from the middle. [BOARD …] What should…?") follows the reply's last sentence, as a tag after it does:
                // what it shows is an input or a one-line note, which needs no words of the cut question. In the round-four
                // interviews the cap often cut a closing question, and one input went with it. A lesson's drawing
                // still goes with its sentence.
                let firstCut = r.filter.dropped.filter { $0 == .lengthCap }.count == 1 && r.delivered > 0
                    && config.usesCues && boardRoom == .interview
                r.beforeCut += firstCut ? r.drawings.filter { $0.at == 0 } : []
                let cut = firstCut ? r.drawings.filter { $0.at != 0 } : r.drawings
                for drawing in cut.map(\.drawing) {
                    logGuard("dropped a board tag (its sentence was cut for length): \(drawing.tag)")
                    noteDrawingProblem(drawing.tag, "not drawn: your reply ran long and the sentence it went with was cut; draw it when you say it, in a shorter reply",
                                       thinker: "not drawn: the voice's reply ran long and the sentence it went with was cut; a line that carries a tag is short")
                }
                r.drawings = []
            }
            run = r
            return
        }
        r.delivered += 1
        r.lastCut = false
        if r.latency.firstSentenceAt == nil { r.latency.firstSentenceAt = now }
        var release = [text]
        var releaseTags: [[PlacedDrawing]]?
        if let check = r.repetition {
            let words = RepetitionGuard.keyWords(text)
            if words.isEmpty && r.held.isEmpty {
                // "Okay." can't make a repeat on its own: say it now.
            } else {
                r.held.append(text)
                r.heldTags.append(r.drawings)
                r.drawings = []
                r.heldWords += words
                if check.mightRepeat(r.heldWords) {
                    release = []
                } else {
                    // It has gone its own way: say what was held and stop checking.
                    release = r.held
                    releaseTags = r.heldTags
                    r.held = []
                    r.heldTags = []
                    r.heldWords = []
                    r.repetition = nil
                }
            }
        }
        run = r
        guard let releaseTags else {
            for line in release { sayLine(line) }
            return
        }
        for (line, tags) in zip(release, releaseTags) {
            run?.drawings = tags
            sayLine(line)
        }
    }

    /// Says a sentence of the reply. A walkthrough's carry-on holds a question until a sentence follows it: a stretch that
    /// ended on one previewed the next step's question ("Which of those keys should send a request?") and left the learner
    /// unsure whether to answer (`settleClosingQuestion`).
    func sayLine(_ line: String) {
        guard let r = run, r.holdsClosingQuestion else { return appendChunk(line) }
        if let held = r.closingQuestion {
            run?.closingQuestion = nil
            let tags = run?.drawings ?? []
            run?.drawings = held.tags
            appendChunk(held.line)
            run?.drawings = tags
        }
        guard Self.endsOnAQuestion(line) else { return appendChunk(line) }
        let tags = run?.drawings ?? []
        run?.closingQuestion = (line, tags)
        run?.drawings = []
    }

    /// The reply ended on the question it held. Said when it is all the reply says, at the recap (its one "anything to go
    /// over?"), on the code step (the offer to write it themselves) and on a step that may check in; otherwise it isn't said,
    /// and its drawings go with it.
    func settleClosingQuestion() {
        guard let r = run, let held = r.closingQuestion else { return }
        run?.closingQuestion = nil
        let saidMore = r.utteranceID != nil && utterance?.id == r.utteranceID && !(utterance?.chunks.isEmpty ?? true)
        if saidMore && (r.cutsClosingQuestion || !closingQuestionAllowed(step: r.step)) {
            logGuard((r.cutsClosingQuestion ? "a reply ended on a question while they were lost, and it wasn't said: "
                : "a stretch ended on a question and it wasn't said: ") + held.line)
            for drawing in held.tags.map(\.drawing) {
                logGuard("dropped a board tag (its sentence, a stretch's closing question, wasn't said): \(drawing.tag)")
            }
            return
        }
        let trailing = run?.drawings ?? []
        run?.drawings = held.tags
        appendChunk(held.line)
        run?.drawings = trailing
    }

    /// At the end of a reply, held sentences are either a repeat (dropped) or not (said).
    /// Returns true if they were a repeat.
    func settleHeldSentences() -> Bool {
        guard let r = run, !r.held.isEmpty else { return false }
        run?.held = []
        run?.heldTags = []
        run?.heldWords = []
        if let check = r.repetition, check.repeats(r.heldWords) {
            logGuard("a reply repeated one of the last \(settings.repetition.window) lines and wasn't said: "
                     + r.held.joined(separator: " "))
            // What was tagged in them goes too: a picture whose words nobody hears is unexplained.
            for drawing in r.heldTags.joined().map(\.drawing) {
                logGuard("dropped a board tag (its sentence repeated a recent line and wasn't said): \(drawing.tag)")
            }
            repeatNoteDue = true
            return true
        }
        // Tags after the reply's last sentence wait for `attachTrailingDrawings`.
        let trailing = r.drawings
        for (line, tags) in zip(r.held, r.heldTags) {
            run?.drawings = tags
            sayLine(line)
        }
        run?.drawings = trailing
        return false
    }

    /// The model has finished (or stalled): close the line, or treat silence as `[WAIT]`.
    func finishRun() {
        guard run?.speculative == false else { return }
        // Tags after the reply's last sentence, then the cues still waiting for a figure this reply never showed.
        acceptWaitingBoards(sentence: utterance?.chunks.last?.display ?? "")
        dropCuesWaitingForFigures()
        guard let r = run else { return }
        if settleHeldSentences() && utterance == nil {
            // Nothing else was said: the repeat counts as `[WAIT]`.
            finishWaited(holds: !r.trigger.walksOn)
            if r.endRequested { Task { await self.end(reason: .completed) } }
            return
        }
        settleClosingQuestion()
        if carryingOn, !r.stalled, r.delivered == 0, r.opener == nil, !r.endRequested, r.trigger.walksOn || r.stepWritten != nil,
           r.completion?.stopReason != .refusal {
            // A walkthrough's stretch with nothing sayable (a bare step tag, a reply filtered to nothing, the token cap): no
            // stock line, which would only fill the gap. A bare tag leaves a note, and the next carry-on asks again. It
            // counts as an empty carry-on whatever asked for it, a typed question included: a hold would stop the lesson
            // with nothing said, and two in a row still hold.
            if r.stepWritten != nil {
                logGuard("a reply was only \(LessonOutline.tag(r.stepWritten ?? 0)): the next stretch asks again for its words")
                walk?.note = .wordlessStep
            }
            finishWaited(holds: false)
            return
        }
        if !r.stalled && r.delivered == 0 {
            var filter = r.filter
            let line: String?
            if r.completion?.stopReason == .refusal {
                line = settings.lines.refusal
            } else if r.completion?.stopReason == .maxTokens {
                // The output limit came before anything sayable (a long code fence or note to
                // itself). Silence here would read as [WAIT] to a candidate who is waiting.
                line = r.trigger == .intro ? (config.isHelp ? settings.lines.helpFallback : settings.lines.introFallback)
                    : r.directives.contains(.timeUp) ? settings.lines.timeUpFallback
                    : fallbackLine()
                logGuard("the reply reached the token limit (\(settings.talkerMaxTokens)) with nothing to say; "
                         + "said a stock line instead")
            } else if let fallback = filter.finish() {
                line = fallback
            } else if r.opener != nil {
                // A cut-in opener with nothing after it: ask the thinker's question directly.
                line = r.directives.compactMap { d -> String? in
                    if case .cutIn(_, let l, _) = d { return l } else { return nil }
                }.first ?? fallbackLine()
            } else if r.endRequested {
                // A bare [END]: the prompt puts it before the goodbye, so say one.
                line = settings.lines.closing
            } else if let tag = r.tags.first, tag.targetPhase != nil {
                // A bare [TO_*]: the prompt always has words after a move. A move nobody hears
                // about leaves the candidate waiting (the simulation of 30 Oct went silent for
                // 85 s of wrap-up on fourteen bare [TO_WRAPUP]s), so ask once for the words, then
                // say the phase's neutral line if the move happened.
                if r.retryOf == nil {
                    logGuard("a reply was only \(tag.literal): asked again for its words")
                    askAgain(r, adding: .wordlessMove(tag, phase: phase, moved: r.moved), retryOf: tag)
                    return
                }
                let movedBefore = r.directives.contains { if case .wordlessMove(_, _, true) = $0 { true } else { false } }
                line = r.moved || movedBefore ? fallbackLine() : nil
            } else {
                line = nil
            }
            run?.filter = filter
            if let line {
                appendChunk(line)
                run?.delivered += 1
            }
        }
        guard let finished = run else { return }
        if utterance == nil || finished.utteranceID == nil {
            // Nothing to say at all: same as [WAIT].
            finishWaited(holds: !finished.trigger.walksOn)
            if finished.endRequested { Task { await self.end(reason: .completed) } }
            return
        }
        var actions: [FinishAction] = []
        if finished.carriesIntro { actions.append(.introDone) }
        // When the clock ran out, that's the reason even if the talker also said [END].
        if finished.directives.contains(.timeUp) { actions.append(.endInterview(.timeUp)) }
        if finished.endRequested { actions.append(.endInterview(.completed)) }
        if finished.stalled { actions.append(.stallFollowUp) }
        let trailing = finished.beforeCut + trailingDrawings(finished)
        if !trailing.isEmpty { attachTrailingDrawings(trailing) }
        logReply(finished, spoken: utterance?.displayText)
        askLessonNote(for: finished)
        utterance?.latency = finished.latency
        latestLatency = finished.latency
        if finished.stalled || finished.closedEarly { finished.task?.cancel() }
        run = nil
        finishUtterance(actions: actions)
    }

    // MARK: - Utterances

    /// Opens a line: a transcript entry, and the chunk stream to the speech output.
    func openUtterance() {
        let entry = TranscriptEntry(speaker: .interviewer, text: "", start: elapsed)
        transcript.append(entry)
        let r = run
        var u = Utterance(
            id: UUID(), transcriptID: entry.id, prepared: r?.prepared, directives: r?.directives ?? [],
            isIntro: r?.carriesIntro ?? false, isNudge: r?.isNudge ?? false, trigger: r?.trigger)
        u.step = r?.step
        u.toldOutOfRange = r?.toldOutOfRange
        if deps.speechOutput != nil {
            let (stream, continuation) = AsyncStream.makeStream(of: String.self)
            u.continuation = continuation
            speak(u.id, stream)
        }
        utterance = u
        run?.utteranceID = u.id
    }

    /// Adds a sentence to the current line (opening one if needed) and sends it to TTS.
    func appendChunk(_ display: String) {
        if utterance == nil { openUtterance() }
        releaseMapLight()
        guard var u = utterance else { return }
        let spoken = normalizer.normalize(display)
        var chunk = Chunk(display: display, spoken: spoken)
        if let r = run, r.utteranceID == u.id, !r.drawings.isEmpty {
            // Drawings tagged in or just before this sentence appear as the voice reaches them.
            chunk.drawings = r.drawings
            run?.drawings = []
        }
        u.chunks.append(chunk)
        if let continuation = u.continuation {
            // A sentence with nothing to say ("Hmm.") is shown, not spoken.
            if !spoken.isEmpty { continuation.yield(spoken) }
        } else {
            // No audio: the line counts as heard the moment it's shown.
            u.heardSpoken = u.spokenText
            if u.isIntro { problemRevealed = true; openingHeard = true }
        }
        utterance = u
        if u.continuation == nil && u.chunks.count == 1 { walkLineSounded(u) }
        if run?.latency.speechRequestedAt == nil, run?.utteranceID == u.id { run?.latency.speechRequestedAt = now }
        if let i = transcript.firstIndex(where: { $0.id == u.transcriptID }) { transcript[i].text = u.displayText }
        showDueDrawings()
    }

    /// No more chunks for this line. Without audio output, it's heard in full right away.
    func finishUtterance(actions: [FinishAction]) {
        guard var u = utterance else { return }
        u.feedDone = true
        u.finishActions += actions
        u.continuation?.finish()
        u.continuation = nil
        utterance = u
        if deps.speechOutput == nil { finalizeUtterance(heardSpoken: u.spokenText, completed: true) }
    }

    /// A line the engine says without a model (intro fallback, error line), still committed
    /// to history so the talker knows it was said.
    func speakStockLine(_ text: String, committing prepared: TalkerConversation.PreparedTurn?, actions: [FinishAction]) {
        let entry = TranscriptEntry(speaker: .interviewer, text: "", start: elapsed)
        transcript.append(entry)
        var u = Utterance(
            id: UUID(), transcriptID: entry.id, prepared: prepared, directives: [],
            isIntro: actions.contains(.introDone), isNudge: false)
        if deps.speechOutput != nil {
            let (stream, continuation) = AsyncStream.makeStream(of: String.self)
            u.continuation = continuation
            speak(u.id, stream)
        }
        utterance = u
        appendChunk(text)
        finishUtterance(actions: actions)
    }

    /// The line is over (played out, stopped, or never had audio). Commits what was heard.
    func finalizeUtterance(heardSpoken: String, completed: Bool, endedByMouth: Bool = false) {
        guard utterance != nil else { return }
        utterance?.heardSpoken = heardSpoken
        showDueDrawings(completed: completed)
        guard let u = utterance else { return }
        utterance = nil
        u.continuation?.finish()
        if let r = run, r.utteranceID == u.id { cancelRun(r, restore: false) }

        let full = u.displayText
        let heard = completed ? full : u.displayPrefix(heardSpoken: heardSpoken)
        lessonLineEnded(u.id, heard: !heard.isEmpty)
        // A stop that lands after the last word of a finished line didn't cut anything off.
        let interrupted = !completed && (heard != full || !u.feedDone)
        if let i = transcript.firstIndex(where: { $0.id == u.transcriptID }) {
            if heard.isEmpty {
                transcript.remove(at: i)
            } else {
                transcript[i].text = heard
                transcript[i].plannedText = interrupted && heard != full ? full : nil
                transcript[i].end = elapsed
                transcript[i].interrupted = interrupted
                log(.transcript(entry: transcript[i]))
            }
        }
        if let prepared = u.prepared {
            // The talker remembers what it drew as the tags it wrote, where it wrote them.
            let said = Self.lineWithTags(u.chunks, drawn: u.drawn, heardWords: heard.split(whereSeparator: \.isWhitespace).count)
            conversation.commit(prepared, interviewerSaid: heard.isEmpty ? nil : (interrupted ? said + " —" : said))
        }
        if !heard.isEmpty {
            drawingTrouble.removeFirst(min(drawingProblemsTold, drawingTrouble.count))
            drawingProblemsTold = 0
            boardNews.removeFirst(min(boardNewsTold, boardNews.count))
            boardNewsTold = 0
            if config.usesCues { teacherRepliesHeard += 1 }
            if let offered = talkerReportOffered { talkerReportThrough = offered }
            walkLineHeard(u, heard: heard)
            lostLineHeard(u, heard: heard)
            if !u.drawn.isEmpty {
                repliesWithoutDrawing = 0
            } else if heard.spokenWords.count >= settings.drawNudgeWords {
                repliesWithoutDrawing += 1
            }
            pendingDirectives.removeAll { $0.isOneShot && u.directives.contains($0) }
            if u.directives.contains(where: { [.finishCutOpening, .finishFalselyCutLine, .finishCutLine].contains($0) }) { openingCut = false }
            runAnswered(by: u.directives)
            for case .hint(let level, _) in u.directives { teacherGaveHint(level) }
            if u.directives.contains(where: { if case .cutIn = $0 { true } else { false } }) {
                pendingCutIn = nil
                lastCutInAt = elapsed
            }
        }
        lastInterviewerLineEnd = elapsed + readingTime(of: heard)
        lastInterviewerLine = heard
        lastLineWasNudge = u.isNudge
        if deps.speechOutput != nil && !u.stopRequested { sendInput(.interviewerSpeaking(false)) }
        if var latency = u.latency {
            if latency.firstAudioAt == nil, let audible = u.audibleAt { latency.firstAudioAt = audible }
            latestLatency = latency
            log(.latency(turn: latency))
        }
        var closing: EndReason?
        // The opening is done once some of it was heard: audible, or shown with no voice (`problemRevealed`). One nobody
        // heard is still owed (`introOwed`), and the next reply carries it. An intro cut off while the talker was still
        // writing it has no `.introDone` action yet (actions are attached when the stream ends); without this the phase
        // stayed at intro for the whole interview (found by `opengrind interview --mode text`).
        let introHeard = u.isIntro && (openingHeard || !heard.isEmpty)
        if introHeard {
            finishIntro()
            // They took the floor after some of it was heard, before it was all said: the next reply finishes it.
            if interrupted && u.stopRequested && !heard.isEmpty && !config.isHelp { openingCut = true }
        } else if u.isIntro && endedByMouth && !u.stopRequested && turn == nil && pausedAt == nil {
            // Nobody talked over it and the engine didn't stop it: the voice isn't playing.
            openingUnplayed = true
        }
        for action in u.finishActions {
            switch action {
            case .introDone:
                if introHeard { finishIntro() }
            case .endInterview(let reason):
                if !interrupted && closing == nil { closing = reason }
            case .stallFollowUp:
                stall?.lineFinished = true
            }
        }
        if let closing { Task { await self.end(reason: closing) } }
        if var t = turn, t.overlap {
            // They were talking as the line ended: now it's simply their turn.
            t.overlap = false
            turn = t
        }
        evaluate()
    }

    /// Hands a line's sentences to the mouth, or holds them while the room is being measured.
    func speak(_ id: UUID, _ chunks: AsyncStream<String>) {
        guard let output = deps.speechOutput else { return }
        if roomPending {
            heldLine = (id, chunks)
            return
        }
        Task { await output.speak(id: id, chunks: chunks) }
        if echoCanReachEars { sendInput(.interviewerSpeaking(true)) }
    }

    /// The person talks and reads (ears, no mouth): a reply still has to be read when its last word is on screen, so the silence
    /// timers start after that. Zero when the reply is heard, or when the person types.
    func readingTime(of line: String) -> TimeInterval {
        guard deps.speechOutput == nil, deps.speechInput != nil else { return 0 }
        return min(settings.silence.readingCap, Double(line.spokenWords.count) / settings.silence.readingWordsPerSecond)
    }

    /// The interviewer's voice can come back through the microphone unless it is in the
    /// candidate's ears: the ears raise their thresholds only then (`SpeechInput.setInterviewerSpeaking`).
    /// Unknown routes count as speakers.
    var echoCanReachEars: Bool { settings.outputRoute != .headphones }

    /// The room is measured, or won't be: the held line, if it is still the current one, is
    /// spoken now. One dropped while it waited (the candidate spoke first, a pause) is let go.
    func roomSettled() {
        guard roomPending else { return }
        roomPending = false
        roomWaitUntil = nil
        guard let held = heldLine else { return }
        heldLine = nil
        guard utterance?.id == held.id else { return }
        speak(held.id, held.chunks)
    }

    func finishIntro() {
        problemRevealed = true
        openingHeard = true
        openingUnplayed = false
        if phase == .intro { setPhase(.clarify, reason: "intro done") }
    }
}
