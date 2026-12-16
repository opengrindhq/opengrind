import Foundation
import Testing
@testable import OpenGrindCore

/// A system design walkthrough's prompts: the teacher's, what it knows of the question, and the summary. A Socratic lesson on the
/// same outline has its own (`StepsTests`); one with no outline is pinned unchanged by PromptSnapshotTests.
@Suite struct LearnWalkthroughPromptTests {
    static func config(_ dossier: ProblemDossier = PromptSnapshotTests.walkDossier(Fixtures.designDossier),
                       purpose: SessionPurpose = .learn, style: TeachingStyle? = .walkthrough) -> InterviewConfig {
        var c = InterviewConfig(dossier: dossier, language: .python, interviewerName: "Sam", candidateName: "Ada", mode: .voice,
                                purpose: purpose)
        c.teachingStyle = style
        return c
    }

    @Test func onlyADesignLessonInTheWalkthroughStyleWalks() {
        #expect(PromptName.speaker(Self.config()) == .designLearnWalk)
        #expect(PromptName.speaker(Self.config(Fixtures.mlDossier)) == .designLearnWalk)
        #expect(PromptName.speaker(Self.config(style: .socratic)) == .designLearnSteps, "Socratic on the outline goes by its steps")
        #expect(PromptName.speaker(Self.config(style: nil)) == .designLearnSteps)
        #expect(PromptName.speaker(Self.config(Fixtures.designDossier, style: .socratic)) == .designLearn, "no lesson, no steps")
        #expect(PromptName.speaker(Self.config(purpose: .help)) == .designLearn, "help stays Socratic")
        #expect(PromptName.speaker(Self.config(Fixtures.dossier)) == .learnWalk, "a DSA walkthrough has its own prompt")
        #expect(PromptName.speaker(Self.config(Fixtures.sqlDossier)) == .learn, "no ladder, no outline: Socratic")
        #expect(PromptName.speaker(Self.config(Fixtures.buildDossier(format: .implementation))) == .buildLearn, "no lesson: Socratic")
        #expect(PromptName.speaker(Self.config(Fixtures.buildWalkDossier)) == .buildLearnWalk)
        #expect(PromptName.watcher(Self.config(Fixtures.buildWalkDossier)) == .buildLearnThinker, "Your turn's watcher")
        #expect(PromptName.watcher(Self.config()) == .designLearnThinker)
    }

    @Test func theTeacherExplainsTheLessonStepByStep() throws {
        let p = try TalkerPrompt(config: Self.config()).systemPrompt
        #expect(p.hasPrefix("You are Sam, a teacher taking one person through one system design question"))
        #expect(p.contains("The learner's name is Ada."))
        #expect(p.contains("[STEP n]") && p.contains("[WAIT]") && p.contains("[END]"))
        #expect(!p.contains("[TO_DESIGN]") && !p.contains("[NEED_THINKER]") && !p.contains("hint ladder"))
        #expect(PromptLibrary.placeholders(in: p).isEmpty)
        // The lesson, numbered for its step tags, with the question as its first step and the recap as its last.
        #expect(p.contains("1. Question: The question: who uses the system"))
        #expect(p.contains("2. Question: What must the system keep?\n   Goal: Names what is stored and why.\n   Figures: parts, parts:store"))
        #expect(p.contains("3. Question: What breaks at peak?"))
        #expect(p.contains("4. Question: Recap:"))
        // The written solution, which a Socratic teacher never sees.
        #expect(p.contains("REFERENCE-DESIGN-TEXT"))
        var unoutlined = PromptSnapshotTests.walkDossier(Fixtures.designDossier)
        unoutlined.teaching?.lesson = []
        #expect(!(try TalkerPrompt(config: Self.config(unoutlined, style: .socratic)).systemPrompt.contains("REFERENCE-DESIGN-TEXT")))
    }

    @Test func theWalkersDossierHoldsNothingBack() {
        var d = PromptSnapshotTests.walkDossier(Fixtures.designDossier)
        d.hints = [Hint(level: 1, text: "HINT-TEXT", when: "stuck")]
        d.neverReveal = ["HELD-BACK"]
        let walker = DossierRenderer.render(d, for: .walker)
        #expect(!walker.contains("HINT-TEXT") && !walker.contains("Words that give"))
        #expect(!walker.contains("Probe question"))
        #expect(walker.contains("explain them in this order"))
        let teacher = DossierRenderer.render(d, for: .teacher)
        #expect(teacher.contains("HINT-TEXT") && teacher.contains("HELD-BACK") && !teacher.contains("REFERENCE-DESIGN-TEXT"))
        #expect(DossierRenderer.walkthroughSteps(d.teaching!).count == 4, "the question, two steps, the recap")
    }

    static let walkJSON = """
        {"headline":"You saw the whole design.","pattern":{"name":"Split the paths","explanation":"Reads and writes apart."},
         "keyInsight":"The ratio decides it.","howItWorks":"Two paths.","mistakes":[],
         "covered":["The store keeps rows.","Peak decides the cache."],
         "questions":[{"question":"Why not one box?","answer":"It falls over at peak.","minute":3.5},{"answer":"no question"}],
         "connections":[],"nextSteps":[{"kind":"practise","text":"Draw it again.","inDays":1}],"solutionCode":null}
        """

