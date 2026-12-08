import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Help in a Codebase room: On your own Practice offers Ask Sam and no With AI format or Interview does;
/// the teacher joins the room at the right, hears the work, keeps its lines out of the attempt's work log, and its session is saved
/// as help, so the attempt counts as with help.
@MainActor
@Suite("Codebase help in the room")
struct CodebaseHelpRoomTests {
    static func helpDossier(_ question: CodebaseQuestion) -> ProblemDossier {
        let notes = CodebaseDossier(
            orientation: "Show them the files.", minutes: ["on-your-own": ["intro": 5, "fix": 25, "build": 25, "wrap-up": 5]],
            probes: ["fix": [.init(ask: "Which test shows it?", listen: "The far one.")]], watch: [], wrapUp: "Ask what they would change.")
        let held = CodebaseHeldBack(
            bugs: [.init(id: "D1", reported: nil, what: "A carry is lost.", tests: ["fix-example"], neverReveal: ["carry"], phase: "fix")],
            explain: [], reference: .init(code: [:], files: [:]), chapter: nil,
            dossier: try? JSONValue.parse(JSONEncoder().encode(notes)), wrong: nil)
        return question.interviewDossier(format: .onYourOwn, heldBack: held, language: .python)!
    }

    @Test func onYourOwnOffersHelpAndNoWithAIFormatOrInterviewDoes() throws {
        var question = Codebase.question()
        question.formats = [.inheritedProject, .codeReading, .assessment, .onYourOwn]
        let round = Self.helpDossier(question)
        for format in CodebaseFormat.allCases where question.formats.contains(format) {
            let session = try CodebaseSession(
                question: question, format: format, language: .python, runner: FailingHiddenRunner(), clock: ManualClock(),
                assistant: format.withAI ? AppModel.demoAssistant(for: format, pacing: .instant) : nil)
            let model = PracticeModel(
                problem: question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: FailingHiddenRunner(),
                store: nil, clock: ManualClock(), appIsDark: false, codebase: session)
            #expect(!model.acceptsHelp, "\(format.rawValue): nothing to teach from until the notes are loaded")
            model.codebase?.helpRound = round
            #expect(model.acceptsHelp == (format == .onYourOwn), "\(format.rawValue)")
            model.close()
        }
    }

