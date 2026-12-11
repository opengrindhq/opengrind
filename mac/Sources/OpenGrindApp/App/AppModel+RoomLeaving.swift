import Foundation
import OpenGrindCore
import OpenGrindSession

/// What Back asks before it leaves a room where something was done: the sheet's words.
struct RoomLeaveWords: Equatable {
    var title: String
    var message: String
    var leave = "Leave"
    var stay: String

    /// Practice: the attempt is saved as Finish would save it, and counts as `status` says.
    static func practice(counting status: QuestionStatus) -> RoomLeaveWords {
        RoomLeaveWords(
            title: "Leave this practice?",
            message: "The practice ends. What you wrote is saved to History, and this attempt counts as \(status.title).",
            stay: "Keep practising")
    }

    /// An online assessment: what was done is saved, and the part not reached is never started.
    static let assessment = RoomLeaveWords(
        title: "Leave the online assessment?",
        message: "What you've done is saved; the rest isn't started.",
        stay: "Keep going")

    /// A Codebase practice: it is kept as it stands, unfinished, as quitting keeps it, and Resume practice opens it again.
    static let codebaseKept = RoomLeaveWords(
        title: "Leave this practice?",
        message: "Your practice is kept as it is: Resume practice on the question opens it again where you left it. It counts once you finish.",
        stay: "Keep practising")

    /// A Build question: the project is kept as a draft, as quitting keeps it.
    static let build = RoomLeaveWords(
        title: "Leave this question?",
        message: "Your files are kept as a draft, and Continue opens them again. Nothing goes to History until you finish.",
        stay: "Keep working")

    /// An interview or a Learn session: it ends early, as End would end it, without its report or summary for now. A reply still
    /// in the field was never sent, so it isn't saved: the sheet says so, and Keep going lets it be sent.
    static func interview(learn: Bool, counting status: QuestionStatus, unsentReply: Bool = false) -> RoomLeaveWords {
        let session = learn ? "session" : "interview"
        let writeUp = learn ? "summary" : "report"
        return RoomLeaveWords(
            title: learn ? "End the session and leave?" : "End the interview and leave?",
            message: "The \(session) ends. What you said and wrote is saved to History, and this \(session) counts as \(status.title). "
                + (unsentReply ? "The reply you haven't sent isn't kept. " : "")
                + "You can write the \(writeUp) later from History.",
            leave: "End and leave",
            stay: "Keep going")
    }
}

/// What Back does in a room: leave at once, or ask first.
enum RoomLeaveRequest: Equatable {
    case now
    case ask(RoomLeaveWords)
}

/// A room Back can leave. Each says whether leaving needs asking and how it is marked, by the rules its Finish
/// already has; a room that comes back later (Debug) conforms the same way.
@MainActor protocol LeavableRoom: AnyObject {
    /// Whether anything was done here, and if so what leaving keeps and how it counts.
    func leaveRequest() async -> RoomLeaveRequest
    /// Ends the room as leaving does, and takes it off screen. False when it stays open (a save that failed says why).
    func leave(from app: AppModel, asked: Bool) async -> Bool
}

extension AppModel {
    /// The room on screen, if any.
    var leavableRoom: (any LeavableRoom)? { interview ?? practice ?? systemDesignPractice }

    /// Go → Back (⌘[) in a room: nothing waits on the room (a report being written, a question being loaded) and no sheet is up.
    var canGoBackFromRoom: Bool {
        guard leavableRoom != nil, !isLeavingRoom, !isSheetUp, !hasWindowSheet else { return false }
        // Leaving the practice under a help turn-off would save the attempt before the help session is noted on it.
        if isTurningOffHelp, interview == nil { return false }
        if let interview { return !interview.isFinishing && !interview.isRoomCovered && !interview.isConfirmingEnd }
        // A run still going would change the mark the question states, so Back waits for it as Finish's mark does.
        if let practice {
            return !practice.isFlagSheetOpen && !practice.isRunningCode && practiceOpening == nil && practice.assessment?.isHandingIn != true
        }
        return true
    }

