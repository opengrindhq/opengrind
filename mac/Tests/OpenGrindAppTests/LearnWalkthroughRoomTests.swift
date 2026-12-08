import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Synchronization
import Testing
@testable import OpenGrindApp

/// A walkthrough in the room: the step list in place of the stages, Go on (the button and Return on an empty reply box),
/// a step picked in the list, and the learner's own Pause, which a sheet closing doesn't end.
@MainActor @Suite("Learn walkthrough room", .serialized)
struct LearnWalkthroughRoomTests {
    /// A system design question with a written lesson of three steps.
    static var dossier: ProblemDossier {
        var d = AppFixtures.dossier(id: "hld-sample", title: "Sample System")
        d.examples = []
        d.tests = []
        d.design = DesignNotes(level: "expert", track: "High-level design", referenceDesign: "REFERENCE", scale: ["A million a day."])
        d.teaching = TeachingNotes(intuition: "", lesson: [
            .init(ask: "What must it do?", goal: "Names the reads and the writes."),
            .init(ask: "Where does a read go?", goal: "Follows a read to the store."),
            .init(ask: "What breaks first?", goal: "Finds the hot key."),
        ])
        return d
    }

    /// A teacher that opens, then takes the steps in order, and goes to a picked step when asked.
    static func teacher() -> ScriptedChatModel {
        let lines = [
            "Hi, I'm Sam. I'll walk you through this one, and you can stop me any time. It's on your screen now.",
            "[STEP 1] First, what it must do. There are reads and there are writes, and reads win by far.",
            "[STEP 2] Now one read, from the front to the store. It asks the store every time.",
            "Good question. A plain store works at first; we'll see where it stops.",
        ]
        let count = Counter()
        return ScriptedChatModel(
            script: .handler { request, _ in
                let text = request.messages.last?.text ?? ""
                if text.contains("They picked step 3") {
                    return ScriptedChatModel.Response("[STEP 3] Going to what breaks first. The hot key goes first.")
                }
                return ScriptedChatModel.Response(lines[min(count.next(), lines.count - 1)])
            },
            pacing: .instant, providerName: "walk-talker")
    }

    func room(_ teaching: TeachingStyle = .walkthrough, dossier: ProblemDossier? = nil) async throws -> InterviewModel {
        try await RoomFixtures.startedRoom(kind: .learn, talker: Self.teacher(), dossier: dossier ?? Self.dossier, teaching: teaching).room
    }

    func teacherLines(_ room: InterviewModel) -> Int {
        room.snapshot.transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count
    }

    @Test(.timeLimit(.minutes(10)))
    func theStepListShowsOnlyInALessonThatGoesByItsSteps() async throws {
        var unwritten = Self.dossier
        unwritten.teaching = nil
        let socratic = try await room(.socratic, dossier: unwritten)
        defer { socratic.close() }
        try await eventually("the opening") { teacherLines(socratic) >= 1 }
        #expect(socratic.lesson == nil && !socratic.canGoOn, "a Socratic lesson with no outline keeps its stages")

        let walk = try await room()
        defer { walk.close() }
        try await eventually("the opening") { teacherLines(walk) >= 1 }
        let lesson = try #require(walk.lesson)
        #expect(lesson.titles == ["The question", "What must it do?", "Where does a read go?", "What breaks first?", "Recap"])
        #expect(LessonStepList.heading(lesson) == "5 steps")
        #expect(LessonStepList.heading(steps: 5, current: 1) == "Step 2 of 5")
        #expect((0..<5).map { LessonStepList.place($0, current: 1) } == [.done, .current, .ahead, .ahead, .ahead])
        #expect((0..<5).map { LessonStepList.place($0, current: nil) } == [.ahead, .ahead, .ahead, .ahead, .ahead])
    }

