import Foundation
import OpenGrindCore

/// What writing a session's report is expected to cost, before it is written: the end screen's
/// choice, the finishing screen under "Always write", and History's "Write report".
///
/// The input side is the report request itself (system prompt, the session rendered as the user
/// message, the report's JSON schema) counted in characters; the output side is a typical length
/// for that input. Both were fitted to measured real reports (docs/mac/modules/session.md §
/// Report cost estimate), so this is an estimate of the order of the bill, not the bill.
public struct ReportCostEstimate: Sendable, Hashable {
    public enum Price: Sendable, Hashable {
        /// List-price dollars: a plausible low, the typical value, a plausible high.
        case dollars(low: Double, typical: Double, high: Double)
        /// A server on this Mac: nothing is billed.
        case onThisMac
        /// The plan pays for it: no figure is shown, since the app never says an amount for the plan.
        case onPlan
        /// No price is known for the model (a custom server elsewhere, a model `Pricing` lacks).
        case unknown
    }

    /// The report model the estimate is for.
    public var choice: RoleModel
    /// The model's name as the catalogue gives it ("Claude Opus 5.5"), else its id.
    public var modelName: String
    /// Estimated prompt tokens: the whole request, uncached.
    public var inputTokens: Int
    /// Estimated output tokens (thinking included), typical.
    public var outputTokens: Int
    public var price: Price
    /// On the plan: what the report or summary uses of it, in the plan's words (`PlanUse.afterLine`). Nil until the app sets it, and
    /// when the server gave no estimate.
    public var planLine: String?

    /// The price in a few words: "about $0.12", "free, runs on your Mac", "price unknown".
    public var short: String {
        switch price {
        case .dollars(_, let typical, _): "about \(Self.dollars(typical))"
        case .onThisMac: "free, runs on your Mac"
        case .onPlan: "uses your plan"
        case .unknown: "price unknown"
        }
    }

    /// The button's words: "Write the report (about $0.12)", "Write the report (free)".
    public func buttonTitle(_ verb: String = "Write the report") -> String {
        switch price {
        case .dollars(_, let typical, _): "\(verb) (about \(Self.dollars(typical)))"
        case .onThisMac: "\(verb) (free)"
        case .onPlan, .unknown: verb
        }
    }

    /// One line on what the estimate is: the model and the range.
    public var detail: String {
        switch price {
        case .dollars(let low, _, let high): "\(modelName) · \(Self.dollars(low))–\(Self.dollars(high))"
        case .onThisMac: "\(modelName) on this Mac"
        case .onPlan: planLine ?? "Uses your plan"
        case .unknown: "\(modelName) · no price known for this model"
        }
    }

    /// "$0.12"; under a cent reads "<$0.01".
    public static func dollars(_ value: Double) -> String {
        if value < 0.005 { return "<$0.01" }
        return String(format: "$%.2f", value)
    }
}

/// Builds `ReportCostEstimate`s. The constants are the fit to measured real reports.
public enum ReportCostEstimator {
    /// Characters per prompt token, fitted to Claude's counts for measured report requests.
    static let charactersPerToken = 2.72
    /// Tokens the provider adds that the request's text doesn't show (the structured-output
    /// instructions around the schema, message framing).
    static let promptOverheadTokens = 500
    /// Output at effort high: about a quarter of the prompt plus a fixed part. Opus 5.5's
    /// reports (thinking included) were 2.6K–5K tokens for 9.4K–18.5K-token prompts.
    static let outputBase = 400.0
    static let outputPerInputToken = 0.25
    /// The spread around the typical output the low and high prices use (the real reports were
    /// within -14% and +15% of the fit).
    static let lowOutputFactor = 0.8
    static let highOutputFactor = 1.3

    /// Prompt tokens for a report request, estimated from its text and schema, plus its
    /// pictures at Claude's rate (`BoardSnapshot.estimatedTokens`).
    public static func promptTokens(of request: ChatRequest) -> Int {
        var characters = request.system.reduce(0) { $0 + $1.text.count }
        characters += request.messages.reduce(0) { $0 + $1.text.count }
        if let schema = request.jsonSchema, let data = try? JSONEncoder().encode(schema) {
            characters += data.count
        }
        let pictures = request.messages.flatMap(\.content).reduce(0) { sum, block in
            guard case .image(let data, _) = block, let size = BoardSnapshot.pngSize(data) else { return sum }
            return sum + BoardSnapshot.estimatedTokens(width: size.width, height: size.height)
        }
        return Int((Double(characters) / charactersPerToken).rounded()) + promptOverheadTokens + pictures
    }

