import Foundation
import Testing
@testable import OpenGrindCore

/// A Codebase Interview: the voice holds a bug's words back until a run passes that bug's tests, never sees
/// a later phase, and asks for a walkthrough after a big paste. The report's numbers are code's.
@Suite("Codebase Interview")
struct CodebaseInterviewTests {
    static let phases = [
        CodebasePhase(id: "fix", title: "Fix the reported bugs", kind: .fix, brief: "Four tests fail. Make them pass."),
        CodebasePhase(id: "build", title: "Work out only what changed", kind: .build, brief: "Recompute only the readers."),
        CodebasePhase(id: "scale", title: "Big sheets", kind: .scale, brief: "Make it finish on big sheets."),
    ]

    static let bug = CodebaseHeldBack.Bug(
        id: "D1", reported: "A cell far along shows the wrong one.", what: "The letters lose a carry.", tests: ["ex1", "zero-k"],
        neverReveal: ["column number"], phase: "fix")

    static let notes = CodebaseDossier(
        orientation: "Show them the files, the tests view and Run.",
        minutes: ["inherited-project": ["intro": 5, "fix": 10, "build": 30, "scale": 10, "wrap-up": 5]],
        probes: ["fix": [.init(ask: "Which test proves the fix?", listen: "The far one.")],
                 "build": [.init(ask: "How many times is the bottom cell worked out?", listen: "Once.")]],
        watch: [.init(id: "big-fix", phase: "fix", trap: "Pastes whole files without reading.", signals: ["big-paste"], probe: "What changed?")],
        wrapUp: "Ask what they would change next.", neverReveal: ["ordering trick"])

    static var dossier: ProblemDossier {
        var d = Fixtures.dossier
        d.statement = "You've joined the team that owns a small engine. Users have reported wrong answers."
        d.neverReveal = ["column number", "ordering trick"]
        d.codebaseRound = CodebaseRoundNotes(
            format: .inheritedProject, phases: phases, explain: [], dossier: notes, bugs: [bug], explainKeys: [],
            reference: "=== sheet.py ===\nREFERENCE_LINE\n", chapter: "CHAPTER_TEXT")
        d.codebaseRound?.start = "=== sheet.py ===\nstart\n"
        d.timePlan = d.codebaseRound!.timePlan
        return d
    }

    @Test func theDossierIsACodebaseRoundWithAnHourPlannedFromItsMinutes() {
        let d = Self.dossier
        #expect(d.format == .codebase)
        #expect(d.timePlan.total == 60)
        #expect(d.timePlan.coding == 50)
    }

    @Test func theVoicesPromptHoldsNoBugWordNoLaterPhaseNoReferenceAndNoGoodAnswer() throws {
        let config = InterviewConfig(dossier: Self.dossier, durationMinutes: 60, mode: .text, strictness: .standard)
        let talker = try TalkerPrompt(config: config).systemPrompt
        for held in ["column number", "ordering trick", "The letters lose a carry", "Work out only what changed", "Big sheets",
                     "REFERENCE_LINE", "CHAPTER_TEXT", "The far one", "Once."] {
            #expect(!talker.contains(held), "the talker's prompt holds \(held)")
        }
        #expect(talker.contains("Show them the files"))
        #expect(talker.contains("the assistant's chat beside it"))
        let thinker = try ThinkerSession(config: config).systemPrompt
        #expect(thinker.contains("column number"))
        #expect(thinker.contains("Big sheets"))
    }

    @Test func onYourOwnHasNoAssistantInTheVoicesPrompt() throws {
        var d = Self.dossier
        d.codebaseRound?.format = .onYourOwn
        let talker = try TalkerPrompt(config: InterviewConfig(dossier: d, durationMinutes: 60, mode: .text, strictness: .standard)).systemPrompt
        #expect(!talker.contains("the assistant's chat beside it"))
        #expect(talker.contains("no assistant"))
    }