    /// The speed control, in a walkthrough and a Socratic lesson alike: steps one at a time, stops at the ends, and each change is
    /// kept for the next lesson.
    @Test(.timeLimit(.minutes(10)))
    func theLessonSpeedStepsAndIsRemembered() async throws {
        for style in [TeachingStyle.walkthrough, .socratic] {
            let room = try await room(style)
            defer { room.close() }
            try await eventually("the opening") { teacherLines(room) >= 1 }
            #expect(room.hasLessonSpeed && room.lessonSpeed == 1)
            var kept: [Double] = []
            room.rememberLessonSpeed = { kept.append($0) }
            room.speedUp()
            room.speedUp()
            #expect(room.lessonSpeed == 1.5)
            room.slowDown()
            room.setLessonSpeed(1.3)
            room.speedUp()
            #expect(room.lessonSpeed == 1.5, "the keys land on whole quarters")
            room.setLessonSpeed(0.75)
            room.slowDown()
            #expect(room.lessonSpeed == 0.75, "the slowest step stays")
            #expect(kept == [1.25, 1.5, 1.25, 1.3, 1.5, 0.75])
        }
    }

    /// A Socratic lesson on an outline shows the same step list, which a click moves along, but no Pause and no Go on: it
    /// waits for the learner's answer, never for a button.
    @Test(.timeLimit(.minutes(10)))
    func aSteppedLessonHasTheStepListButNoPauseOrGoOn() async throws {
        let room = try await room(.socratic)
        defer { room.close() }
        try await eventually("the opening") { teacherLines(room) >= 1 }
        let lesson = try #require(room.lesson)
        #expect(lesson.asks && lesson.titles.count == 5 && lesson.codeStep == nil)
        #expect(room.stepsNow && !room.walksNow && !room.canGoOn && room.hasLessonSpeed)
        room.pauseLesson()
        #expect(!room.isPausedByLearner && !room.canGoOn, "no Pause")
        room.pickStep(2)
        try await eventually("step 3, picked") { room.lesson?.current == 2 }
        #expect(!room.canGoOn)
    }

    @Test(.timeLimit(.minutes(10)))
    func goOnAndAPickedStepReachTheTeacher() async throws {
        let room = try await room()
        defer { room.close() }
        // Typed and read: the teacher waits for Go on after each stretch, and Return on an empty box is Go on.
        try await eventually("waiting after the opening") { room.canGoOn }
        room.submitReply()
        try await eventually("step 1") { room.lesson?.current == 0 }
        try await eventually("waiting after step 1") { room.canGoOn }
        room.goOn()
        try await eventually("step 2") { room.lesson?.current == 1 }

        try await eventually("waiting after step 2") { room.canGoOn }
        room.pickStep(2)
        try await eventually("step 3, picked") { room.lesson?.current == 2 }
        room.pickStep(9)
        #expect(room.lesson?.current == 2, "no such step")
    }

    @Test(.timeLimit(.minutes(10)))
    func closingASheetLeavesTheLearnersPause() async throws {
        let room = try await room()
        defer { room.close() }
        try await eventually("the opening") { teacherLines(room) >= 1 }
        room.pauseLesson()
        #expect(room.isPausedByLearner && room.canGoOn && !room.isRoomCovered, "a pause is not a sheet: the talk key still works")
        try await eventually("paused") { room.snapshot.isPaused }

        room.roomCoverChanged(.flag, open: true)
        #expect(room.isRoomCovered)
        room.roomCoverChanged(.flag, open: false)
        try await Task.sleep(for: .milliseconds(300)) // quiet: the closed sheet must not resume the pause
        #expect(room.snapshot.isPaused && room.isPausedByLearner, "closing the sheet doesn't end the learner's pause")

        room.goOn()
        #expect(!room.isPausedByLearner)
        try await eventually("going on") { !room.snapshot.isPaused }
    }

    @Test(.timeLimit(.minutes(10)))
    func aMessageTypedWhilePausedIsSentNotDropped() async throws {
        let room = try await room()
        defer { room.close() }
        try await eventually("the opening") { teacherLines(room) >= 1 }
        room.pauseLesson()
        try await eventually("paused") { room.snapshot.isPaused }
        room.draft = "Why not one database?"
        room.submitReply()
        #expect(!room.isPausedByLearner)
        try await eventually("the question reached the teacher") {
            room.snapshot.transcript.contains { $0.speaker == .candidate && $0.text == "Why not one database?" }
        }
    }

