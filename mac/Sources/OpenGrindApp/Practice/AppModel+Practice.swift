import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

extension AppModel {
    // MARK: - Practice

    /// Opens the practice room for a problem the setup screen loaded. No AI is involved: the
    /// model gets the dossier, the app's code runner and the session store, nothing else.
    func enterPractice(problem: ProblemDossier, language: CodeLanguage, isRandom: Bool) {
        guard canStartSomethingNew else { return }
        stopVoiceSample()
        // A blueprint needs a program to practise, so SQL never gets here; the format is the one the question page has picked.
        let format = problem.build != nil ? buildFormat(forQuestion: problem.id, offered: problem.build?.formats ?? []) : nil
        let model = PracticeModel(
            problem: problem, language: language, isRandom: isRandom, settings: settings, runner: runner, store: store,
            buildFormat: format, buildDrafts: format == nil ? nil : buildDrafts, testsMissing: testsMissing.contains(problem.id),
            customTestStore: customTestStore)
        Log.notice("Practice started on \(problem.id) (\(language.displayName))", Log.interview)
        showPractice(model)
    }

    // MARK: - Build formats

    /// The format a Build question opens on: the one picked on its page, else the last one used, else the first of
    /// implementation, machine coding and classic that it offers.
    func buildFormat(forQuestion id: String, offered: [BuildFormat]) -> BuildFormat? {
        if let picked = buildFormatChoice[id], offered.contains(picked) { return picked }
        if let last = progressStore?.lastBuildFormat(question: id), offered.contains(last) { return last }
        return ([.implementation, .machineCoding, .classic] as [BuildFormat]).first(where: offered.contains)
    }

    /// Whether this format has unfinished work for the language the room would open in.
    func hasBuildDraft(question id: String, format: BuildFormat) -> Bool {
        buildDrafts.exists(question: id, format: format, language: settings.interview.language)
    }

    // MARK: - Opening the room from the Practice button

    /// Whether Practice can open its room now.
    func practiceStart(for entry: CatalogEntry) -> PracticeStart {
        // A tour stays in the library; the start sheet is one of the screens it checks.
        guard !options.isTour else { return .sheet }
        return .decide(isSQL: entry.isSQL, preferred: settings.interview.language, installed: toolchains?.runnable)
    }

    /// Reads the problem, then puts its page under the room and opens the room, with no sheet. A problem that can't be read (not
    /// downloaded and offline, say) opens its start sheet, which says why at Start and can try again. Leaving the page meanwhile
    /// drops it.
    func openPracticeRoom(on id: String, language: CodeLanguage) {
        guard practiceOpening == nil, canStartSomethingNew else { return }
        practiceOpening = id
        let from = (section, path)
        Task { [self] in
            let dossier = try? await loadDossier(id: id)
            practiceOpening = nil
            guard canStartSomethingNew, section == from.0, path == from.1 else { return }
            guard let dossier else {
                if let entry = entry(id) { showStartSheet(for: entry, kind: .practice) }
                return
            }
            standOnQuestion(id)
            enterPractice(problem: dossier, language: language, isRandom: false)
        }
    }

    /// Puts the question's page on screen under the room about to open, with the deck it had kept: Back from the room lands
    /// there, and the place the room was started from is the step after.
    func standOnQuestion(_ id: String, design: Bool = false) {
        let page: Route = design ? .systemDesignQuestion(id) : .question(id)
        let here = place
        if [.settings, .history, .share].contains(section) {
            navigate(to: LibraryPlace(section: .explore, path: [page]))
            roomStartedFrom = here
        } else if path.last != page {
            navigate(to: LibraryPlace(section: section, path: path + [page]))
            roomStartedFrom = here
        }
    }

    // MARK: - Stepping on through a list

    /// Every test passed on a question opened from a list or a round: the attempt is saved at once and the room offers the next
    /// question. A question with nothing to step through stays as it was, and Finish ends it.
    func practicePassed(_ model: PracticeModel) async {
        guard practice === model, !model.isRandom, !model.isFinished else { return }
        // Only the examples ran: passing them says nothing yet, so Finish stays the person's.
        guard !testsMissing.contains(model.problem.id) else { return }
        let deck = deck(for: model.problem.id)
        guard deck.ids.count > 1, deck.title != nil else { return }
        await model.finish()
        guard practice === model, model.savedSessionID != nil else { return }
        await reloadHistory()
        guard practice === model else { return }
        practiceStep = practiceStep(after: model.problem.id, in: deck, finished: model.presentation.title)
    }

    /// The step on from a question of a list or a round, once its attempt is saved; nil for a question opened on its own.
    private func deckStep(for model: PracticeModel) -> PracticeStep? {
        guard !model.isRandom else { return nil }
        let deck = deck(for: model.problem.id)
        guard deck.ids.count > 1, deck.title != nil else { return nil }
        return practiceStep(after: model.problem.id, in: deck, finished: model.presentation.title)
    }

