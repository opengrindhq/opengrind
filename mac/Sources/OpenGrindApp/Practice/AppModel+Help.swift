import Foundation
import OpenGrindCore
import OpenGrindSession

/// Help when stuck, for any place that is a `HelpedAttempt` (the coding and Build practice rooms, the system design page, a card, a story): Ask Sam
/// opens the start sheet, its Start puts Learn's room over the place with help on, and Turn off help, Back or Finish puts it back.
/// The place itself never reaches a model: only the sheet's Start does, through the same `SetupModel` Learn starts with.
extension AppModel {
    /// Whether Ask Sam is offered on this attempt now: it accepts help (not finished, help not already on, a round to teach) and
    /// is in the catalog.
    func offersHelp(on attempt: any HelpedAttempt) -> Bool {
        attempt.acceptsHelp && helpEntry(for: attempt) != nil
    }

    /// The catalog's entry for the question help joins. A system design question's is made from its listing, as Learn's setup
    /// makes it (`startSystemDesignSession`): the catalog database may not list it.
    func helpEntry(for attempt: any HelpedAttempt) -> CatalogEntry? {
        attempt.helpDesign?.catalogEntry ?? entry(attempt.helpQuestionID)
    }

    /// Ask Sam: the start sheet, every time, with the last way of talking picked. Asked from the place on screen only.
    func askForHelp(_ attempt: any HelpedAttempt) {
        guard interview == nil, practice == nil || practice === attempt, helpStart == nil, !holdsRoomActions,
              offersHelp(on: attempt), let entry = helpEntry(for: attempt) else { return }
        helpStart = SetupModel(app: self, entry: entry, isRandom: attempt.helpIsRandom, designLevel: attempt.helpDesign?.difficulty, help: attempt)
    }

    /// The sheet closed without starting: a start under way is given up, and nothing was spent.
    func closeHelpStart() async {
        guard let sheet = helpStart else { return }
        helpStart = nil
        sheet.markDiscarded()
        await sheet.discard()
    }

    /// The attempt as it stands, with what History has of the question: earlier help on it (this attempt's too) to continue from,
    /// and each earlier attempt.
    func helpSeed(for attempt: any HelpedAttempt) async -> HelpSeed {
        let question = attempt.helpQuestionID
        var ids = HelpHistory.earlierSessions(history, question: question).map(\.id)
        ids += attempt.helpSessions.filter { !ids.contains($0) }
        let store = store
        let earlier = await Task.detached {
            ids.compactMap { try? store.load(id: $0).transcript }.filter { !$0.isEmpty }.map(HelpSeed.EarlierHelp.init)
        }.value
        return await attempt.helpSeed(earlier: earlier, past: HelpHistory.past(history, question: question))
    }

    /// Whether a started help session may still go over `attempt`: it is still the place on screen, still taking help, and no room
    /// has come over it since Start was pressed.
    func canEnterHelp(_ attempt: any HelpedAttempt) -> Bool {
        interview == nil && attemptUnderHelp == nil && attempt.acceptsHelp && (!(attempt is PracticeModel) || practice === attempt)
    }

    /// The sheet's Start went through: the help room goes over the attempt, which waits under it. The hints and the solution are
    /// one ladder both ways from here.
    func enterHelp(_ room: InterviewModel, over attempt: any HelpedAttempt) {
        let session = room.session
        helpJoinMark = (attempt as? PracticeModel).map { ($0.runs, $0.drafts.language) }
        attempt.helpJoined(HelpLink(
            hintShown: { level in Task { await session.hintShown(level: level) } },
            solutionShown: { Task { await session.solutionShown() } }))
        session.setHintObserver { [weak attempt] level in
            Task { @MainActor in attempt?.hintGiven(level: level) }
        }
        room.helpActions = HelpRoomActions(
            turnOff: { [weak self] in Task { await self?.turnOffHelp() } },
            finish: { [weak self] in Task { await self?.finishPracticeWithHelp() } })
        Log.notice("Help joined \(attempt.helpQuestionID) (\(Format.mode(room.setup.mode)))", Log.interview)
        showHelpRoom(room, over: attempt)
    }

