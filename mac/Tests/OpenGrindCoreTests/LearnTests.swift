import Foundation
import Testing
@testable import OpenGrindCore

/// Learn mode: the teacher's prompts, the engine's policies
/// without a clock, the summary, and older files still reading as interviews.
@Suite struct LearnTests {
    /// Today's Socratic lesson: a question with no lesson outline (a lesson on one goes by its steps, `StepsTests`).
    static let config = InterviewConfig(
        dossier: Fixtures.socraticDossier, language: .python, durationMinutes: 45, interviewerName: "Sam", candidateName: "Ada",
        mode: .voice, strictness: .demanding, purpose: .learn,
        priorProblems: [PriorProblem(title: "Best Time to Buy and Sell Stock", topics: ["arrays"], how: ["learned", "interviewed"])])

    // MARK: Older files

    @Test func anOlderConfigOrAnUnknownPurposeReadsAsAnInterview() throws {
        var json = try JSONValue.parse(JSONEncoder().encode(InterviewConfig(dossier: Fixtures.dossier))).objectValue!
        json["purpose"] = nil
        json["priorProblems"] = nil
        let old = try JSONDecoder().decode(InterviewConfig.self, from: JSONEncoder().encode(JSONValue.object(json)))
        #expect(old.purpose == .interview && old.priorProblems.isEmpty && !old.isLearning)
        json["purpose"] = "mentoring"
        let unknown = try JSONDecoder().decode(InterviewConfig.self, from: JSONEncoder().encode(JSONValue.object(json)))
        #expect(unknown.purpose == .interview)
        let learn = try JSONDecoder().decode(InterviewConfig.self, from: JSONEncoder().encode(Self.config))
        #expect(learn.purpose == .learn && learn.priorProblems.count == 1)

        // The teaching style: absent in an older file, Socratic when a later build's value is unknown, kept when known.
        #expect(old.teachingStyle == nil && !old.teachesAlone)
        json["purpose"] = "learn"
        json["teachingStyle"] = "lecture"
        let later = try JSONDecoder().decode(InterviewConfig.self, from: JSONEncoder().encode(JSONValue.object(json)))
        #expect(later.teachingStyle == .socratic && !later.teachesAlone)
        json["teachingStyle"] = "walkthrough"
        let walk = try JSONDecoder().decode(InterviewConfig.self, from: JSONEncoder().encode(JSONValue.object(json)))
        #expect(walk.teachingStyle == .walkthrough && walk.teachesAlone)
    }

    @Test func aDossierWithoutTeachingNotesStillDecodesAndPartialNotesFillIn() throws {
        var json = try JSONValue.parse(JSONEncoder().encode(Fixtures.dossier)).objectValue!
        #expect(json["teaching"] == nil)
        let plain = try JSONDecoder().decode(ProblemDossier.self, from: JSONEncoder().encode(JSONValue.object(json)))
        #expect(plain.teaching == nil)
        json["teaching"] = ["intuition": "Check every pair, then remember what you've seen."]
        let partial = try JSONDecoder().decode(ProblemDossier.self, from: JSONEncoder().encode(JSONValue.object(json)))
        #expect(partial.teaching?.intuition == "Check every pair, then remember what you've seen.")
        #expect(partial.teaching?.lesson.isEmpty == true && partial.teaching?.isEmpty == false)
        // The older teaching fields of a published dossier are not read.
        json["teaching"] = ["intuition": "i", "analogies": ["a"], "visualScripts": [], "practiceVariants": []]
        let older = try JSONDecoder().decode(ProblemDossier.self, from: JSONEncoder().encode(JSONValue.object(json)))
        #expect(older.teaching == TeachingNotes(intuition: "i"))
    }

    // MARK: Prompts

    @Test func theTeachersPromptIsLearnsAndHasNoClockOrStrictness() throws {
        let p = try TalkerPrompt(config: Self.config).systemPrompt
        #expect(p.contains("You are Sam, a teacher working through one coding problem"))
        #expect(p.contains("The learner's name is Ada."))
        #expect(p.contains("This is a learning session, not an interview. There is no clock"))
        #expect(p.contains("Socratic first") && p.contains("encourage one more try"))
        #expect(p.contains("Intuition first") && p.contains("counterexample"))
        #expect(p.contains("- Best Time to Buy and Sell Stock (arrays): learned, interviewed"))
        #expect(p.contains("lead them up it one step at a time"), "the ladder is framed for teaching")
        #expect(p.contains("Words that give the insight away"))
        #expect(!p.contains("Demanding") && !p.contains("Never give the solution"))
        // The teaching drawing policy; with no board data the teacher is told it draws nothing.
        #expect(Self.config.drawingPolicy == .teaching)
        #expect(p.contains(try PromptLibrary.part("board-off")))
        #expect(!p.contains("def has_pair_with_gap"), "no reference code for a voice")
        #expect(PromptLibrary.placeholders(in: p).isEmpty)
    }