    // MARK: - A DSA walkthrough: the code step and Your turn

    static let solution = "def has_pair_with_gap(nums, k):\n    seen = set()  # SHOWN\n    return False\n"
    static let javaSolution = "class Solution {\n    // SHOWN IN JAVA\n}\n"

    /// A DSA question whose best approach has code in Python and Java: the problem, Seen set, the code (step 3), cost, a
    /// variant and the recap.
    static var codingDossier: ProblemDossier {
        var d = AppFixtures.dossier()
        d.solutionLadder[0].referenceCode = ["python": solution, "java": javaSolution]
        return d
    }

    /// A teacher that opens and takes the first three steps, the third the code step, then hands over in a line.
    static func codingTeacher(yourTurnTag: Bool = false) -> ScriptedChatModel {
        let lines = [
            "Hi, I'm Sam. I'll walk you through this one; stop me any time.",
            "[STEP 1] The problem: two values whose difference is k.",
            "[STEP 2] Seen set: look up the partner instead of scanning.",
            "[STEP 3] Now the code, on your screen. Line two keeps what we passed.",
            yourTurnTag ? "[YOUR_TURN] Sure, it's yours. The starter code is back." : "It's yours now. I'll stay out of the way.",
        ]
        let count = Counter()
        return ScriptedChatModel(
            script: .handler { _, _ in ScriptedChatModel.Response(lines[min(count.next(), lines.count - 1)]) },
            pacing: .instant, providerName: "walk-coding-talker")
    }

    /// A walkthrough room on the coding question, led to its code step with Go on; the editor's text is `screen`.
    /// `typed` is code they had written before the code step.
    func codeStepRoom(yourTurnTag: Bool = false, typed: String? = nil) async throws -> (InterviewModel, Screen) {
        let room = try await RoomFixtures.startedRoom(
            kind: .learn, talker: Self.codingTeacher(yourTurnTag: yourTurnTag), dossier: Self.codingDossier, teaching: .walkthrough).room
        let screen = Screen(room.drafts.starter(for: .python))
        room.codeSource = { screen.code }
        try await eventually("the lesson") { room.lesson != nil }
        #expect(room.lesson?.codeStep == 2 && room.solutionShown == nil)
        if let typed {
            screen.code = typed
            room.handleEditorEvent(.change(typed))
        }
        for step in 0..<3 {
            try await eventually("waiting before step \(step + 1)") { room.canGoOn }
            room.goOn()
            try await eventually("step \(step + 1)") { room.lesson?.current == step }
        }
        try await eventually("the solution on screen") { room.solutionShown == .python }
        screen.code = Self.solution
        return (room, screen)
    }

    @Test func theDemoCodingWalkthroughOffersYourTurnAtTheCodeStep() throws {
        let outline = try #require(LessonOutline(dossier: Self.codingDossier))
        #expect(outline.codeStep == 2)
        let lines = DemoInterview.codingWalkthroughScript(outline)
        #expect(lines[3].hasPrefix("[STEP 3]") && lines[3].contains("press Your turn"))
        #expect(lines.last?.hasPrefix("[END]") == true)
        #expect(lines == DemoInterview.script(for: Self.codingDossier, learn: true, board: nil, walkthrough: true))
        var setup = InterviewSetup(problem: Self.codingDossier, language: .python, durationMinutes: 45, mode: .text, kind: .learn)
        setup.teaching = .walkthrough
        #expect(setup.walks)
    }

    @Test(.timeLimit(.minutes(10)))
    func theCodeStepShowsTheSolutionReadOnlyAndItIsntTheirs() async throws {
        let (room, _) = try await codeStepRoom()
        defer { room.close() }
        try await eventually("the engine knows") { room.lesson?.codeShown == .python }
        #expect(room.offersYourTurn && !room.canRunCode)
        room.runCode()
        room.handleEditorEvent(.run(Self.solution))
        try await Task.sleep(for: .milliseconds(200)) // quiet: no run may start while the solution shows
        #expect(room.runsStarted == 0, "Run is off while the solution is shown")
        room.handleEditorEvent(.change(Self.solution + "# typed"))
        #expect(room.lastEditedCode != Self.solution + "# typed", "the shown code's changes aren't theirs")
        #expect(await room.hasCandidateWork() == false, "Back doesn't ask about the teacher's code")
        #expect(room.drafts.otherDrafts.isEmpty)
    }