    @Test func theSummaryHasWhatTheLessonCoveredAndTheQuestionsAsked() throws {
        let s = try StructuredReply.decode(LearnSummary.self, from: Self.walkJSON)
        #expect(s.covered == ["The store keeps rows.", "Peak decides the cache."])
        #expect(s.questions == [LearnSummary.Question(question: "Why not one box?", answer: "It falls over at peak.", minute: 3.5)])
        #expect(try JSONDecoder().decode(LearnSummary.self, from: JSONEncoder().encode(s)) == s)
        let md = s.markdown(fence: "text")
        #expect(md.contains("## What the lesson covered\n\n1. The store keeps rows.\n2. Peak decides the cache."))
        #expect(md.contains("## Your questions\n\n- [3:30] **Why not one box?** It falls over at peak."))
        // A Socratic summary has neither, and nothing is repaired for their absence.
        let socratic = try StructuredReply.decode(LearnSummary.self, from: LearnTests.summaryJSON)
        #expect(socratic.covered == nil && socratic.questions == nil)
        #expect(!socratic.decodingRepairs.contains { $0.path == "covered" || $0.path == "questions" })
        let saved = String(decoding: try JSONEncoder().encode(socratic), as: UTF8.self)
        #expect(!saved.contains("covered") && !saved.contains("questions"))
    }

    @Test func theSummaryRequestHasItsOwnPromptAndSchema() throws {
        func input(_ config: InterviewConfig) -> ReportInput {
            ReportInput(config: config, transcript: [TranscriptEntry(speaker: .candidate, text: "Why not one box?", start: 210)],
                        codeTimeline: [], testRuns: [], evidence: [], finalNotebook: nil, phaseTimeline: [], hintLevelGiven: 0,
                        endReason: .completed, elapsed: 900)
        }
        let walk = try LearnSummaryGenerator().request(for: input(Self.config()))
        #expect(walk.system[0].text.hasPrefix("You write the summary a learner reads after a walkthrough"))
        #expect(walk.system[0].text.contains("REFERENCE-DESIGN-TEXT"))
        #expect(walk.jsonSchema == LearnSummary.walkSchema)
        let required = LearnSummary.walkSchema["required"]?.arrayValue?.compactMap(\.stringValue) ?? []
        #expect(required.suffix(2) == ["covered", "questions"])
        var unoutlined = PromptSnapshotTests.walkDossier(Fixtures.designDossier)
        unoutlined.teaching?.lesson = []
        let socratic = try LearnSummaryGenerator().request(for: input(Self.config(unoutlined, style: .socratic)))
        #expect(socratic.jsonSchema == LearnSummary.schema)
        #expect(socratic.system[0].text.hasPrefix("You write the summary a learner reads after a one-to-one learning session"))
        #expect(walk.messages == socratic.messages, "the session is rendered the same way")
    }

    @Test func aBuildTeacherExplainsTheDesignThenTheProject() throws {
        var d = Fixtures.buildWalkDossier
        d.hints = [Hint(level: 1, text: "HINT-TEXT", when: "stuck")]
        d.neverReveal = ["HELD-BACK"]
        d.buildRound?.referenceDesign = "BUILD-CHAPTER-TEXT"
        let p = try TalkerPrompt(config: Self.config(d)).systemPrompt
        #expect(p.hasPrefix("You are Sam, a teacher taking one person through one low-level design problem"))
        #expect(p.contains("[STEP n]") && p.contains("[YOUR_TURN]") && p.contains("# Your turn"))
        #expect(PromptLibrary.placeholders(in: p).isEmpty)
        // Its own outline, numbered for the step tags: the class picture, the written steps, the project, the recap. The written
        // lesson isn't numbered a second time.
        #expect(p.contains("1. The big picture\n   Question: The big picture: what does the question ask of the classes, and where do we start?"))
        #expect(p.contains("2. What does the shelf remember between calls?\n   Question: What does the shelf remember between calls?"))
        #expect(p.contains("4. The code\n   Question: How does the project say it, file by file?"))
        #expect(p.contains("5. Recap\n") && !p.contains("1. Question: What does the shelf"))
        // Every stage open, the chapter, nothing held back.
        #expect(p.contains("every one is on their screen from the start") && p.contains("BUILD-CHAPTER-TEXT"))
        #expect(!p.contains("HINT-TEXT") && !p.contains("HELD-BACK") && !p.contains("Probe question"))
        d.teaching?.lesson = []
        let socratic = try TalkerPrompt(config: Self.config(d, style: .socratic)).systemPrompt
        #expect(socratic.contains("HINT-TEXT") && !socratic.contains("BUILD-CHAPTER-TEXT"), "Socratic with no outline")
    }

    @Test func aBuildWalkthroughsSummaryHasItsOwnPrompt() throws {
        let input = ReportInput(config: Self.config(Fixtures.buildWalkDossier), transcript: [], codeTimeline: [], testRuns: [],
                                evidence: [], finalNotebook: nil, phaseTimeline: [], hintLevelGiven: 0, endReason: .completed, elapsed: 900)
        let request = try LearnSummaryGenerator().request(for: input)
        #expect(request.system[0].text.hasPrefix("You write the summary a learner reads after a walkthrough of a low-level design"))
        #expect(request.system[0].text.contains("4. The code"))
        #expect(request.jsonSchema == LearnSummary.walkSchema)
    }
}