    @Test func aBugsWordsStayHeldBackUntilARunPassesItsTests() async throws {
        let h = try Harness(mode: .text, durationMinutes: 60, dossier: Self.dossier)
        try await h.startThroughIntro()
        let line = "So what does the column number come to there?"
        let before = await h.engine.filterContext(directives: [])
        #expect(await h.engine.outputFilter.leaks(line, context: before))
        // A run that fails one of the bug's tests finds nothing.
        await h.engine.codebaseRan(Fixtures.passingRun, dossier: Self.dossier, passedPhases: [])
        #expect(await h.engine.outputFilter.leaks(line, context: await h.engine.filterContext(directives: [])))
        await h.engine.codebaseRan(Fixtures.allPassRun, dossier: Self.dossier, passedPhases: ["fix"])
        #expect(await h.engine.codebaseFound == ["D1"])
        #expect(!(await h.engine.outputFilter.leaks(line, context: await h.engine.filterContext(directives: []))))
        // The dossier's own words stay held, through wrap-up too.
        var wrap = await h.engine.filterContext(directives: [])
        wrap.phase = .wrapUp
        #expect(await h.engine.outputFilter.leaks("Did you try the ordering trick?", context: wrap))
    }

    /// The cost fixes of 20 Nov: history keeps each live state short, and the thinker runs on the Codebase floor.
    @Test func historyKeepsShortLiveStatesAndTheThinkerHasItsFloor() async throws {
        let h = try Harness(mode: .text, durationMinutes: 60, dossier: Self.dossier)
        try await h.startThroughIntro()
        let kept = await h.engine.conversation.messages.filter { $0.role == .system }.map(\.text)
        #expect(!kept.isEmpty)
        #expect(kept.allSatisfy { $0.hasPrefix("Live state of that turn, kept short") && !$0.contains("Probes for this phase") })
        #expect(await h.engine.settings.thinkerSchedule.minRunInterval == 90)
    }

    /// Only a Codebase interview keeps short states and has the floor: help, Build, an ordinary and a system design interview don't.
    @Test func everyOtherSessionKeepsWholeStatesAndNoFloor() async throws {
        for dossier in [Fixtures.dossier, Fixtures.buildDossier(), Fixtures.designDossier] {
            let h = try Harness(mode: .text, dossier: dossier)
            try await h.startThroughIntro()
            let kept = await h.engine.conversation.messages.filter { $0.role == .system }.map(\.text)
            #expect(!kept.isEmpty && kept.allSatisfy { $0.hasPrefix("Live state for this turn only") }, "\(dossier.format)")
            #expect(await h.engine.settings.thinkerSchedule.minRunInterval == 0)
        }
        let helped = try CodebaseHelpTests.harness()
        await helped.engine.start()
        try await eventually("a committed line") { await helped.engine.conversation.messages.contains { $0.role == .system } }
        let kept = await helped.engine.conversation.messages.filter { $0.role == .system }.map(\.text)
        #expect(kept.allSatisfy { $0.hasPrefix("Live state for this turn only") })
        #expect(await helped.engine.settings.thinkerSchedule.minRunInterval == 0)
    }