    /// Back's question is up, or the room is being left: nothing else in the room may start (Run code, Finish, End), so what
    /// the sheet said is what happens.
    /// So are the help start sheet, which Finish must not end the practice beneath, and a help turn-off still ending its session.
    var holdsRoomActions: Bool {
        roomLeave != nil || isLeavingRoom || helpStart != nil || isTurningOffHelp || practice?.codebaseHelpEnding != nil
    }

    /// Where Back in a room goes, for its link: the page the room was opened from.
    var roomBackTitle: String { title(of: roomOrigin ?? place) }

    /// The page a room was started from when starting it put the question's page on top (a list, a company, Explore), while that
    /// page is still Back's step. Nil when the room was opened on the page under it, which is then where Back goes.
    var roomOrigin: LibraryPlace? {
        guard let from = roomStartedFrom, path.last?.isAnsweredPage == true, let previous = trail.previous, previous.isSame(as: from) else { return nil }
        return previous
    }

    /// After a room has gone: back to the page it was started from, with its scroll and choices, when the question's page was only put
    /// there to start it. A room that left elsewhere (a finished interview's report) stays where it went.
    private func returnFromRoom(to origin: LibraryPlace?, leftOn under: LibraryPlace) {
        defer { roomStartedFrom = nil }
        guard origin != nil, leavableRoom == nil, place.isSame(as: under) else { return }
        back()
    }

    /// The menu's Back: in a room it leaves the room, elsewhere it is the library's Back. A setup that is connecting gives the connection up.
    var canGoBackCommand: Bool {
        if fullSolution != nil { return true }
        if leavableRoom != nil { return canGoBackFromRoom }
        return !isSheetUp && canGoBack
    }

    func goBackCommand() {
        if fullSolution != nil {
            // Back from a solution read across the window is the page it was opened from.
            fullSolution = nil
        } else if leavableRoom != nil {
            backFromRoom()
        } else if !isSheetUp, !hasWindowSheet {
            back()
        }
    }

    /// Back in a room: with nothing done it leaves at once; otherwise it asks, and an interview waits while it does.
    func backFromRoom() {
        guard canGoBackFromRoom, let room = leavableRoom else { return }
        isLeavingRoom = true
        let (origin, under) = (roomOrigin, place)
        Task { [self] in
            let request = await room.leaveRequest()
            guard leavableRoom === room else {
                isLeavingRoom = false
                return
            }
            switch request {
            case .now:
                if await room.leave(from: self, asked: false) { returnFromRoom(to: origin, leftOn: under) }
                isLeavingRoom = false
            case .ask(let words):
                isLeavingRoom = false
                interview?.roomCoverChanged(.leave, open: true)
                roomLeave = words
            }
        }
    }

    /// The sheet's Leave.
    func confirmRoomLeave() {
        guard roomLeave != nil, let room = leavableRoom else { return }
        roomLeave = nil
        // A link's End and open: the room ends, then the link's page opens (`AppModel+Links`).
        if linkOverRoom != nil {
            Task { await leaveRoomForLink() }
            return
        }
        isLeavingRoom = true
        let (origin, under) = (roomOrigin, place)
        Task { [self] in
            let gone = await room.leave(from: self, asked: true)
            if gone { returnFromRoom(to: origin, leftOn: under) } else { interview?.roomCoverChanged(.leave, open: false) }
            isLeavingRoom = false
        }
    }

    /// The sheet's Keep going: nothing changes, and an interview carries on.
    func cancelRoomLeave() {
        guard roomLeave != nil else { return }
        roomLeave = nil
        // A link's Open when I finish: it opens once the room has gone.
        keepLinkForLater()
        interview?.roomCoverChanged(.leave, open: false)
    }

    /// The sheet went away without a button (Escape): the same as Keep going, once a button's own action has had its turn.
    func roomLeaveDismissed() {
        Task { @MainActor [self] in cancelRoomLeave() }
    }
}

// MARK: - The rooms

