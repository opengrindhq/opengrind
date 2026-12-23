import Foundation
import Testing
@testable import OpenGrindCore

/// A walkthrough lesson: the teacher carries on by itself after the beat, holds when asked, follows the step tag only when
/// a line is heard, and ends at the recap.
extension Fixtures {
    static var walkDossier: ProblemDossier {
        var d = designDossier
        d.teaching = TeachingNotes(intuition: "", lesson: [
            .init(ask: "What must it do?", goal: "Names the reads and the writes.", figures: ["flow:start"]),
            .init(ask: "Where does a read go?", goal: "Follows a read to the store"),
            .init(ask: "What breaks first?", goal: "Finds the hot key."),
        ])
        return d
    }

    /// The Build fixture with what a Build walkthrough needs: a written lesson and a reference project in Python.
    static var buildWalkDossier: ProblemDossier {
        var d = buildDossier(format: .implementation)
        d.teaching = TeachingNotes(intuition: "", lesson: [
            .init(ask: "What does the shelf remember between calls?", goal: "Names the books and where each is.", figures: ["classes:base"]),
            .init(ask: "Where does the rule for lending live?", goal: "Gives lending a class of its own."),
        ])
        d.build?.reference = ["python": [
            "solution.py": "from shelf import Shelf\n\nclass Solution:\n    def __init__(self):\n        self.shelf = Shelf()\n",
            "shelf.py": "class Shelf:\n    def __init__(self):\n        self.books = {}\n",
        ]]
        return d
    }
}

@Suite(.serialized) struct WalkthroughTests {
    static let intro = "Hi, I'm Sam. I'll walk you through this one, and you can stop me any time. It's on your screen now."

    func harness(
        mode: IOMode = .voice, outputMode: FakeSpeechOutput.Mode = .autoComplete, purpose: SessionPurpose = .learn,
        style: TeachingStyle? = .walkthrough, dossier: ProblemDossier = Fixtures.walkDossier, settings: EngineSettings? = nil,
        talkerFallback: (@Sendable (ChatRequest) -> ScriptedChatModel.Reply)? = nil
    ) throws -> Harness {
        try Harness(mode: mode, outputMode: outputMode, settings: settings, talkerFallback: talkerFallback, purpose: purpose,
                    dossier: dossier, teachingStyle: style)
    }

    /// Starts the lesson with its opening and these replies queued behind it, and waits until the opening was heard.
    func begin(_ h: Harness, _ replies: String...) async throws {
        h.talker.enqueue(Self.intro)
        for reply in replies { h.talker.enqueue(reply) }
        await h.engine.start()
        if let output = h.output, h.outputMode == .manual {
            try await eventually("opening fed") { output.lines.count == 1 && output.lines[0].feedFinished }
            output.complete(output.lines[0].id)
        }
        try await eventually("opening heard") { await h.engine.phase == .clarify }
    }

    func lesson(_ h: Harness) async -> LessonProgress? { await h.snapshot().lesson }

    func steps(_ h: Harness) -> [Int] {
        h.sink.events.compactMap { if case .lessonStep(let n, _) = $0.kind { n } else { nil } }
    }

    // MARK: The outline

    @Test func theOutlineIsTheQuestionTheDesignLessonThenARecap() throws {
        let outline = try #require(LessonOutline(dossier: Fixtures.walkDossier))
        #expect(outline.steps.map(\.title) == ["The question", "What must it do?", "Where does a read go?", "What breaks first?", "Recap"])
        #expect(outline.steps.last?.isRecap == true && outline.steps.dropLast().allSatisfy { !$0.isRecap })
        #expect(outline.steps[1].figures == ["flow:start"])
        #expect(outline.questionStep == 0 && outline.openingStep == nil && !outline.opensOnTheWhole, "no map, no big picture")
        #expect(LessonOutline(dossier: Fixtures.designDossier) == nil, "no lesson written, no outline")
        #expect(LessonOutline(dossier: Fixtures.buildDossier(format: .implementation)) == nil, "no Build lesson written, no outline")
        #expect(LessonOutline.tag(4) == "[STEP 4]")
    }