    /// The short form keeps the open phases' titles and never a bug's words, a later phase, a probe or a brief.
    @Test func theShortFormHoldsNoBugWordsAndNoLaterPhase() async throws {
        let h = try Harness(mode: .text, durationMinutes: 60, dossier: Self.dossier)
        try await h.startThroughIntro()
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 1, at: 1_000, action: .open(file: "sheet.py")))
        await h.engine.codebaseRan(Fixtures.passingRun, dossier: Self.dossier, passedPhases: [])
        let short = await h.engine.turnState(directives: []).renderForHistory()
        #expect(short.contains("Open on their screen: Fix the reported bugs (fix)"))
        for held in ["column number", "ordering trick", "The letters lose a carry", "Work out only what changed", "Big sheets",
                     "Which test proves the fix?", "Four tests fail", "Pastes whole files", "D1"] {
            #expect(!short.contains(held), "\(held)")
        }
    }

    /// A big paste while the floor holds the thinker back still sets the walkthrough at once, before any thinker run.
    @Test func aBigPasteDuringTheFloorAsksForTheWalkthroughBeforeTheThinkerRuns() async throws {
        let h = try Harness(mode: .text, durationMinutes: 60, thinkerEnabled: true, dossier: Self.dossier)
        try await h.startThroughIntro()
        await h.engine.codebaseRan(Fixtures.passingRun, dossier: Self.dossier, passedPhases: [])
        try await eventually("the run's thinker call") { h.thinker.requests.count >= 1 }
        try await h.advance(by: 5)
        let before = h.thinker.requests.count
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 2, at: 6_000, action: .prompt(model: .fast, words: 4)), prompt: "Fix it all")
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 3, at: 7_000, action: .reply(prompt: 2, lines: 40, codeLines: 30)))
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 4, at: 8_000, action: .paste(file: "sheet.py", lines: 30, reply: 3)))
        #expect(await h.engine.pendingDirectives.contains(.walkThroughPaste(lines: 30, file: "sheet.py")))
        #expect(h.thinker.requests.count == before)
        try await h.advance(by: 10, step: 1)
        #expect(h.thinker.requests.count == before, "the floor holds the thinker")
    }

    /// Wrap-up comes on the clock while the floor holds a thinker request back.
    @Test func wrapUpFiresWhileTheFloorWaits() async throws {
        let h = try Harness(mode: .text, durationMinutes: 60, thinkerEnabled: true, dossier: Self.dossier)
        try await h.startThroughIntro()
        let wrapAt = await h.engine.totalSeconds - h.engine.budget(.wrapUp)
        let now = await h.engine.elapsed
        try await h.advance(by: wrapAt - 20 - now, step: 10)
        await h.engine.codebaseRan(Fixtures.passingRun, dossier: Self.dossier, passedPhases: [])
        try await h.advance(by: 2, step: 1)
        let before = h.thinker.requests.count
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 9, at: 3_000_000, action: .prompt(model: .fast, words: 4)), prompt: "Speed it up")
        try await h.advance(by: 30, step: 1)
        #expect(await h.phase() == .wrapUp)
        #expect(h.thinker.requests.count == before, "the floor still holds the prompt's run")
    }

    /// The app's own move to the work was worded by the voice as "Time's moving, so let's get into the code": an order.
    @Test func theTimeWarningBeforeAnyWorkInvitesAndNeverOrders() {
        let text = Directive.timeWarning(left: "20 minutes").text(for: .codebase)
        #expect(text.contains("invitation") && text.contains("not as an order"))
        #expect(text.contains("Say nothing of what to open, run or build"))
        #expect(!text.contains("Mention the time in one short sentence."))
    }

    @Test func aBigPasteOfTheAssistantsCodeAsksForAWalkthroughAndOpensNoLaterPhaseInTheLiveState() async throws {
        let h = try Harness(mode: .text, durationMinutes: 60, dossier: Self.dossier)
        try await h.startThroughIntro()
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 1, at: 1_000, action: .open(file: "sheet.py")))
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 2, at: 2_000, action: .prompt(model: .fast, words: 9)), prompt: "Fix the tokenizer please")
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 3, at: 3_000, action: .reply(prompt: 2, lines: 40, codeLines: 30)))
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 4, at: 4_000, action: .paste(file: "sheet.py", lines: 30, reply: 3)))
        #expect(await h.engine.pendingDirectives.contains(.walkThroughPaste(lines: 30, file: "sheet.py")))
        #expect(await h.engine.phase == .coding)
        let live = await h.engine.codebaseLines(forThinker: false).joined(separator: "\n")
        #expect(live.contains("Which test proves the fix?"))
        #expect(!live.contains("Work out only what changed"))
        #expect(!live.contains("How many times"))
        #expect(!live.contains("The far one"))
        #expect(live.contains("not run yet"))
        // The next phase opens with its line and its brief.
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 5, at: 5_000, action: .phaseOpened(phase: "build")))
        let after = await h.engine.codebaseLines(forThinker: false).joined(separator: "\n")
        #expect(after.contains("How many times"))
        #expect(await h.engine.pendingDirectives.contains { if case .stageOpened = $0 { true } else { false } })
    }

    @Test func theVoiceSeesOnlyTheExamplesOfARun() async throws {
        let h = try Harness(mode: .text, durationMinutes: 60, dossier: Self.dossier)
        try await h.startThroughIntro()
        await h.engine.codebaseRan(Fixtures.passingRun, dossier: Self.dossier, passedPhases: [])
        let shown = await h.engine.codebaseShownRun(await h.engine.latestRun)
        #expect(shown?.cases.map(\.testID) == ["ex1"])
    }

    // MARK: - Measures and the report

    static func attempt(log: [CodebaseAction], pasted: [Int: String] = [:], runs: [CodebaseRunMark] = [], final: String) -> CodebaseAttempt {
        let lines = log.enumerated().map { CodebaseWorkLogLine(id: $0.offset + 1, at: ($0.offset + 1) * 1_000, action: $0.element) }
        return CodebaseAttempt(
            question: "q", format: .inheritedProject, language: .python,
            project: BuildProject(language: .python, files: ["sheet.py": final], entry: "sheet.py"), phasesOpened: ["fix"],
            phasesPassed: [], answers: [:], chat: [], log: lines, pasted: pasted, runs: runs, lastRun: nil, submission: nil, seconds: 60)
    }

    @Test func codeCountsReadingPastesRunsAndBugsFixedWithOrWithoutAsking() {
        let block = (1...16).map { "value_\($0) = compute(\($0))" }.joined(separator: "\n")
        let a = Self.attempt(log: [
            .prompt(model: .fast, words: 12),            // 1: before any file was opened
            .reply(prompt: 1, lines: 20, codeLines: 16), // 2
            .paste(file: "sheet.py", lines: 16, reply: 2), // 3: big, never run before the next prompt
            .prompt(model: .fast, words: 4),             // 4
            .run(phase: "fix", passed: 1, of: 2),        // 5
            .open(file: "sheet.py"),                     // 6
            .edit(file: "sheet.py", added: 1, removed: 1), // 7
            .run(phase: "fix", passed: 2, of: 2),        // 8: fixes D1, no prompt since the run before
        ], pasted: [3: block], runs: [
            CodebaseRunMark(line: 5, phases: ["fix"], passed: ["ex1"], failed: ["zero-k"]),
            CodebaseRunMark(line: 8, phases: ["fix"], passed: ["ex1", "zero-k"], failed: []),
        ], final: block)
        let m = CodebaseMeasures(attempt: a, phases: Self.phases, bugs: [Self.bug], watch: Self.notes.watch, wrongTests: [:], testPhase: ["ex1": "fix", "zero-k": "fix"])
        #expect(m.filesOpenedFirst == 0)
        #expect(m.signals["no-reading"] == [1])
        #expect(m.signals["big-paste"] == [3])
        #expect(m.signals["paste-not-run"] == [3])
        #expect(m.signals["pasted-unchanged"] == [3])
        #expect(m.pastes.first?.kept == 16)
        #expect(m.bugs.first?.fixedAt == 8)
        #expect(m.bugs.first?.withAssistant == false)
        #expect(m.traps.first?.signals == [3])
    }

    @Test func theCodebaseReportHasRoomForThinkingWhateverTheEffort() {
        #expect(CodebaseReportWriter(model: "m", effort: .medium).maxTokens == 32_000)
        #expect(CodebaseReportWriter(model: "m", effort: .xhigh).maxTokens == 64_000, "the API guide's minimum at xhigh and max")
        #expect(CodebaseReportWriter(model: "m", effort: .max).maxTokens == 64_000)
        #expect(CodebaseReportWriter(model: "m", maxTokens: 9_000, effort: .max).maxTokens == 9_000)
    }

    @Test func theReviewReadsEachFailureAsItsCauseNotAsSpeed() {
        var a = Self.attempt(log: [.open(file: "sheet.py"), .run(phase: "fix", passed: 1, of: 4)], final: "x = 1\n")
        a.log[1].failed = CodebaseFailures(counts: [.wrong: 2, .slow: 1])
        let question = CodebaseQuestion(
            id: "q", title: "Q", summary: "", difficulty: .medium, track: "projects", topic: "engines", statement: "Brief.",
            formats: [.inheritedProject], phases: Self.phases, start: [.python: BuildProject(language: .python, files: ["sheet.py": ""], entry: "sheet.py")],
            explain: [], methodPhases: [:], dossier: Fixtures.dossier, testsMissing: false)
        let input = CodebaseReportInput(kind: .review, question: question, format: .inheritedProject,
                                        heldBack: CodebaseHeldBack(bugs: [Self.bug], explain: [], reference: .init(code: [:], files: [:])), attempt: a)
        let text = CodebaseReportWriter.render(input)
        #expect(text.contains("run (newest phase fix): 1/4 passed; failed: 2 wrong answers, 1 too slow"))
    }

    @Test func theReportKeepsOnlyCitedLinesThatExistAndTheSessionsOwnDimensions() throws {
        let a = Self.attempt(log: [.open(file: "sheet.py"), .run(phase: "fix", passed: 1, of: 2)], final: "x = 1\n")
        let question = CodebaseQuestion(
            id: "q", title: "Q", summary: "", difficulty: .medium, track: "projects", topic: "engines", statement: "Brief.",
            formats: [.inheritedProject, .onYourOwn], phases: Self.phases, start: [.python: BuildProject(language: .python, files: ["sheet.py": ""], entry: "sheet.py")],
            explain: [], methodPhases: [:], dossier: Fixtures.dossier, testsMissing: false)
        let held = CodebaseHeldBack(bugs: [Self.bug], explain: [], reference: .init(code: [:], files: [:]), chapter: nil, dossier: nil, wrong: nil)
        var mine = a
        mine.format = .onYourOwn
        let input = CodebaseReportInput(kind: .interview, question: question, format: .onYourOwn, heldBack: held, attempt: mine)
        #expect(input.dimensions == [.readingTheCode, .problemSolving, .owningTheCode, .communication])
        let reply = CodebaseReportReply(headline: "H", dimensions: [
            .init(dimension: "readingTheCode", score: 7, summary: "S", moments: [.init(line: 1, comment: "opened"), .init(line: 99, comment: "made up")]),
            .init(dimension: "directingTheAssistant", score: 3, summary: "S", moments: []),
        ], explain: nil, nextTime: ["Run after each paste."])
        let report = CodebaseReportWriter.report(reply, for: input)
        // The one judged first; the ones it left out are there, not scored. An Interview's scores are out of 5.
        #expect(report.dimensions.map(\.dimension) == [.readingTheCode, .problemSolving, .owningTheCode, .communication])
        #expect(report.dimensions.first?.score == 5)
        #expect(report.maxScore == 5)
        #expect(report.dimensions.dropFirst().allSatisfy { $0.score == nil })
        #expect(report.dimensions.first?.moments.map(\.line) == [1])
        #expect(report.droppedMoments == 1)
        #expect(report.outcome.map(\.id) == ["fix", "build", "scale"])
        #expect(report.outcome.first?.passed == false)
        #expect(report.strip.marks.map(\.kind) == [.run])
        // Its prompt holds the dimensions and the request holds the key as data.
        let request = try CodebaseReportWriter(model: "m").request(for: input)
        #expect(request.system.first?.text.contains("Owning the code") == true)
        #expect(request.system.first?.text.contains("Directing the assistant (") == false)
    }
}


