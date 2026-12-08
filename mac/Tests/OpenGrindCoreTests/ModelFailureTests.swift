import Foundation
import Testing
@testable import OpenGrindCore

/// Sorting failures into kinds, and what the engine does when the talker or the thinker fails
/// after its retries: pause the interview (talker), stop the analysis (thinker), and carry on
/// only when the room retries or switches model. Never a backup model.
@Suite(.serialized) struct ModelFailureTests {
    @Test func errorsAreSortedIntoKinds() {
        func kind(_ error: Error, _ family: ProviderFamily = .unknown) -> ModelFailureKind {
            ModelFailureKind.classify(error, family: family)
        }
        #expect(kind(ChatModelError.missingAPIKey) == .keyRejected)
        #expect(kind(ChatModelError.transport("The request timed out.")) == .temporary)
        #expect(kind(ChatModelError.transport("Could not connect to the server."), .local) == .localServerDown)
        #expect(kind(URLError(.cannotConnectToHost), .local) == .localServerDown)
        #expect(kind(ChatModelError.noCompletion) == .temporary)
        #expect(kind(StructuredReplyError.refused(type: "Notebook")) == .blocked)
        #expect(kind(ChatModelError.http(status: 404, type: nil, message: "generation thread died"), .local) == .localServerDown)
        #expect(kind(ChatModelError.http(status: 400, type: "invalid_request_error", message: "Bad field `foo`.")) == .unknown)
        #expect(kind(ChatModelError.decoding("garbage")) == .unknown)
        // Gemini's per-minute 429 reads like a quota; only the daily one is out of credit.
        let perMinute = ChatModelError.http(status: 429, type: "RESOURCE_EXHAUSTED",
            message: "You exceeded your current quota, please check your plan and billing details. (quota: GenerateRequestsPerMinutePerProjectPerModel-FreeTier)")
        #expect(kind(perMinute, .gemini) == .temporary)
        #expect(kind(perMinute, .openai) == .outOfCredit, "OpenAI uses the same words for insufficient_quota")
        #expect(ProviderFamily(providerName: "anthropic-talker") == .anthropic)
        #expect(ProviderFamily(providerName: "lmStudio-report") == .local)
        #expect(ProviderFamily(providerName: "scripted") == .unknown)
    }

    @Test func aFailureKeepsTheServersWordsForDetails() {
        let failure = ModelFailure(
            ChatModelError.http(status: 402, type: "billing_error", message: "Add a payment method."),
            purpose: .report, providerName: "anthropic-report", model: "claude-opus-5-5")
        #expect(failure.kind == .outOfCredit)
        #expect(failure.family == .anthropic)
        #expect(failure.detail == "HTTP 402 billing_error: Add a payment method.")
    }

