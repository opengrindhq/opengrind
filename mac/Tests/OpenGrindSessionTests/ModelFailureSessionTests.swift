import Foundation
import OpenGrindCore
import OpenGrindLLM
import Synchronization
import Testing
@testable import OpenGrindSession

/// The check before starting (against fake model lists), the words for each failure, and the
/// session's side of a failure: switching a role's model by the person's choice only, the
/// report's failure kept on the saved outcome, and History writing the report again.
@Suite("Model failures: session")
struct ModelFailureSessionTests {
    // MARK: - The check before starting

    static func checker(_ provider: ModelProvider, host: String) -> ModelAvailabilityChecker {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [StubURLProtocol.self]
        let scheme = provider.usesConfiguredServer ? "http" : "https"
        let base = URL(string: "\(scheme)://\(host)\(provider.usesConfiguredServer || provider == .openai || provider == .groq || provider == .openrouter ? "/v1" : "")")!
        return ModelAvailabilityChecker(baseURLs: [provider: base], session: URLSession(configuration: configuration), cache: ModelListCache())
    }

    static func host() -> String { "models-\(UUID().uuidString.lowercased()).test" }

    @Test func claudesListNamesDatedSnapshotsAndAliasesPass() async throws {
        let host = Self.host()
        StubURLProtocol.register(host: host, path: "/v1/models", status: 200, body: """
            {"data": [{"type": "model", "id": "claude-haiku-5-5-20261001", "display_name": "Claude Haiku 5.5"},
                      {"type": "model", "id": "claude-opus-5-5", "display_name": "Claude Opus 5.5"}], "has_more": false}
            """)
        let checker = Self.checker(.anthropic, host: host)
        let settings = ProviderSettings()
        #expect(await checker.check(RoleModel(model: "claude-haiku-5-5", effort: .low), provider: settings, key: "k") == .available)
        #expect(await checker.check(RoleModel(model: "claude-opus-5-5", effort: .high), provider: settings, key: "k") == .available)
        #expect(await checker.check(RoleModel(model: "claude-haiku-5", effort: .low), provider: settings, key: "k") == .missing(listed: 2),
                "a shorter id isn't a dated snapshot of a longer one")
        #expect(StubURLProtocol.requestedPaths(host: host) == ["/v1/models"], "one listing, cached for every later check")
    }

    @Test func geminiAndOllamaNamesAreMatchedTheirWay() async throws {
        let gemini = Self.host()
        StubURLProtocol.register(host: gemini, path: "/v1beta/models", status: 200, body: """
            {"models": [{"name": "models/gemini-3.8-flash"}, {"name": "models/gemini-3.5-flash-lite"}]}
            """)
        #expect(await Self.checker(.gemini, host: gemini).check(
            RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .low), provider: ProviderSettings(), key: "k") == .available)

        let ollama = Self.host()
        StubURLProtocol.register(host: ollama, path: "/api/tags", status: 200, body: #"{"models": [{"name": "qwen3:latest"}, {"name": "llama3.2:3b"}]}"#)
        let checker = Self.checker(.ollama, host: ollama)
        #expect(await checker.check(RoleModel(provider: .ollama, model: "qwen3", effort: .low), provider: ProviderSettings(), key: nil) == .available)
        #expect(await checker.check(RoleModel(provider: .ollama, model: "qwen3:8b", effort: .low), provider: ProviderSettings(), key: nil) == .missing(listed: 2))
    }

    @Test func aRefusedKeyBlocksAndNoAnswerDoesnt() async throws {
        let host = Self.host()
        StubURLProtocol.register(host: host, path: "/v1/models", status: 401, body: #"{"error": {"message": "Incorrect API key provided.", "code": "invalid_api_key"}}"#)
        let rejected = await Self.checker(.openai, host: host).check(
            RoleModel(provider: .openai, model: "gpt-6-luna", effort: .low), provider: ProviderSettings(), key: "k")
        #expect(rejected == .keyRejected("Incorrect API key provided."))
        #expect(rejected.blocksStart)

        // Nothing answers at this host: the network error is unknown, which never blocks.
        let silent = await Self.checker(.openai, host: Self.host()).check(
            RoleModel(provider: .openai, model: "gpt-6-luna", effort: .low), provider: ProviderSettings(), key: "k")
        guard case .unknown = silent else { Issue.record("expected unknown, got \(silent)"); return }
        #expect(!silent.blocksStart)

        let error = Self.host()
        StubURLProtocol.register(host: error, path: "/v1/models", status: 503, body: "upstream down")
        let busy = await Self.checker(.openai, host: error).check(
            RoleModel(provider: .openai, model: "gpt-6-luna", effort: .low), provider: ProviderSettings(), key: "k")
        #expect(!busy.blocksStart)
    }

    @Test func rolesOnOneProviderShareOneListing() async throws {
        let host = Self.host()
        StubURLProtocol.register(host: host, path: "/v1/models", status: 200, body: #"{"data": [{"id": "claude-haiku-5-5"}, {"id": "claude-sonnet-5-5"}]}"#)
        let checker = Self.checker(.anthropic, host: host)
        let keys = APIKeyStore(backend: InMemorySecretBackend(), environment: [:])
        try keys.setKey("sk-ant-test", for: .anthropic)
        let results = await checker.check([.talker, .thinker, .report], settings: OpenGrindSettings(), keys: keys)
        #expect(results[.talker] == .available)
        #expect(results[.thinker] == .available)
        #expect(results[.report] == .missing(listed: 2), "Opus isn't in this list")
        #expect(StubURLProtocol.requestedPaths(host: host).count == 1)
    }

    @Test func aModelNotListedBlocksTheStartWithTheRole() async throws {
        let (models, _) = InterviewSessionTests.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: FakeCodeRunner(), modelCheck: { _, roles in
                Dictionary(uniqueKeysWithValues: roles.map { ($0, $0 == .talker ? ModelCheckResult.missing(listed: 4) : .available) })
            }))
        await session.prepare()
        let state = await session.state
        guard case .blocked(.modelsUnavailable(let problems)) = state.status else {
            Issue.record("not blocked by the check: \(state.status)")
            return
        }
        #expect(problems.map(\.role) == [.talker])
        #expect(problems[0].message == "Haiku 5.5 (the talker) isn't in Claude's model list for this key. Pick another model.")
        #expect(!SessionBlocker.modelsUnavailable(problems).textModeWouldHelp)
        guard case .failed = state.preparation[.modelCheck] else { Issue.record("step not failed"); return }
    }

    @Test func anUnansweredCheckIsNotedQuietly() async throws {
        let (models, _) = InterviewSessionTests.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: FakeCodeRunner(), modelCheck: { _, roles in
                Dictionary(uniqueKeysWithValues: roles.map { ($0, ModelCheckResult.unknown("The request timed out.")) })
            }))
        await session.prepare()
        #expect(await session.state.status == .ready)
        #expect(await session.state.preparation[.modelCheck] == .done("Not confirmed for talker, thinker, report"))
        #expect(await session.state.preparation.warnings.isEmpty, "no warning gate before the start")
    }

    // MARK: - Words

    @Test func eachKindSaysWhatFailedWhyAndWhatToDo() {
        func text(_ kind: ModelFailureKind, _ provider: String = "anthropic-talker", _ model: String = "claude-haiku-5-5",
                  _ purpose: ChatRequest.Purpose = .talker) -> ModelFailureText {
            ModelFailureText(ModelFailure(purpose: purpose, kind: kind, providerName: provider, model: model, detail: "HTTP 400: x"))
        }
        #expect(text(.outOfCredit).title == "The interviewer stopped answering")
        #expect(text(.outOfCredit).reason == "Claude says this key is out of credit or over its quota.")
        #expect(text(.outOfCredit).advice.contains("Claude Console"))
        #expect(text(.outOfCredit, "openai-thinker", "gpt-6-luna", .thinker).advice.contains("OpenAI platform"))
        #expect(text(.outOfCredit, "openrouter-report", "x", .report).advice.contains("OpenRouter account"))
        #expect(text(.temporary).reason.hasPrefix("Haiku 5.5 on Claude is busy"))
        #expect(text(.modelUnavailable, "ollama-talker", "qwen3:8b").advice.contains("ollama pull qwen3:8b"))
        #expect(text(.localServerDown, "ollama-talker", "qwen3").reason == "Ollama at 127.0.0.1:11434 isn't answering, or has no model loaded.")
        #expect(text(.localServerDown, "lmStudio-talker", "qwen3").advice.contains("LM Studio"))
        #expect(text(.keyRejected, "gemini-report", "gemini-3.8-flash", .report).advice.contains("Settings → Keys"))
        #expect(text(.keyRejected, "custom-talker", "qwen3").advice.contains("Settings → Advanced"), "the custom server's key is with its address")
        #expect(text(.tooLarge).advice.contains("larger context"))
        #expect(text(.blocked).reason.contains("safety filter"))
        for kind in ModelFailureKind.allCases {
            let words = text(kind)
            #expect(!words.reason.contains("HTTP") && !words.advice.contains("{"), "no codes or JSON in the words: \(kind)")
        }
    }

    @Test func aKeyCheckThatIsNeitherYesNorNoIsSaidPlainly() {
        #expect(APIKeyVerifier.plain(status: 429, message: "You exceeded your current quota, please check your plan and billing details.", provider: .openai)
            .hasPrefix("The key works, but OpenAI says the account is out of credit"))
        #expect(APIKeyVerifier.plain(status: 503, message: nil, provider: .groq).hasPrefix("Groq is busy or out of reach"))
    }

    // MARK: - Switching and the report

    @Test func switchingTheTalkerResumesThePausedInterviewOnTheNewModel() async throws {
        let usage = Usage(inputTokens: 10, outputTokens: 10)
        let failing = ScriptedChatModel(script: .byPurpose([
            .talker: [.init(InterviewSessionTests.intro, usage: usage),
                      .failure(ChatModelError.http(status: 429, type: "insufficient_quota", message: "You exceeded your current quota."))],
            .thinker: [.init(Fixtures.notebookJSON())],
            .report: [.init(Fixtures.reportJSON, usage: usage)],
        ]), exhaustion: .repeatLast, providerName: "openai-talker")
        let replacement = ScriptedChatModel(script: .sequence([.init("Yes, it can be empty.", usage: usage)]), exhaustion: .repeatLast)
        let switched = Mutex<[ModelRole]>([])
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(ChatModels(talker: failing, thinker: failing, report: failing)),
                runner: FakeCodeRunner(), modelSwitch: { role, settings in
                    switched.withLock { $0.append(role) }
                    #expect(settings.models[role].model == "gemini-3.8-flash")
                    return replacement
                }))
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        await session.send("Can the list be empty?")
        try await eventually("paused") { await session.latestSnapshot?.talkerFailure != nil }
        #expect(await session.latestSnapshot?.talkerFailure?.kind == .outOfCredit)
        #expect(await session.latestSnapshot?.isPaused == true)
        #expect(switched.withLock { $0 }.isEmpty, "nothing switches by itself")

        try await session.switchModel(.talker, to: RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .low))
        #expect(await session.currentModels.talker.model == "gemini-3.8-flash")
        await session.retryTalker()
        try await eventually("answered") { await session.latestSnapshot?.transcript.last?.text == "Yes, it can be empty." }
        let transcript = await session.latestSnapshot?.transcript.map(\.text) ?? []
        #expect(transcript.contains(InterviewSessionTests.intro))
        #expect(transcript.contains("Can the list be empty?"))
        _ = try await session.end(generateReport: false)
    }

    @Test func aSuppliedSessionWithoutASwitcherSaysSo() async throws {
        let (models, _) = InterviewSessionTests.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models)))
        await #expect(throws: SessionError.cannotSwitchModel) {
            try await session.switchModel(.report, to: RoleModel(model: "claude-sonnet-5-5", effort: .high))
        }
    }

    @Test func aFailedReportIsSavedWithItsKindAndCanBeWrittenWithAnotherModel() async throws {
        let temp = TemporaryDirectory()
        let usage = Usage(inputTokens: 10, outputTokens: 10)
        let scripted = ScriptedChatModel(script: .byPurpose([
            .talker: [.init(InterviewSessionTests.intro, usage: usage)],
            .thinker: [.init(Fixtures.notebookJSON())],
            .report: [.failure(ChatModelError.http(status: 404, type: "not_found_error", message: "model: claude-opus-5-5"))],
        ]), exhaustion: .repeatLast)
        let models = ChatModels(talker: scripted, thinker: scripted, report: scripted)
        let good = ScriptedChatModel(script: .sequence([.init(Fixtures.reportJSON, usage: usage)]), exhaustion: .repeatLast)
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), store: SessionStore(root: temp.url),
                                      modelSwitch: { _, _ in good }))
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let failed = try await session.end()
        #expect(failed.report == nil)
        let failure = try #require(failed.outcome.reportFailure)
        #expect(failure.kind == .modelUnavailable)
        #expect(failure.purpose == .report)
        #expect(failure.model == "claude-opus-5-5")
        // Saved before the report call and kept after it: the transcript and the outcome.
        let directory = try #require(failed.directory)
        let saved = try SessionStore(root: temp.url).load(id: directory.id)
        #expect(saved.entry.outcome?.reportFailure == failure)
        #expect(!saved.transcript.isEmpty)
        #expect(saved.reportInput != nil)

        try await session.switchModel(.report, to: RoleModel(model: "claude-sonnet-5-5", effort: .high))
        let report = try await session.retryReport()
        #expect(report == Fixtures.checked(in: directory))
        #expect(try SessionStore(root: temp.url).load(id: directory.id).entry.outcome?.reportFailure == nil)
    }

    @Test func historysWriteReportSavesWhyItFailed() async throws {
        let temp = TemporaryDirectory()
        let (models, _) = InterviewSessionTests.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), store: SessionStore(root: temp.url)))
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end(generateReport: false)
        let id = try #require(result.directory?.id)
        let store = SessionStore(root: temp.url)
        let overloaded = ScriptedChatModel(script: .sequence([.failure(ChatModelError.http(status: 529, type: "overloaded_error", message: "Overloaded"))]))
        await #expect(throws: (any Error).self) {
            _ = try await store.writeReport(id: id, generator: try OpenGrindSettings().reportGenerator(), model: overloaded,
                                            choice: RoleModel(model: "claude-opus-5-5", effort: .high))
        }
        #expect(try store.load(id: id).entry.outcome?.reportFailure?.kind == .temporary)
    }

    /// Each kind at the report: sorted and saved on the outcome, the rest of the session saved.
    @Test(arguments: [
        (ModelFailureKind.temporary, ChatModelError.http(status: 529, type: "overloaded_error", message: "Overloaded")),
        (.outOfCredit, .http(status: 402, type: "billing_error", message: "Billing problem.")),
        (.modelUnavailable, .http(status: 404, type: "not_found_error", message: "model: claude-opus-5-5")),
        (.keyRejected, .http(status: 401, type: "authentication_error", message: "invalid x-api-key")),
        (.tooLarge, .http(status: 400, type: "invalid_request_error", message: "prompt is too long: 210000 tokens > 200000 maximum")),
        (.blocked, .http(status: 403, type: nil, message: "Your input was flagged for moderation.")),
        (.unknown, .http(status: 400, type: "invalid_request_error", message: "Unexpected field `foo`.")),
    ])
    func everyKindAtTheReportIsSavedOnTheOutcome(_ kind: ModelFailureKind, _ error: ChatModelError) async throws {
        let temp = TemporaryDirectory()
        let scripted = ScriptedChatModel(script: .byPurpose([
            .talker: [.init(InterviewSessionTests.intro)],
            .thinker: [.init(Fixtures.notebookJSON())],
            .report: [.failure(error)],
        ]), exhaustion: .repeatLast)
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
                                      store: SessionStore(root: temp.url)))
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end()
        #expect(result.outcome.reportFailure?.kind == kind)
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory?.id))
        #expect(saved.entry.outcome?.reportFailure?.kind == kind)
        #expect(saved.reportInput != nil, "everything the report needs was saved first")
    }

    /// The start check, per result: only a list without the model, or a refused key, blocks.
    @Test(arguments: [
        (ModelCheckResult.available, false), (.missing(listed: 3), true), (.keyRejected("no"), true),
        (.unknown("The request timed out."), false), (.unknown("HTTP 503"), false),
    ])
    func eachCheckResultBlocksOrNot(_ result: ModelCheckResult, _ blocks: Bool) async throws {
        let (models, _) = InterviewSessionTests.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: FakeCodeRunner(), modelCheck: { _, roles in
                Dictionary(uniqueKeysWithValues: roles.map { ($0, $0 == .thinker ? result : .available) })
            }))
        await session.prepare()
        let blocked: Bool = if case .blocked(.modelsUnavailable) = await session.state.status { true } else { false }
        #expect(blocked == blocks)
    }
}
