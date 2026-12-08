import OpenGrindSession
import SwiftUI

/// Settings → Interview's "Report after each session": ask (the default), always write, or
/// never; one setting for an interview's report and a Learn session's summary. The footer
/// prices a typical report with the report model chosen in Models.
struct ReportPolicySection: View {
    @Binding var policy: ReportPolicy
    let reportModel: RoleModel
    /// "Use my plan" is on: the report runs on the plan, and no price is said.
    var usesPlan = false

    /// A typical report request's prompt: the middle of measured real ones (9.4K–18.5K tokens).
    static let typicalPromptTokens = 12_000

    var body: some View {
        Section {
            LabeledContent {
                ChoiceTrack(options: ReportPolicy.allCases, selection: $policy, title: Self.title, help: Self.help, compact: true)
            } label: {
                Text("Report or summary after each session")
                Text(Self.help(policy))
            }
        } header: {
            Text("Report")
        } footer: {
            Text(footer)
        }
    }

    private var footer: String {
        if usesPlan { return "A report uses your plan. History can write a skipped one later." }
        let estimate = ReportCostEstimator.estimate(inputTokens: Self.typicalPromptTokens, choice: reportModel)
        let price: String = switch estimate.price {
        case .dollars(let low, _, let high):
            "A typical report with \(estimate.modelName) costs \(ReportCostEstimate.dollars(low))–\(ReportCostEstimate.dollars(high))."
        case .onThisMac: "\(estimate.modelName) runs on your Mac, so a report is free."
        case .onPlan: "A report uses your plan."
        case .unknown: "No price is known for \(estimate.modelName)."
        }
        return "\(price) History can write a skipped one later."
    }

    static func title(_ policy: ReportPolicy) -> String {
        switch policy {
        case .ask: "Ask"
        case .always: "Always write"
        case .never: "Never"
        }
    }

    static func help(_ policy: ReportPolicy) -> String {
        switch policy {
        case .ask: "The end screen offers it, with its estimated cost."
        case .always: "Written as the session ends; the end screen shows what it costs."
        case .never: "Not written; write one from the end screen or History."
        }
    }
}