    /// Prompt tokens for writing `input`'s report with `generator`; `images` as the report
    /// model takes them (`ReportGenerator.request(for:images:)`).
    public static func promptTokens(for input: ReportInput, generator: ReportGenerator, images: Bool = true) throws -> Int {
        promptTokens(of: try generator.request(for: input, images: images))
    }

    /// Typical output tokens for a prompt of `inputTokens` at `effort`. Only `high` was measured;
    /// the others scale it by a guess (less thinking at lower effort, more above).
    static func outputTokens(forInput inputTokens: Int, effort: Effort) -> Int {
        let atHigh = outputBase + outputPerInputToken * Double(inputTokens)
        let scale: Double = switch effort {
        case .low: 0.5
        case .medium: 0.75
        case .high: 1
        case .xhigh: 1.5
        case .max: 2
        }
        return Int((atHigh * scale).rounded())
    }

    /// The estimate for a report of `inputTokens` prompt tokens written by `choice`.
    ///
    /// - Parameter provider: where the servers you run are, to tell a custom server on this Mac
    ///   (free) from one elsewhere (unknown).
    public static func estimate(
        inputTokens: Int, choice: RoleModel, provider: ProviderSettings = ProviderSettings(), on date: Date = Date()
    ) -> ReportCostEstimate {
        let output = outputTokens(forInput: inputTokens, effort: choice.effort)
        let name = modelName(choice)
        let price: ReportCostEstimate.Price
        if choice.plan != nil {
            price = .onPlan
        } else if runsOnThisMac(choice.provider, provider) {
            price = .onThisMac
        } else if choice.provider == .custom {
            // A custom server elsewhere may be anything behind any id; its bill isn't ours to guess.
            price = .unknown
        } else if let pricing = Pricing.pricing(for: choice.model, on: date) {
            func cost(_ factor: Double) -> Double {
                pricing.cost(of: Usage(inputTokens: inputTokens, outputTokens: Int(Double(output) * factor)))
            }
            price = .dollars(low: cost(lowOutputFactor), typical: cost(1), high: cost(highOutputFactor))
        } else {
            price = .unknown
        }
        return ReportCostEstimate(choice: choice, modelName: name, inputTokens: inputTokens, outputTokens: output, price: price)
    }

    /// The estimate for writing `input`'s report with the report model in `settings`; nil if the
    /// report prompt can't be built (its template is missing from the bundle).
    /// - Parameter onPlan: the report will be written on the plan (the session ran on it, or "Use my plan" is on): no price is said.
    public static func estimate(for input: ReportInput, settings: OpenGrindSettings, onPlan: Bool = false, on date: Date = Date()) -> ReportCostEstimate? {
        var settings = settings
        if onPlan, settings.models.report.plan == nil {
            settings.models.report.plan = PlanRoute(format: .claude, role: .report)
        }
        let choice = settings.models.report
        let images = ModelCatalog.acceptsImages(provider: choice.provider, model: choice.model)
        // Learn's summary: its own prompt over the same session; the output fit is the report's
        // (unmeasured for summaries, which are shorter, so the estimate leans high).
        let tokens: Int? = input.config.isLearning
            ? (try? settings.reportGenerator()).flatMap { report in
                (try? LearnSummaryGenerator(report)).flatMap { try? promptTokens(of: $0.request(for: input, images: images)) }
            }
            : try? promptTokens(for: input, generator: settings.reportGenerator(), images: images)
        guard let tokens else { return nil }
        return estimate(inputTokens: tokens, choice: settings.models.report, provider: settings.provider, on: date)
    }

    /// "Claude Opus 5.5", "Gemini 4 Argon", or the id for a model the catalogue doesn't know.
    static func modelName(_ choice: RoleModel) -> String {
        guard let known = ModelCatalog.model(choice.model, provider: choice.provider) else { return choice.model }
        return choice.provider == .anthropic ? "Claude \(known.name)" : known.name
    }

    static func runsOnThisMac(_ provider: ModelProvider, _ servers: ProviderSettings) -> Bool {
        switch provider {
        case .ollama, .lmStudio:
            return true
        case .custom:
            guard let host = servers.baseURL(for: .custom)?.host()?.lowercased() else { return false }
            return host == "localhost" || host == "127.0.0.1" || host == "::1" || host == "[::1]" || host.hasSuffix(".localhost")
        default:
            return false
        }
    }
}