    @Test func aFailedThinkerStopsTheAnalysisUntilRetried() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true)
        try await h.startThroughIntro()
        h.thinker.enqueue(.failure(.http(status: 429, type: "rate_limit_error", message: "Slow down")))
        try await h.typed("Can the list be empty?", replies: "No, there's at least one value.")
        try await h.advance(by: 1.25)
        try await eventually("the thinker failure") { await h.snapshot().thinkerFailure != nil }
        let failure = try #require(await h.snapshot().thinkerFailure)
        #expect(failure.kind == .temporary)
        #expect(failure.purpose == .thinker)
        #expect(!(await h.snapshot().isPaused), "the interview goes on")

        let asked = h.thinker.requestCount
        try await h.typed("Can k be negative?", replies: "No, k is at least zero.")
        try await h.advance(by: 3)
        #expect(h.thinker.requestCount == asked, "a stopped analysis isn't asked again by itself")

        await h.engine.retryThinker()
        #expect(await h.snapshot().thinkerFailure == nil)
        try await h.advance(by: 30, step: 0.5)
        try await eventually("the thinker asked again") { h.thinker.requestCount > asked }
        try await eventually("the failure cleared") { await h.snapshot().thinkerFailure == nil }
        // The retried run carries what was said while the analysis was stopped.
        let request = try #require(h.thinker.requests.last)
        #expect(request.messages.map(\.text).joined().contains("Can k be negative?"))
    }

    @Test func aSwitchedTalkerAnswersTheSameTurnWithTheTranscriptKept() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue(.failure(.http(status: 400, type: "invalid_request_error",
            message: "Your credit balance is too low to access the Anthropic API. Please go to Plans & Billing to upgrade or purchase credits.")))
        await h.engine.codeChanged("def solve(nums, k):\n    return 0\n")
        await h.engine.candidateTyped("Can k be zero?")
        try await eventually { await h.snapshot().talkerFailure != nil }
        #expect(await h.snapshot().talkerFailure?.kind == .outOfCredit)

        let other = ScriptedChatModel()
        other.enqueue("Yes. Zero means duplicates.")
        await h.engine.replaceTalker(other, modelID: "gemini-3-flash", effort: .low, thinking: .disabled, maxTokens: 250)
        #expect(await h.snapshot().isPaused, "a switch alone doesn't resume: retry does")
        await h.engine.retryTalker()
        try await eventually { await h.snapshot().transcript.last?.text == "Yes. Zero means duplicates." }
        #expect(other.requests.first?.model == "gemini-3-flash")
        #expect(other.requests.first?.messages.map(\.text).joined().contains("Can k be zero?") == true)
        let input = await h.engine.reportInput()
        #expect(input.transcript.map(\.text).contains("Hi, I'm Sam, thanks for joining. We have about 45 minutes for one problem. It's on your screen now: find two values that differ by k. Any questions before you start?"))
        let code = await h.engine.code
        #expect(code.contains("def solve"), "the code is untouched by the failure and the switch")
    }

    /// One documented-shape error per kind (a local server's needs a local client; its sorting is
    /// in `errorsAreSortedIntoKinds` and the provider tests).
    static let errorPerKind: [(ModelFailureKind, ChatModelError)] = [
        (.temporary, .http(status: 529, type: "overloaded_error", message: "Overloaded")),
        (.outOfCredit, .http(status: 400, type: "invalid_request_error", message: "Your credit balance is too low to access the Anthropic API.")),
        (.modelUnavailable, .http(status: 404, type: "not_found_error", message: "model: claude-haiku-9")),
        (.keyRejected, .http(status: 401, type: "authentication_error", message: "invalid x-api-key")),
        (.tooLarge, .http(status: 413, type: "request_too_large", message: "Request exceeds the maximum allowed number of bytes.")),
        (.blocked, .http(status: 403, type: nil, message: "Your input was flagged for moderation.")),
        (.unknown, .http(status: 400, type: "invalid_request_error", message: "Unexpected field `foo`.")),
    ]

    @Test(arguments: Self.errorPerKind.indices)
    func everyKindPausesTheInterviewAtTheTalker(_ index: Int) async throws {
        let (kind, error) = Self.errorPerKind[index]
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue(.failure(error))
        await h.engine.candidateTyped("Can k be zero?")
        try await eventually { await h.snapshot().talkerFailure != nil }
        #expect(await h.snapshot().talkerFailure?.kind == kind)
        #expect(await h.snapshot().isPaused)
        await h.engine.end()
    }

    @Test(arguments: Self.errorPerKind.indices)
    func everyKindStopsTheAnalysisAtTheThinker(_ index: Int) async throws {
        let (kind, error) = Self.errorPerKind[index]
        let h = try Harness(mode: .text, thinkerEnabled: true)
        try await h.startThroughIntro()
        h.thinker.enqueue(.failure(error))
        try await h.typed("Can the list be empty?", replies: "No, there's at least one value.")
        try await h.advance(by: 1.25)
        try await eventually { await h.snapshot().thinkerFailure != nil }
        #expect(await h.snapshot().thinkerFailure?.kind == kind)
        #expect(!(await h.snapshot().isPaused))
        await h.engine.end()
    }
}