    @Test func theSecondMentorsPromptIsLearnsWithTheWholeDossier() throws {
        let p = try ThinkerSession(config: Self.config).systemPrompt
        #expect(p.contains("You are the second mentor in a live, one-to-one learning session"))
        #expect(p.contains("cutIn: should is true only when you're confident (0.8 or more) they're solving a different problem"))
        #expect(p.contains("- Best Time to Buy and Sell Stock (arrays): learned, interviewed"))
        #expect(p.contains("def has_pair_with_gap"), "the thinker sees the references")
        #expect(PromptLibrary.placeholders(in: p).isEmpty)
    }

    @Test func teachingNotesReachLearnsPromptsOnly() throws {
        var config = Self.config
        config.dossier.teaching = TeachingNotes(
            intuition: "Checking every pair repeats work.", prerequisites: ["hash sets"],
            lesson: [.init(ask: "What do you check for each number?", goal: "Says what to look up for each number.", figures: ["pairs:seen"])])
        let teacher = try TalkerPrompt(config: config).systemPrompt
        #expect(teacher.contains("### Teaching notes") && teacher.contains("Checking every pair repeats work."))
        #expect(teacher.contains("1. Ask: What do you check for each number?\n   Goal: Says what to look up for each number.\n   Figures: pairs:seen"))
        #expect(teacher.contains("a step's goal is its exit test"))
        #expect(!teacher.contains("Step-by-step pictures"))
        config.purpose = .interview
        #expect(!(try TalkerPrompt(config: config).systemPrompt.contains("Teaching notes")), "an interviewer never gets them")
    }

    @Test func theLearnerAndSummaryPromptsRender() throws {
        let learner = try SimulatedCandidate(dossier: Fixtures.dossier, language: .python, persona: .struggling, learning: true)
        #expect(learner.systemPrompt.contains("someone learning a coding problem with a mentor"))
        #expect(PromptLibrary.placeholders(in: learner.systemPrompt).isEmpty)
        let candidate = try SimulatedCandidate(dossier: Fixtures.dossier, language: .python, persona: .struggling)
        #expect(candidate.systemPrompt.contains("software engineering candidate"))
    }

    // MARK: Live state

    @Test func theLiveStateHasNoClockOrBudget() {
        var state = TalkerTurnState(
            elapsed: 1_800, totalDuration: 2_700, phase: .approach, phaseElapsed: 700, phaseBudget: 540, language: .python)
        state.untimed = true
        let text = state.render()
        #expect(text.contains("Clock: 30:00 into the session. There is no time limit."))
        #expect(text.contains("Stage: approach, 11:40 in."))
        #expect(!text.contains("left") && !text.contains("budget"))
    }

    // MARK: Phase guards

    func facts(_ phase: Phase, minute: Double = 200, words: Int = 0, lines: Int = 0, run: RunResult? = nil,
               askedToStop: Bool = false) -> PhaseFacts {
        PhaseFacts(
            phase: phase, elapsed: minute * 60, total: 45 * 60, phaseStartedAt: 0, plan: .standard45,
            timeLimits: TimeLimitSettings(), approachWords: words, codeLinesWritten: lines, lastRun: run,
            lastRunIsOfCurrentCode: run != nil, testingTurns: phase >= .testing ? 1 : 0, askedToStop: askedToStop, untimed: true)
    }

    func refused(_ v: PhaseVerdict) -> Bool { if case .refuse = v { true } else { false } }

