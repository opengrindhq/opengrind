import Foundation

/// The thinker: when it runs (`ThinkerCadence`), what it is told, and what the engine does with
/// its notebook.
extension InterviewEngine {
    /// Asks for a thinker run `delay` seconds from now (`ThinkerCadence.request`).
    func requestThinker(_ reason: ThinkerUpdate.Reason, delay: TimeInterval) {
        guard settings.thinkerSchedule.enabled, started, !ended, thinkerFailure == nil else { return }
        thinkerCadence.request(reason, at: elapsed, delay: delay)
        if delay <= 0 {
            checkThinkerSchedule()
        } else {
            scheduleWake(atElapsed: elapsed + delay)
        }
    }

    func checkThinkerSchedule() {
        guard settings.thinkerSchedule.enabled, thinkerFailure == nil else { return }
        switch thinkerCadence.check(at: elapsed, inFlight: thinkerTask != nil, phase: phase, codeUnsent: code != thinkerCodeSent,
                                    boardUnsent: thinkerBoardRevision != boardRevision) {
        case .run(let reasons): runThinker(reasons)
        case .wait(let until): scheduleWake(atElapsed: until)
        case .idle: break
        }
    }

    func runThinker(_ reasons: [ThinkerUpdate.Reason]) {
        thinkerInputRevision = workRevision
        thinkerInputRuns = testRuns.count

        // Only finished lines: an interviewer line still being spoken may yet be cut short.
        let newEntries = transcript.filter { entry in
            !thinkerSentEntries.contains(entry.id) && (entry.speaker != .interviewer || entry.end != nil)
        }
        thinkerSentEntries.formUnion(newEntries.map(\.id))
        let codeUpdate: String? = code != thinkerCodeSent ? code : nil
        thinkerCodeSent = code
        let runs = Array(testRuns[thinkerTestCursor...])
        thinkerTestCursor = testRuns.count

        var update = ThinkerUpdate(
            reasons: reasons, elapsed: elapsed, totalDuration: totalSeconds, phase: phase, phaseElapsed: phaseElapsed,
            phaseBudget: phaseBudget, hintLevelGiven: hintLevelGiven, newTranscript: newEntries, code: codeUpdate,
            language: language, startedIn: languageSwitches.isEmpty ? nil : config.language, testRuns: runs, sinceCandidateSpoke: elapsed - lastCandidateSpokeAt,
            sinceCandidateTyped: lastTypedAt.map { elapsed - $0 }, sinceCandidateDrew: lastDrewAt.map { elapsed - $0 },
            board: boardForThinker())
        update.untimed = teaching
        update.solutionLine = solutionLine
        update.format = config.dossier.format
        update.caseText = CaseText(config.dossier)
        update.yours = yoursForThinkerLog()
        update.workLines = codebaseWorkForThinker()
        update.codebaseLines = codebaseLines(forThinker: true)
        update.ladder = codebaseHelps
        update.lessonLine = stepsThinkerLine()
        let quiet = quietCheckForThinker()
        update.quietCheck = quiet
        if let quiet {
            thinkerToldBrief = quiet.check.brief
        } else if let run = runs.last {
            thinkerToldBrief = RunBrief(run.result, in: runDossier(through: buildStage))
        }
        update.round = config.dossier.designRound
        if config.usesCues {
            // Told until a run that carried them comes back with a notebook, as the voice's are until a reply is heard.
            update.drawingProblems = thinkerTrouble.map(\.line)
            thinkerDrawingProblemsTold = thinkerTrouble.count
            update.boardNews = thinkerBoardNews
            thinkerBoardNewsTold = thinkerBoardNews.count
        }
        if teaching {
            update.mentorDrawings = teachingBoardLine(forThinker: true)
        } else if config.usesCues {
            // The interview thinker writes the interviewer's board tags (round four), so it reads what is on the board too.
            update.mentorDrawings = cueBoardLine(forThinker: true)
        }
        var request = thinkerSession.request(
            for: update, model: settings.thinkerModel, maxTokens: settings.thinkerMaxTokens,
            effort: settings.thinkerEffort, thinking: settings.thinkerThinking)
        if !thinkerSeesImages { request = request.replacingImages(with: Self.pictureUnseen) }

        thinkerGeneration += 1
        let generation = thinkerGeneration
        let model = deps.thinker
        thinkerTask = Task { [weak self] in
            let result: Result<ChatCompletion, Error>
            do {
                result = .success(try await model.complete(request))
            } catch {
                result = .failure(error)
            }
            await self?.thinkerFinished(generation, result)
        }
    }