extension CodebaseInterviewTests {
    @Test func aDimensionWhoseEveryMomentWasDroppedIsNotScoredAndAHugeScoreIsClamped() {
        var a = Self.attempt(log: [.open(file: "sheet.py")], final: "")
        a.runs = nil
        let question = CodebaseQuestion(
            id: "q", title: "Q", summary: "", difficulty: .medium, track: "projects", topic: "engines", statement: "Brief.",
            formats: [.inheritedProject], phases: Self.phases, start: [.python: BuildProject(language: .python, files: ["sheet.py": ""], entry: "sheet.py")],
            explain: [], methodPhases: [:], dossier: Fixtures.dossier, testsMissing: false)
        let input = CodebaseReportInput(kind: .review, question: question, format: .inheritedProject,
                                        heldBack: CodebaseHeldBack(bugs: [Self.bug], explain: [], reference: .init(code: [:], files: [:])), attempt: a)
        let reply = CodebaseReportReply(headline: "You passed all three phases. Nicely read.", dimensions: [
            .init(dimension: "readingTheCode", score: 1e300, summary: "S", moments: [.init(line: 1, comment: "c")]),
            .init(dimension: "problemSolving", score: 3, summary: "S", moments: [.init(line: 42, comment: "made up")]),
        ], explain: nil, nextTime: nil)
        let report = CodebaseReportWriter.report(reply, for: input)
        // A review stays on 4, with no verdict.
        #expect(report.dimensions.first?.score == 4)
        #expect(report.maxScore == 4 && report.scoreScale == nil && report.overall == nil)
        #expect(report.dimensions[1].score == nil)
        #expect(report.headline.hasPrefix("The tests passed 0 of 3 phases."))
        // An attempt saved before runs were kept says nothing about its bugs.
        #expect(report.measures.bugs.isEmpty)
    }

