import Foundation
import Testing
@testable import OpenGrindCore

/// A written lesson (a story question's `lesson.yaml`): its steps are taught as written. No big picture comes first; each step is
/// framed, asked, its answer taken as the step expects, its beats said in order, and its exit check asked and waited for.
extension Fixtures {
    static let countTerm = StoryTerm(name: "counter row", plain: "a row that holds one running count", step: "one-table")

    static var storyDossier: ProblemDossier {
        var d = designDossier
        let first = StoryStep(
            id: "one-table", title: "Count every view", frame: "Views come in fast.", right: ["One row per page"],
            wrong: [StoryWrongAnswer(says: "A file per view", breaks: "nothing ever adds them up", shows: "load")],
            hint: "Think of one row for each page.",
            beats: [StoryBeat(say: "Each view adds one to its page's row.", board: "diagram:one-table", note: "view → +1")],
            exit: "Why does one row per page work for a small site?", term: countTerm, map: "diagram:one-table")
        let second = StoryStep(
            id: "batch", title: "Add up views in memory", frame: "At peak there are too many writes.", right: ["Add up, then write once"],
            hint: "What if a server waited a second?", beats: [StoryBeat(say: "Each server adds up its views for a second.")],
            map: "diagram:batch")
        d.teaching = TeachingNotes(intuition: "", lesson: [
            .init(ask: "What's the simplest way to count views?", goal: "They can answer: Why does one row per page work for a small site?",
                  figures: ["load", "diagram:one-table"], story: first),
            .init(ask: "How do we write less often?", goal: "Add up, then write once", figures: ["diagram:batch"], story: second),
        ], recap: [StoryBeat(say: "Views are added up, then written once a second.", board: "diagram:batch")], terms: [countTerm])
        return d
    }
}

@Suite(.serialized) struct StoryLessonTests {
    static let intro = "Hi, I'm Sam. We'll take this one step by step, and I'll ask you one question a step. Ready to start?"

    func harness(style: TeachingStyle? = .socratic) throws -> Harness {
        try Harness(thinkerEnabled: false, purpose: .learn, dossier: Fixtures.storyDossier, teachingStyle: style)
    }

    func answer(_ h: Harness, _ text: String, line: Int) async throws {
        await h.engine.candidateTyped(text)
        try await h.spokenLine(line)
        try await eventually("line \(line) heard") { await h.engine.utterance == nil && h.output!.lines.count >= line }
    }

    @Test func aWrittenLessonHasNoBigPictureAndEachStepKeepsItsTitleAndMapStage() throws {
        let teaching = try #require(Fixtures.storyDossier.teaching)
        #expect(teaching.isStory && !DossierRenderer.opensWithMap(teaching))
        let outline = try #require(LessonOutline(dossier: Fixtures.storyDossier))
        #expect(outline.steps.map(\.title) == ["The question", "Count every view", "Add up views in memory", "Recap"])
        #expect(outline.openingStep == nil, "no big picture: the map grows from the first step")
        #expect(outline.mapPart(at: 1) == "diagram:one-table" && outline.mapPart(at: 2) == "diagram:batch")
        #expect(outline.mapPart(at: 3) == "diagram:all", "the recap shows the map whole")
        #expect(outline.steps[1].story?.exit == "Why does one row per page work for a small site?")
    }

    @Test func theTeacherIsGivenEachStepAsWritten() throws {
        let walker = DossierRenderer.render(Fixtures.storyDossier, for: .walker)
        for line in ["2. Count every view", "   Frame: Views come in fast.", "   Question: What's the simplest way to count views?",
                     "   A right answer says: One row per page",
                     "   A known wrong answer: \"A file per view\". It breaks because nothing ever adds them up. Show: load",
                     "   The hint, once, when they are stuck: Think of one row for each page.",
                     "   - Each view adds one to its page's row. [board: diagram:one-table] [note: view → +1]",
                     "   Exit check: Why does one row per page work for a small site?",
                     "   The word it teaches: counter row, meaning a row that holds one running count",
                     "- counter row: a row that holds one running count (taught in: Count every view)",
                     "- Views are added up, then written once a second. [board: diagram:batch]"] {
            #expect(walker.contains(line), "\(line)")
        }
        #expect(!walker.contains("The big picture"))
        let teacher = DossierRenderer.render(Fixtures.storyDossier, for: .teacher)
        #expect(teacher.contains("The lesson, written step by step, in order (follow it") && teacher.contains("1. Count every view"))
        var config = InterviewConfig(dossier: Fixtures.storyDossier, purpose: .learn)
        config.teachingStyle = .socratic
        let prompt = try TalkerPrompt(config: config).systemPrompt
        #expect(prompt.contains("This lesson is written step by step.") && prompt.contains("The exit check."))
        #expect(!prompt.contains("Your notes say to pose a step's question"))
    }

