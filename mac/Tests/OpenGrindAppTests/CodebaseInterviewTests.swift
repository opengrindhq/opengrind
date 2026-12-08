import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// A Codebase Interview in the room: the work log reaches the interviewer, what is said reaches the work
/// log, and Finish ends the interview and saves one Codebase attempt marked as an interview.
@MainActor
@Suite("Codebase Interview in the room")
struct CodebaseInterviewRoomTests {
    static func dossier(_ question: CodebaseQuestion) -> ProblemDossier {
        let notes = CodebaseDossier(
            orientation: "Show them the files.", minutes: ["inherited-project": ["intro": 5, "fix": 25, "build": 25, "wrap-up": 5]],
            probes: ["fix": [.init(ask: "Which test shows it?", listen: "The far one.")]], watch: [], wrapUp: "Ask what they would change.")
        let held = CodebaseHeldBack(
            bugs: [.init(id: "D1", reported: nil, what: "A carry is lost.", tests: ["fix-example"], neverReveal: ["carry"], phase: "fix")],
            explain: [], reference: .init(code: [:], files: [:]), chapter: nil,
            dossier: try? JSONValue.parse(JSONEncoder().encode(notes)), wrong: nil)
        return question.interviewDossier(format: .inheritedProject, heldBack: held, language: .python)!
    }

    final class Seen: @unchecked Sendable {
        private let lock = NSLock()
        private var items: [String] = []
        func add(_ s: String) { lock.withLock { items.append(s) } }
        var all: [String] { lock.withLock { items } }
    }

    static func models(_ talkerSaw: Seen) -> ChatModels {
        let talker = ScriptedChatModel(
            script: .handler { request, _ in
                let all = request.messages.flatMap { $0.content.compactMap { if case .text(let t) = $0 { t } else { nil } } }.joined(separator: "\n")
                talkerSaw.add(all)
                return ScriptedChatModel.Response("Before you run that, walk me through it.", usage: Usage(inputTokens: 10, outputTokens: 10))
            },
            pacing: .instant, providerName: "fake-talker")
        let thinker = ScriptedChatModel(
            script: .handler { _, _ in ScriptedChatModel.Response("{}", usage: Usage(inputTokens: 1, outputTokens: 1)) },
            pacing: .instant, providerName: "fake-thinker")
        return ChatModels(talker: talker, thinker: thinker, report: thinker)
    }

    @Test func theWorkLogReachesTheInterviewerAndWhatIsSaidReachesTheWorkLog() async throws {
        let question = Codebase.question()
        let saw = Seen()
        let setup = InterviewSetup(problem: Self.dossier(question), language: .python, durationMinutes: 60, mode: .text, kind: .interview)
        let interview = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(Self.models(saw)), runner: nil, store: nil, baseEngineSettings: DemoInterview.engineSettings))
        await interview.prepare()
        try await interview.start()
        let session = try CodebaseSession(
            question: question, format: .inheritedProject, language: .python, runner: FailingHiddenRunner(), clock: ManualClock(),
            assistant: AppModel.demoAssistant(for: .inheritedProject, pacing: .instant))
        let link = CodebaseInterviewLink(interview: interview, codebase: session)
        session.open(file: "pkg/a.py")
        try await session.ask("What does a.py do?")
        if let block = session.chat.last?.reply.codeBlocks.first {
            session.paste(block, into: "pkg/a.py", text: block)
        }
        link.draft = "I'll start with the failing test."
        link.send()
        // The interviewer's reply reaches the log after the talker has seen the page, so each thing asserted below is waited for.
        try await eventually {
            session.log.lines.contains { if case .say(.candidate, let t) = $0.action { t.contains("failing test") } else { false } }
                && saw.all.contains { $0.contains("failing test") }
                && session.log.lines.contains { if case .say(.interviewer, _) = $0.action { true } else { false } }
        }
        let seen = saw.all.joined(separator: "\n")
        #expect(seen.contains("[opened pkg/a.py]"))
        #expect(seen.contains("asked the assistant"))
        await link.end()
        #expect(link.ended)
    }

    @Test func finishSavesOneCodebaseAttemptMarkedAsAnInterview() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let question = Codebase.question()
        let saw = Seen()
        let setup = InterviewSetup(problem: Self.dossier(question), language: .python, durationMinutes: 60, mode: .text, kind: .interview)
        let interview = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(Self.models(saw)), runner: nil, store: nil, baseEngineSettings: DemoInterview.engineSettings))
        await interview.prepare()
        try await interview.start()
        let session = try CodebaseSession(question: question, format: .inheritedProject, language: .python, runner: FailingHiddenRunner(),
                                          clock: ManualClock(), assistant: AppModel.demoAssistant(for: .inheritedProject, pacing: .instant))
        let link = CodebaseInterviewLink(interview: interview, codebase: session)
        let model = PracticeModel(
            problem: question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: FailingHiddenRunner(),
            store: store, clock: ManualClock(), appIsDark: false, codebase: session, interview: link)
        model.codeSource = { nil }
        model.projectSource = { nil }
        model.codebaseEdited("pkg/a.py", "x = 2\n")
        let id = try #require(await model.finish())
        #expect(link.ended)
        let saved = try store.load(id: id)
        #expect(saved.entry.practice?.codebaseInterview == true)
        #expect(saved.directory.readCodebase()?.format == .inheritedProject)
        #expect(store.history().count == 1)
    }
}