    @Test func aProbeTiedToABugWaitsForItAndATrapForItsSignal() async throws {
        var d = Self.dossier
        d.codebaseRound?.dossier.probes["fix"] = [.init(ask: "Where do AZ and AAA land?", listen: "x", after: "D1"), .init(ask: "Plain probe?", listen: "y")]
        let h = try Harness(mode: .text, durationMinutes: 60, dossier: d)
        try await h.startThroughIntro()
        var live = await h.engine.codebaseLines(forThinker: false).joined(separator: "\n")
        #expect(!live.contains("AZ"))
        #expect(live.contains("Plain probe?"))
        #expect(!live.contains("Pastes whole files"))
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 1, at: 1_000, action: .paste(file: "sheet.py", lines: 30, reply: 9)))
        await h.engine.codebaseRan(Fixtures.allPassRun, dossier: d, passedPhases: ["fix"])
        live = await h.engine.codebaseLines(forThinker: false).joined(separator: "\n")
        #expect(live.contains("AZ"))
        #expect(live.contains("Pastes whole files"))
    }
}


extension CodebaseInterviewTests {
    static func reportInput(kind: CodebaseReportKind) -> CodebaseReportInput {
        let a = Self.attempt(log: [.open(file: "sheet.py"), .run(phase: "fix", passed: 1, of: 2)], final: "x = 1\n")
        let question = CodebaseQuestion(
            id: "q", title: "Q", summary: "", difficulty: .medium, track: "projects", topic: "engines", statement: "Brief.",
            formats: [.inheritedProject], phases: Self.phases, start: [.python: BuildProject(language: .python, files: ["sheet.py": ""], entry: "sheet.py")],
            explain: [], methodPhases: [:], dossier: Fixtures.dossier, testsMissing: false)
        return CodebaseReportInput(kind: kind, question: question, format: .inheritedProject,
                                   heldBack: CodebaseHeldBack(bugs: [Self.bug], explain: [], reference: .init(code: [:], files: [:])), attempt: a)
    }