    /// The code walk stays on the code: a drawing while the solution is on screen is mentioned, never switched to, in tabs.
    @Test(.timeLimit(.minutes(10)))
    func aDrawingDuringTheCodeStepIsOnlyMentioned() async throws {
        let (room, _) = try await codeStepRoom()
        defer { room.close() }
        try await eventually("the code forward") { room.panel.shown == .code }
        room.panel.setBoardVisible(false)
        room.panel.interviewerDrew()
        room.considerShowingBoard()
        #expect(room.panel.shown == .code && room.panel.boardNews && !room.panel.boardNewsWaits)
        #expect(room.drawingMention == "\(room.setup.interviewerName) drew on the board")
    }

    @Test(.timeLimit(.minutes(10)))
    func aLanguageSwitchShowsTheSolutionInTheNewLanguage() async throws {
        let (room, _) = try await codeStepRoom()
        defer { room.close() }
        room.requestLanguage(.java)
        try await eventually("Java") { room.drafts.language == .java && room.solutionShown == .java }
        #expect(room.drafts.pending == nil, "nothing of theirs to ask about")
        #expect(!room.drafts.hasDraft(.python), "the Python solution isn't kept as their draft")
        try await eventually("the engine follows") { room.lesson?.codeShown == .java && room.snapshot.phase != .notStarted }
        #expect(await room.hasCandidateWork() == false)
    }

    @Test(.timeLimit(.minutes(10)))
    func yourTurnBringsBackTheStarterAndRun() async throws {
        let (room, screen) = try await codeStepRoom()
        defer { room.close() }
        room.takeYourTurn()
        try await eventually("handed over") { room.lesson?.yourTurn == true && room.solutionShown == nil }
        screen.code = room.drafts.starter(for: .python)
        #expect(room.canRunCode && !room.offersYourTurn && !room.walksNow && !room.canGoOn)
        #expect(room.lastEditedCode == room.drafts.starter(for: .python))
        try await eventually("a coding stage") { room.snapshot.phase == .coding }
        // Their code counts from here: an edit is theirs, and Back would ask.
        room.handleEditorEvent(.change("def has_pair_with_gap(nums, k):\n    return True\n"))
        #expect(room.lastEditedCode == "def has_pair_with_gap(nums, k):\n    return True\n")
        screen.code = "def has_pair_with_gap(nums, k):\n    return True\n"
        #expect(await room.hasCandidateWork())
    }

    @Test(.timeLimit(.minutes(10)))
    func theTeachersYourTurnTagHandsOverToo() async throws {
        let (room, _) = try await codeStepRoom(yourTurnTag: true)
        defer { room.close() }
        try await eventually("waiting after the code step") { room.canGoOn }
        room.goOn()
        try await eventually("handed over") { room.lesson?.yourTurn == true && room.solutionShown == nil && room.handedOver }
        #expect(room.canRunCode)
    }

    static let typedCode = "def has_pair_with_gap(nums, k):\n    return nums == []\n"

    @Test(.timeLimit(.minutes(10)))
    func yourTurnBeforeTheCodeStepKeepsTheirCode() async throws {
        let room = try await RoomFixtures.startedRoom(
            kind: .learn, talker: Self.codingTeacher(), dossier: Self.codingDossier, teaching: .walkthrough).room
        defer { room.close() }
        let screen = Screen(room.drafts.starter(for: .python))
        room.codeSource = { screen.code }
        try await eventually("the lesson") { room.lesson != nil }
        _ = room.drafts.switchTo(.java, leaving: "def other():\n    return 2\n", at: 1)
        screen.code = Self.typedCode
        room.handleEditorEvent(.change(Self.typedCode))
        room.handOver()
        try await eventually("handed over") { room.handedOver && room.solutionShown == nil }
        await room.solutionWork?.value
        #expect(room.solutionPut == false && room.canRunCode)
        #expect(room.lastEditedCode == Self.typedCode, "the editor and what the engine has stay as they were")
        #expect(room.drafts.hasDraft(.python) && room.drafts.language == .java, "their other drafts stay")
        #expect(await room.hasCandidateWork())
    }