/// The Codebase call's rules (2 Dec): the clock's plan, the step line, the words for who is doing what, where the column is, and the
/// assistant's sight line in an Interview.
@MainActor
@Suite("Codebase call")
struct CodebaseCallTests {
    static let steps = [
        CodebaseCallPlan.Step(title: "Intro", minutes: 5), CodebaseCallPlan.Step(title: "Explain", minutes: 10),
        CodebaseCallPlan.Step(title: "Fix", minutes: 20), CodebaseCallPlan.Step(title: "Wrap-up", minutes: 5),
    ]

    @Test func theStepsAreTheDossiersMinutesForTheFormat() {
        let phases = [
            CodebasePhase(id: "explain", title: "Explain the code", kind: .explain, brief: "Say what it does."),
            CodebasePhase(id: "fix", title: "Fix the answers", kind: .fix, brief: "Two answers are wrong."),
        ]
        let steps = CodebaseCallPlan.steps(phases: phases, minutes: ["intro": 5, "explain": 10, "fix": 20, "wrap-up": 5])
        #expect(steps.map(\.title) == ["Intro", "Explain", "Fix", "Wrap-up"])
        #expect(steps.map(\.minutes) == [5, 10, 20, 5])
        // A minute the dossier leaves out takes the engine's own default, and the intro and wrap-up keep its floors.
        let thin = CodebaseCallPlan.steps(phases: phases, minutes: ["intro": 1, "wrap-up": 1])
        #expect(thin.map(\.minutes) == [2, 10, 10, 3])
        #expect(CodebaseCallPlan.title(of: .speedUp) == "Speed up")
    }

    @Test func theStepFollowsTheEngineAndTheOpenPhases() {
        #expect(CodebaseCallPlan.step(enginePhase: .notStarted, openPhases: 1, phaseCount: 2) == 0)
        #expect(CodebaseCallPlan.step(enginePhase: .intro, openPhases: 1, phaseCount: 2) == 0)
        #expect(CodebaseCallPlan.step(enginePhase: .clarify, openPhases: 2, phaseCount: 2) == 2)
        #expect(CodebaseCallPlan.step(enginePhase: .coding, openPhases: 1, phaseCount: 2) == 1)
        #expect(CodebaseCallPlan.step(enginePhase: .coding, openPhases: 2, phaseCount: 2) == 2)
        #expect(CodebaseCallPlan.step(enginePhase: .followUps, openPhases: 1, phaseCount: 2) == 3)
        #expect(CodebaseCallPlan.step(enginePhase: .ended, openPhases: 2, phaseCount: 2) == 3)
    }

    @Test func aStepIsNotedOnceWhenFirstSeen() {
        #expect(CodebaseCallPlan.noting([], step: 0, at: 0) == [0])
        #expect(CodebaseCallPlan.noting([0], step: 0, at: 30) == [0])
        #expect(CodebaseCallPlan.noting([0], step: 2, at: 400) == [0, 400, 400])
    }