    @Test func movesFollowTheWorkNotTheClock() {
        let guards = PhaseGuards(settings: PhaseGuardSettings())
        // Hours in, nothing opens by the clock alone.
        #expect(refused(guards.verdict(for: .toCoding, facts(.approach, minute: 300))))
        #expect(guards.verdict(for: .toCoding, facts(.approach, words: 15)) == .accept)
        #expect(refused(guards.verdict(for: .toFollowUps, facts(.testing, lines: 6))))
        #expect(guards.verdict(for: .toFollowUps, facts(.testing, lines: 6, run: Fixtures.allPassRun)) == .accept)
        #expect(refused(guards.verdict(for: .end, facts(.coding, lines: 6))))
        #expect(refused(guards.verdict(for: .toWrapUp, facts(.approach, words: 40))), "coding isn't skipped by the clock")
        // Asking to stop ends it anywhere; from follow-ups on, closing is open.
        #expect(guards.verdict(for: .toWrapUp, facts(.approach, askedToStop: true)) == .accept)
        #expect(guards.verdict(for: .end, facts(.approach, askedToStop: true)) == .accept)
        #expect(guards.verdict(for: .end, facts(.followUps, lines: 6)) == .accept)
        #expect(guards.verdict(for: .toWrapUp, facts(.testing, lines: 6, run: Fixtures.allPassRun)) == .accept)
        // The "Not yet:" lines name no time.
        let note = guards.note(facts(.testing, lines: 6, run: Fixtures.passingRun))
        #expect(note?.contains("Not yet: [TO_FOLLOWUPS]") == true && note?.contains(":") == true)
        #expect(note.map { !$0.contains("from ") } == true)
    }

    @Test func endingTheSessionCountsAsAskingToStop() {
        let guards = PhaseGuards(settings: PhaseGuardSettings())
        #expect(guards.asksToStop("Can we end the session here?"))
        #expect(guards.asksToStop("I'd like to stop the session"))
    }

    // MARK: Engine

    @Test func noTimeLimitsNoForcedPhasesAndNoWordsHeldBack() async throws {
        let h = try Harness(mode: .text, durationMinutes: 10, talkerFallback: { _ in .text("[WAIT]") }, purpose: .learn,
                            dossier: Fixtures.socraticDossier)
        try await h.startThroughIntro("Hi, I'm Sam. We'll learn this one together. Tell me what it's asking.")
        #expect(h.talkerRequests[0].system[0].text.contains("This is a learning session"))
        // Twice the nominal length, and nothing happens by the clock.
        try await h.advance(by: 1_200, step: 5)
        #expect(await h.engine.ended == false)
        #expect(await h.phase() == .clarify)
        let states = h.talkerRequests.compactMap { $0.messages.last { $0.role == .system }?.text }
        #expect(!states.isEmpty)
        #expect(states.allSatisfy { !$0.contains("are left") && !$0.contains("over its") && !$0.contains("time budget") })
        #expect(states.last?.contains("There is no time limit") == true)

        // The technique, said by the teacher, is spoken: nothing is locked in Learn.
        h.talker.enqueue("That's it: keep the values you've seen in a hash set, and look up each partner value.")
        await h.engine.candidateTyped("I'm stuck. Can you just tell me?")
        try await eventually("the answer") {
            await h.snapshot().transcript.contains { $0.speaker == .interviewer && $0.text.contains("hash set") }
        }
    }