    @Test(.timeLimit(.minutes(10)))
    func codeTypedBeforeTheCodeStepComesBackAtYourTurn() async throws {
        let (room, screen) = try await codeStepRoom(typed: Self.typedCode)
        defer { room.close() }
        try await eventually("the engine knows") { room.lesson?.codeShown == .python }
        #expect(room.keptCode == [.python: Self.typedCode], "kept when the solution went up")
        room.takeYourTurn()
        try await eventually("handed over") { room.lesson?.yourTurn == true && room.solutionShown == nil }
        screen.code = Self.typedCode
        #expect(room.lastEditedCode == Self.typedCode && room.keptCode.isEmpty && room.canRunCode)
        #expect(await room.hasCandidateWork(), "their code is in the editor again")
    }

    @Test(.timeLimit(.minutes(10)))
    func backAsksWhileOnlyTheKeptCodeExists() async throws {
        let (room, _) = try await codeStepRoom(typed: Self.typedCode)
        defer { room.close() }
        #expect(room.runsStarted == 0 && room.drafts.otherDrafts.isEmpty)
        #expect(await room.hasCandidateWork(), "the solution is on screen but their code is kept")
        let (plain, _) = try await codeStepRoom()
        defer { plain.close() }
        #expect(await plain.hasCandidateWork() == false, "starter only: nothing to ask about")
    }

    // MARK: - A Build walkthrough: every stage open, the reference project and Your turn

    static let reference = [
        "solution.py": "from books import Books\n\nclass Shelf:\n    pass  # REFERENCE\n",
        "books.py": "class Books:\n    pass\n",
    ]

    /// The Build shelf as a Learn round, with a written lesson of two steps and a reference project in Python: the code step is
    /// step 3.
    static var buildDossier: ProblemDossier {
        var d = HelpBuildRoomTests.dossier()
        d.teaching = TeachingNotes(intuition: "", lesson: [
            .init(ask: "What does the shelf remember?", goal: "Names the books."),
            .init(ask: "Where does tagging live?", goal: "Gives tags a home."),
        ])
        d.build?.dossier?.teaching = d.teaching
        d.build?.reference = ["python": reference]
        return d.buildRound(format: .implementation)!
    }

    @Test(.timeLimit(.minutes(10)))
    func aBuildWalkthroughShowsTheReferenceProjectThenHandsBackTheStarterFiles() async throws {
        let room = try await RoomFixtures.startedRoom(
            kind: .learn, talker: Self.codingTeacher(), dossier: Self.buildDossier, teaching: .walkthrough).room
        defer { room.close() }
        try await eventually("the lesson") { room.lesson != nil }
        // Every stage is open from the start: the starter has every stage's methods.
        #expect(room.state.problem.starterCode.contains("def name_of"))
        #expect(room.buildFiles?.project.files.count == 1)
        try await eventually("every stage open") { room.snapshot.buildStage == "tag" }
        #expect(room.lesson?.codeStep == 2)
        for step in 0..<3 {
            try await eventually("waiting before step \(step + 1)") { room.canGoOn }
            room.goOn()
            try await eventually("step \(step + 1)") { room.lesson?.current == step }
        }
        try await eventually("the reference project on screen") { room.solutionShown != nil && room.buildFiles?.project.files.count == 2 }
        #expect(room.buildFiles?.project.files == Self.reference && !room.canRunCode)
        #expect(room.codeStepNote == nil, "a Python learner sees Python: nothing to say")
        try await eventually("the engine knows") { room.lesson?.codeShown == .python }
        // None of it is theirs: no edit, no new file, no run, nothing for Back to ask about.
        let before = room.lastEditedCode
        room.handleEditorEvent(.fileChange(path: "books.py", code: "class Books:\n    typed = 1\n"))
        #expect(room.lastEditedCode == before && room.buildFiles?.project.files["books.py"] == Self.reference["books.py"])
        #expect(room.createBuildFile(name: "more.py") == nil && room.buildFiles?.project.files["more.py"] == nil)
        room.handleEditorEvent(.fileRun(path: "solution.py", code: Self.reference["solution.py"]!))
        try await Task.sleep(for: .milliseconds(200)) // quiet: no run may start on the reference project
        #expect(room.runsStarted == 0)
        #expect(await room.hasCandidateWork() == false)
        // The teacher's [CODE …] brings the file it names forward; a file the project hasn't changes nothing.
        room.pointAtCode(CodeLines(text: "[CODE books.py:1-2]", path: "Books.py", first: 1, last: 2))
        await room.solutionWork?.value
        #expect(room.buildFiles?.activeFile == "books.py")
        room.pointAtCode(CodeLines(text: "[CODE shelf.py:1]", path: "shelf.py", first: 1, last: 1))
        await room.solutionWork?.value
        #expect(room.buildFiles?.activeFile == "books.py")

        room.takeYourTurn()
        try await eventually("handed over") { room.lesson?.yourTurn == true && room.solutionShown == nil }
        try await eventually("the starter files") { room.buildFiles?.project.files.count == 1 }
        let starter = try #require(room.buildFiles?.project.files["solution.py"])
        #expect(starter.contains("def name_of") && !starter.contains("REFERENCE"), "every stage's methods, none of the reference")
        #expect(room.canRunCode && room.lastEditedCode?.contains("def name_of") == true)
        try await eventually("a building stage") { room.snapshot.phase == .coding }
    }