    // MARK: - The solve card

    /// The Accepted card for a practice room while its last run solved the question (a Codebase project: while Finish's verdict
    /// passed every task). Nil in an online assessment, a Codebase Interview, and once a later run fails. Only facts the app keeps.
    func solveCard(for model: PracticeModel) -> SolveCard? {
        guard let solved = model.solved, model.assessment == nil, model.codebaseInterview == nil else { return nil }
        if model.codebase == nil, !model.lastRunSolves { return nil }
        let id = model.problem.id
        let past = SolveMoment.pastSolves(history, question: id, excluding: model.savedSessionID, mark: progress.marks[id])
        // Help joined after the solve is no help with it, as with hints.
        let helped = SolveMoment.helpedBefore(solveAt: solved.at, firstHelpAt: model.firstHelpAt)
        let facts: SolveFacts
        if let codebase = model.codebase {
            facts = SolveMoment.projectFacts(
                tasks: codebase.session.progress.phases.count, seconds: solved.at, runs: model.runs,
                helped: codebase.format.withAI ? nil : helped, past: past)
        } else {
            // What was used before the solve: a hint asked for afterwards is no help with it.
            facts = SolveMoment.facts(
                run: solved.run, seconds: solved.at, hints: model.hintsShown.filter { $0.at <= solved.at }.count,
                solutionShown: model.solutionStage == .shown, helped: helped, past: past)
        }
        var progress: SolveListProgress?
        if case .list(let listID)? = path.dropLast().last, let view = list(listID) {
            var tally = tally(of: view)
            // An attempt not saved yet isn't in History's count: it is solved all the same.
            if !isDone(id), let index = tally.kinds.firstIndex(where: { $0.kind == workKind(id) }) { tally.kinds[index].done += 1 }
            progress = SolveMoment.listProgress(name: shortName(of: view), tally: tally)
        }
        let step = practiceStep
        return SolveCard(
            headline: model.codebase == nil ? "Accepted" : "All tasks done", facts: facts, progress: progress,
            topic: SolveMoment.topicLine((entry(id)?.topics ?? model.problem.topics).map(topicName)),
            next: step?.next.map { "Next in \(step?.listName ?? ""): \($0.title)" },
            compares: model.codebase == nil && (model.build.map(\.hasSolution) ?? (model.solution != nil)),
            quiet: step?.backLabel ?? "Finish practice", quietGoesBack: step != nil)
    }

    /// The card's quiet button: back to the list (the attempt saved itself), or Finish.
    func solveCardQuiet(_ model: PracticeModel) {
        guard practice === model else { return }
        if practiceStep != nil { return practiceBackToList() }
        if model.isFinished { return leavePractice() }
        Task { await finishPractice() }
    }

    /// Compare with the solution: the solution opens beside the code. Read after the solve, it doesn't count against it.
    func solveCardCompare(_ model: PracticeModel) {
        model.openSolution()
    }

    /// The step on from a question of a deck, once its practice is over: the list's name, where it is, its next question still to do.
    func practiceStep(after id: String, in deck: QuestionDeck, finished: String) -> PracticeStep? {
        guard let name = deck.title, let counter = deck.counter(of: id) else { return nil }
        let next = deck.nextToDo(after: id, isToDo: isOpenWork).flatMap { id in entry(id).map { PracticeStep.Next(id: id, title: $0.title) } }
        var isList = false
        if case .list? = path.dropLast().last { isList = true }
        return PracticeStep(
            listName: name, position: counter.place, total: counter.count, finished: finished, next: next,
            backLabel: isList ? "Back to list" : "Back to \(backTitle)")
    }

    /// Next: <the next question>. The room goes straight to the next room when it can; a question with a page of its own, or one
    /// that needs a choice first, opens there.
    func practiceGoNext() {
        guard let practice, practice.isFinished, let next = practiceStep?.next, practiceOpening == nil, let entry = entry(next.id) else { return }
        guard !entry.isCodebase, pageRoute(forQuestion: next.id) == .question(next.id), case .room(let language) = practiceStart(for: entry) else {
            leaveFinished(practice)
            stepDeck(to: next.id)
            startSession(on: next.id, kind: .practice)
            return
        }
        practiceOpening = next.id
        Task { [self] in
            let dossier = try? await loadDossier(id: next.id)
            practiceOpening = nil
            guard self.practice === practice else { return }
            leaveFinished(practice)
            stepDeck(to: next.id)
            if let dossier {
                enterPractice(problem: dossier, language: language, isRandom: false)
            } else {
                startSession(on: next.id, kind: .practice)
            }
        }
    }