    /// A Build question's written lesson: its steps on the classes' map, with the reference project for its code step.
    static var buildDossier: ProblemDossier {
        var d = Fixtures.buildWalkDossier
        let term = StoryTerm(name: "strategy pattern", plain: "a rule you can swap", step: "rule")
        let step = StoryStep(id: "rule", title: "Give lending a class of its own", frame: "The library changes its rule.", right: ["Only the rule's class"],
                             hint: "Which class should know it?", beats: [StoryBeat(say: "The shelf asks a rule.", board: "classes-map:rule")],
                             exit: "Which class changes?", term: term, map: "classes-map:rule", stage: "late")
        d.teaching = TeachingNotes(intuition: "", lesson: [.init(ask: "What changes?", goal: "Says which", figures: ["classes:rule"], story: step)],
                                   recap: [StoryBeat(say: "A rule says who may borrow.", board: "classes-map"), StoryBeat(say: "One call runs through.", board: "move")],
                                   terms: [term])
        return d
    }

    @Test func aBuildQuestionsWrittenLessonIsTaughtAsWritten() throws {
        let board = BoardData(facts: ["figures": [["id": "classes"], ["id": "classes-map"], ["id": "move"]]])
        let outline = try #require(LessonOutline(dossier: Self.buildDossier, board: board))
        #expect(outline.steps.map(\.title) == ["Give lending a class of its own", "The code", "Recap"], "no big picture first; the code step stays")
        #expect(outline.steps[0].story?.beats.count == 1 && outline.mapPart(at: 0) == "classes-map:rule")
        #expect(outline.stage(at: nil) == "late" && outline.stage(at: 0) == "late", "the spec on screen shows the stages up to the step's")
        #expect(outline.stage(at: 1) == nil && outline.stage(at: 9) == nil, "the code step opens every stage")
        let recap = outline.steps[2]
        #expect(recap.figures == ["classes-map", "move"] && recap.goal.hasPrefix("The recap's beats"))
        #expect(outline.recapWalksTheMap(recap))
        let plain = try #require(LessonOutline(dossier: Fixtures.buildWalkDossier, board: board))
        #expect(!plain.recapWalksTheMap(plain.steps.last!), "a lesson that isn't written keeps its one-stretch recap")
        let notes = DossierRenderer.render(Self.buildDossier, for: .walker, lesson: outline)
        for line in ["1. Give lending a class of its own", "   Frame: The library changes its rule.", "   - The shelf asks a rule. [board: classes-map:rule]",
                     "   Exit check: Which class changes?", "- strategy pattern: a rule you can swap (taught in: Give lending a class of its own)",
                     "2. Question: How does the project say it, file by file?", "- A rule says who may borrow. [board: classes-map]"] {
            #expect(notes.contains(line), "\(line)")
        }
        var config = InterviewConfig(dossier: Self.buildDossier, purpose: .learn)
        config.teachingStyle = .socratic
        #expect(try TalkerPrompt(config: config).systemPrompt.contains("This lesson is written step by step."))
    }