    @Test func theBarFillsAsTimePassesAndTheLineSaysWhereTheRoundIs() {
        let plan = CodebaseCallPlan(steps: Self.steps, starts: [0, 300], elapsed: 540)
        #expect(plan.current == 1)
        #expect(plan.stepLine == "Explain · 4 of 10 min")
        #expect(plan.shortStepLine == "Explain · 4/10")
        #expect(!plan.isOver)
        #expect(plan.segments == [
            .init(weight: 5, filled: 1, over: 0), .init(weight: 10, filled: 0.4, over: 0),
            .init(weight: 20, filled: 0, over: 0), .init(weight: 5, filled: 0, over: 0),
        ])
    }

    @Test func aStepPastItsPlanGetsAPaleEndAndSaysSo() {
        // Ten minutes and 59 seconds of a ten-minute step is still on plan.
        let onPlan = CodebaseCallPlan(steps: Self.steps, starts: [0, 300], elapsed: 959)
        #expect(onPlan.stepLine == "Explain · 10 of 10 min")
        #expect(onPlan.segments[1] == .init(weight: 10, filled: 1, over: 0))
        let late = CodebaseCallPlan(steps: Self.steps, starts: [0, 300], elapsed: 1080)
        #expect(late.isOver)
        #expect(late.stepLine == "Explain · 3 min past its 10")
        #expect(late.shortStepLine == "Explain · +3")
        #expect(late.segments[1].filled == 1)
        #expect(abs(late.segments[1].over - 180.0 / 780.0) < 1e-9)
        // A step that ran over keeps its pale end once the round has moved on.
        let after = CodebaseCallPlan(steps: Self.steps, starts: [0, 300, 1080], elapsed: 1200)
        #expect(after.stepLine == "Fix · 2 of 20 min")
        #expect(abs(after.segments[1].over - 180.0 / 780.0) < 1e-9)
        #expect(after.segments[2].filled == 0.1)
    }

    @Test func theCallSaysWhoIsDoingWhat() {
        #expect(CodebaseCallWords.state(.listening, candidateSpeaking: false, muted: false, ended: false) == "listening")
        #expect(CodebaseCallWords.state(.listening, candidateSpeaking: true, muted: false, ended: false) == "hears you")
        #expect(CodebaseCallWords.state(.idle, candidateSpeaking: false, muted: true, ended: false) == "can't hear you")
        #expect(CodebaseCallWords.state(.speaking, candidateSpeaking: false, muted: true, ended: false) == "speaking")
        #expect(CodebaseCallWords.state(.thinking, candidateSpeaking: false, muted: false, ended: false) == "thinking")
        #expect(CodebaseCallWords.state(.speaking, candidateSpeaking: false, muted: false, ended: true) == "ended")
        #expect(CodebaseCallWords.dockLine(name: "Sam", .listening, candidateSpeaking: false, muted: false) == "Sam is listening")
        #expect(CodebaseCallWords.dockLine(name: "Sam", .speaking, candidateSpeaking: true, muted: false) == "Sam hears you")
        #expect(CodebaseCallWords.dockLine(name: "Sam", .speaking, candidateSpeaking: false, muted: true) == "Muted")
        #expect(CodebaseCallWords.mutedLine(name: "Ava") == "You're muted. Ava can't hear you.")
    }

    @Test func theColumnMovesBetweenTheCallAndTheAssistantAndTheCallNeverGoes() {
        // A, the call open, is the default; opening the assistant folds the call to its bar (C).
        #expect(CodebaseColumnState.call.openingAssistant == .assistant)
        #expect(CodebaseColumnState.assistant.openingCall == .both)
        #expect(CodebaseColumnState.both.foldingCall == .assistant)
        #expect(CodebaseColumnState.both.foldingAssistant == .call)
        #expect(CodebaseColumnState.assistant.foldingAssistant == .call)
        #expect(CodebaseColumnState.both.openingAssistant == .both)
        #expect(CodebaseColumnState.call.openingCall == .call)
        #expect(CodebaseColumnState.assistant.onTranscriptKey == .both)
        #expect(CodebaseColumnState.both.onTranscriptKey == .call)
        #expect(CodebaseColumnState.assistant.callIsBar)
        #expect(CodebaseColumnState.call.assistantFolded)
        #expect(CodebaseColumnState.callShare(0.1) == 0.25)
        #expect(CodebaseColumnState.callShare(0.9) == 0.66)
        #expect(CodebaseColumnState.callShare(0.5) == 0.5)
    }

    @Test func theAssistantSaysTheInterviewerSeesWhatIsAskedOfIt() {
        #expect(CodebaseAssistantPanel.sightLine(interviewer: nil) == "It sees the code and what you attach, not runs or test results unless you attach them.")
        #expect(CodebaseAssistantPanel.sightLine(interviewer: "Sam")
            == "Sees the code and what you attach, not runs or test results unless you attach them. Sam sees what you ask here.")
    }
}