    /// An On your own Interview has its interviewer already: no Ask Sam, whatever the notes.
    @Test func anInterviewOffersNoHelp() async throws {
        let question = Codebase.question()
        let setup = InterviewSetup(problem: CodebaseInterviewRoomTests.dossier(question), language: .python, durationMinutes: 60, mode: .text, kind: .interview)
        let interview = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(CodebaseInterviewRoomTests.models(CodebaseInterviewRoomTests.Seen())), runner: nil,
                                      store: nil, baseEngineSettings: DemoInterview.engineSettings))
        await interview.prepare()
        try await interview.start()
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: FailingHiddenRunner(), clock: ManualClock())
        let model = PracticeModel(
            problem: question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: FailingHiddenRunner(),
            store: nil, clock: ManualClock(), appIsDark: false, codebase: session, interview: CodebaseInterviewLink(interview: interview, codebase: session))
        model.codebase?.helpRound = Self.helpDossier(question)
        #expect(model.helpDossier == nil && !model.acceptsHelp)
        await model.codebaseInterview?.end()
        model.close()
    }

    /// A hidden test's string inputs (a simulated help session, 19 Nov: AZ and AAA reached the teacher through the notes) are held
    /// back as the bug's words are: until the learner says them, a run passes the bug, or the ladder's top frees the bug's words.
    @Test func aBugsHiddenInputsAreHeldBackLikeItsWords() throws {
        let question = Codebase.question()
        let notes = CodebaseDossier(
            orientation: "Show them the files.", minutes: ["on-your-own": ["intro": 5, "fix": 25, "build": 25, "wrap-up": 5]],
            probes: [:], watch: [], wrapUp: "Ask what they would change.")
        let held = CodebaseHeldBack(
            bugs: [.init(id: "D1", reported: nil, what: "A carry is lost.", tests: ["fix-column-zz-narrow-edge"], neverReveal: ["carry"], phase: "fix")],
            explain: [], reference: .init(code: [:], files: [:]), chapter: nil,
            dossier: try? JSONValue.parse(JSONEncoder().encode(notes)), wrong: nil)
        let dossier = try #require(question.interviewDossier(format: .onYourOwn, heldBack: held, language: .python))
        let round = try #require(dossier.codebaseRound)
        #expect(round.bugs[0].neverReveal.contains("SECRET") && round.bugs[0].neverReveal.contains("INPUT") && round.bugs[0].neverReveal.contains("carry"))
        #expect(dossier.neverReveal.contains("SECRET"))
        let filter = OutputFilter(dossier: dossier)
        let line = "Try SECRET and tell me what comes back."
        #expect(filter.leaks(line, context: OutputFilter.Context(phase: .coding)))
        #expect(!filter.leaks(line, context: OutputFilter.Context(phase: .coding, candidateText: "I tried SECRET already.")), "theirs first")
        #expect(!filter.leaks("What does the example with 1 give?", context: OutputFilter.Context(phase: .coding)))
        // A bug's inputs the brief names are no secret.
        var briefed = question
        briefed.statement = "The brief says SECRET and INPUT."
        let open = try #require(briefed.interviewDossier(format: .onYourOwn, heldBack: held, language: .python))
        #expect(!(open.codebaseRound?.bugs[0].neverReveal.contains("SECRET") ?? true))
    }

    @Test func helpJoinsTheRoomAndTheAttemptIsSavedWithHelp() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let question = Codebase.question()
        let saw = CodebaseInterviewRoomTests.Seen()
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: FailingHiddenRunner(), clock: ManualClock())
        let model = PracticeModel(
            problem: question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: FailingHiddenRunner(),
            store: store, clock: ManualClock(), appIsDark: false, codebase: session)
        model.codeSource = { nil }
        model.projectSource = { nil }
        model.codebase?.helpRound = Self.helpDossier(question)
        session.open(file: "pkg/a.py")
        model.codebaseEdited("pkg/a.py", "x = 2\n")

        var setup = InterviewSetup(
            problem: try #require(model.helpDossier), language: .python, durationMinutes: 60, mode: .text, kind: .help)
        setup.help = await model.helpSeed(earlier: [], past: [])
        #expect(setup.help?.codebase?.open == ["fix"])
        #expect(setup.help?.codebase?.log.contains { if case .open("pkg/a.py") = $0.action { true } else { false } } == true)
        let help = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(CodebaseInterviewRoomTests.models(saw)), runner: nil, store: store,
                                      baseEngineSettings: DemoInterview.engineSettings))
        await help.prepare()
        try await help.start()
        model.joinCodebaseHelp(CodebaseInterviewLink(interview: help, codebase: session, isHelp: true))
        #expect(!model.acceptsHelp, "help is on")
        let link = try #require(model.codebaseHelp)
        link.draft = "I can't see why the first test fails."
        link.send()
        try await eventually { !link.lines.filter { $0.speaker == .interviewer }.isEmpty }
        #expect(!session.log.lines.contains { if case .say = $0.action { true } else { false } }, "help's lines are its own session's")

        let id = try #require(await model.finish())
        #expect(model.codebaseHelp == nil && link.ended)
        let saved = try store.load(id: id)
        let helpIDs = try #require(saved.entry.practice?.helpSessions)
        #expect(helpIDs.count == 1)
        #expect(saved.entry.practice?.hadHelp == true)
        #expect(try store.load(id: helpIDs[0]).entry.record.kind == .help)
    }

    /// An On your own room with help joined, on `store`; `edit` false leaves only a file opened.
    static func helped(store: SessionStore, edit: Bool = true) async throws -> PracticeModel {
        let question = Codebase.question()
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: FailingHiddenRunner(), clock: ManualClock())
        let model = PracticeModel(
            problem: question.dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: FailingHiddenRunner(),
            store: store, clock: ManualClock(), appIsDark: false, codebase: session)
        model.codeSource = { nil }
        model.projectSource = { nil }
        model.codebase?.helpRound = helpDossier(question)
        session.open(file: "pkg/a.py")
        if edit { model.codebaseEdited("pkg/a.py", "x = 2\n") }
        var setup = InterviewSetup(problem: try #require(model.helpDossier), language: .python, durationMinutes: 60, mode: .text, kind: .help)
        setup.help = await model.helpSeed(earlier: [], past: [])
        let help = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(CodebaseInterviewRoomTests.models(CodebaseInterviewRoomTests.Seen())), runner: nil,
                                      store: store, baseEngineSettings: DemoInterview.engineSettings))
        await help.prepare()
        try await help.start()
        model.joinCodebaseHelp(CodebaseInterviewLink(interview: help, codebase: session, isHelp: true))
        return model
    }

    /// Finish pressed while Turn off help is still ending the session waits for it: the attempt is saved with its help session.
    @Test func finishRightAfterTurnOffKeepsTheHelpSession() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let model = try await Self.helped(store: store)
        let turnOff = Task { await model.endCodebaseHelp() }
        await Task.yield()
        #expect(model.codebaseHelpLive)
        let id = try #require(await model.finish())
        await turnOff.value
        #expect(try store.load(id: id).entry.practice?.helpSessions?.count == 1)
    }

    /// Back with help on, after only opening a file, still asks, and the mark it names is with help; leaving saves both.
    @Test func backWithHelpOnAsksAndSavesWithHelp() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let model = try await Self.helped(store: store, edit: false)
        #expect(model.hasWork, "help on is work")
        guard case .ask = await model.leaveRequest() else { Issue.record("Back with help on didn't ask"); return }
        let id = try #require(await model.finish())
        let saved = try #require(try store.load(id: id).entry.practice)
        #expect(saved.helpSessions?.count == 1)
        // A pass with help is "Solved with help", the same outcome without it "Solved".
        var passed = saved
        passed.lastRun = PracticeRunTally(RunResult(status: .passed, language: .python, cases: [
            CaseResult(testID: "fix-example", passed: true, visible: true, args: [1], expected: "one", actual: "one"),
        ], wallTimeMs: 1), at: 1)
        passed.runEveryTest = true
        #expect(QuestionStatus.of(practice: passed) == .solvedWithHelp)
        passed.helpSessions = nil
        #expect(QuestionStatus.of(practice: passed) == .solved)
    }

    /// A Codebase Interview is kept as a Codebase attempt marked as an interview: History's Interview tab lists it, Practice doesn't.
    @Test func historysInterviewTabListsACodebaseInterview() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let question = Codebase.question()
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: FailingHiddenRunner(), clock: ManualClock())
        session.edit(file: "pkg/a.py", text: "x = 2\n")
        let interview = try store.saveCodebasePractice(
            session.attempt(), question: question, startedAt: Date(), candidateName: nil, settings: OpenGrindSettings(), interview: true)
        let practice = try store.saveCodebasePractice(
            session.attempt(), question: question, startedAt: Date(), candidateName: nil, settings: OpenGrindSettings())
        let entries = store.history()
        let byID = Dictionary(entries.map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        let a = try #require(byID[interview.id]), b = try #require(byID[practice.id])
        #expect(HistoryFilter.interview.matches(a) && !HistoryFilter.practice.matches(a))
        #expect(HistoryFilter.practice.matches(b) && !HistoryFilter.interview.matches(b))
        #expect(HistoryFilter.all.matches(a) && HistoryFilter.all.matches(b))
    }
}