    /// The reference project in another language than the learner's says so, in the reading pages' words; gone at Your turn.
    @Test func theCodeStepSaysWhenTheReferenceIsInAnotherLanguage() {
        #expect(InterviewModel.codeStepNote(reader: .cpp, shown: .python) == "No C++ version; shown in Python")
        #expect(InterviewModel.codeStepNote(reader: .javascript, shown: .python) == "No JavaScript version; shown in Python")
        #expect(InterviewModel.codeStepNote(reader: .java, shown: .java) == nil)
        #expect(InterviewModel.codeStepNote(reader: nil, shown: .python) == nil, "Your turn: the solution is gone")
        #expect(InterviewModel.codeStepNote(reader: .cpp, shown: nil) == nil, "a DSA or SQL lesson has no reference project")
    }

    @Test(.timeLimit(.minutes(10)))
    func aBuildLessonKeepsTheirFilesAcrossTheCodeStep() async throws {
        let room = try await RoomFixtures.startedRoom(
            kind: .learn, talker: Self.codingTeacher(), dossier: Self.buildDossier, teaching: .walkthrough).room
        defer { room.close() }
        try await eventually("the lesson") { room.lesson != nil }
        let typed = "class Shelf:\n    typed = 1\n"
        // The page is what the room reads before the solution goes up: put their file there, as typing would.
        var onPage = try #require(room.buildFiles?.project.files)
        onPage["solution.py"] = typed
        await room.editor.openProject(files: onPage, active: "solution.py")
        room.handleEditorEvent(.fileChange(path: "solution.py", code: typed))
        #expect(room.buildFiles?.project.files["solution.py"] == typed)
        for step in 0..<3 {
            try await eventually("waiting before step \(step + 1)") { room.canGoOn }
            room.goOn()
            try await eventually("step \(step + 1)") { room.lesson?.current == step }
        }
        try await eventually("the reference project on screen") { room.solutionShown != nil && room.buildFiles?.project.files.count == 2 }
        #expect(room.keptProject?.project.files["solution.py"] == typed)
        #expect(await room.hasCandidateWork(), "Back asks: their files are kept")
        room.takeYourTurn()
        try await eventually("handed over") { room.lesson?.yourTurn == true && room.solutionShown == nil }
        try await eventually("their files") { room.buildFiles?.project.files["solution.py"] == typed }
        #expect(room.buildFiles?.project.files.count == 1 && room.keptProject == nil && room.lastEditedCode?.contains("typed = 1") == true)
    }

    private final class Counter: Sendable {
        private let value = Mutex(0)
        func next() -> Int { value.withLock { v in defer { v += 1 }; return v } }
    }
}