    /// Back to the list, or the page the round was opened from.
    func practiceBackToList() {
        guard let practice, practice.isFinished else { return }
        leaveFinished(practice)
        back()
    }

    private func leaveFinished(_ practice: PracticeModel) {
        practice.close()
        clearPractice()
    }

    // MARK: - Finishing

    /// Finish: saves the attempt (when there is anything to save) and leaves the room, for
    /// History with the attempt open, or the library when nothing was saved. A failed save
    /// keeps the room open with the reason, so the code isn't lost.
    func finishPractice() async {
        // A help turn-off still ending its session is waited for: the attempt is saved only once it counts "with help".
        if let turnOff = helpTurnOff { _ = await turnOff.value }
        // The same for a Codebase room's help, which ends in the room itself.
        if let ending = practice?.codebaseHelpEnding { _ = await ending.value }
        guard let practice, !holdsRoomActions else { return }
        // An online assessment's Finish is Submit part 1 or End assessment, by the run's own rules.
        if practice.assessment != nil { return await finishAssessmentPart(practice) }
        let wasFinished = practice.isFinished
        let id = await practice.finish()
        guard self.practice === practice else { return }
        // Only Finish's own failed save keeps the room open, and that one leaves the attempt unfinished. A draft's problem is no reason to stay.
        if id == nil, !practice.isFinished { return }
        // A Codebase project whose Finish passed every task stays for its card, saved; the card's own buttons leave.
        if !wasFinished, id != nil, practice.codebase != nil, solveCard(for: practice) != nil {
            await reloadHistory()
            guard self.practice === practice else { return }
            practiceStep = deckStep(for: practice)
            return
        }
        leavePractice()
    }

    /// Closes the practice room without saving (after `finishPractice`, or nothing to save).
    func leavePractice() {
        guard let practice else { return }
        let sessionID = practice.savedSessionID
        let problemID = practice.problem.id
        practice.close()
        clearPractice()
        showAfterRoom(sessionID: sessionID) { [self] in
            if entry(problemID) != nil {
                if path.last != .question(problemID) { open(.question(problemID)) }
            } else if section != .explore || !path.isEmpty {
                show(.explore)
            }
        }
    }

    /// The entry point for "Continue without the interviewer": turns the interview in
    /// progress into practice on the same problem, with the same code and language and the
    /// time already used, then stops the interviewer for good.
    ///
    /// The practice room takes the window before the session ends, so the finished interview's
    /// report screen never flashes up. The session is then ended without a report (no report
    /// call, and the engine makes no further talker or thinker calls), which leaves it in
    /// History as an interview with no report; the practice attempt points back to it.
    /// Returns the practice model, or nil when `room` isn't the live interview on screen.
    @discardableResult
    func continueWithoutInterviewer(_ room: InterviewModel) async -> PracticeModel? {
        guard interview === room, practice == nil, room.isLive else { return nil }
        guard let handover = await room.practiceHandover(), interview === room, practice == nil else { return nil }
        let model = PracticeModel(
            problem: handover.problem, language: handover.language, isRandom: handover.isRandom, settings: settings,
            runner: runner, store: store, handover: handover, customTestStore: customTestStore)
        Log.notice("Continuing \(handover.problem.id) as practice at \(Format.clock(handover.elapsed)); stopping the interviewer", Log.interview)
        showPractice(model)
        await room.stopInterviewerForPractice()
        Task { await reloadHistory() }
        return model
    }
}

extension InterviewModel {
    /// What practice needs from this interview, read while it is still live: the code on
    /// screen (the editor's own text, not the debounced feed), the time used, the length
    /// (the practice timer's target) and the last run.
    func practiceHandover() async -> PracticeHandover? {
        guard isLive else { return nil }
        let code = await codeSource() ?? state.problem.starterCode
        // From the session itself: it sets its directory after publishing `.running` and
        // doesn't publish again, so the room's copy of the state can still lack it.
        let directory = await session.state.directory?.lastPathComponent
        let scene = board.hasDrawn ? await board.currentScene() : nil
        return PracticeHandover(
            problem: setup.problem, isRandom: setup.isRandom, language: drafts.language, code: code,
            elapsed: snapshot.elapsed, targetMinutes: setup.durationMinutes, interviewSessionID: directory ?? sessionDirectoryID,
            lastRun: snapshot.latestRun, drafts: drafts, boardScene: scene, pane: panel.shown)
    }

    /// Ends the session without a report and closes the room: the interviewer stops (talker,
    /// thinker, cache keeper, audio) and no model is called again.
    func stopInterviewerForPractice() async {
        do {
            _ = try await session.end(generateReport: false)
        } catch {
            Log.error("Stopping the interviewer failed: \(error.localizedDescription)", Log.interview)
        }
        close()
    }
}