    func thinkerFinished(_ generation: Int, _ result: Result<ChatCompletion, Error>) {
        guard generation == thinkerGeneration, !ended else { return }
        thinkerTask = nil
        switch result {
        case .success(let completion):
            usage.record(completion.usage, model: completion.model, purpose: .thinker)
            log(.modelCall(purpose: .thinker, model: completion.model, usage: completion.usage,
                           stopReason: completion.stopReason, timeToFirstToken: completion.timeToFirstToken,
                           totalTime: completion.totalTime))
            do {
                handleNotebook(try thinkerSession.record(completion))
                thinkerTrouble.removeFirst(min(thinkerDrawingProblemsTold, thinkerTrouble.count))
                thinkerDrawingProblemsTold = 0
                thinkerBoardNews.removeFirst(min(thinkerBoardNewsTold, thinkerBoardNews.count))
                thinkerBoardNewsTold = 0
            } catch {
                // Refused, cut off or unreadable: the error says which, and what to do.
                thinkerFailures += 1
                notice(.modelError, Self.describe(error))
            }
        case .failure(let error):
            if error is CancellationError { return }
            thinkerFailures += 1
            // After the client's retries: the analysis stops until the room retries or switches
            // model. The interview goes on; the talker works from the last notebook, if any.
            let failure = ModelFailure(error, purpose: .thinker, providerName: deps.thinker.providerName,
                                       model: settings.thinkerModel)
            thinkerFailure = failure
            log(.notice(notice: EngineNotice(
                at: elapsed, kind: .modelError, message: "The background analysis stopped (\(failure.kind.rawValue)): \(failure.detail)")))
            publish()
        }
        evaluate()
    }

    /// Starts the background analysis again after it stopped on a failure, on the thinker in
    /// place now. The next run catches up on everything since the last one that worked.
    public func retryThinker() {
        guard thinkerFailure != nil, started, !ended else { return }
        thinkerFailure = nil
        log(.notice(notice: EngineNotice(at: elapsed, kind: .modelError, message: "Retrying the background analysis.")))
        requestThinker(.candidateTurn, delay: 0)
        publish()
    }

    /// Puts another model in the thinker's place for the rest of the interview.
    public func replaceThinker(_ model: any ChatModel, modelID: String, effort: Effort?) {
        thinkerTask?.cancel()
        thinkerTask = nil
        thinkerGeneration += 1
        let sawImages = thinkerSeesImages
        deps.thinker = model
        settings.thinkerModel = modelID
        settings.thinkerEffort = effort
        // A model that sees differently is told about the board its own way on its next run.
        if thinkerSeesImages != sawImages && board != nil { thinkerBoardRevision = 0 }
        log(.notice(notice: EngineNotice(
            at: elapsed, kind: .modelError, message: "The analysis model is now \(modelID) (\(model.providerName)).")))
        publish()
    }

    func handleNotebook(_ n: Notebook) {
        notebook = n
        notebookAt = elapsed
        notebookRevision = thinkerInputRevision
        notebookRuns = thinkerInputRuns
        notebooksReceived += 1
        evidence += n.evidence
        for c in n.newClarifications where !clarifications.contains(c) { clarifications.append(c) }
        teacherGaveHint(min(n.hint.levelGiven, hintLevels))
        takeLadder(n.ladder)
        if phase == .clarify, !stepping, let move = n.phaseAdvice.moveTo, move >= .approach {
            setPhase(.approach, reason: "thinker: \(n.phaseAdvice.reason)")
        }
        log(.notebook(notebook: n))
        lostNotebook(n)
        if n.cutIn.should && n.cutIn.reason != .none {
            // A failing quiet check doesn't stop a cut-in: in coding only a misunderstanding at high
            // confidence passes `cutInAllowed`, and a misread problem shows in their words and code
            // whatever the check says. The thinker prompt keeps the check itself from being the reason.
            if notebookIsCurrent {
                pendingCutIn = CutInCandidate(reason: n.cutIn.reason, line: n.cutIn.line, confidence: n.cutIn.confidence)
            } else {
                pendingCutIn = nil
                logGuard("dropped a \(n.cutIn.reason.rawValue) cut-in: the notes were written before the latest code "
                         + "change or test run")
            }
        } else {
            pendingCutIn = nil
        }
        publish()
    }

    /// The notebook was written from the latest code and test run. What the engine lets the
    /// notes do on their own (cut in, supply ready lines to say) needs it to be: the candidate's
    /// code may have passed every test since the thinker looked.
    var notebookIsCurrent: Bool { notebook != nil && notebookRevision >= workRevision }

    /// The notebook has seen the latest test run (edits since don't matter). The bar for a
    /// hint directive: a run can show they're no longer stuck, a keystroke can't, and the editor
    /// sends a change every couple of seconds while they type, so holding hints for every edit
    /// held them for as long as a stuck candidate kept trying things.
    var notebookCoversLatestRun: Bool { notebook != nil && notebookRuns >= testRuns.count }

    /// The code changed or a test run finished: a cut-in from older notes is dropped. The next
    /// notebook (the thinker runs after edits and runs) raises it again if it still holds.
    func dropStaleCutIn(because why: String) {
        guard let c = pendingCutIn else { return }
        pendingCutIn = nil
        logGuard("dropped a \(c.reason.rawValue) cut-in: \(why) after the notes were written")
    }
}