/// A Codebase report's skill rows: an Interview's on 5, a review's on 4, each with its change since the last one on this question,
/// its line over the earlier ones, and the work log moments with their pins' numbers.
@Suite("Codebase report rows")
struct CodebaseReportRowsTests {
    static let log = [CodebaseWorkLogLine(id: 1, at: 20_000, action: .open(file: "Zone.java")), CodebaseWorkLogLine(id: 2, at: 90_000, action: .run(phase: "fix", passed: 1, of: 3))]

    static func report(kind: CodebaseReportKind, scores: [Int?]) -> CodebaseReport {
        let attempt = CodebaseAttempt(
            question: "q", format: .inheritedProject, language: .java, project: BuildProject(language: .java, files: [:], entry: "Main.java"),
            phasesOpened: [], phasesPassed: [], answers: [:], chat: [], log: log, lastRun: nil, submission: nil, seconds: 120)
        let dimensions = zip(CodebaseDimension.allCases, scores).map { d, s in
            CodebaseReport.Dimension(dimension: d, score: s, summary: "Sample summary.", moments: [.init(line: 1, comment: "Sample moment.")])
        }
        return CodebaseReport(
            kind: kind, format: .inheritedProject, outcome: [],
            measures: CodebaseMeasures(attempt: attempt, phases: [], bugs: [], watch: [], wrongTests: [:], testPhase: [:]),
            strip: CodebaseStrip(log: log, seconds: 120), headline: "Sample headline.", dimensions: dimensions, explain: [], nextTime: [],
            droppedMoments: 0, overall: kind == .interview ? .leanHire : nil, scoreScale: kind == .interview ? 5 : nil)
    }

    @Test func anInterviewsRowsAreOnFiveWithChangeLineAndMoments() {
        let report = Self.report(kind: .interview, scores: [4, 5, 2, 2, 4, nil])
        let pins = [SessionTimeline.Pin(id: SessionTimeline.pinID(.readingTheCode, 0), number: 3, at: 0.3, text: "x")]
        let earlier = EarlierScores(date: Date(), scores: ["readingTheCode": 3, "problemSolving": 5], overall: .leanNoHire)
        let history = [EarlierScores(date: Date(), scores: ["readingTheCode": 2]), EarlierScores(date: Date(), scores: ["readingTheCode": 3])]
        let rows = CodebaseAttemptReview.skillRows(report, withAI: true, log: Self.log, pins: pins, earlier: earlier, history: history)
        #expect(report.maxScore == 5)
        #expect(rows.map(\.id) == CodebaseDimension.allCases.map(\.rawValue))
        #expect(rows[0].score == 4 && rows[0].change == 1 && rows[0].trend == [2, 3, 4])
        #expect(rows[1].change == 0 && rows[1].trend == [5], "one point draws no line")
        #expect(rows[2].change == nil, "no earlier score for it")
        #expect(rows[5].score == nil && rows[5].trend.isEmpty)
        #expect(rows[0].moments.first?.number == 3)
        #expect(rows[0].moments.first?.caption == "0:20  Opened Zone.java")
        #expect(rows[1].moments.first?.number == nil)
    }

    @Test func aReviewStaysOnFourWithNoVerdict() {
        let review = Self.report(kind: .review, scores: [3, 4, 2, 1, 3])
        #expect(review.maxScore == 4 && review.overall == nil)
        let rows = CodebaseAttemptReview.skillRows(review, withAI: true, log: Self.log, pins: [], earlier: nil, history: [])
        #expect(rows.count == 5, "a review has no communication to judge")
        #expect(rows.allSatisfy { $0.change == nil })
    }
}