    @Test func aDesignLessonWithTheMapOpensOnTheBigPicture() throws {
        var d = Fixtures.walkDossier
        d.teaching?.lesson[0].figures = ["diagram:start"]
        let outline = try #require(LessonOutline(dossier: d))
        #expect(outline.steps.map(\.title) == ["The question", "The big picture", "What must it do?", "Where does a read go?",
                                                "What breaks first?", "Recap"])
        #expect(outline.questionStep == 0 && outline.openingStep == 1 && outline.opensOnTheWhole, "the big picture after the question")
        // The map as far as the first step names it, built on in place; the recap ends on the whole map.
        #expect(outline.steps[1].figures == ["diagram:start"] && outline.steps[1].ask.hasPrefix("The big picture:"))
        #expect(outline.steps[1].goal.hasPrefix("The map's first parts are on the board"))
        #expect(outline.steps.last?.figures == ["diagram:all"] && outline.mapPart(at: outline.steps.count - 1) == "diagram:all")
        // The teacher's prompt numbers the same steps, so a [STEP n] means one step to both.
        let prompt = DossierRenderer.teachingNotes(try #require(d.teaching), walks: true)
        #expect(prompt.contains("1. Question: The question: who uses the system")
                && prompt.contains("2. Question: The big picture: what are the parts of the whole system")
                && prompt.contains("   Figures: diagram:start\n3. Question: What must it do?") && prompt.contains("6. Question: Recap"))
        #expect(LessonOutline(dossier: Fixtures.walkDossier)?.steps[1].title == "What must it do?", "no map, no opening on it")
        // A lesson whose first step names the map with no group opens on all of it, as before.
        d.teaching?.lesson[0].figures = ["diagram"]
        let whole = try #require(LessonOutline(dossier: d))
        #expect(whole.steps[1].figures == ["diagram:all"] && whole.steps[1].goal.hasPrefix("The whole map is on the board"))
    }

    static func menu(_ ids: [String]) -> BoardData {
        BoardData(facts: .object(["figures": .array(ids.map { .object(["id": .string($0)]) })]))
    }

    @Test func theQuestionShowsTheQuestionsPictureElseTheLoadChartElseNothing() throws {
        let d = Self.mapDossier
        func first(_ board: BoardData?) throws -> LessonOutline.Step { try #require(LessonOutline(dossier: d, board: board)).steps[0] }
        let withQuestion = try first(Self.menu(["diagram", "load", "question"]))
        #expect(withQuestion.title == "The question" && withQuestion.figures == ["question"] && !withQuestion.isRecap)
        #expect(withQuestion.goal.contains("No part of the design is named yet"))
        #expect(try first(Self.menu(["diagram", "load"])).figures == ["load"], "no question picture: the chart of its numbers")
        #expect(try first(Self.menu(["diagram"])).figures.isEmpty, "neither: notes only")
        #expect(try first(nil).figures.isEmpty, "no board: notes only")
        // The prompt lists the same question step with the same figure, numbered 1, and as many steps as the engine.
        let menu = DossierRenderer.menuFigures(Self.menu(["diagram", "load"]))
        let prompt = DossierRenderer.teachingNotes(try #require(d.teaching), walks: true, menu: menu)
        #expect(prompt.contains("1. Question: The question: who uses the system")
                && prompt.contains("   Figures: load\n2. Question: The big picture:"))
        let numbered = prompt.split(separator: "\n").filter { $0.range(of: #"^\d+\. Question: "#, options: .regularExpression) != nil }
        #expect(numbered.count == (try #require(LessonOutline(dossier: d, board: Self.menu(["diagram", "load"])))).steps.count)
    }

    @Test func onlyADesignLessonExplainsTheQuestionFirst() throws {
        let coding = try #require(LessonOutline(dossier: Fixtures.dossier))
        #expect(coding.questionStep == nil && coding.openingStep == 0 && coding.steps[0].title == "The idea on a small example")
        let sql = try #require(LessonOutline(dossier: Fixtures.sqlWalkDossier))
        #expect(sql.questionStep == nil && sql.openingStep == 0)
        let build = try #require(LessonOutline(dossier: Fixtures.buildWalkDossier, board: Self.menu(["classes", "classes-map"])))
        #expect(build.questionStep == nil && build.openingStep == 0 && build.steps[0].title == "The big picture")
        #expect(!build.steps.contains { $0.title == "The question" } && !coding.steps.contains { $0.title == "The question" })
    }

    /// A design lesson whose map's groups come in its steps, on a board whose menu has the map.
    static var mapDossier: ProblemDossier {
        var d = Fixtures.walkDossier
        d.teaching?.lesson[0].figures = ["diagram:start"]
        d.teaching?.lesson[2].figures = ["load", "diagram:cache"]
        return d
    }

    static let mapBoard: BoardData = {
        guard case .object(var json) = CuesPromptTests.facts.json else { fatalError("the snapshot facts are an object") }
        json["figures"] = [["id": "diagram", "parts": ["app", "store", "cache"], "groups": ["start", "cache"]]]
        return BoardData(facts: .object(json))
    }()

    @Test func eachStepNamesItsPartOfTheMap() throws {
        let outline = try #require(LessonOutline(dossier: Self.mapDossier))
        #expect((0..<6).map { outline.mapPart(at: $0) } == [nil, nil, "diagram:start", nil, "diagram:cache", "diagram:all"],
                "the question and the opening have none, a step with no group of its own has none, the recap the whole map")
        #expect(LessonOutline(dossier: Fixtures.walkDossier)?.mapPart(at: 2) == nil, "no map, no part")
    }

    @Test func theBoardLightsTheStepsPartAsItOpensAndTheLineNamesIt() async throws {
        let h = try Harness(mode: .voice, purpose: .learn, dossier: Self.mapDossier, board: Self.mapBoard, teachingStyle: .walkthrough)
        try await begin(h, "[STEP 3] Reads come first. They go to the app.", "[STEP 5] Now the cache. It keeps hot keys.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        func lit() -> [String] {
            h.sink.events.compactMap { if case .interviewerDrew(let tag) = $0.kind, tag.contains("show diagram") { tag } else { nil } }
        }
        #expect(lit() == ["[BOARD show diagram:start]"])
        let line = try #require(await h.engine.lessonLine())
        #expect(line.contains(" Its part of the map: diagram:start. The app lights it as the step opens, so don't show it again;"),
                "\(line)")
        try await h.advance(by: 4.75)   // a show went up: the longer beat
        try await h.spokenLine(3)
        #expect(lit() == ["[BOARD show diagram:start]", "[BOARD show diagram:cache]"])
        let plain = try Harness(mode: .voice, purpose: .learn, dossier: Self.mapDossier, board: CuesPromptTests.board, teachingStyle: .walkthrough)
        try await begin(plain, "[STEP 3] Reads come first. They go to the app.")
        try await plain.advance(by: 3.25)
        try await plain.spokenLine(2)
        #expect(!(try #require(await plain.engine.lessonLine())).contains("part of the map"), "a menu with no map")
        #expect(!plain.sink.events.contains { if case .interviewerDrew(let tag) = $0.kind { tag.contains("diagram") } else { false } })
    }

    @Test func aStepWithNoPartOfItsOwnLightsNothing() async throws {
        let h = try Harness(mode: .voice, purpose: .learn, dossier: Self.mapDossier, board: Self.mapBoard, teachingStyle: .walkthrough)
        try await begin(h, "[STEP 3] Reads come first. They go to the app.", "[STEP 4] Where does a read go? To the store.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await h.advance(by: 4.75)
        try await h.spokenLine(3)
        let lit = h.sink.events.compactMap { if case .interviewerDrew(let tag) = $0.kind, tag.contains("diagram") { tag } else { nil } }
        #expect(lit == ["[BOARD show diagram:start]"], "step 4 names no group: nothing lit for it")
        #expect(!(try #require(await h.engine.lessonLine())).contains("part of the map"))
    }

    @Test func theTeachersOwnShowOfThePartGoesAlone() async throws {
        let h = try Harness(mode: .voice, purpose: .learn, dossier: Self.mapDossier, board: Self.mapBoard, teachingStyle: .walkthrough)
        try await begin(h, "[STEP 3] [BOARD show diagram:start] Reads come first. They go to the app.",
                        "[STEP 5] Now the cache. [BOARD show diagram:start] It keeps hot keys.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        func shows() -> [String] { h.sink.events.compactMap { if case .cuesRead(let tag, _, _) = $0.kind, tag.contains("diagram") { tag } else { nil } } }
        #expect(shows() == ["[BOARD show diagram:start]"], "one show, the teacher's")
        #expect(guardNotes(h).contains { $0.contains("the teacher lights the step's part of the map itself: diagram:start") })
        #expect(!guardNotes(h).contains { $0.contains("again") })
        try await h.advance(by: 4.75)
        try await h.spokenLine(3)
        #expect(shows() == ["[BOARD show diagram:start]", "[BOARD show diagram:cache]", "[BOARD show diagram:start]"],
                "another part first in the sentence: the step's own goes before it")
        #expect(InterviewEngine.firstCueShows("BOARD add diagram:cache; point diagram:cache", part: "diagram:cache"))
        #expect(!InterviewEngine.firstCueShows("BOARD point diagram:cache", part: "diagram:cache"))
        #expect(!InterviewEngine.firstCueShows("BOARD show diagram:start", part: "diagram:cache"))
    }

    @Test func theOpeningHasTwiceAStepsShareOfTime() async throws {
        var settings = EngineSettings()
        settings.silence.walkStepTarget = 2
        let h = try harness(dossier: Self.mapDossier, settings: settings, talkerFallback: { _ in .text("It has two parts.") })
        #expect(await h.engine.stepShares(try #require(LessonOutline(dossier: Self.mapDossier))) == [1, 4, 2, 2, 2, 2], "the question half a step, the opening twice")
        try await begin(h, "[STEP 2] Here is the whole system.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await h.advance(by: 0.5)
        #expect(try #require(await h.engine.lessonLine()).contains("on this step, on plan."), "past one step's share, within its own")
        try await h.advance(by: 5)
        #expect(try #require(await h.engine.lessonLine()).contains("behind the plan."))
    }

    @Test func aCodingLessonOpensOnTheIdeaOnASmallExample() throws {
        let outline = try #require(LessonOutline(dossier: Fixtures.dossier, board: Self.runsBoard))
        let first = outline.steps[0]
        #expect(first.title == "The idea on a small example" && !first.isCode && !first.isRecap)
        #expect(first.goal.contains("the one idea that gets it, seen working there: Look up the partner value instead of scanning "
                                    + "for it. Slower ways, and the code, come after."))
        #expect(first.material == "the question's example [ex1], or a smaller one when it is too big to work by hand")
        #expect(try #require(LessonOutline(dossier: Fixtures.dossier)).steps[0].material == nil, "no board, no example named")
    }

    @Test func aSocraticLessonsRepliesAreCutAsAStretchIs() async throws {
        let socratic = try harness(style: .socratic)
        #expect(await socratic.engine.settings.outputFilter.maxSentences == 4)
        #expect(await socratic.engine.settings.outputFilter.maxWords == 60)
        #expect(await socratic.engine.settings.outputFilter.keepsClosingQuestion)
        #expect(await !(try harness()).engine.settings.outputFilter.keepsClosingQuestion, "a walkthrough's stretch ends on no question")
        var learning = EngineSettings()
        learning.adaptForLearning()
        let help = try harness(purpose: .help, style: nil, settings: learning)
        #expect(await help.engine.settings.outputFilter.maxSentences == 8, "help keeps the learning caps")
    }

    @Test func onlyAWalkthroughLessonWalksNeverHelpOrSocratic() async throws {
        #expect(await (try harness()).engine.walking)
        #expect(await !(try harness(style: .socratic)).engine.walking)
        #expect(await !(try harness(style: nil)).engine.walking)
        #expect(await !(try harness(purpose: .help)).engine.walking)
        #expect(await !(try harness(dossier: Fixtures.designDossier)).engine.walking, "no outline: Socratic")
    }

    @Test func theTeacherOpensAsATutorWithTheSecondMentorOff() async throws {
        let h = try harness()
        try await begin(h)
        let opening = stateText(h.talkerRequests[0])
        #expect(opening.contains("walk them through it step by step") && opening.contains("don't ask them anything"))
        #expect(opening.contains("Lesson: 5 steps, none started yet. Next: step 1, \"The question: who uses the system and for what, what must it do, and which numbers shape it?\", opened with [STEP 1]."))
        #expect(await !h.engine.settings.thinkerSchedule.enabled)
        #expect(await h.engine.settings.lines.introFallback == StockLines.walkthrough.introFallback)
    }

    // MARK: Carrying on

    @Test func theTeacherCarriesOnAfterTheBeatAskingEarly() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] First, what it must do. It takes reads and writes.")
        try await h.spokenLine(1)
        try await eventually("asked at the line's end") { h.talker.requestCount == 2 }
        #expect(await h.engine.run?.isEarlyCarryOn == true)
        #expect(stateText(h.talkerRequests[1]).contains("Carry on the lesson from where it stopped"))
        try await h.advance(by: 2.75)
        #expect(h.output!.lines.count == 1, "held until the beat passes")
        try await h.advance(by: 0.5)
        #expect(try await h.spokenLine(2).contains("First, what it must do"))
        #expect(await lesson(h)?.current == 0)
        #expect(steps(h) == [1])
        #expect(await h.phase() == .approach, "the stage follows the step")
        #expect(h.replyRecords.contains { $0.trigger == "carryOn" && $0.step == 1 })
    }

    @Test func theBeatIsLongerAfterACheckIn() async throws {
        var settings = EngineSettings()
        settings.silence.walkCheckInEvery = 1
        let h = try harness(settings: settings)
        try await begin(h, "[STEP 1] That covers the reads. Any questions so far?", "[STEP 2] Now a read goes to the cache.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await h.advance(by: 2)
        #expect(h.output!.lines.count == 2, "silence after a check-in waits longer")
        try await h.advance(by: 3.25)
        #expect(try await h.spokenLine(3).contains("a reed goes to the cache"))
        #expect(await lesson(h)?.current == 1)
    }

    @Test func theBeatIsLongerAfterALineThatPutAFigureUp() async throws {
        let board = try Harness(mode: .voice, purpose: .learn, dossier: Fixtures.walkDossier, board: CuesPromptTests.board,
                                teachingStyle: .walkthrough)
        try await begin(board, "[STEP 1] Here is the whole thing. [BOARD show f-a] It has two parts.", "[STEP 2] Now the reads.")
        try await board.advance(by: 3.25)
        try await board.spokenLine(2)
        #expect(board.sink.events.contains { if case .interviewerDrew(let tag) = $0.kind { tag.contains("show f-a") } else { false } })
        try await board.advance(by: 3.25)
        #expect(board.output!.lines.count == 2, "a figure went up: the beat is 1.5 s longer")
        try await board.advance(by: 1.5)
        try await board.spokenLine(3)
        try await board.advance(by: 3.25)
        #expect(await board.engine.walk?.lastLineShowedFigure == false, "a line with no figure: the plain beat again")
    }

    @Test func theBeatFollowsTheLessonSpeedChangedLive() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] First, what it must do.", "[STEP 2] Now a read goes to the cache.")
        // 2×, chosen in the room after the lesson started: 3 s becomes 1.5 s.
        await h.engine.setLessonSpeed(2)
        try await h.spokenLine(1)
        try await h.advance(by: 1.25)
        #expect(h.output!.lines.count == 1, "held until the shorter beat passes")
        try await h.advance(by: 0.5)
        #expect(try await h.spokenLine(2).contains("First, what it must do"))
    }

    @Test func aFastLessonsBeatStopsAtTheFloorAndAQuestionKeepsItsThinkingTime() async throws {
        var settings = EngineSettings()
        settings.silence.walkCheckInEvery = 1
        settings.silence.lessonSpeed = 4
        let h = try harness(settings: settings)
        try await begin(h, "[STEP 1] That covers the reads. Any questions so far?", "[STEP 2] Now a read goes to the cache.",
                        "[STEP 2] And a write goes to the store.")
        // The opening's beat: 3 s / 4 is 0.75 s, held at the 1 s floor.
        try await h.advance(by: 0.75)
        #expect(h.output!.lines.count == 1, "never under the floor")
        try await h.advance(by: 0.5)
        try await h.spokenLine(2)
        // After a question the beat is the learner's thinking time, 5 s whatever the speed.
        try await h.advance(by: 4.5)
        #expect(h.output!.lines.count == 2, "a question's beat isn't scaled")
        try await h.advance(by: 0.75)
        #expect(try await h.spokenLine(3).contains("a reed goes to the cache"))
    }

    @Test func nothingCarriesOnWhileTheyWriteAReply() async throws {
        let h = try harness(mode: .textInVoiceOut, talkerFallback: { _ in .text("[STEP 1] Reads come first. They go to the cache.") })
        try await begin(h)
        try await h.spokenLine(1)
        await h.engine.draftActivity()
        try await h.advance(by: 4)
        #expect(h.output!.lines.count == 1)
        try await h.advance(by: 2.5)
        try await h.spokenLine(2)
    }

    @Test func nothingCarriesOnWhilePausedAndResumeGoesOn() async throws {
        let h = try harness(talkerFallback: { _ in .text("[STEP 1] Reads come first. They go to the cache.") })
        try await begin(h)
        try await h.spokenLine(1)
        await h.engine.pause()
        #expect(await h.engine.run == nil, "the early ask goes with the pause")
        try await h.advance(by: 10)
        #expect(h.output!.lines.count == 1)
        await h.engine.resume()
        try await h.advance(by: 3.5)
        try await h.spokenLine(2)
    }

    @Test func aWaitHoldsTheLessonUntilGoOn() async throws {
        let h = try harness()
        try await begin(h, "[WAIT]", "[STEP 1] Reads come first.")
        try await h.advance(by: 3.5)
        #expect(await lesson(h)?.waitingForGoOn == true)
        let asked = h.talker.requestCount
        try await h.advance(by: 10)
        #expect(h.talker.requestCount == asked && h.output!.lines.count == 1, "held: nothing asked")
        await h.engine.goOn()
        #expect(try await h.spokenLine(2).contains("Reeds come first"))
        #expect(await lesson(h)?.waitingForGoOn == false)
    }

    @Test func holdOnGetsAnOkayAndThenNothingUntilTheyAreBack() async throws {
        let h = try harness(mode: .textInVoiceOut)
        try await begin(h, "[STEP 1] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the next stretch asked") { h.talker.requestCount == 3 }
        h.talker.enqueue("Sure, take your time.")
        await h.engine.candidateTyped("Hold on, let me think about that.")
        try await h.spokenLine(3)
        let asked = h.talker.requestCount
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == asked, "held after the okay")
        #expect(await lesson(h)?.waitingForGoOn == true)
        h.talker.enqueue("Right. [STEP 2] Now a read goes to the cache.")
        await h.engine.goOn()
        try await h.spokenLine(4)
    }

    @Test func whenTheWordsAreReadOnlyGoOnCarriesOn() async throws {
        let h = try harness(mode: .text)
        h.talker.enqueue(Self.intro, "[STEP 1] Reads come first.")
        await h.engine.start()
        try await eventually("opening shown") { await h.engine.phase == .clarify }
        try await h.advance(by: 300, step: 5)
        #expect(h.talker.requestCount == 1, "no carry-on and no silence nudge")
        #expect(await lesson(h)?.waitingForGoOn == true)
        await h.engine.goOn()
        try await eventually("the stretch is shown") { await lesson(h)?.current == 0 }
        try await h.advance(by: 10)
        #expect(h.talker.requestCount == 2, "it waits for Go on after each stretch")
    }

    // MARK: Interrupting

    @Test func wordsInTheGapDropTheEarlyAsk() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Reads come first.", "A shard is one slice of the data.")
        try await h.spokenLine(1)
        try await eventually("asked early") { await h.engine.run?.isEarlyCarryOn == true }
        try await h.say("Wait, what is a shard here?", score: 0.95, speakingFor: 1)
        try await h.advance(by: 2)
        #expect(try await h.spokenLine(2) == "A shard is one slice of the data.")
        #expect(!h.output!.lines.contains { $0.text.contains("Reads come first") })
        #expect(h.replyRecords.first { $0.trigger == "candidateTurn" } != nil)
    }

    @Test func aSoundWithNoWordsKeepsTheEarlyAsk() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Reads come first.")
        try await h.spokenLine(1)
        try await eventually("asked early") { await h.engine.run?.isEarlyCarryOn == true }
        let input = h.input!
        input.send(.speechStarted(at: h.clock.now))
        try await eventually("turn") { await h.engine.turn != nil }
        try await h.advance(by: 0.5)
        input.send(.paused(at: h.clock.now))
        input.send(.turnScore(probability: 0.95, at: h.clock.now))
        input.send(.transcript(text: "", start: h.clock.now - 0.5, end: h.clock.now))
        try await h.advance(by: 1)
        try await eventually("the turn ended") { await h.engine.turn == nil }
        try await h.advance(by: 2)
        // The queue held one stretch, taken by the early ask: had it been dropped, the ask again would have had nothing.
        #expect(try await h.spokenLine(2).contains("Reeds come first"))
        #expect(!h.replyRecords.contains { $0.trigger == "candidateTurn" })
    }

    @Test func aGotItInTheGapIsListeningNotATurn() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Reads come first.")
        try await h.spokenLine(1)
        try await h.say("Got it.", score: 0.95, speakingFor: 0.5)
        try await h.advance(by: 4)
        #expect(try await h.spokenLine(2).contains("Reeds come first"))
        #expect(h.talker.requestCount == 2 || h.talker.requestCount == 3, "no reply to the okay itself")
        #expect(!h.replyRecords.contains { $0.trigger == "candidateTurn" })
    }

    @Test func anOkayWhileTheAnswerIsWrittenStillGetsTheAnswer() async throws {
        let h = try harness(talkerFallback: { r in
            .text(stateText(r).contains("Carry on the lesson") ? "[WAIT]" : "A cache saves the trip to the store.")
        })
        let gate = Gate()
        try await begin(h, "[STEP 1] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the next stretch asked") { h.talker.requestCount == 3 }
        h.talker.enqueue(.text("A cache saves the trip.", gate: gate))
        try await h.say("Why a cache here?", score: 0.95, speakingFor: 1)
        try await h.advance(by: 1.5)
        try await eventually("the answer is being written") {
            let r = await h.engine.run
            return r?.trigger == .candidateTurn && r?.speculative == false
        }
        try await h.say("Okay.", score: 0.95, speakingFor: 0.5)
        try await h.advance(by: 2)
        #expect(try await h.spokenLine(3).contains("A cache saves the trip to the store"), "answered, not stalled")
    }

    @Test func aPickCancelledByACoughIsAskedAgain() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the next stretch asked") { h.talker.requestCount == 3 }
        h.talker.enqueue(.text("[STEP 3] Let's go to the hot key.", gate: Gate()))
        h.talker.enqueue("[STEP 3] Going to what breaks first: the hot key.")
        await h.engine.pickStep(3)
        let input = h.input!
        input.send(.speechStarted(at: h.clock.now))
        try await eventually("turn") { await h.engine.turn != nil }
        #expect(await h.engine.run == nil, "the cough cancelled the pick's request")
        try await h.advance(by: 0.5)
        input.send(.paused(at: h.clock.now))
        input.send(.turnScore(probability: 0.95, at: h.clock.now))
        input.send(.transcript(text: "", start: h.clock.now - 0.5, end: h.clock.now))
        try await h.advance(by: 1)
        #expect(try await h.spokenLine(3).contains("the hot key"))
        #expect(h.talker.requests.filter { stateText($0).contains("They picked step 3") }.count == 2)
        try await eventually("there") { await lesson(h)?.current == 2 }
        #expect(await h.engine.walk?.pickedPending == nil)
    }

    @Test func aLongStretchIsCutAtASentenceAndTheNextGoesOnFromWhatWasHeard() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Reads come first. They go to the cache. The cache holds the hot keys. A miss goes to the "
                         + "store. The store is slow. That is the cost of a miss. So we warm the cache.")
        try await h.advance(by: 3.25)
        let line = try await h.spokenLine(2)
        #expect(line.hasSuffix("A miss goes to the store."), "four sentences, ending where one did")
        try await eventually("the next stretch asked") { h.talker.requestCount >= 3 }
        let history = h.talkerRequests[2].messages.map(\.text).joined(separator: "\n")
        #expect(history.contains("A miss goes to the store.") && !history.contains("The store is slow."))
    }

    // MARK: The step

    @Test func theCursorMovesOnlyWhenTheLineWasHeard() async throws {
        let h = try harness(outputMode: .manual)
        try await begin(h, "[STEP 1] Reads come first.", "[STEP 2] A read goes to the cache. It is fast.",
                         "[STEP 2] A read goes to the cache. It is fast.")
        let output = h.output!
        try await h.advance(by: 3.25)
        try await eventually("stretch one fed") { output.lines.count == 2 && output.lines[1].feedFinished }
        #expect(await lesson(h)?.current == 0, "the list follows the line as it sounds")
        #expect(await h.engine.walk?.current == nil, "not heard yet")
        output.complete(output.lines[1].id)
        try await eventually("heard") { await lesson(h)?.current == 0 }

        // Cut before a word of it was heard: the learner stays on the step they heard.
        try await h.advance(by: 3.25)
        try await eventually("stretch two fed") { output.lines.count == 3 && output.lines[2].feedFinished }
        await h.engine.pause()
        try await eventually("line closed") { await h.engine.utterance == nil }
        #expect(await lesson(h)?.current == 0)

        // Cut after some of it was heard: the step moves.
        await h.engine.resume()
        try await h.advance(by: 3.25)
        try await eventually("stretch two again") { output.lines.count == 4 && output.lines[3].feedFinished }
        output.start(output.lines[3].id)
        output.progress(output.lines[3].id, heard: "A read goes to the cache.")
        try await eventually("progress seen") { await h.engine.utterance?.heardSpoken.isEmpty == false }
        await h.engine.pause()
        try await eventually("moved") { await lesson(h)?.current == 1 }
        #expect(steps(h) == [1, 2])
    }

    @Test func theListFollowsTheLinePlayingAndTheStepIsLoggedAsItStarts() async throws {
        let h = try harness(outputMode: .manual)
        try await begin(h, "[STEP 1] Reads come first. They go to the cache.")
        let output = h.output!
        output.holdStarts()
        try await h.advance(by: 3.25)
        try await eventually("stretch one fed") { output.lines.count == 2 && output.lines[1].feedFinished }
        #expect(await lesson(h)?.current == nil, "not sounding yet")
        #expect(steps(h).isEmpty)
        output.start(output.lines[1].id)
        try await eventually("the list follows the line") { await lesson(h)?.current == 0 }
        #expect(await h.engine.walk?.current == nil, "the teacher's cursor waits for heard words")
        #expect(steps(h) == [1])
        output.complete(output.lines[1].id)
        try await eventually("heard") { await h.engine.walk?.current == 0 }
        #expect(steps(h) == [1], "logged once")
    }

    @Test func aBareStepTagToATypedQuestionAsksAgainInsteadOfHolding() async throws {
        let h = try harness(mode: .textInVoiceOut)
        try await begin(h, "[STEP 1] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the next stretch asked") { h.talker.requestCount == 3 }
        h.talker.enqueue("[STEP 2]", "[STEP 2] A read goes to the cache first.")
        await h.engine.candidateTyped("And the reads?")
        try await h.advance(by: 3)
        try await eventually("asked again") { h.talker.requests.contains { stateText($0).contains("Your last reply was only a step tag") } }
        #expect(await lesson(h)?.waitingForGoOn == false)
        #expect(try await h.spokenLine(3).contains("A reed goes to the cache"))
    }

    @Test func aBareStepTagAsksAgainForWords() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1]", "[STEP 1] Reads come first. They go to the cache.")
        try await h.advance(by: 3.25)
        try await eventually("asked again") { h.talker.requestCount >= 3 }
        #expect(stateText(h.talkerRequests[2]).contains("Your last reply was only a step tag"))
        try await h.advance(by: 0.5)
        #expect(try await h.spokenLine(2).contains("Reeds come first"))
        #expect(await lesson(h)?.current == 0)
    }

    @Test func emptyCarryOnsTwiceInARowHoldTheLesson() async throws {
        let h = try harness(talkerFallback: { _ in .text("[STEP 1]") })
        try await begin(h)
        try await h.advance(by: 7)
        #expect(await lesson(h)?.waitingForGoOn == true)
        let asked = h.talker.requestCount
        #expect(asked == 3, "the opening, then one ask and one ask again")
        try await h.advance(by: 10)
        #expect(h.talker.requestCount == asked)
    }

    @Test func aStepOutOfRangeIsIgnoredAndTheTeacherIsTold() async throws {
        let h = try harness()
        try await begin(h, "[STEP 9] Reads come first.", "[STEP 1] Right, the first step. Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        #expect(await lesson(h)?.current == nil)
        try await h.advance(by: 3.25)
        try await h.spokenLine(3)
        #expect(stateText(h.talkerRequests[2]).contains("Your tag [STEP 9] named no step of this lesson"))
        #expect(await lesson(h)?.current == 0)
    }

    @Test func theTeacherIsToldOfABadTagUntilAReplyAskedWithItIsHeard() async throws {
        let h = try harness()
        try await begin(h, "[STEP 9] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the next stretch asked") { h.talker.requestCount == 3 }
        #expect(stateText(h.talkerRequests[2]).contains("named no step"))
        // Their question drops that request unheard: the answer's request tells it again.
        h.talker.enqueue("A shard is one slice of the data.", "[STEP 1] Right, the first step.")
        try await h.say("Wait, what is a shard here?", score: 0.95, speakingFor: 1)
        try await h.advance(by: 2)
        try await h.spokenLine(3)
        let answer = try #require(h.talker.requests.last { !stateText($0).contains("Carry on the lesson") })
        #expect(stateText(answer).contains("named no step"))
        #expect(await h.engine.walk?.outOfRange == nil, "told and heard")
    }

    @Test func pickingAStepGoesThere() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Reads come first. They go to the cache.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the next stretch asked") { h.talker.requestCount == 3 }
        let asked = h.talker.requestCount
        await h.engine.pickStep(9)
        #expect(h.talker.requestCount == asked, "no such step")
        h.talker.enqueue("[STEP 3] Let's go to what breaks first. The hot key.")
        await h.engine.pickStep(3)
        try await eventually("asked") { h.talker.requests.contains { stateText($0).contains("They picked step 3") } }
        try await eventually("there") { await lesson(h)?.current == 2 }
        #expect(stateText(h.talker.requests.last { stateText($0).contains("They picked step 3") }!).contains("[STEP 3]"))
    }

    // MARK: Ending

    @Test func theLessonsVerdicts() {
        let guards = PhaseGuards(settings: PhaseGuardSettings())
        func facts(recap: Bool = false, stop: Bool = false) -> PhaseFacts {
            PhaseFacts(phase: .approach, elapsed: 600, total: 2700, phaseStartedAt: 0, plan: .standard45,
                       timeLimits: TimeLimitSettings(), askedToStop: stop, untimed: true, designing: true, walking: true, atRecap: recap)
        }
        for tag in [ControlTag.toCoding, .toTesting, .toFollowUps, .toWrapUp] {
            #expect(guards.verdict(for: tag, facts(recap: true)) == .refuse(PhaseGuards.walkMovesBySteps))
        }
        #expect(guards.verdict(for: .end, facts()) == .refuse(PhaseGuards.lessonNotOver))
        #expect(guards.verdict(for: .end, facts(recap: true)) == .accept)
        #expect(guards.verdict(for: .end, facts(stop: true)) == .accept)
        #expect(guards.note(facts()) == nil, "no \"Not yet:\" lines")
    }

    @Test func aLearnersGoodbyeEndsTheLessonButNotAnInterview() {
        let guards = PhaseGuards(settings: PhaseGuardSettings())
        for said in ["Thanks, Sam. Bye for now.", "I think I need to stop here.", "Okay, see you next time!", "Goodbye.",
                      "We ran out of time, so thanks.", "Let's leave the viral video as the one to pick up next time.",
                      "We're almost out of time, so I'll stop there.", "Is there anything I should write down before we finish?", "Thanks, I'm fine to wrap up now, I'm running low on time."] {
            #expect(guards.saysGoodbye(said), "\(said)")
        }
        for said in ["I need to stop and think about the copies.", "What does bye mean in the protocol?", "Where should the loop stop here?"] {
            #expect(!guards.saysGoodbye(said), "\(said)")
        }
        func facts(walking: Bool) -> PhaseFacts {
            PhaseFacts(phase: .approach, elapsed: 600, total: 2700, phaseStartedAt: 0, plan: .standard45,
                       timeLimits: TimeLimitSettings(), saidGoodbye: true, untimed: true, designing: true, walking: walking)
        }
        #expect(guards.verdict(for: .end, facts(walking: true)) == .accept)
        #expect(guards.verdict(for: .end, facts(walking: false)) != .accept, "an interview's [END] doesn't take a goodbye")
        #expect(PhaseGuards.lessonNotOver.contains("don't ask them where to go next"))
    }

    @Test func anEarlyEndIsAskedAgainAndTheRecapEndsTheLesson() async throws {
        let h = try harness()
        try await begin(h, "[END] Thanks, that's all.", "[STEP 1] Sorry, on we go. Reads come first.",
                         "[STEP 5] To sum up, reads go to the cache and the hot key breaks first. Good work today. [END]")
        try await h.advance(by: 3.25)
        try await eventually("asked again") { h.talker.requestCount >= 3 }
        #expect(stateText(h.talkerRequests[2]).contains("the lesson isn't over"))
        try await h.advance(by: 0.5)
        try await h.spokenLine(2)
        #expect(await !h.engine.ended)
        try await h.advance(by: 3.25)
        try await h.spokenLine(3)
        try await eventually("ended at the recap") { await h.engine.ended }
        #expect(await h.engine.endReason == .completed)
        #expect(steps(h) == [1, 5])
    }

    @Test func aMoveTagIsRefusedInAWalkthrough() async throws {
        let h = try harness()
        try await begin(h, "[TO_DESIGN] Let's draw it.", "[STEP 1] Reads come first.")
        try await h.advance(by: 3.25)
        try await eventually("asked again") { h.talker.requestCount >= 3 }
        #expect(stateText(h.talkerRequests[2]).contains("a walkthrough moves by its steps"))
        try await h.advance(by: 0.5)
        #expect(try await h.spokenLine(2).contains("Reeds come first"))
    }

    // MARK: What the teacher reads

    @Test func theLessonLineSaysWhereTheLessonIsAndWhatComesNext() async throws {
        let h = try harness()
        try await begin(h, "[STEP 2] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        let line = try #require(await h.engine.lessonLine())
        #expect(line.hasPrefix("Lesson: step 2 of 5, \"What must it do?\". Its goal: Names the reads and the writes. "
                + "Its figures: flow:start. Pace: 0:0"))
        #expect(line.hasSuffix(" on this step, on plan. No check-in on this step: don't ask whether they have questions. "
                + "Next: step 3, \"Where does a read go?\", opened with [STEP 3]."))
        #expect(OutputFilter.fallbackLine(for: .approach, walking: true).hasSuffix("."), "a walkthrough's stock line asks nothing")
        #expect(StockLines.walkthrough.introFallback.contains("?") == false)
    }

    @Test func aStepThatRunsLongIsToldToFinish() async throws {
        var settings = EngineSettings()
        settings.silence.walkStepTarget = 2
        let h = try harness(settings: settings, talkerFallback: { _ in .text("They go to the cache.") })
        try await begin(h, "[STEP 1] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        #expect(try #require(await h.engine.lessonLine()).contains("on this step, on plan."))
        try await h.advance(by: 5)
        let line = try #require(await h.engine.lessonLine())
        #expect(line.contains("behind the plan. Take this step to its end with one stretch fewer"), "\(line)")
        #expect(line.contains("keep every new word's meaning and every number's working"))
    }

    @Test func aLessonWellBehindKeepsEveryRemainingStepShort() async throws {
        var settings = EngineSettings()
        settings.silence.walkStepTarget = 2
        settings.silence.walkCheckInEvery = 1
        let h = try harness(settings: settings)
        try await begin(h, "[STEP 1] Reads come first. Any questions so far?", "[STEP 2] Now a read goes to the cache.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        #expect(try #require(await h.engine.lessonLine()).contains("well behind") == false, "the first step can't be")
        try await h.advance(by: 5.25)
        try await h.spokenLine(3)
        let line = try #require(await h.engine.lessonLine())
        #expect(line.contains("on this step, well behind the plan as a whole. From here, teach each step's main idea"), "\(line)")
        #expect(line.contains("at most one stretch a step; never cut an explanation short, skip a word's meaning"))
        #expect(line.contains("They may ask as much as they like"))
    }

    @Test func aCheckInIsAllowedOnlyEverySoManySteps() async throws {
        var settings = EngineSettings()
        settings.silence.walkCheckInEvery = 2
        let h = try harness(settings: settings)
        try await begin(h, "[STEP 1] Reads come first. Any questions so far?", "[STEP 2] Now a read goes to the cache.",
                         "[STEP 3] The hot key breaks first. Any questions so far?", "Recap.")
        try await h.advance(by: 3.25)
        #expect(try await h.spokenLine(2) == "Reeds come first.", "never on the first step: the check-in isn't said")
        #expect(try #require(await h.engine.lessonLine()).contains("No check-in on this step"))
        try await h.advance(by: 3.25)
        try await h.spokenLine(3)
        #expect(try #require(await h.engine.lessonLine()).contains("You may end this step's last stretch with a plain"))
        try await h.advance(by: 3.25)
        #expect(try await h.spokenLine(4).hasSuffix("Any questions so far?"), "two steps on, the check-in is said")
        #expect(try #require(await h.engine.lessonLine()).contains("No check-in on this step"), "once a step")
    }

    // MARK: Short answers and closing questions

    @Test func aShortTurnGetsAShortAnswerAndAStepItOpensTheFullStretch() async throws {
        let h = try harness(mode: .textInVoiceOut)
        try await begin(h, "[STEP 1] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the next stretch asked") { h.talker.requestCount == 3 }
        h.talker.enqueue("Yes. The cache answers it first. Then the store. And the store is slow.")
        await h.engine.candidateTyped("So a read hits the cache, right?")
        try await h.advance(by: 1)
        #expect(try await h.spokenLine(3) == "Yes. The cache answers it first. Then the store.", "three sentences to a short turn")
        try await eventually("the next stretch asked") { h.talker.requestCount == 5 }
        h.talker.enqueue("Not quite. The cache answers it first. Then the store. And the store is slow.")
        await h.engine.candidateTyped("I thought every single read went straight to the store and never anywhere else first?")
        try await h.advance(by: 1)
        #expect(try await h.spokenLine(4).hasSuffix("And the store is slow."), "a longer turn: the stretch's caps")
        try await eventually("the next stretch asked") { h.talker.requestCount == 7 }
        h.talker.enqueue("[STEP 2] Sure. A read goes to the cache. It is fast. It is near.")
        await h.engine.candidateTyped("Skip ahead, please.")
        try await h.advance(by: 1)
        #expect(try await h.spokenLine(5).hasSuffix("It is near."), "a reply that opens a step is the lesson")
    }

    @Test func aStretchNeverEndsOnAQuestionOfItsOwn() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Reads come first. [BOARD note reads] So where does a read go next?",
                         "Where does a read go? To the cache.", "Which part breaks first?")
        try await h.advance(by: 3.25)
        #expect(try await h.spokenLine(2) == "Reeds come first.", "the next step's question previewed isn't said")
        #expect(guardNotes(h).contains { $0.contains("a stretch ended on a question and it wasn't said") })
        #expect(guardNotes(h).contains { $0.contains("dropped a board tag") && $0.contains("note reads") })
        try await h.advance(by: 3.25)
        #expect(try await h.spokenLine(3) == "Where does a reed go? To the cache.", "a question it answers is said")
        try await h.advance(by: 3.25)
        #expect(try await h.spokenLine(4) == "Which part breaks first?", "a reply that is only a question is said")
    }

    @Test func aHeardRecapIsNotSaidAgainOnlyItsQuestion() async throws {
        let h = try harness()
        try await begin(h, "[STEP 5] To sum up, reads go to the cache. The hot key breaks first. Keep the cache warm.",
                         "Anything you'd like to go over again?", "[END] Thanks, see you next time.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        #expect(try #require(await h.engine.lessonLine()).contains("They have heard the recap: don't say it again."))
        try await h.advance(by: 3.25)
        #expect(stateText(h.talkerRequests[2]).contains("They have heard the recap, so don't say it again. Ask once"))
        #expect(!stateText(h.talkerRequests[2]).contains("Carry on the lesson"))
        try await h.spokenLine(3)
        try await h.advance(by: 5.25)
        #expect(stateText(h.talkerRequests[3]).contains("they said nothing. Close now"))
        try await h.spokenLine(4)
        try await eventually("ended") { await h.engine.ended }
    }

    @Test func aMapRecapIsHeardOnlyOnceItsStretchesAre() async throws {
        var d = Fixtures.walkDossier
        d.teaching?.lesson[0].figures = ["diagram:start"]
        let h = try harness(dossier: d)
        try await begin(h, "[STEP 6] We started with one table, and each number broke it.", "Reads went to the cache first.",
                        "The hot key broke next, so it got copies.", "Anything you'd like to go over again?")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        #expect(try #require(await h.engine.lessonLine()).contains("The whole map is on the board. Walk it once"),
                "one stretch is only the start of the walk")
        try await h.advance(by: 3.25)
        try await h.spokenLine(3)
        #expect(try #require(await h.engine.lessonLine()).contains("The whole map is on the board. Walk it once"))
        try await h.advance(by: 3.25)
        try await h.spokenLine(4)
        #expect(try #require(await h.engine.lessonLine()).contains("They have heard the recap: don't say it again."))
    }

    @Test func theRecapRunsLongSoItsQuestionIsNotCut() async throws {
        let h = try harness()
        let recap = "[STEP 5] To sum up, reads go to the cache first. The hot key is what breaks first under load. "
            + "Keep the cache warm before the peak. A miss costs a trip to the store, which is slow. "
            + "Anything you'd like to go over again?"
        try await begin(h, recap)
        try await h.advance(by: 3.25)
        #expect(try await h.spokenLine(2).hasSuffix("Anything you'd like to go over again?"))
    }

    @Test func theRecapAsksOnceThenSilenceClosesTheLesson() async throws {
        let h = try harness()
        try await begin(h, "[STEP 5] To sum up, reads go to the cache and the hot key breaks first. Anything to go over again?",
                         "[END] Thanks, see you next time.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        let line = try #require(await h.engine.lessonLine())
        #expect(line.contains("the recap, the last step. You have asked whether there's anything to go over again."))
        try await h.advance(by: 5.25)
        #expect(stateText(h.talkerRequests[2]).contains("they said nothing. Close now"))
        try await h.spokenLine(3)
        try await eventually("ended") { await h.engine.ended }
        #expect(await h.engine.endReason == .completed)
    }
}