    static func scored(_ scores: [Double], overall: String?) -> CodebaseReportReply {
        let names = ["readingTheCode", "problemSolving", "directingTheAssistant", "checkingItsWork", "owningTheCode", "communication"]
        return CodebaseReportReply(headline: "H", dimensions: zip(names, scores).map {
            .init(dimension: $0, score: $1, summary: "S", moments: [.init(line: 1, comment: "c")])
        }, explain: nil, nextTime: nil, overall: overall)
    }

    @Test func anInterviewScoresOnFiveAndKeepsTheVerdictItWasGiven() {
        let report = CodebaseReportWriter.report(Self.scored([9, 0, 5, 2, 4, 3], overall: "leanHire"), for: Self.reportInput(kind: .interview))
        #expect(report.scoreScale == 5 && report.maxScore == 5)
        #expect(report.dimensions.compactMap(\.score) == [5, 1, 5, 2, 4, 3])
        #expect(report.overall == .leanHire)
    }

    @Test func anInterviewWithNoVerdictOrABadOneGetsTheMedianOfItsScores() {
        let input = Self.reportInput(kind: .interview)
        // Scores 2, 3, 3, 4, 4, 5: signals leanNoHire, leanHire, leanHire, hire, hire, strongHire; the lower middle is leanHire.
        #expect(CodebaseReportWriter.report(Self.scored([2, 3, 3, 4, 4, 5], overall: nil), for: input).overall == .leanHire)
        #expect(CodebaseReportWriter.report(Self.scored([4, 4, 5, 5, 4, 4], overall: "maybe"), for: input).overall == .hire)
        #expect(CodebaseReportWriter.report(Self.scored([], overall: nil), for: input).overall == nil, "nothing scored, no verdict")
    }

    @Test func theInterviewsSchemaAsksForAVerdictAndTheReviewsDoesNot() {
        func keys(_ kind: CodebaseReportKind) -> [String] {
            guard case .object(let o) = CodebaseReportWriter.schema(for: Self.reportInput(kind: kind)), case .array(let required)? = o["required"] else { return [] }
            return required.compactMap { if case .string(let s) = $0 { s } else { nil } }
        }
        #expect(keys(.interview).contains("overall"))
        #expect(!keys(.review).contains("overall"))
        #expect("\(CodebaseReportWriter.schema(for: Self.reportInput(kind: .interview)))".contains("1 to 5"))
        #expect("\(CodebaseReportWriter.schema(for: Self.reportInput(kind: .review)))".contains("1 to 4"))
        let review = CodebaseReportWriter.report(Self.scored([5, 5, 5, 5], overall: "strongHire"), for: Self.reportInput(kind: .review))
        #expect(review.dimensions.compactMap(\.score).allSatisfy { $0 == 4 } && review.overall == nil && review.maxScore == 4)
    }
}