    @Test func aStepIsAskedThenItsBeatsCarryOnThenItsExitCheckWaits() async throws {
        let h = try harness()
        h.talker.enqueue(Self.intro)
        for reply in ["[STEP 2] Views come in fast. What's the simplest way to count them?", "Yes. One row per page.",
                      "Each view adds one. Why does one row per page work for a small site?",
                      "Right, it stays small. [STEP 3] At peak there are too many writes. How do we write less often?"] {
            h.talker.enqueue(reply)
        }
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Ready.", line: 2)
        try await eventually("on the first written step") { await h.snapshot().lesson?.current == 1 }
        var w = await h.engine.walk
        #expect(w?.askedIn == 1)
        #expect(try #require(await h.engine.lessonLine()).contains("Its question: asked. Their next words are their answer."))
        #expect(await !h.engine.overrunExitDue, "the step's question isn't answered yet")
        try await answer(h, "One row per page.", line: 3)
        #expect(await h.engine.overrunExitDue, "an overrun now asks the exit check before the next step")
        #expect(stateText(h.talkerRequests[2]).contains("Its question: asked and answered. Now say the step's beats in order"))
        #expect(stateText(h.talkerRequests[2]).contains("end one stretch on its exit check, \"Why does one row per page work"))
        try await h.advance(by: 20)
        try await h.spokenLine(4)
        #expect(stateText(h.talkerRequests[3]).contains("end this stretch on its exit check"),
                "the carry-on while the exit check is due ends on it, not on the next step")
        #expect(!stateText(h.talkerRequests[3]).contains("open the next one with its step tag"))
        try await eventually("the exit check heard") { await h.engine.walk?.exitAskedIn == 1 }
        #expect(await !h.engine.stepCarriesOn, "the exit check waits for their answer")
        #expect(await !h.engine.overrunExitDue, "asked: an overrun opens the next step")
        #expect(try #require(await h.engine.lessonLine()).contains("Its exit check: asked."))
        let asked = h.talker.requestCount
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == asked, "nothing carries on while it waits")
        await h.engine.candidateTyped("Because a small site has few views.")
        try await eventually("answered") { await h.engine.walk?.exitAnsweredIn == 1 }
        try await eventually("asked for the reply") { h.talker.requestCount > asked }
        #expect(stateText(h.talkerRequests[asked]).contains("Its exit check: asked and answered."))
        try await h.spokenLine(5)
        try await eventually("on the next step") { await h.snapshot().lesson?.current == 2 }
        w = await h.engine.walk
        #expect(w?.exitAskedIn == nil && w?.exitAnsweredIn == nil, "a new step starts afresh")
    }

    // MARK: The map's part waits for the answer

    static let mapBoard: BoardData = {
        guard case .object(var json) = CuesPromptTests.facts.json else { fatalError("the snapshot facts are an object") }
        json["figures"] = [["id": "diagram", "parts": ["app", "store"], "groups": ["one-table", "batch"]]]
        return BoardData(facts: .object(json))
    }()

    func mapHarness(_ style: TeachingStyle = .socratic, lost: Bool = false, _ replies: String...) throws -> Harness {
        let h = try Harness(thinkerEnabled: false, purpose: .learn, dossier: Fixtures.storyDossier, board: Self.mapBoard, teachingStyle: style, lost: lost)
        h.talker.enqueue(Self.intro)
        for reply in replies { h.talker.enqueue(reply) }
        return h
    }

    func lit(_ h: Harness) -> [String] {
        h.sink.events.compactMap { if case .interviewerDrew(let tag) = $0.kind, tag.contains("show diagram") { tag } else { nil } }
    }

    @Test func aWrittenStepsPartIsLitOnlyOnceItsQuestionIsAnswered() async throws {
        let h = try mapHarness(.socratic, "[STEP 2] Views come in fast. What's the simplest way to count them?",
                               "Not quite. What would each page need?", "Yes. One row per page.",
                               "Each view adds one. Why does one row per page work for a small site?",
                               "Right, it stays small. [STEP 3] At peak there are too many writes. How do we write less often?")
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Ready.", line: 2)
        #expect(lit(h) == [], "the part is the answer: nothing lit as the step opens")
        #expect(try #require(await h.engine.lessonLine()).contains("Its part of the map: diagram:one-table. It shows the answer to the step's question, so it isn't up yet"))
        try await answer(h, "A file for every view.", line: 3)
        #expect(lit(h) == [], "a wrong answer, and the question asked again")
        try await answer(h, "One row per page.", line: 4)
        #expect(lit(h) == [], "the reply that takes the answer")
        #expect(try #require(await h.engine.lessonLine()).contains("The step's question is settled, so the app lights it now"))
        try await h.advance(by: 20)
        try await h.spokenLine(5)
        try await eventually("lit with the first beat") { lit(h) == ["[BOARD show diagram:one-table]"] }
        try await eventually("the exit check heard") { await h.engine.walk?.exitAskedIn == 1 }
        try await answer(h, "Because a small site has few views.", line: 6)
        try await eventually("on the next step") { await h.snapshot().lesson?.current == 2 }
        #expect(lit(h) == ["[BOARD show diagram:one-table]"], "lit once, and the next step's part waits in its turn")
    }

    @Test func aStepLeftInTheReplyToItsAnswerHasItsPartLitAsTheNextOpens() async throws {
        let h = try mapHarness(.socratic, "[STEP 2] Views come in fast. What's the simplest way to count them?", "[STEP 3] At peak there are too many writes. How do we write less often?")
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "One row per page.", line: 3)
        try await eventually("on the next step") { await h.snapshot().lesson?.current == 2 }
        #expect(lit(h) == ["[BOARD show diagram:one-table]"], "the step left, not the one just asked")
    }

    @Test func aWrittenStepWhoseQuestionIsDroppedIsLitAsItOpens() async throws {
        let h = try mapHarness(.socratic, lost: true, "Sure, I'll teach.", "[STEP 2] Views come in fast. One row per page counts them.")
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Just teach me.", line: 2)
        try await answer(h, "Just tell me.", line: 3)
        #expect(await h.engine.lost.teachRequests >= 2)
        #expect(lit(h) == ["[BOARD show diagram:one-table]"])
    }

    @Test func aWrittenWalkthroughStillLightsAStepAsItOpens() async throws {
        let h = try mapHarness(.walkthrough, "[STEP 2] Views come in fast. One row per page counts them.")
        await h.engine.start()
        try await h.spokenLine(1)
        try await h.advance(by: 20)
        try await h.spokenLine(2)
        try await eventually("lit") { lit(h) == ["[BOARD show diagram:one-table]"] }
        #expect(try #require(await h.engine.lessonLine()).contains("The app lights it as the step opens, so don't show it again;"))
    }

    @Test func theNextStepWaitsWhileTheExitCheckIsStillToAsk() async throws {
        let h = try harness()
        h.talker.enqueue(Self.intro)
        for reply in ["[STEP 2] Views come in fast. What's the simplest way to count them?",
                      "Yes. One row per page. [STEP 3] At peak there are too many writes. How do we write less often?",
                      "Each view adds one. Why does one row per page work for a small site?"] {
            h.talker.enqueue(reply)
        }
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "One row per page.", line: 3)
        #expect(h.output!.lines[2].text == "Yes. One row per page.", "the reply ends before the next step")
        #expect(await h.snapshot().lesson?.current == 1, "the step stays open")
        #expect(guardNotes(h).contains { $0.contains("held [STEP 3]") })
        try await h.advance(by: 20)
        try await h.spokenLine(4)
        #expect(stateText(h.talkerRequests[3]).contains("end this stretch on its exit check"), "the carry-on asks it")
    }

    @Test func aQuestionInTheReplyToTheFollowUpsAnswerIsTheExitCheckAndWaits() async throws {
        let h = try harness()
        h.talker.enqueue(Self.intro)
        for reply in ["[STEP 2] Views come in fast. What's the simplest way to count them?", "Close. What would each page need?",
                      "Yes, a row each. So why does that work for a small site?", "Right, it stays small. On we go."] {
            h.talker.enqueue(reply)
        }
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Count them all.", line: 3)
        #expect(await h.engine.walk?.followUpWaits == true, "the reply's question is the one follow-up")
        try await answer(h, "A row.", line: 4)
        let w = await h.engine.walk
        #expect(w?.exitAskedIn == 1, "the follow-up used, the next question in a reply to an answer is the exit check")
        #expect(w?.questionWaitsIn == 1)
        #expect(await !h.engine.stepCarriesOn, "it waits for their words")
        let asked = h.talker.requestCount
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == asked, "no carry-on answers it for them")
    }

    @Test func aQuestionAfterTheExitCheckWaitsForTheirWords() async throws {
        let h = try harness()
        h.talker.enqueue(Self.intro)
        for reply in ["[STEP 2] Views come in fast. What's the simplest way to count them?", "Yes. One row per page.",
                      "Each view adds one. Why does one row per page work for a small site?",
                      "Right. And what happens to that row at peak?", "Yes, it gets hot. On we go."] {
            h.talker.enqueue(reply)
        }
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "One row per page.", line: 3)
        try await h.advance(by: 20)
        try await h.spokenLine(4)
        try await eventually("the exit check heard") { await h.engine.walk?.exitAskedIn == 1 }
        try await answer(h, "Because a small site has few views.", line: 5)
        #expect(await h.engine.walk?.questionWaitsIn == 1)
        #expect(await !h.engine.stepCarriesOn, "the question in the reply waits for their words")
        let asked = h.talker.requestCount
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == asked, "nothing carries on over it")
        try await answer(h, "It gets written too often.", line: 6)
        #expect(await h.engine.walk?.questionWaitsIn == nil)
        #expect(await h.engine.stepCarriesOn, "answered: the step carries on")
    }

    @Test func anAnswerEndingOnACheckIsAnAnswerAndAQuestionAloneIsNot() async throws {
        let h = try harness()
        h.talker.enqueue(Self.intro)
        h.talker.enqueue("[STEP 2] Views come in fast. What's the simplest way to count them?")
        h.talker.enqueue("A row is a line in a table.")
        h.talker.enqueue("Yes, one row per page.")
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Ready.", line: 2)
        try await eventually("on the first written step") { await h.snapshot().lesson?.current == 1 }
        try await answer(h, "What do you mean by a row?", line: 3)
        #expect(await h.engine.walk?.answeredIn == nil, "only a question to the teacher")
        try await answer(h, "We keep one row per page and add one each view, is that right?", line: 4)
        #expect(await h.engine.walk?.answeredIn == 1, "an answer that ends on a check")
    }

    @Test func aTagThatSkipsAheadIsIgnoredAndTheTeacherIsTold() async throws {
        let h = try harness()
        h.talker.enqueue(Self.intro)
        h.talker.enqueue("[STEP 2] Views come in fast. What's the simplest way to count them?")
        h.talker.enqueue("[STEP 4] Views are added up, then written once a second.")
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
        try await answer(h, "Ready.", line: 2)
        try await eventually("on the first written step") { await h.snapshot().lesson?.current == 1 }
        try await answer(h, "Can we skip to the end?", line: 3)
        #expect(await h.snapshot().lesson?.current == 1, "the recap's tag skipped a step, so it stays shut")
        #expect(await h.engine.walk?.outOfOrder == 4)
        #expect(try #require(await h.engine.lessonLine()).contains("Your tag [STEP 4] was out of order, so it was ignored"))
    }

    @Test func aWrittenStepsTimeGrowsWithItsBeats() async throws {
        let h = try harness()
        var outline = try #require(LessonOutline(dossier: Fixtures.storyDossier))
        #expect(await h.engine.stepShares(outline) == [90, 180, 180, 180], "a one-beat step keeps the plain share")
        outline.steps[1].story?.beats = Array(repeating: StoryBeat(say: "One more beat."), count: 6)
        #expect(await h.engine.stepShares(outline)[1] == 45 * 9, "six beats, the frame, the answer and the exit: a stretch each")
        // Written steps too long for a lesson are scaled down together to fit it.
        let written = outline.steps.indices.filter { outline.steps[$0].story != nil }
        for i in written { outline.steps[i].story?.beats = Array(repeating: StoryBeat(say: "One more beat."), count: 40) }
        let shares = await h.engine.stepShares(outline)
        #expect(abs(written.map { shares[$0] }.reduce(0, +) - 2400) < 1e-6, "they fill the written lesson's time and no more")
        #expect(shares[0] == 90, "the question step keeps its share")
    }

    @Test func aLongWrittenLessonsRecapTakesMoreStretches() throws {
        var outline = try #require(LessonOutline(dossier: Fixtures.storyDossier))
        #expect(InterviewEngine.recapStretches(outline) == 3, "two written steps: the map recap's three")
        outline.steps.insert(contentsOf: Array(repeating: outline.steps[1], count: 9), at: 2)
        #expect(InterviewEngine.recapStretches(outline) == 6, "eleven: about two a stretch")
    }

    @Test func anOverrunTagStaysWithinTheFirstSentenceAndAWrittenStepAsksItsExitFirst() {
        let close = Directive.stepOverrun.text(for: .systemDesign)
        #expect(close.contains("one sentence at most") && close.contains("Then the tag, at the start of a sentence"))
        let exit = Directive.stepOverrunExit.text(for: .systemDesign)
        #expect(exit.contains("end the reply on the step's exit check") && !exit.contains("tag"))
    }

    @Test func aSteppedOpeningAsksForItsStepTagAndNoOther() {
        let opening = Directive.stepsIntro(teacherName: "Sam").text(for: .systemDesign)
        #expect(opening.contains("start it with [STEP 1]") && opening.contains("[STEP 1] is the only tag before the greeting"))
        #expect(!opening.contains("No tag on this turn"))
    }

    @Test func theStepLineBeforeItsQuestionGivesTheFrame() {
        let step = Fixtures.storyDossier.teaching!.lesson[0]
        let line = InterviewEngine.storyState(step.story!, ask: step.ask, WalkState(outline: LessonOutline(steps: []), asks: true), step: 1)
        #expect(line.contains("Open the step with its frame, \"Views come in fast.\", on the board as it stands"))
        #expect(line.contains("\"What's the simplest way to count views?\""))
    }
}