    /// A lesson reads the reply the way an interview does: an `[END]` after the closing words
    /// ends it once the learner has asked to stop, and is refused, words said, before that.
    @Test func aLessonsEndAfterTheClosingWordsEndsIt() async throws {
        let h = try Harness(mode: .text, purpose: .learn)
        try await h.startThroughIntro()
        h.talker.enqueue("That's a good place to stop. Your summary is on its way. [END]")
        await h.engine.candidateTyped("I'd like to stop the session.")
        try await eventually { await h.engine.ended }
        #expect(await h.snapshot().endReason == .completed)
        #expect(await h.snapshot().transcript.last { $0.speaker == .interviewer }?.text
                == "That's a good place to stop. Your summary is on its way.")
    }

    @Test func aLessonsEndBeforeTheWorkIsDoneIsRefusedAndTheLessonGoesOn() async throws {
        let h = try Harness(mode: .text, purpose: .learn)
        try await h.startThroughIntro()
        h.talker.enqueue("Nice, that's the idea. What would you try first? [END]")
        await h.engine.candidateTyped("I think a hash set would hold what I've seen.")
        try await eventually("the reply") {
            await h.snapshot().transcript.contains { $0.speaker == .interviewer && $0.text.contains("What would you try first?") }
        }
        #expect(!(await h.engine.ended))
        #expect(h.sink.events.contains { e in
            if case .notice(let n) = e.kind { n.message.contains("refused [END] in clarify after words were said") } else { false }
        })
    }

    @Test func onlyAMisreadProblemIsWorthACutIn() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .learn)
        try await h.startThroughIntro()
        let engine = h.engine
        #expect(await engine.cutInAllowed(CutInCandidate(reason: .misunderstanding, line: nil, confidence: 0.9), turnLength: 10))
        #expect(!(await engine.cutInAllowed(CutInCandidate(reason: .wrongApproach, line: nil, confidence: 0.95), turnLength: 10)))
        #expect(!(await engine.cutInAllowed(CutInCandidate(reason: .rambling, line: nil, confidence: 0.95), turnLength: 200)))
        #expect(!(await engine.cutInAllowed(CutInCandidate(reason: .timeLimit, line: nil, confidence: 1), turnLength: 30)))
    }

    @Test func theFirstStageEndsWhenTheLearnerHasTalkedItThrough() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("Mm-hm. Go on.") }, purpose: .learn, dossier: Fixtures.socraticDossier)
        try await h.startThroughIntro()
        await h.engine.candidateTyped("It wants to know whether any two numbers at different positions differ by exactly k.")
        try await h.advance(by: 1)
        #expect(await h.phase() == .clarify, "a restatement alone is still the problem")
        await h.engine.candidateTyped("I'd check every pair of numbers, which is slow, but maybe I could remember what I've seen.")
        try await eventually("the idea stage") { await h.phase() == .approach }
    }

    /// The 31 Oct session: the teacher drew once, only when asked twice. Asked, it is told to draw this turn; after two
    /// explanations that left the board alone, it is told again. A question with no board data is never nudged.
    @Test func theTeacherIsAskedToDraw() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        func state() -> String { h.talkerRequests.last.map(stateText) ?? "" }
        try await h.typed("Can you show it to me on the board?", replies: "Sure. \(lines[0]) Here it is for this one.")
        #expect(state().contains("They asked to see it on the board"))
        try await h.typed("I'd check every pair of them.", replies: "Think about what the slow version keeps doing again on every single pass.")
        #expect(!state().contains("without the board"), "one drawing just now")
        try await h.typed("It compares the same numbers.", replies: "Right, and for a thousand numbers that is half a million comparisons to make.")
        try await h.typed("So that's too slow.", replies: "Yes.")
        #expect(state().contains("Your last replies explained without the board"))

        let none = try CueHarness(facts: nil, purpose: .learn, mode: .text)
        try await none.startThroughIntro()
        try await none.typed("Can you show it to me on the board?", replies: "Sure. Here are the numbers for this one.")
        #expect(!(none.talkerRequests.last.map(stateText) ?? "").contains("They asked to see it on the board"))
    }

    /// The 2 Nov session: the learner spoke of "the diagram" and both the teacher and the second reader
    /// took the teacher's own drawing for theirs. The live state now says whether the learner drew anything.
    @Test func theLiveStateSaysWhetherTheLearnerHasDrawnAnything() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, talkerSeesImages: true, purpose: .learn)
        try await h.startThroughIntro()
        func state(_ typed: String) async throws -> String {
            let before = h.talker.requestCount
            await h.engine.candidateTyped(typed)
            // A [WAIT] to a question is asked again for an answer, so one message can make two requests.
            // Wait for the run to finish, or the second one lands in the next message's count.
            try await eventually("a request for \(typed)") { h.talker.requestCount > before }
            try await eventually("the run for \(typed) to end") { await h.engine.run == nil }
            return stateText(h.talkerRequests.last!)
        }
        func picture(_ seed: UInt8, byCandidate: Bool, candidateElements: Int?) -> BoardSnapshot {
            var p = boardPicture(seed)
            p.byCandidate = byCandidate
            p.candidateElements = candidateElements
            return p
        }
        let marks = "own marks on the board"

        #expect(try await !state("Hello.").contains(marks), "no picture yet: nothing to say")

        await h.engine.boardChanged(picture(1, byCandidate: false, candidateElements: 0))
        let none = try await state("What diagram?")
        #expect(none.contains("Their own marks on the board: none, so everything on it is yours."))
        #expect(await h.engine.teachingBoardLine(forThinker: true).hasSuffix("The learner's own marks on the board: none, so everything on it is the mentor's."))

        await h.engine.boardChanged(picture(2, byCandidate: true, candidateElements: 2))
        #expect(try await state("I added a box.").contains("Their own marks on the board: some (the picture shows them in indigo; yours are in the plain pen, apart from your highlights and pointers)."))

        await h.engine.boardChanged(picture(3, byCandidate: true, candidateElements: nil))
        #expect(try await !state("And again.").contains(marks), "a page that doesn't count says nothing, not none")

        await h.engine.boardChanged(picture(4, byCandidate: false, candidateElements: 0))
        try await h.advance(by: 1, step: 1)   // a stroke after the picture, as a real one is
        await h.engine.boardActivity()
        try await h.advance(by: 2, step: 1)
        let drawing = try await state("Drawing now.")
        #expect(drawing.contains("they're drawing right now") && !drawing.contains(marks), "the picture is out of date mid-stroke")
    }

    @Test func learningSettingsLengthenTurnsAndSilences() {
        var s = EngineSettings()
        s.adaptForLearning()
        #expect(s.outputFilter.maxSentences == 8 && s.outputFilter.maxWords == 160)
        var lesson = EngineSettings()
        lesson.adaptForLearning(sql: true)
        #expect(lesson.outputFilter.maxSentences == 7 && lesson.outputFilter.maxWords == 110)
        #expect(s.silence.discussionNudgeAfter == 120 && s.silence.codingNudgeAfter == 240)
        #expect(s.talkerMaxTokens >= 450)
        #expect(s.lines.closing.contains("summary"))
    }

    // MARK: The summary

    static let summaryJSON = """
        {"headline":"You found the set idea yourself.","pattern":{"name":"Seen set","explanation":"Remember what you passed."},
         "keyInsight":"Look up the partner instead of scanning for it.","howItWorks":"One pass with a set. O(n).",
         "mistakes":[{"mistake":"Compared neighbours only","lesson":"One, five, three breaks it.","minute":4.5},{"lesson":"no mistake text"}],
         "connections":["Two Sum: the same lookup."],
         "nextSteps":[{"kind":"Practice again","text":"Solve it again tomorrow.","inDays":1},{"kind":"mock interview","text":"Interview on it.","inDays":4},{"kind":"dance","text":"?"}],
         "solutionCode":"def has_pair_with_gap(nums, k):\\n    return False"}
        """

    @Test func theSummaryDecodesLeniently() throws {
        let s = try StructuredReply.decode(LearnSummary.self, from: Self.summaryJSON)
        #expect(s.patternName == "Seen set" && s.keyInsight.hasPrefix("Look up"))
        #expect(s.mistakes.count == 1 && s.mistakes[0].minute == 4.5)
        #expect(s.nextSteps.map(\.kind) == [.practise, .interview], "near misses mapped, an unknown kind dropped")
        #expect(!s.decodingRepairs.isEmpty)
        // Saved and read back unchanged.
        let again = try JSONDecoder().decode(LearnSummary.self, from: JSONEncoder().encode(s))
        #expect(again == s)
        #expect(throws: StructuredReplyError.self) { try StructuredReply.decode(LearnSummary.self, from: #"{"headline":"Nice."}"#) }
    }

    @Test func theSummaryRequestUsesItsOwnPromptAndSchema() throws {
        let input = ReportInput(
            config: Self.config, transcript: [TranscriptEntry(speaker: .candidate, text: "I'd use a set.", start: 60)],
            codeTimeline: [], testRuns: [], evidence: [], finalNotebook: nil, phaseTimeline: [], hintLevelGiven: 1,
            endReason: .completed, elapsed: 900)
        let request = try LearnSummaryGenerator().request(for: input)
        #expect(request.system[0].text.contains("You write the summary a learner reads"))
        #expect(request.jsonSchema == LearnSummary.schema)
        let text = request.messages[0].text
        #expect(text.hasPrefix("Learn session with a mentor: Pair With Gap, in Python 3. No time limit; ran 15 min"))
        #expect(text.contains("## Problems they've done before\n- Best Time to Buy and Sell Stock (arrays): learned, interviewed"))
        #expect(text.hasSuffix("Write the summary.") && !text.contains("Write the report."))
        // The report's own request is unchanged.
        var interview = input
        interview.config.purpose = .interview
        #expect(try ReportGenerator(template: "{{LANGUAGE}} {{STRICTNESS}} {{DOSSIER}}").request(for: interview).messages[0].text
            .hasSuffix("Write the report."))
    }

    @Test func aNextStepIsNamedInAmericanEnglishAndTheSavedWordStays() {
        #expect(LearnSummary.NextStep.Kind.allCases.map(\.label) == ["Practice", "Interview", "Variant", "Related"])
        #expect(LearnSummary.NextStep.Kind.practise.rawValue == "practise", "summaries already saved and the model's schema use this word")
    }

    @Test func theSummaryAsMarkdown() throws {
        let s = try StructuredReply.decode(LearnSummary.self, from: Self.summaryJSON)
        let md = s.markdown(fence: "python")
        #expect(md.hasPrefix("## The pattern: Seen set"))
        #expect(md.contains("- [4:30] **Compared neighbours only** One, five, three breaks it."))
        #expect(md.contains("- Practice (tomorrow): Solve it again tomorrow."))
        #expect(md.contains("```python\ndef has_pair_with_gap"))
    }
}