extension PracticeModel: LeavableRoom {
    func leaveRequest() async -> RoomLeaveRequest {
        // A run asks once, wherever it is: a part handed in is saved already, the one under way is saved as it stands.
        if let assessment, assessment.stage != .ended { return .ask(.assessment) }
        if isFinished { return .now }
        if let codebase {
            await syncCodebaseFromPage()
            guard hasWork else { return .now }
            // A practice is kept to resume; an Interview ends here and counts as History will mark it.
            if keepsToResume { return .ask(.codebaseKept) }
            // The mark History will give it: the same outcome, so an assessment counts only by its Submit.
            var outcome = SessionStore.outcome(codebase.session.attempt(), question: codebase.question, endedAt: Date())
            // Help on now is saved with the attempt, so the mark is "with help" as History will give it.
            if !helpSessions.isEmpty || codebaseHelpLive { outcome.helpSessions = helpSessions.isEmpty ? ["help"] : helpSessions }
            return .ask(.practice(counting: QuestionStatus.of(practice: outcome)))
        }
        var code = latestCode
        if let build {
            await syncFilesFromPage()
            code = build.files.project.files[build.files.entry] ?? ""
        } else {
            code = await currentCode()
        }
        guard hasWorkThisSitting else { return .now }
        if build != nil { return .ask(.build) }
        return .ask(.practice(counting: QuestionStatus.of(practice: outcome(finalCode: code))))
    }

    func leave(from app: AppModel, asked: Bool) async -> Bool {
        guard app.practice === self else { return true }
        if keepsToResume, !isFinished {
            // Never finished: the practice is kept to resume, as quitting keeps it. One that can't be kept keeps the room open with
            // its reason, once the question said it is kept.
            guard await flushCodebaseKeep() || !asked else { return false }
        } else if build != nil, !isFinished {
            // Never finished: the project stays a draft, as quitting keeps it. Saved only when there is something to keep.
            // A draft that can't be saved keeps the room open with its reason: the question said it is kept. With nothing done this
            // sitting there was no question, and the draft on disk is as it was, so a failed save never holds the room (601).
            guard await flushBuildDraft() || !asked else { return false }
        } else if asked {
            // The same save Finish makes, with the same mark. A failed one keeps the room open with its reason.
            let id = await finish()
            guard app.practice === self else { return true }
            if id == nil, !isFinished { return false }
        }
        guard app.practice === self else { return true }
        assessment?.stop()
        close()
        app.clearPractice()
        Task { await app.reloadHistory() }
        return true
    }
}

extension InterviewModel: LeavableRoom {
    func leaveRequest() async -> RoomLeaveRequest {
        // Back from help is Turn off help: the practice goes on, and nothing ends that needs asking.
        if isHelp { return .now }
        guard isLive, await hasCandidateWork() else { return .now }
        let status = QuestionStatus.of(interviewKind: setup.kind, lastRun: snapshot.latestRun.map(TestTally.init), lastPhase: snapshot.phase)
        return .ask(.interview(learn: isLearn, counting: status, unsentReply: hasUnsentReply))
    }

    func leave(from app: AppModel, asked: Bool) async -> Bool {
        guard app.interview === self else { return true }
        if isHelp {
            await app.turnOffHelp()
            return true
        }
        if result != nil {
            // Already over, its report on screen: Back is the report's own way out.
            app.leaveRoom()
            return true
        }
        isLeaving = true
        if asked || isFinishing {
            // Ended early, as End ends it, and saved with everything a report needs. Back never writes the report itself:
            // that would hold the person here for up to a minute, and spend money on a session they walked away from. Once the
            // question was asked, or the session is already ending by itself, it is never thrown away: it may have ended on its
            // own since Back looked (time up, the interviewer's close), and its work is kept the same way, the report skipped.
            await session.cancel()
        } else {
            // Nothing happened: no interview in History, no mark.
            await session.discard()
        }
        guard app.interview === self else { return true }
        close()
        app.clearInterview()
        Task { await app.reloadHistory() }
        return true
    }
}

extension SystemDesignPractice: LeavableRoom {
    /// Nothing here is graded, timed or marked, and the drawing is kept as it is drawn: Back never needs to ask.
    func leaveRequest() async -> RoomLeaveRequest { .now }

    func leave(from app: AppModel, asked: Bool) async -> Bool {
        await app.closeSystemDesign()
        return true
    }
}