/// A DSA or SQL walkthrough: the outline built by code, the code step's shown solution, and Your turn.
extension WalkthroughTests {
    static let runsBoard = BoardData(facts: [
        "example": ["id": "ex1"],
        "runs": [
            ["solution": "adjacent", "test": "ex1", "steps": 3, "wrong": true],
            ["solution": "set", "test": "zero-k", "steps": 2],
            ["solution": "set", "test": "ex1", "steps": 3],
        ],
    ])

    @Test func aCodingOutlineIsBuiltFromTheLadderSlowestFirst() throws {
        let outline = try #require(LessonOutline(dossier: Fixtures.dossier))
        #expect(outline.steps.map(\.title) == ["The idea on a small example", "All pairs", "Seen set", "A tempting wrong idea",
                                                "The code", "Cost and edge cases", "A variant", "Recap"])
        #expect(outline.codeStep == 4 && outline.steps[4].isCode && outline.steps.last?.isRecap == true)
        #expect(outline.steps[2].ask.contains("key insight") && outline.steps[1].ask.contains("too slow"))
        #expect(outline.steps[3].material == "the wrong approach [adjacent]")
        #expect(LessonOutline.solution(Fixtures.codingWalkDossier, in: .java)?.hasPrefix("class Solution") == true)
        #expect(LessonOutline.solution(Fixtures.dossier, in: .cpp) == nil, "no C++ in the fixture")
    }

    @Test func aRecordedRunOfTheBestApproachIsWatchedOnTheExample() throws {
        let outline = try #require(LessonOutline(dossier: Fixtures.dossier, board: Self.runsBoard))
        #expect(outline.steps.map(\.title)[3] == "Watch it run")
        #expect(outline.steps[3].material == "the recorded run of [set] on [ex1]", "the example's run, not a wrong one")
    }

    @Test func aWrongIdeaGetsItsRecordedCaseAndRunSoNoNumberIsWorkedOut() throws {
        var d = Fixtures.dossier
        d.wrongApproaches[0].test = "ex1"
        var board = Self.runsBoard
        board.runs = [["solution": "adjacent", "test": "ex1", "args": ["k": 2, "nums": [1, 5, 3]], "expected": true,
                       "trace": ["format": 1, "solution": "adjacent", "test": "ex1", "frames": [], "result": false]]]
        let step = try #require(LessonOutline(dossier: d, board: board)).steps[4]
        #expect(step.title == "A tempting wrong idea")
        #expect(step.material == "the wrong approach [adjacent] and the recorded run of [adjacent] on [ex1]")
        #expect(step.goal.hasSuffix("The case that breaks it: one, five, three with k equal to two. Recorded on that case "
            + "(nums = [1,5,3], k = 2): the right answer is true, and this idea returns false."))
    }

    @Test func aWrongIdeaWithNoRecordedRunStillGetsItsTestsInputAndAnswer() throws {
        var d = Fixtures.dossier
        d.wrongApproaches[0].test = "ex1"
        let step = try #require(LessonOutline(dossier: d)).steps[3]
        #expect(step.material == "the wrong approach [adjacent]", "no run to point at")
        #expect(step.goal.hasSuffix("with k equal to two. Recorded on that case (nums = [1,5,3], k = 2): the right answer is true."),
                "what the idea returns is said only from a recorded run")
        d.tests[0].args = [.array((0..<200).map { .int(Int64($0)) }), 2]
        #expect(try #require(LessonOutline(dossier: d)).steps[3].goal.hasSuffix("with k equal to two"), "too long to say: left out")
        #expect(try #require(LessonOutline(dossier: Fixtures.dossier)).steps[3].goal.hasSuffix("with k equal to two"),
                "a dossier saved before has no test")
    }

    /// An every-pair run on [3, 7, 2], stepped by the outer loop, as the recorder writes it: one step is wall `left` against
    /// every later wall.
    static let pairsRunBoard = BoardData(facts: [
        "example": ["id": "ex1"],
        "runs": [["solution": "brute", "test": "ex1", "steps": 3], ["solution": "set", "test": "ex1", "steps": 3]],
    ], runs: [[
        "solution": "brute", "test": "ex1", "walk": ["steps": "loop", "loop": 0],
        "trace": ["format": 1, "solution": "brute", "test": "ex1", "result": 4, "frames": [
            ["line": 2, "enter": ["fn": "pairs", "text": "pairs([3, 7, 2])", "args": [["heights", ["$": "o1"]]]],
             "new": ["o1": ["kind": "list", "items": [3, 7, 2]]], "set": ["best": 0]],
            ["line": 3, "set": ["n": 3]],
            ["line": 4, "loop": 0, "set": ["left": 0]],
            ["line": 5, "loop": 0, "of": 1, "set": ["right": 1]],
            ["line": 6, "set": ["best": 3]],
            ["line": 5, "loop": 1, "of": 1, "set": ["right": 2]],
            ["line": 6, "set": ["best": 4, "o1[0]": 9]],
            ["line": 4, "loop": 1, "set": ["left": 1]],
            ["line": 5, "loop": 0, "of": 1, "set": ["right": 2]],
            ["line": 6, "set": ["best": 4]],
            ["line": 4, "loop": 2, "set": ["left": 2]],
            ["line": 7, "exit": 4],
        ]],
    ]])

    @Test func aRunIsGivenStepByStepWithWhatOneStepCovers() throws {
        let text = try #require(LessonOutline.runSteps(solution: "brute", test: "ex1", board: Self.pairsRunBoard))
        #expect(text == "One step is one pass of the loop that sets left, with every pass of the loop inside it. Before step 1: "
            + "best 0, n 3. Step 1: left 0, right 2, best 4, heights[0] 9. Step 2: left 1, right 2, best 4. Step 3: left 2. "
            + "It returns 4.")
        var miscounted = Self.pairsRunBoard
        miscounted.facts = ["runs": [["solution": "brute", "test": "ex1", "steps": 2]]]
        #expect(LessonOutline.runSteps(solution: "brute", test: "ex1", board: miscounted) == nil, "never numbers that may be wrong")
        #expect(LessonOutline.runSteps(solution: "set", test: "ex1", board: Self.pairsRunBoard) == nil, "no stored run")
    }

    /// Tally's test as the Python recorder writes it (jobs/verify/test_recorder.py's Tally): a step is a call the test makes.
    static let tallyRunBoard = BoardData(facts: [
        "example": ["id": "ex1"],
        "runs": [["solution": "keep", "test": "ex1", "steps": 4]],
    ], runs: [[
        "solution": "keep", "test": "ex1", "walk": ["steps": "call"],
        "trace": ["format": 1, "solution": "keep", "test": "ex1", "entry": "Tally", "result": [nil, nil, nil, 7], "frames": [
            ["line": 3, "enter": ["fn": "__init__", "text": "Tally()", "args": [["self", ["$": "o1"]]]],
             "new": ["o1": ["kind": "object", "type": "Tally", "fields": [:]], "o2": ["kind": "list", "items": []]], "set": ["o1.seen": ["$": "o2"]]],
            ["line": 4, "set": ["o1.count": 0], "exit": nil],
            ["line": 7, "enter": ["fn": "add", "text": "add(2)", "args": [["self", ["$": "o1"]], ["x", 2]]], "set": ["o2[0]": 2], "read": ["x"]],
            ["line": 8, "set": ["o1.count": 1], "exit": nil],
            ["line": 7, "enter": ["fn": "add", "text": "add(5)", "args": [["self", ["$": "o1"]], ["x", 5]]], "set": ["o2[1]": 5], "read": ["x"]],
            ["line": 8, "set": ["o1.count": 2], "exit": nil],
            ["line": 11, "enter": ["fn": "total", "text": "total()", "args": [["self", ["$": "o1"]]]], "set": ["s": 0]],
            ["line": 12, "loop": 0, "set": ["x": 2], "read": ["o1.seen"]],
            ["line": 13, "set": ["s": 2], "read": ["x"]],
            ["line": 12, "loop": 1, "set": ["x": 5], "read": ["o1.seen"]],
            ["line": 13, "set": ["s": 7], "read": ["x"]],
            ["line": 12, "read": ["o1.seen"]],
            ["line": 14, "read": ["s"], "exit": 7],
        ]],
    ]])

    @Test func aClassRunIsGivenACallTheTestMakesAStep() throws {
        let text = try #require(LessonOutline.runSteps(solution: "keep", test: "ex1", board: Self.tallyRunBoard))
        #expect(text == "One step is one call the test makes. Step 1: calls Tally(), self.count 0. Step 2: calls add(2), self.seen[0] 2, "
            + "self.count 1. Step 3: calls add(5), self.seen[1] 5, self.count 2. Step 4: calls total(), x 5, s 7, total returns 7. "
            + "The calls return [null,null,null,7].", "\(text)")
    }

    @Test func eachApproachSaysHowMuchToShowAndItsCost() throws {
        let outline = try #require(LessonOutline(dossier: Fixtures.dossier, board: Self.pairsRunBoard))
        let slow = outline.steps[1], best = outline.steps[2]
        #expect(slow.material == "the ladder's [brute] and its recorded run on [ex1]")
        #expect(slow.run?.hasPrefix("One step is one pass of the loop that sets left") == true)
        #expect(slow.goal == "Try everything. Run it on the example: two or three steps, then step end and its answer. Its time "
            + "O(n^2) and space O(1): say each in plain words, then as written (\"... written O(n^2)\"), never in words alone; "
            + "the note \"O(n^2) time, O(1) space\".")
        #expect(best.goal.contains("call it by its short name") && !best.goal.contains("Look up the partner"),
                "the idea was said in full in the opening")
        #expect(best.goal.contains("Work only its first two moves by hand") && best.goal.contains("never the reason again"),
                "Watch it run passes them and takes it to the end")
        #expect(best.goal.contains("add only what the small example could not show"), "the reason where the method needs it")
        let watch = outline.steps[3]
        #expect(watch.title == "Watch it run" && watch.run == nil, "listed, but no stored run to spell out")
        #expect(watch.goal.contains("Its first two moves were worked by hand in that step: say so in one short line (\"the first two "
            + "moves we did by hand\")") && watch.goal.contains("`step 2` and no words of their own, then narrate from step 3"),
                "the moves worked by hand are passed in one line, and the run goes on from the next")
        let cost = try #require(outline.steps.first { $0.title == "Cost and edge cases" })
        #expect(cost.goal.hasPrefix("Time O(n) and space O(n), each in plain words then as written, against All pairs, O(n^2) "
            + "time and O(1) space. The reason for its time"))
        #expect(cost.goal.hasSuffix("each tied to the idea by its short name, never its reason again."))
        #expect(outline.steps.first { $0.title == "A variant" }?.goal == "Sort externally, then two pointers. When an approach the "
            + "lesson already taught answers it, say so in one line, naming it, and add only what is new: never derive it again. "
            + "It is the lesson's one follow-up: never say more follow.")
        #expect(outline.steps.first { $0.title == "The code" }?.goal.hasSuffix("by its short name, never its reason again.") == true)
        let recap = try #require(outline.steps.last)
        #expect(recap.isRecap && recap.goal == "Names the pattern, the key insight in full once more, the trap to avoid, each "
            + "approach's time and space as written (All pairs, O(n^2) time and O(1) space; Seen set, O(n) time and O(n) space), "
            + "and the one idea to keep.", "the recap carries each approach's cost, from the ladder")
        let hand = try #require(LessonOutline(dossier: Fixtures.dossier))
        #expect(hand.steps[1].goal.contains("Work two or three of its moves by hand") && hand.steps[1].run == nil)
    }

    @Test func theMovesWorkedByHandAreAsManyAsTheRunCanSpare() throws {
        func board(steps: Int?) -> BoardData {
            var b = Self.pairsRunBoard
            var run: [String: JSONValue] = ["solution": "set", "test": "ex1"]
            if let steps { run["steps"] = .int(Int64(steps)) }
            b.facts = ["example": ["id": "ex1"], "runs": [.object(run)]]
            return b
        }
        #expect(LessonOutline.handMoves(solution: "set", test: "ex1", board: board(steps: 5)) == 2)
        #expect(LessonOutline.handMoves(solution: "set", test: "ex1", board: board(steps: 2)) == 1)
        #expect(LessonOutline.handMoves(solution: "set", test: "ex1", board: board(steps: 1)) == 0)
        #expect(LessonOutline.handMoves(solution: "set", test: "ex1", board: board(steps: nil)) == 2, "unknown: two")
        let one = try #require(LessonOutline(dossier: Fixtures.dossier, board: board(steps: 2)))
        #expect(one.steps[2].goal.contains("Work only its first move by hand") && one.steps[3].goal.contains("Its first move was worked by hand"))
        let none = try #require(LessonOutline(dossier: Fixtures.dossier, board: board(steps: 1)))
        #expect(none.steps[2].goal.contains("Leave its run to the next step.") && !none.steps[3].goal.contains("by hand"))
    }

    @Test func aWrongIdeaWithARunGoesStraightToIt() throws {
        var d = Fixtures.dossier
        d.wrongApproaches[0].test = "ex1"
        let step = try #require(LessonOutline(dossier: d, board: Self.runsBoard)).steps[4]
        #expect(step.goal.hasPrefix(LessonOutline.straightToTheRun + "Misses pairs"))
        let byHand = try #require(LessonOutline(dossier: d)).steps[3]
        #expect(byHand.goal.hasPrefix("Misses pairs"), "no run: worked by hand")
    }

    @Test func aStepsRunIsInTheLessonList() throws {
        let outline = try #require(LessonOutline(dossier: Fixtures.dossier, board: Self.pairsRunBoard))
        let text = DossierRenderer.lessonText(outline)
        #expect(text.contains("   Teaches: the ladder's [brute] and its recorded run on [ex1]\n   Its run: One step is one pass"))
    }

    @Test func aBoardMovedByTheTeachersOwnCuesIsToldAsNoMistake() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Reads come first.", "A shard is one slice of the data.")
        try await h.spokenLine(1)
        try await eventually("asked early") { await h.engine.run?.isEarlyCarryOn == true }
        var ours = boardPicture(1)
        ours.byCandidate = false
        await h.engine.boardChanged(ours)
        try await h.advance(by: 4)
        try await eventually("asked again, told why") {
            h.talkerRequests.contains { stateText($0).contains("the board moved by the cues of your own last reply") }
        }
    }

    @Test func noWrongIdeaMeansNoTrapStepAndTheLadderIsAtMostFour() throws {
        var d = Fixtures.dossier
        d.wrongApproaches = []
        d.followUps = []
        let base = d.solutionLadder[0]
        d.solutionLadder = (1...5).map { i in var s = base; s.id = "slow\(i)"; s.name = "Slow \(i)"; return s } + [d.solutionLadder[1]]
        let outline = try #require(LessonOutline(dossier: d))
        #expect(outline.steps.map(\.title) == ["The idea on a small example", "Slow 1", "Slow 4", "Slow 5", "Seen set", "The code",
                                                "Cost and edge cases", "Recap"])
    }

    @Test func aSQLOutlineEndsOnTheQueryAndItsNulls() throws {
        let outline = try #require(LessonOutline(dossier: Fixtures.sqlWalkDossier))
        #expect(outline.steps.map(\.title) == ["The idea on a small example", "A subquery per row", "Group and filter",
                                                "A tempting wrong idea", "The query", "NULLs, ties and empty groups", "Recap"])
        #expect(outline.steps[0].ask.contains("seen on a few rows"))
        #expect(LessonOutline(dossier: Fixtures.sqlDossier) == nil, "no ladder, no outline")
    }

    @Test func theCodeIsInTheLessonLineOnlyWhenNextOrOnScreen() async throws {
        let h = try harness(dossier: Fixtures.codingWalkDossier)
        try await begin(h, "[STEP 2] All pairs checks every pair.", "[STEP 4] A tempting idea is to sort.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await h.advance(by: 3.25)
        try await h.spokenLine(3)
        #expect(!stateText(h.talkerRequests[2]).contains("Next is the code"), "two steps away: no code")
        try await eventually("asked again") { h.talker.requestCount == 4 }
        let state = stateText(h.talkerRequests[3])
        #expect(state.contains("Next is the code") && state.contains("seen = set()"))
        #expect(await lesson(h)?.codeStep == 4)
    }

    @Test func theShownSolutionIsNotTheirsAndCannotRun() async throws {
        let h = try harness(dossier: Fixtures.codingWalkDossier)
        try await begin(h)
        #expect(await h.engine.solutionCode(in: .python)?.contains("seen = set()") == true)
        await h.engine.showSolution(language: .python)
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    seen = set()\n")
        #expect(await h.engine.code == "" && h.sink.events.allSatisfy { if case .code = $0.kind { false } else { true } })
        #expect(await h.engine.runTests() == nil && h.runner.runTestCounts.isEmpty, "Run is refused")
        #expect(await lesson(h)?.codeShown == .python)
        await h.engine.languageChanged(to: .java, code: "class Solution {}", starterCode: "")
        #expect(await lesson(h)?.codeShown == .java, "a switch shows the solution in the new language")
        #expect(await h.engine.code == "" && h.sink.events.allSatisfy { if case .code = $0.kind { false } else { true } })
    }

    @Test func yourTurnHandsOverAndTheLessonBecomesTodays() async throws {
        let h = try harness(dossier: Fixtures.codingWalkDossier)
        try await begin(h, "[STEP 5] Now the code, on your screen.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        await h.engine.showSolution(language: .python)
        h.talker.enqueue("It's yours now. I'll stay out of the way.")
        await h.engine.yourTurn()
        #expect(await h.phase() == .coding)
        let progress = await lesson(h)
        #expect(progress?.yourTurn == true && progress?.codeShown == nil)
        #expect(await !h.engine.walking)
        #expect(await h.engine.settings.thinkerSchedule.enabled)
        try await eventually("handed over") { h.talker.requests.contains { stateText($0).contains("They chose to write it themselves") } }
        try await h.advance(by: 3)
        #expect(h.thinker.requestCount >= 1, "the thinker starts")
        #expect(h.thinker.requests[0].messages.map(\.text).joined().contains("Now the code, on your screen"), "it reads the lesson so far")
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return False\n")
        #expect(await h.engine.code.contains("return False"), "their code counts now")
        let asked = h.talker.requestCount
        try await h.advance(by: 10)
        #expect(h.talker.requestCount == asked, "nothing carries on by itself")
        #expect(stateText(h.talkerRequests.last!).contains("Lesson: your turn."))
    }

    @Test func theTeachersYourTurnTagHandsOverToo() async throws {
        let h = try harness(dossier: Fixtures.codingWalkDossier)
        try await begin(h, "[YOUR_TURN] Sure, it's yours. The starter code is back.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        #expect(await lesson(h)?.yourTurn == true)
        #expect(await h.phase() == .coding)
        let design = try harness()
        try await begin(design, "[YOUR_TURN] Sure.")
        try await design.advance(by: 3.25)
        try await design.spokenLine(2)
        #expect(await lesson(design)?.yourTurn == false, "a design lesson has no code to hand over")
    }

    @Test func theYourTurnTagParses() {
        var p = TalkerReplyParser()
        let out = p.feed("[YOUR_TURN] It's yours.") + p.finish()
        #expect(out.first == .tag(.yourTurn))
        #expect(ControlTag(loose: "your turn") == .yourTurn && ControlTag.yourTurn.targetPhase == nil)
    }

    // MARK: Build

    @Test func aBuildLessonOpensOnTheClassesMapWhenTheBoardHasIt() throws {
        let board = BoardData(facts: ["figures": [["id": "classes"], ["id": "classes-map"]]])
        var whole = Fixtures.buildWalkDossier
        whole.teaching?.lesson[0].figures = ["move"]
        whole.teaching?.lesson[1].figures = ["classes:base"]
        let outline = try #require(LessonOutline(dossier: whole, board: board))
        #expect(outline.steps[0].title == "The big picture" && outline.steps[0].figures == ["classes-map:all"])
        #expect(outline.steps[0].goal.hasPrefix("The map of the classes is on the board, each a box with no members yet."))
        let noMap = try #require(LessonOutline(dossier: whole, board: BoardData(facts: ["figures": [["id": "classes"]]])))
        #expect(noMap.steps[0].figures == ["classes:all"], "no map on the menu: the whole class picture")
    }

    @Test func aBuildLessonWhoseFirstStepNamesAGroupOpensTheMapOnlyThatFar() throws {
        let board = BoardData(facts: ["figures": [["id": "classes"], ["id": "classes-map"]]])
        let outline = try #require(LessonOutline(dossier: Fixtures.buildWalkDossier, board: board))
        #expect(outline.steps[0].title == "The big picture" && outline.steps[0].figures == ["classes-map:base"],
                "the first step names classes:base, so the opening shows the map that far and the rest comes a class at a time")
        #expect(outline.steps[0].goal.hasPrefix("The map's first classes are on the board") && outline.mapPart(at: 0) == nil)
        let noMap = try #require(LessonOutline(dossier: Fixtures.buildWalkDossier, board: BoardData(facts: ["figures": [["id": "classes"]]])))
        #expect(noMap.steps[0].figures == ["classes:base"])
        var all = Fixtures.buildWalkDossier
        all.teaching?.lesson[0].figures = ["classes:all"]
        #expect(LessonOutline(dossier: all, board: board)?.steps[0].figures == ["classes-map:all"], "naming the whole names no group")
    }

    @Test func aBuildLessonsStepsShowTheClassPictureOnTheMapAndEndOnIt() throws {
        let board = BoardData(facts: ["figures": [["id": "classes"], ["id": "classes-map"]]])
        let outline = try #require(LessonOutline(dossier: Fixtures.buildWalkDossier, board: board))
        #expect(outline.steps[1].figures == ["classes-map:base"], "a stage of the class picture is its change on the map")
        #expect(outline.mapPart(at: 1) == "classes-map:base")
        #expect(outline.steps.last?.figures == ["classes-map"] && outline.mapPart(at: outline.steps.count - 1) == "classes-map",
                "the recap brings the map back whole")
        let noMap = try #require(LessonOutline(dossier: Fixtures.buildWalkDossier))
        #expect(noMap.steps[1].figures == ["classes:base"] && noMap.mapPart(at: 1) == nil && noMap.steps.last?.figures == [])
        #expect(LessonOutline.onTheMap("classes") == "classes-map" && LessonOutline.onTheMap("classes-map:all") == "classes-map:all"
                    && LessonOutline.onTheMap("move") == "move")
    }

    @Test func aBuildOutlineIsItsLessonThenTheProjectThenARecap() throws {
        let outline = try #require(LessonOutline(dossier: Fixtures.buildWalkDossier))
        #expect(outline.steps.map(\.title) == ["The big picture", "What does the shelf remember between calls?",
                                                "Where does the rule for lending live?", "The code", "Recap"])
        #expect(outline.codeStep == 3 && outline.steps[3].material == "the reference project, on screen")
        #expect(outline.steps[0].figures == ["classes:base"] && outline.steps[1].figures == ["classes:base"])
        #expect(outline.steps.last?.isRecap == true)
        var noPicture = Fixtures.buildWalkDossier
        noPicture.teaching?.lesson[0].figures = nil
        #expect(LessonOutline(dossier: noPicture)?.steps.first?.title == "What does the shelf remember between calls?",
                "no class picture in the lesson, no opening on it")
        var noProject = Fixtures.buildWalkDossier
        noProject.build?.reference = [:]
        #expect(LessonOutline(dossier: noProject) == nil, "no reference project, no code step: Socratic")
        // The project as one text, in Python for a language the reference doesn't come in.
        let project = try #require(LessonOutline.solution(Fixtures.buildWalkDossier, in: .cpp))
        #expect(project.hasPrefix("=== solution.py ===") && project.contains("=== shelf.py ==="))
        #expect(LessonOutline.solutionProject(Fixtures.buildWalkDossier, in: .java) == nil, "no Java in the fixture")
    }

    @Test func aBuildWalkthroughOpensEveryStageFromTheStart() async throws {
        let h = try harness(dossier: Fixtures.buildWalkDossier)
        #expect(await h.engine.walking)
        #expect(await h.engine.buildStage == "lend", "every stage is open")
        var socratic = InterviewConfig(dossier: Fixtures.buildDossier(format: .implementation), language: .python, purpose: .learn)
        #expect(socratic.openingBuildStage == "fill", "a Socratic lesson without an outline opens on the first stage")
        socratic.teachingStyle = .walkthrough
        #expect(socratic.openingBuildStage == "fill", "and so does a walkthrough without one")
        socratic.dossier = Fixtures.buildWalkDossier
        #expect(socratic.openingBuildStage == "lend")
        socratic.teachingStyle = .socratic
        #expect(socratic.openingBuildStage == "lend", "a stepped Socratic lesson opens every stage too")
        // No run opens a stage, so no stage-opened directive and no event.
        await h.engine.openNextBuildStage(after: Fixtures.allPassRun)
        #expect(await h.engine.buildStage == "lend")
        #expect(await h.engine.pendingDirectives.allSatisfy { if case .stageOpened = $0 { false } else { true } })
        try await begin(h)
        #expect(stateText(h.talkerRequests[0]).contains("Open on their screen: stage 3 of 3, Lend"))
    }

    @Test func aBuildWalkthroughsStageFollowsItsStepsNotTheirCode() async throws {
        let h = try harness(dossier: Fixtures.buildWalkDossier)
        try await begin(h)
        let lines = (1...20).map { "x\($0) = \($0)" }.joined(separator: "\n")
        await h.engine.codeChanged(lines)
        await h.engine.checkBuildPhases()
        #expect(await h.phase() == .clarify, "code of theirs before Your turn doesn't move a walkthrough to the build")
    }

    @Test func theReferenceProjectIsNotTheirsAndCannotRun() async throws {
        let h = try harness(dossier: Fixtures.buildWalkDossier)
        try await begin(h, "[STEP 3] Lending is its own rule.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("asked again") { h.talker.requestCount == 3 }
        let next = stateText(h.talkerRequests[2])
        #expect(next.contains("Next is the code") && next.contains("=== shelf.py ===") && next.contains("(Python 3)"))
        #expect(await h.engine.solutionCode(in: .python)?.contains("self.books = {}") == true)
        await h.engine.showSolution(language: .python)
        await h.engine.codeChanged("=== solution.py ===\nclass Solution:\n    pass\n=== shelf.py ===\nclass Shelf:\n    pass\n")
        #expect(await h.engine.code == "" && h.sink.events.allSatisfy { if case .code = $0.kind { false } else { true } })
        #expect(await h.engine.runTests() == nil && h.runner.runTestCounts.isEmpty, "Run is refused")
        #expect(await lesson(h)?.codeShown == .python)
    }

    @Test func yourTurnInABuildLessonHandsOverToTheBuild() async throws {
        let h = try harness(dossier: Fixtures.buildWalkDossier)
        try await begin(h, "[STEP 4] Now the code, on your screen.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        await h.engine.showSolution(language: .python)
        h.talker.enqueue("It's yours now. I'll stay out of the way.")
        await h.engine.yourTurn()
        #expect(await h.phase() == .coding)
        #expect(await !h.engine.walking)
        #expect(await h.engine.settings.thinkerSchedule.enabled)
        #expect(await lesson(h)?.codeShown == nil)
        await h.engine.codeChanged("=== solution.py ===\nclass Solution:\n    pass\n")
        #expect(await h.engine.code.contains("class Solution"), "their project counts now")
        #expect(await h.engine.buildStage == "lend", "a run still covers every stage")
    }
}

/// The notes fallback: a lesson's teaching reply that wrote no line in the notes column gets one, from a small call to the
/// talker's model, while the line plays.
extension WalkthroughTests {
    func noted(_ answer: String = "3 parts × 2 = 6") throws -> Harness {
        try Harness(mode: .voice, talkerFallback: { r in .text(r.purpose == .lessonNote ? answer : "[WAIT]") }, purpose: .learn,
                    dossier: Fixtures.walkDossier, board: CuesPromptTests.board, teachingStyle: .walkthrough, lessonNotes: true)
    }

    func notes(_ h: Harness) -> [(step: Int?, by: String, text: String?)] {
        h.sink.events.compactMap { if case .lessonNote(let step, let by, let text) = $0.kind { (step, by, text) } else { nil } }
    }

    static let stretch = "[STEP 2] The store keeps every cart, and each cart has three parts. With two copies of each, "
        + "that makes six parts in all."

    @Test func aStretchWithNoNoteGetsOneWrittenForIt() async throws {
        let h = try noted()
        try await begin(h, Self.stretch)
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the fallback wrote") { notes(h).contains { $0.by == "fallback" } }
        #expect(notes(h).map(\.step) == [2] && notes(h).first?.text == "3 parts × 2 = 6")
        try await eventually("drawn") {
            h.sink.events.contains { if case .interviewerDrew(let tag) = $0.kind { tag == "[BOARD note \"3 parts × 2 = 6\"]" } else { false } }
        }
        let asked = try #require(h.talker.requests.first { $0.purpose == .lessonNote })
        #expect(asked.model == EngineSettings().talkerModel && asked.effort == .low && asked.thinking == .disabled)
        #expect(stateText(asked).contains("The lesson step: What must it do?")
                && stateText(asked).contains("each cart has three parts"))
        #expect(h.sink.events.contains { if case .modelCall(.lessonNote, _, _, _, _, _) = $0.kind { true } else { false } })
        let report = await h.engine.reportInput()
        #expect(report.lessonNotes == [LessonNotes(step: 2, title: "What must it do?", lines: ["3 parts × 2 = 6"])])
    }

    @Test func aStretchThatWroteItsNoteAsksNothing() async throws {
        let h = try noted()
        try await begin(h, "[STEP 1] Reads come first, before anything else happens. [BOARD note \"cache: a fast copy\"] "
                         + "They go straight to the cache.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("logged") { !notes(h).isEmpty }
        #expect(notes(h).first?.by == "teacher" && notes(h).first?.text == "cache: a fast copy")
        #expect(!h.talker.requests.contains { $0.purpose == .lessonNote })
    }

    /// A stretch of the code walk names its lines with `[CODE …]`: they reach the room as the voice gets there, and the code is its
    /// note, so nothing is written for it.
    @Test func aStretchThatPointsAtTheCodeAsksNothing() async throws {
        let h = try noted()
        try await begin(h, "[STEP 1] The loop walks every cart once and counts its three parts. [CODE solution.py:4-9] "
                         + "Each pass adds two copies of each part.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("pointed at") {
            await h.engine.interviewerDrawings.contains {
                if case .code(let lines) = $0.drawing { lines.path == "solution.py" && lines.first == 4 && lines.last == 9 } else { false }
            }
        }
        #expect(!h.talker.requests.contains { $0.purpose == .lessonNote })
        #expect(!h.sink.events.contains { if case .interviewerDrew = $0.kind { true } else { false } }, "no drawing on the board")
    }

    @Test func nothingWorthWritingWritesNothing() async throws {
        let h = try noted("none")
        try await begin(h, Self.stretch, "[STEP 1] Reads come first.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("logged") { !notes(h).isEmpty }
        #expect(notes(h).first?.by == "none")
        #expect(!h.sink.events.contains { if case .interviewerDrew(let tag) = $0.kind { tag.contains("note") } else { false } })
        try await h.advance(by: 3.25)
        try await h.spokenLine(3)
        try await h.advance(by: 1)
        #expect(notes(h).count == 1, "a stretch too short to explain anything writes nothing")
    }

    @Test func theFallbacksAnswerIsReadAsOneLine() {
        #expect(InterviewEngine.noteLine("\"replica = a full copy on another machine.\"") == "replica = a full copy on another machine")
        #expect(InterviewEngine.noteLine("- each data centre: 30 TB\nmore") == "each data centre: 30 TB")
        #expect(InterviewEngine.noteLine("none") == nil && InterviewEngine.noteLine("None.") == nil)
        #expect(InterviewEngine.noteLine("yes") == nil, "one word is no line")
        #expect(InterviewEngine.noteLine(String(repeating: "word ", count: 13)) == nil, "too long for the column")
        #expect(InterviewEngine.noteLine("The list changes only when an operator adds or removes a node") == nil, "over 60 characters")
        #expect(InterviewEngine.saysNone(" None.\n") && !InterviewEngine.saysNone("none of the nodes"))
        #expect(InterviewEngine.noteLine("Under 8 words, about the copies.\n<note>replica = a full copy</note>") == "replica = a full copy",
                "the line in its tag, the reasoning before it left")
        #expect(InterviewEngine.noteLine("The point is the two copies, so a sum.\nFinal answer:\n2 of 3 copies = saved") == "2 of 3 copies = saved",
                "no tag: the last line that reads as a note")
        #expect(InterviewEngine.noteLine("〔Final answer〕") == nil, "a final-answer mark is no line")
        #expect(InterviewEngine.saysNone("Nothing new here.\n<note>none</note>") && InterviewEngine.noteLine("<note>none</note>") == nil)
        #expect(InterviewEngine.noteLine("Need sum with working, ≤8 words, ≤60 chars") == nil, "a line about the rules")
        #expect(InterviewEngine.noteLine("8 words: cache = fast copy") == nil && InterviewEngine.noteLine("2 copies = safe save") != nil)
    }

    @Test func aLineTheColumnHoldsIsNotWrittenAgainAndTheStepsLinesAreShown() async throws {
        let h = try noted()
        try await begin(h, Self.stretch, Self.stretch.replacingOccurrences(of: "[STEP 2] ", with: "") + " So six in all.")
        try await h.advance(by: 3.25)
        try await h.spokenLine(2)
        try await eventually("the first written") { notes(h).contains { $0.by == "fallback" } }
        try await h.advance(by: 3.25)
        try await h.spokenLine(3)
        try await eventually("the second answered") { notes(h).count == 2 }
        #expect(notes(h).map(\.by) == ["fallback", "repeat"])
        let asks = h.talker.requests.filter { $0.purpose == .lessonNote }
        #expect(asks.count == 2 && stateText(asks[1]).hasSuffix("The lines already written in this step, oldest first:\n- 3 parts × 2 = 6"))
        #expect(await h.engine.lessonNoteLines.count == 1)
    }

    /// As the page's column keeps a line (`formats/figure.json` engine.column): one the step's group holds already, or the line just
    /// before, case, spacing and closing marks aside, is not kept again for the summary.
    @Test func aRepeatedNoteIsKeptOnceForTheSummary() async throws {
        let h = try noted()
        func note(_ w: String) -> BoardDrawing {
            .cues(CueTag(text: "[BOARD note \"\(w)\"]", cues: [Cue(verb: "note", text: "note \"\(w)\"", args: ["words": .string(w)])]))
        }
        for w in ["Cache = fast copy.", "cache  = fast copy", "other line", "CACHE = fast copy!", "other line"] {
            await h.engine.collectLessonNotes(note(w))
        }
        #expect(await h.engine.lessonNoteLines.map(\.1) == ["Cache = fast copy.", "other line"])
        #expect(InterviewEngine.sameNote(" A  b. ") == "a b")
    }

    @Test func theSummaryIsGivenTheNotesByStep() throws {
        let part = try LearnSummaryGenerator.notesPart([
            LessonNotes(step: 1, title: "The big picture", lines: ["cache = a fast copy nearby"]),
            LessonNotes(step: 2, title: "Sizing", lines: ["10 billion × 3 KB = 30 TB", "each data centre: 30 TB"]),
        ])
        #expect(part.hasPrefix("\n# The board's notes column\n"))
        #expect(part.hasSuffix("Step 1: The big picture\n- cache = a fast copy nearby\n\nStep 2: Sizing\n- 10 billion × 3 KB = 30 TB\n"
                               + "- each data centre: 30 TB"))
        #expect(try LearnSummaryGenerator.notesPart([LessonNotes(step: nil, title: nil, lines: ["a / b"])]).hasSuffix("\n\n- a / b"))
        #expect(try LearnSummaryGenerator.notesPart(nil) == "" && LearnSummaryGenerator.notesPart([]) == "")
    }
}
