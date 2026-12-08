import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

@Suite("Interview session")
struct InterviewSessionTests {
    static let intro = "Hi, I'm Sam, thanks for joining. The problem is on your screen now. Any questions before you start?"
    static let answer = "No, the list always has at least one element."

    /// One scripted model plays talker, thinker and report, each from its own queue.
    static func scriptedModels(talker: [String] = [intro, answer]) -> (ChatModels, ScriptedChatModel) {
        let usage = Usage(inputTokens: 1000, outputTokens: 100)
        let scripted = ScriptedChatModel(script: .byPurpose([
            .talker: talker.map { ScriptedChatModel.Response($0, usage: usage) },
            .thinker: [ScriptedChatModel.Response(Fixtures.notebookJSON(), usage: usage)],
            .report: [ScriptedChatModel.Response(Fixtures.reportJSON, usage: usage)],
        ]), exhaustion: .repeatLast)
        return (ChatModels(talker: scripted, thinker: scripted, report: scripted), scripted)
    }

    static func session(
        setup: InterviewSetup, models: ChatModels, root: URL, runner: FakeCodeRunner = FakeCodeRunner()
    ) -> InterviewSession {
        InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: runner, store: SessionStore(root: root)))
    }

    /// For the interviewer, also waits until the line has finished streaming: text mode shows a
    /// line a sentence at a time, and a message sent mid-line cuts it at the sentence reached
    /// (seen once under a loaded full run, where the intro lost its last sentence).
    static func waitForTranscript(_ session: InterviewSession, count: Int, speaker: Speaker) async throws {
        try await eventually("\(count) \(speaker) lines") {
            guard let snapshot = await session.latestSnapshot else { return false }
            let lines = snapshot.transcript.filter { $0.speaker == speaker && !$0.text.isEmpty }
            return lines.count >= count && (speaker != .interviewer || snapshot.interviewer != .speaking)
        }
    }

    @Test func aTextInterviewIsSavedWithItsTranscriptLogAndReport() async throws {
        let temp = TemporaryDirectory()
        let (models, scripted) = Self.scriptedModels()
        let runner = FakeCodeRunner()
        let setup = InterviewSetup(problem: Fixtures.dossier(), language: .python, durationMinutes: 45, mode: .text)
        let session = Self.session(setup: setup, models: models, root: temp.url, runner: runner)
        let states = Collector(session.stateUpdates())

        await session.prepare()
        guard case .ready = await session.state.status else {
            Issue.record("not ready: \(await session.state.status)")
            return
        }
        let preparation = await session.state.preparation
        #expect(preparation.steps.map(\.kind) == [.chatModels, .modelCheck, .connection, .promptCache, .runner], "text mode needs no audio")
        #expect(preparation.isFinished)
        #expect(preparation.warnings.isEmpty)
        #expect(preparation[.connection] == .skipped("The talker has no connection to warm up."))
        #expect(preparation[.runner] == .done("Python 3"))

        try await session.start()
        let snapshots = Collector(session.snapshotUpdates())
        try await Self.waitForTranscript(session, count: 1, speaker: .interviewer)
        try await eventually("the problem is revealed") { await session.latestSnapshot?.problemRevealed == true }

        await session.send("Can the list be empty?")
        try await Self.waitForTranscript(session, count: 2, speaker: .interviewer)
        let code = "def has_pair_with_gap(nums, k):\n    seen = set()\n    return False\n"
        await session.codeChanged(code)
        let run = await session.runTests(code: code)
        #expect(run?.status == .passed)
        #expect(runner.runCodes == [code])
        try await eventually("the thinker answered") { await session.latestSnapshot?.notebook != nil }

        let result = try await session.end()
        #expect(snapshots.elements.isEmpty == false)

        // The result.
        #expect(result.report == Fixtures.checked(in: result.directory))
        #expect(result.report?.dimensions.first?.evidence.map(\.quote) == ["Can the list be empty?"], "a quote that was said stays")
        #expect(result.outcome.overall == .hire)
        #expect(result.outcome.endReason == .userEnded)
        #expect(result.outcome.reportError == nil)
        #expect(result.outcome.lastRun == TestTally(Fixtures.passingRun))
        #expect(result.finalCode == code)
        #expect(result.problem == SessionProblem(id: "pair-gap", title: "Pair With Gap", difficulty: .easy))
        #expect(result.transcript.contains { $0.speaker == .candidate && $0.text == "Can the list be empty?" })
        #expect(result.transcript.contains { $0.speaker == .interviewer && $0.text == Self.answer })
        let purposes = Set(result.outcome.cost.lines.map(\.purpose))
        #expect(purposes.isSuperset(of: [.talker, .thinker, .report]))
        #expect(result.outcome.cost.unpricedModels.isEmpty == false || result.outcome.cost.totalUSD > 0)
        #expect(result.outcome.latency.measuredTurns >= 1, "the typed question's reply was timed")
        guard case .finished(let finished) = await session.state.status else {
            Issue.record("not finished")
            return
        }
        #expect(finished == result)
        #expect(try await session.end() == result, "end() is idempotent")

        // The files.
        let directory = try #require(result.directory)
        #expect(directory.url.deletingLastPathComponent() == temp.url)
        #expect(directory.id.contains("-pair-gap-"))
        let fm = FileManager.default
        for url in [directory.configURL, directory.eventsURL, directory.transcriptURL, directory.notebookURL,
                    directory.reportInputURL, directory.reportURL, directory.outcomeURL] {
            #expect(fm.fileExists(atPath: url.path), "\(url.lastPathComponent)")
        }
        let codeFiles = try fm.contentsOfDirectory(atPath: directory.codeDirectory.path)
        #expect(codeFiles.count >= 1)
        #expect(codeFiles.allSatisfy { $0.hasSuffix(".py") })

        let saved = try SessionStore(root: temp.url).load(id: directory.id)
        #expect(saved.report == Fixtures.checked(in: result.directory))
        #expect(saved.transcript == result.transcript)
        #expect(saved.codeSnapshots.last?.code == code)
        #expect(saved.notebook != nil)
        #expect(saved.reportInput?.config.dossier.title == "Pair With Gap")
        #expect(saved.entry.record.mode == .text)
        #expect(saved.entry.record.voiceUsed == nil)
        #expect(saved.entry.outcome == result.outcome)

        let events = try saved.events()
        let kinds = events.map { String(describing: $0.kind) }
        #expect(kinds.first?.hasPrefix("started") == true)
        #expect(kinds.contains { $0.hasPrefix("ended") })
        #expect(kinds.contains { $0.hasPrefix("testRun") })
        #expect(events.contains {
            if case .modelCall(.report, _, _, _, _, _) = $0.kind { true } else { false }
        }, "the report call is in the log too")

        let history = SessionStore(root: temp.url).history()
        #expect(history.count == 1)
        #expect(history.first?.overall == .hire)
        #expect(history.first?.problem.title == "Pair With Gap")

        // What was sent to the models.
        let reportRequest = try #require(scripted.requests.first { $0.purpose == .report })
        #expect(reportRequest.messages.first?.text.contains("Can the list be empty?") == true)
        #expect(scripted.requests.contains { $0.purpose == .thinker })

        // The state stream keeps only the newest unread state, so short-lived statuses may be
        // skipped; long-lived ones and the last one are always seen.
        let statuses = states.elements.map(\.status)
        #expect(statuses.contains(.running))
        try await eventually("the final state arrives") { states.elements.last?.status == .finished(result) }
    }

    @Test func aRandomInterviewHidesTheProblemUntilTheReport() async throws {
        let temp = TemporaryDirectory()
        let (models, scripted) = Self.scriptedModels()
        let problem = Fixtures.dossier(id: "trapping-rain-water", title: "Trapping Rain Water", difficulty: .hard)
        let session = Self.session(setup: InterviewSetup(problem: problem, mode: .text, isRandom: true), models: models, root: temp.url)

        let hidden = await session.problem
        #expect(hidden.isIdentityHidden)
        #expect(hidden.title == "Mystery problem")
        #expect(hidden.difficulty == .hard, "the difficulty is part of the random filter, so it shows")
        #expect(hidden.statement == problem.statement)
        #expect(hidden.starterCode.contains("def has_pair_with_gap"))

        try await session.start()
        try await Self.waitForTranscript(session, count: 1, speaker: .interviewer)
        let talkerRequest = try #require(scripted.requests.first { $0.purpose == .talker })
        let systemPrompt = talkerRequest.system.map(\.text).joined()
        #expect(!systemPrompt.contains("Trapping Rain Water"), "the interviewer can't name it")
        #expect(systemPrompt.contains(InterviewSetup.hiddenTitle))
        #expect(await session.problem.isIdentityHidden, "still hidden while running")

        let result = try await session.end()
        let revealed = await session.problem
        #expect(!revealed.isIdentityHidden)
        #expect(revealed.title == "Trapping Rain Water")
        #expect(result.problem.title == "Trapping Rain Water")
        let reportRequest = try #require(scripted.requests.first { $0.purpose == .report })
        #expect(reportRequest.system.map(\.text).joined().contains("Trapping Rain Water"), "the report names it")
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        #expect(saved.entry.record.isRandom)
        #expect(saved.reportInput?.config.dossier.title == "Trapping Rain Water")
    }

    @Test func aMissingKeyBlocksPreparationWithAMessage() async throws {
        let temp = TemporaryDirectory()
        let keys = APIKeyStore(backend: InMemorySecretBackend(), environment: [:])
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .factory(keys), runner: FakeCodeRunner(), store: SessionStore(root: temp.url)))
        await session.prepare()
        let state = await session.state
        guard case .blocked(let blocker) = state.status else {
            Issue.record("expected blocked, got \(state.status)")
            return
        }
        #expect(blocker == .missingAPIKey(.anthropic))
        #expect(!blocker.textModeWouldHelp)
        #expect(blocker.commandLineMessage.contains("ANTHROPIC_API_KEY"))
        #expect(state.preparation[.chatModels] == .failed(blocker.message))
        #expect(state.preparation[.runner] == .skipped("Checked once Claude is set up."))
        // The steps after a blocked one say when they'll be checked, by what blocked.
        #expect(InterviewSession.skippedReason(.apiKeyRejected("401")) == "Checked once Claude is set up.")
        #expect(InterviewSession.skippedReason(.missingAPIKey(.gemini)) == "Checked once the key is added.")
        #expect(InterviewSession.skippedReason(.modelConfiguration("no model name")) == "Checked once the model settings are fixed.")
        #expect(InterviewSession.skippedReason(.setupFailed("prompts missing")) == "Not checked.")

        await #expect(throws: SessionError.notReady(.missingAPIKey(.anthropic))) { try await session.start() }
        #expect(SessionStore(root: temp.url).history().isEmpty, "nothing saved for an interview that never started")
        await #expect(throws: SessionError.notStarted) { try await session.end() }
    }

    @Test func aSpokenModeWithoutSpeechOffersTextMode() async throws {
        let (models, _) = Self.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .textInVoiceOut), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: FakeCodeRunner()))
        await session.prepare()
        let state = await session.state
        #expect(state.status == .blocked(.speechUnavailable))
        #expect(SessionBlocker.speechUnavailable.textModeWouldHelp)
        #expect(state.preparation.steps.map(\.kind) == [.chatModels, .modelCheck, .connection, .promptCache, .voice, .phrases, .runner])
    }

    @Test func aMissingToolchainIsOnlyAWarning() async throws {
        let (models, _) = Self.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .java, mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: FakeCodeRunner(languages: [.python])))
        await session.prepare()
        let state = await session.state
        #expect(state.status == .ready)
        #expect(state.preparation.warnings == ["Preparing the code runner: Java isn't installed on this Mac, so running code won't work."])
    }

    @Test func runningUntouchedCodeRunsTheStarter() async throws {
        let (models, _) = Self.scriptedModels()
        let runner = FakeCodeRunner()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: runner))
        #expect(await session.runTests() == nil, "nothing runs before the interview starts")
        try await session.start()
        _ = await session.runTests()
        #expect(runner.runCodes == [await session.problem.starterCode])
        let result = try await session.end(generateReport: false)
        #expect(result.report == nil)
        #expect(result.outcome.reportError == nil)
        #expect(result.directory == nil, "no store, nothing saved")
    }

    @Test func aFailedReportCanBeRetried() async throws {
        let temp = TemporaryDirectory()
        let usage = Usage(inputTokens: 10, outputTokens: 10)
        let scripted = ScriptedChatModel(script: .byPurpose([
            .talker: [.init(Self.intro, usage: usage)],
            .thinker: [.init(Fixtures.notebookJSON())],
            .report: [.failure(ChatModelError.http(status: 529, type: "overloaded_error", message: "Overloaded")),
                      .init(Fixtures.reportJSON, usage: usage)],
        ]), exhaustion: .repeatLast)
        let models = ChatModels(talker: scripted, thinker: scripted, report: scripted)
        let session = Self.session(setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), models: models, root: temp.url)
        try await session.start()
        try await Self.waitForTranscript(session, count: 1, speaker: .interviewer)

        let failed = try await session.end()
        #expect(failed.report == nil)
        #expect(failed.outcome.reportError?.contains("529") == true || failed.outcome.reportError?.contains("Overloaded") == true)
        let directory = try #require(failed.directory)
        #expect(!FileManager.default.fileExists(atPath: directory.reportURL.path))
        #expect(SessionStore(root: temp.url).history().first?.overall == nil)

        let report = try await session.retryReport()
        #expect(report == Fixtures.checked(in: directory))
        guard case .finished(let result) = await session.state.status else {
            Issue.record("not finished")
            return
        }
        #expect(result.report == report)
        #expect(result.outcome.overall == .hire)
        #expect(result.outcome.reportError == nil)
        #expect(FileManager.default.fileExists(atPath: directory.reportURL.path))
        #expect(SessionStore(root: temp.url).history().first?.overall == .hire)
        let reportCalls = try SessionStore(root: temp.url).load(id: directory.id).events().filter {
            if case .modelCall(.report, _, _, _, _, _) = $0.kind { true } else { false }
        }
        #expect(reportCalls.count == 1, "the successful retry is logged after the session log closed")
    }

    @Test func cancellingBeforeStartReleasesTheSession() async throws {
        let (models, _) = Self.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models)))
        await session.prepare()
        await session.cancel()
        #expect(await session.state.status == .cancelled)
        await #expect(throws: SessionError.notReady(nil)) { try await session.start() }
    }

    @Test func mutingIsANoOpWithoutAMicrophone() async throws {
        let (models, _) = Self.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models)))
        try await session.start()
        await session.setMicrophoneMuted(true)
        #expect(await session.state.isMicrophoneMuted == false)
        _ = try await session.end(generateReport: false)
    }
}
