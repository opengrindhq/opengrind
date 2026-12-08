import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// The assistant's role in settings and on the plan, and a Codebase attempt's records. Every call goes to a
/// recording server: no key is read and nothing is billed.
@Suite("Codebase: the assistant role and records")
struct CodebaseAssistantRoleTests {
    @Test func aSettingsFileFromBeforeTheAssistantGivesItTheTalkersChoice() throws {
        let old: JSONValue = [
            "version": .int(Int64(OpenGrindSettings.currentVersion)),
            "models": [
                "talker": ["provider": "gemini", "model": "gemini-3.5-flash-lite", "effort": "low"],
                "thinker": ["provider": "gemini", "model": "gemini-3.8-flash", "effort": "medium"],
                "report": ["provider": "gemini", "model": "gemini-4-argon", "effort": "high"],
                "teacher": ["provider": "gemini", "model": "gemini-3.8-flash", "effort": "low"],
            ],
        ]
        let settings = try Backfill.decode(OpenGrindSettings.self, from: old)
        #expect(settings.models.assistant == settings.models.talker)
        #expect(settings.models.assistant.provider == .gemini, "no key the person hasn't given")
        #expect(settings.requiredKeys == [.gemini])

        var chosen = OpenGrindSettings()
        chosen.models.assistant = RoleModel(provider: .openai, model: "gpt-6.1-terra", effort: .low)
        let saved = try Backfill.decode(OpenGrindSettings.self, from: JSONDecoder().decode(JSONValue.self, from: JSONEncoder().encode(chosen)))
        #expect(saved.models.assistant.provider == .openai, "a choice made stays")
        #expect(OpenGrindSettings().models.assistant.model == OpenGrindSettings().models.talker.model, "the talker's fast model by default")
    }

