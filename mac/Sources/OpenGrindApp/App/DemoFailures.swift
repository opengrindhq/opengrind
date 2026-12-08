import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindLLM
import OpenGrindSession
import Synchronization

/// The demo's failing models, for the snapshot tour's pictures of every failure screen: a
/// blocked start, the paused room, the stopped analysis and the report.
/// The errors are shaped like the providers' documented ones (docs/mac/modules/llm.md § Failures);
/// nothing here is used outside `--demo`, and no real API is called.
enum DemoFailures {
    enum Scenario: Sendable {
        /// Every model works.
        case none
        /// The start check says the talker isn't in Claude's list for the key.
        case blockedStart
        /// The thinker fails at once (a rate limit); the talker after its second line (out of
        /// credit); the report always (a model the key can't use).
        case failingInterview
    }

    static let scenario = Mutex(Scenario.none)

    /// The demo's start check: all available, or the talker missing under `.blockedStart`.
    static let modelCheck: SessionServices.ModelCheck = { _, roles in
        let blocked = scenario.withLock { $0 } == .blockedStart
        return Dictionary(uniqueKeysWithValues: roles.map { role in
            (role, blocked && role == .talker ? ModelCheckResult.missing(listed: 9) : .available)
        })
    }

    /// The demo's models, failing as the scenario says.
    static func models(
        for dossier: ProblemDossier, language: CodeLanguage, learn: Bool = false, board: BoardData? = nil, walkthrough: Bool = false
    ) -> ChatModels {
        let working = DemoInterview.models(for: dossier, language: language, learn: learn, board: board, walkthrough: walkthrough)
        guard scenario.withLock({ $0 }) == .failingInterview else { return working }
        return failing(working)
    }

    /// `working` with the thinker failing at once, the talker after two lines and the report always.
    static func failing(_ working: ChatModels) -> ChatModels {
        ChatModels(
            talker: FailingModel(inner: working.talker, succeeding: 2, error: talkerError, providerName: "anthropic-talker"),
            thinker: FailingModel(inner: working.thinker, succeeding: 0, error: thinkerError, providerName: "anthropic-thinker"),
            report: FailingModel(inner: working.report, succeeding: 0, error: reportError, providerName: "anthropic-report"))
    }

    /// Switch model in the demo: the working scripted model for the role, whatever was picked.
    static func modelSwitch(for dossier: ProblemDossier, language: CodeLanguage, board: BoardData? = nil) -> SessionServices.ModelSwitch {
        { role, settings in
            let working = DemoInterview.models(for: dossier, language: language, board: board)
            let model: any ChatModel = role == .talker ? FreshTalker.make(dossier: dossier, language: language, board: board) : working[role]
            return RenamedModel(inner: model, providerName: "\(settings.models[role].provider.rawValue)-\(role.rawValue)")
        }
    }

    /// Claude's answer when the account has no credit (a 400, not a 402: widely reported,
    /// not in the error table).
    static let talkerError = ChatModelError.http(
        status: 400, type: "invalid_request_error",
        message: "Your credit balance is too low to access the Anthropic API. Please go to Plans & Billing to upgrade or purchase credits.")
    static let thinkerError = ChatModelError.http(
        status: 429, type: "rate_limit_error",
        message: "This request would exceed your organization's rate limit of 50 requests per minute. Please reduce the prompt length or the maximum tokens requested, or try again later.")
    static let reportError = ChatModelError.http(
        status: 404, type: "not_found_error", message: "model: claude-opus-5-5")
}

/// Passes the first `succeeding` calls to `inner`, then fails every call with `error`.
private final class FailingModel: ChatModel, @unchecked Sendable {
    let inner: any ChatModel
    let succeeding: Int
    let error: ChatModelError
    let providerName: String
    private let calls = Mutex(0)

    init(inner: any ChatModel, succeeding: Int, error: ChatModelError, providerName: String) {
        self.inner = inner; self.succeeding = succeeding; self.error = error; self.providerName = providerName
    }

    func acceptsImages(model: String) -> Bool { inner.acceptsImages(model: model) }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        let call = calls.withLock { value in defer { value += 1 }; return value }
        guard call >= succeeding else { return inner.stream(request) }
        let error = error
        return AsyncThrowingStream { continuation in
            Task {
                try? await Task.sleep(for: .milliseconds(400))
                continuation.finish(throwing: error)
            }
        }
    }
}

/// A model under the provider name of what was picked, so the room's notices name it.
private struct RenamedModel: ChatModel {
    let inner: any ChatModel
    let providerName: String
    func acceptsImages(model: String) -> Bool { inner.acceptsImages(model: model) }
    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> { inner.stream(request) }
}

/// The scripted talker after a switch: it carries on from the script's third line.
private enum FreshTalker {
    static func make(dossier: ProblemDossier, language: CodeLanguage, board: BoardData?) -> any ChatModel {
        let counter = Mutex(2)
        return ScriptedChatModel(
            script: .handler { _, _ in
                let index = counter.withLock { value in defer { value += 1 }; return value }
                let lines = DemoInterview.interviewerScript(DemoCues(board: board, learn: false, dossier: dossier))
                return ScriptedChatModel.Response(lines[min(index, lines.count - 1)], usage: Usage(inputTokens: 2_400, outputTokens: 30))
            },
            pacing: .realistic, providerName: "demo-talker")
    }
}