    /// The sheet's Start went through on a Codebase room: the teacher joins the room itself, at the right, as the Codebase
    /// Interview's interviewer does. The room runs the tests and keeps the work log; the teacher hears both.
    func enterCodebaseHelp(_ session: InterviewSession, over practice: PracticeModel) {
        guard let codebase = practice.codebase else { return }
        helpStart = nil
        let link = CodebaseInterviewLink(interview: session, codebase: codebase.session, isHelp: true)
        practice.joinCodebaseHelp(link)
        Log.notice("Help joined \(practice.problem.id) in its Codebase room", Log.interview)
    }

    /// Turn off help in a Codebase room: the teacher leaves the right panel and its session is saved.
    func turnOffCodebaseHelp(_ practice: PracticeModel) async {
        await practice.endCodebaseHelp()
        Log.notice("Help turned off on \(practice.problem.id)", Log.interview)
        await reloadHistory()
    }

    /// Turn off help (and Back, and the failure card's Back to practice): the place again, with the code, every language's draft,
    /// a Build project's files and the drawing as they are now. The help session is ended and saved as kind help, with no summary.
    /// The turn-off is a task kept in `helpTurnOff`, which Finish and quit await; a second call while it runs waits and returns nil.
    /// `steppingOn` lets a pass made in the help room step a list's question on, once the practice is back; Finish and quit don't.
    /// Returns the attempt.
    @discardableResult
    func turnOffHelp(steppingOn: Bool = true) async -> (any HelpedAttempt)? {
        if let running = helpTurnOff {
            _ = await running.value
            return nil
        }
        guard let room = interview, room.isHelp, let attempt = attemptUnderHelp else { return nil }
        let task = Task { @MainActor [self] in
            let back = await endHelp(room, attempt: attempt, steppingOn: steppingOn)
            helpTurnOff = nil
            return back
        }
        helpTurnOff = task
        return await task.value
    }

    private func endHelp(_ room: InterviewModel, attempt: any HelpedAttempt, steppingOn: Bool) async -> (any HelpedAttempt)? {
        let code = await room.codeSource()
        let files = room.buildFiles
        let scene = room.board.hasDrawn ? await room.board.currentScene() : nil
        room.isLeaving = true
        room.handBackEditor()
        room.helpActions = nil
        room.session.setHintObserver(nil)
        clearHelpRoom()
        await attempt.helpEnded(HelpHandback(drafts: room.drafts, code: code, buildFiles: files, boardScene: scene))
        // The session reads the code on screen as it ends: the same editor, now the attempt's.
        var saved: String?
        do {
            saved = try await room.session.end(generateReport: false).directory?.id
        } catch {
            Log.error("Ending the help session failed: \(error.localizedDescription)", Log.interview)
        }
        saved = saved ?? room.sessionDirectoryID
        attempt.helpSessionSaved(saved)
        if saved == nil {
            // The attempt can't list it, and so can't count as with help: said, not silent.
            Log.error("The help session wasn't saved on \(attempt.helpQuestionID)", Log.interview)
            appProblem = "The help session couldn't be saved, so this attempt won't show it."
        }
        room.close()
        Log.notice("Help turned off on \(attempt.helpQuestionID)", Log.interview)
        Task { await reloadHistory() }
        if let practice = attempt as? PracticeModel, let mark = helpJoinMark {
            helpJoinMark = nil
            await catchUp(practice, since: mark, steppingOn: steppingOn)
        }
        return attempt
    }

    /// What the practice's screen does as it happens (a pass steps a list on, the language is remembered) didn't see what was done
    /// in the help room, where that screen wasn't showing: it is applied once, as help leaves.
    private func catchUp(_ practice: PracticeModel, since mark: (runs: Int, language: CodeLanguage), steppingOn: Bool) async {
        if practice.drafts.language != mark.language, practice.drafts.language != .sql {
            settings.interview.language = practice.drafts.language
        }
        guard steppingOn, practice.runs != mark.runs else { return }
        if practice.lastRunSolves { await practicePassed(practice) }
    }

    /// Finish in the help room: help off, then the practice's own Finish. A place with no attempt has nothing
    /// more to finish.
    func finishPracticeWithHelp() async {
        guard await turnOffHelp(steppingOn: false) is PracticeModel else { return }
        await finishPractice()
    }
}
