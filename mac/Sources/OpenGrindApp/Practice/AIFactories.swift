import Foundation
import OpenGrindCore
import OpenGrindSession

/// The only ways the app builds the AI side: an interview's collaborators (whose models are
/// built from them: `SessionServices.models`), the speech stack (models, voices, the
/// interview's microphone), and the setup screen's microphone check.
///
/// Practice must never call any of them. The one exception is a With AI Codebase room's assistant, asked for
/// only by its start sheet; an On your own room never asks. That is enforced by shape (a `PracticeModel` is made
/// from a dossier, a runner and a store, and has nowhere to put a model) and checked by
/// `PracticeNoAITests`, which swaps in factories that fail if called and walks practice from
/// the setup screen to History, and through the hand-over from a live interview.
struct AIFactories {
    /// The collaborators for one interview (chat models, speech, runner, store).
    var sessionServices: @MainActor (AppModel, InterviewSetup) -> SessionServices
    /// The app's one speech stack, made on first use.
    var speechStack: @MainActor (OpenGrindPaths) -> SpeechStack
    /// Opens the setup screen's microphone level meter.
    var openMicrophone: @MainActor (MicrophoneLevelMeter) async -> Void
    /// A With AI Codebase room's assistant, built only when its start sheet's Start is pressed. On your own never
    /// calls it.
    var codebaseAssistant: @MainActor (AppModel, CodebaseFormat) async throws -> CodebaseAssistantModels? = { app, format in
        try await app.makeCodebaseAssistant(for: format)
    }
    /// The model that writes a Codebase Interview's report, or a With AI practice's review when the person asks for it at Finish.
    var codebaseReportModel: @MainActor (AppModel) async throws -> (any ChatModel, RoleModel) = { app in
        try await app.makeCodebaseReportModel()
    }
    /// Where the start sheet's key check asks: nil is each provider's own free request; a test points it at a stub.
    var keyVerifier: APIKeyVerifier?

    static let live = AIFactories(
        sessionServices: { app, setup in app.liveServices(for: setup) },
        speechStack: { SpeechStack(paths: $0) },
        openMicrophone: { await $0.start() })
}