    static let roles = #"""
        {"status":"active","used":3,"roles":{
          "talker":{"format":"claude","model":"claude-haiku-5-5","effort":null},
          "thinker":{"format":"claude","model":"claude-sonnet-5-5","effort":"medium"},
          "report":{"format":"claude","model":"claude-opus-5-5","effort":"high"},
          "teacher":{"format":"claude","model":"claude-sonnet-5-5","effort":"low"}
          ASSISTANT}}
        """#

    @Test func thePlansAssistantIsOptional() throws {
        let older = try JSONDecoder().decode(PlanState.self, from: Data(Self.roles.replacingOccurrences(of: "ASSISTANT", with: "").utf8))
        let roles = try #require(older.roles, "an older server's reply still parses")
        #expect(!roles.hasAssistant && !older.rolesUnreadable)
        let newer = try JSONDecoder().decode(PlanState.self, from: Data(Self.roles.replacingOccurrences(
            of: "ASSISTANT", with: #","assistant":{"format":"claude","model":"claude-haiku-5-5","effort":"low"}"#).utf8))
        #expect(newer.roles?.hasAssistant == true)
        let settings = OpenGrindSettings().applying(try #require(newer.roles))
        #expect(settings.models.assistant.plan?.role == .assistant)
    }

    private static let usedUp = SeenReply.json(402, #"{"error":{"code":"used_up","message":"Used up."}}"#)

    private func assistant(_ format: CodebaseFormat, server: RecordingServer) throws -> CodebaseAssistantModels? {
        let state = try JSONDecoder().decode(PlanState.self, from: Data(Self.roles.replacingOccurrences(
            of: "ASSISTANT", with: #","assistant":{"format":"claude","model":"claude-haiku-5-5","effort":"low"}"#).utf8))
        let settings = OpenGrindSettings().applying(try #require(state.roles))
        let plan = PlanAccess(planBase: server.baseURL, session: "sess-1", clientVersion: "mac/1.2.3", urlSession: server.session())
        let keys = APIKeyStore(backend: InMemorySecretBackend([:]), environment: [:])
        return try ChatModelFactory(settings: settings, keys: keys, transport: server.transport(), plan: plan).makeCodebaseAssistant(for: format)
    }

    private func send(_ choice: CodebaseAssistantModels.Choice) async {
        let request = ChatRequest(model: choice.model, system: [SystemBlock("s")], messages: [.user("Hi")], maxTokens: 50, purpose: .assistant)
        do { for try await _ in choice.client.stream(request) {} } catch {}
    }

    @Test func theAssistantsCallsSayRoleAssistantAndStrongIsTheThinkers() async throws {
        let server = RecordingServer(reply: Self.usedUp)
        let models = try #require(try assistant(.inheritedProject, server: server))
        await send(models.fast)
        #expect(server.requests.last?.header("OpenGrind-Role") == "assistant")
        #expect(server.requests.last?.json["model"] as? String == "claude-haiku-5-5")
        await send(try #require(models.strong))
        #expect(server.requests.last?.header("OpenGrind-Role") == "thinker")
        #expect(server.requests.last?.json["model"] as? String == "claude-sonnet-5-5")

        #expect(try assistant(.assessment, server: server)?.strong == nil, "Assessment has one fast model")
        #expect(try assistant(.codeReading, server: server)?.strong == nil, "Code reading has one fast model")
        #expect(try assistant(.onYourOwn, server: server) == nil, "On your own has no assistant")
    }

    @Test func aSessionsModelsNeverIncludeTheAssistant() throws {
        var settings = OpenGrindSettings()
        // An assistant on a provider with no key must not stop an interview from starting.
        settings.models.assistant = RoleModel(provider: .openai, model: "gpt-6.1-terra", effort: .low)
        let keys = APIKeyStore(backend: InMemorySecretBackend([.anthropic: "k"]), environment: [:])
        _ = try ChatModelFactory(settings: settings, keys: keys).makeModels()
    }

    static func page() throws -> Data {
        let page: [String: Any] = [
            "id": "tally", "title": "Tally", "summary": "A word counter.", "difficulty": "easy", "track": "projects", "topic": "tools",
            "domain": "codebase", "statement": "Own the counter.", "formats": ["inherited-project", "assessment", "on-your-own"],
            "signature": ["kind": "class", "name": "Counter", "constructor": [],
                          "methods": [["name": "total", "params": [], "returns": "int", "phase": "fix"]]],
            "compare": ["mode": "exact"], "limits": ["timeMs": 2000],
            "codebase": ["phases": [["id": "fix", "title": "Fix", "kind": "fix", "brief": "Fix it."],
                                    ["id": "build", "title": "Build", "kind": "build", "brief": "Build it."]],
                         "start": ["python": ["entry": "solution.py", "files": ["solution.py": "class Counter:\n    pass\n"]]], "explain": []],
            "tests": ["examples": [["id": "e", "phase": "fix", "args": ["calls": ["Counter", "total"], "inputs": [[], []]], "expected": [NSNull(), 0]]],
                      "hidden": []],
        ]
        return try JSONSerialization.data(withJSONObject: page)
    }

    @Test @MainActor func aCodebaseAttemptIsSavedWithItsFormatAndWorkLog() async throws {
        let question = try CodebasePage.question(page: Self.page())
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: PassingRunner(), clock: ManualClock())
        session.open(file: "solution.py")
        session.edit(file: "solution.py", text: "class Counter:\n    def total(self):\n        return 0\n")
        _ = await session.run()
        #expect(session.attempt().phasesPassed == [], "a run of the round passes no phase on the record")
        _ = await session.finish()
        let temp = TemporaryDirectory("opengrind-codebase")
        let store = SessionStore(paths: OpenGrindPaths(root: temp.url))
        let directory = try store.saveCodebasePractice(session.attempt(), question: question, startedAt: Date(timeIntervalSince1970: 1_800_000_000),
                                                       candidateName: nil, settings: OpenGrindSettings())
        let lines = try String(contentsOf: directory.workLogURL, encoding: .utf8).split(separator: "\n")
        #expect(lines.count == session.log.lines.count && lines.count == 4)
        #expect(directory.readCodebase()?.format == .onYourOwn)
        let entry = try #require(store.history().first)
        #expect(entry.record.codebaseFormat == .onYourOwn && entry.record.buildFormat == nil)
        #expect(entry.practice?.phasesPassed == ["fix"] && entry.practice?.runs == 1)
        #expect(entry.practice?.finalTally == nil, "a verdict on the first phase only isn't the whole attempt")

        let user = UserStore.open(UserStoreConfig(directory: temp.url.appending(path: "user"), schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        UserProgressStore(user: user).indexAttempts(store.history())
        #expect(try user.database?.scalarText("SELECT format FROM attempt") == "on-your-own", "attempt.format is the Codebase format")
    }
}

extension CodebaseAssistantRoleTests {
    /// What you changed needs the project as the room opened it, and History files an Interview under Interview.
    @Test @MainActor func aCodebaseAttemptKeepsItsStartAndAnInterviewCountsAsOne() async throws {
        let question = try CodebasePage.question(page: Self.page())
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: PassingRunner(), clock: ManualClock())
        session.edit(file: "solution.py", text: "class Counter:\n    def total(self):\n        return 0\n")
        let temp = TemporaryDirectory("opengrind-codebase-start")
        let store = SessionStore(paths: OpenGrindPaths(root: temp.url))
        let directory = try store.saveCodebasePractice(session.attempt(), question: question, startedAt: Date(timeIntervalSince1970: 1_800_000_000),
                                                       candidateName: nil, settings: OpenGrindSettings(), interview: true)
        #expect(directory.readStartFiles() == ["solution.py": "class Counter:\n    pass\n"])
        #expect(directory.readProjectFiles()?["solution.py"]?.contains("def total") == true)
        let entry = try #require(store.history().first)
        #expect(entry.record.kind == .practice && entry.kind == .interview)

        let user = UserStore.open(UserStoreConfig(directory: temp.url.appending(path: "user"), schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        UserProgressStore(user: user).indexAttempts(store.history())
        #expect(try user.database?.scalarText("SELECT kind FROM attempt") == "interview")
        // A row indexed before this build said "practice": indexing again corrects it.
        try user.database?.execute("UPDATE attempt SET kind = 'practice'")
        UserProgressStore(user: user).indexAttempts(store.history())
        #expect(try user.database?.scalarText("SELECT kind FROM attempt") == "interview")
        #expect(SessionDirectory(url: temp.url.appending(path: "none")).readStartFiles() == nil, "an older attempt has no start")
    }
}

extension CodebaseAssistantRoleTests {
    /// Every phase open and every run green isn't solved: a run of the round judged no hidden test. Finish's verdict is.
    @Test @MainActor func onlyFinishsVerdictCountsTowardSolved() async throws {
        var object = try #require(try JSONSerialization.jsonObject(with: Self.page()) as? [String: Any])
        var tests = try #require(object["tests"] as? [String: Any])
        let call: [String: Any] = ["calls": ["Counter", "total"], "inputs": [[], []]]
        tests["examples"] = (tests["examples"] as? [Any] ?? []) + [["id": "b", "phase": "build", "args": call, "expected": [NSNull(), 0]]]
        tests["hidden"] = [["id": "h", "phase": "build", "args": call, "expected": [NSNull(), 0]]]
        object["tests"] = tests
        let question = try CodebasePage.question(page: JSONSerialization.data(withJSONObject: object))
        let session = try CodebaseSession(question: question, format: .onYourOwn, language: .python, runner: PassingRunner(), clock: ManualClock())
        _ = await session.run()
        _ = await session.run()
        #expect(session.progress.isComplete)
        let ran = SessionStore.outcome(session.attempt(), question: question, endedAt: Date())
        #expect(ran.finalTally == nil && ran.phasesPassed == [], "runs alone never finish a Codebase attempt")
        _ = await session.finish()
        let judged = SessionStore.outcome(session.attempt(), question: question, endedAt: Date())
        #expect(judged.finalTally?.passedEveryTest == true && judged.finalTally?.hiddenTotal == 1)
        #expect(judged.phasesPassed == ["fix", "build"] && judged.runs == 2, "Finish's judge is no run")
    }

    @Test @MainActor func anAssessmentsVerdictIsItsSubmitAlone() async throws {
        let question = try CodebasePage.question(page: Self.page())
        let session = try CodebaseSession(question: question, format: .assessment, language: .python, runner: PassingRunner(), clock: ManualClock(),
                                          assistant: CodebaseAssistantModels(fast: .init(client: ScriptedChatModel(script: .sequence([])), model: "m")))
        _ = await session.run()
        _ = await session.run()
        #expect(session.progress.isComplete)
        let unsubmitted = SessionStore.outcome(session.attempt(), question: question, endedAt: Date())
        #expect(unsubmitted.lastRun == nil && unsubmitted.finalTally == nil, "runs alone never finish an assessment")
        _ = try await session.submit()
        let submitted = SessionStore.outcome(session.attempt(), question: question, endedAt: Date())
        #expect(submitted.lastSubmit?.passedEveryTest == true && submitted.finalTally != nil)
        var missing = question
        missing.testsMissing = true
        #expect(SessionStore.outcome(session.attempt(), question: missing, endedAt: Date()).finalTally == nil, "nothing counts without the hidden tests")
    }
}

/// Passes every test it is given.
private struct PassingRunner: CodeRunner {
    func availableLanguages() async -> [CodeLanguage] { [.python] }
    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        RunResult(status: .passed, language: language, cases: tests.map {
            CaseResult(testID: $0.id, passed: true, visible: $0.visible, args: $0.args, expected: $0.expected, actual: $0.expected, outcome: .passed)
        }, wallTimeMs: 1)
    }
}
