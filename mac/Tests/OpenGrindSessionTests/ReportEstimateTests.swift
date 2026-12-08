import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

/// The report's cost estimate: tokens × the report model's price, unknown and local prices,
/// and (when asked for) the fit against real reports.
@Suite("Report cost estimate")
struct ReportEstimateTests {
    static let opus = RoleModel(provider: .anthropic, model: "claude-opus-5-5", effort: .high)

    static func input() -> ReportInput {
        ReportInput(
            config: InterviewConfig(dossier: Fixtures.dossier()),
            transcript: [
                TranscriptEntry(speaker: .interviewer, text: "Walk me through your approach.", plannedText: nil, start: 0, end: 2),
                TranscriptEntry(speaker: .candidate, text: "I'd keep the running minimum and the best profit so far.", plannedText: nil, start: 3, end: 8),
            ],
            codeTimeline: [CodeSnapshot(at: 300, code: "def f(prices):\n    return 0\n")],
            testRuns: [TestRunRecord(at: 320, code: "x", result: Fixtures.passingRun)],
            evidence: [], finalNotebook: nil, phaseTimeline: [PhaseMark(phase: .intro, at: 0)], hintLevelGiven: 0,
            endReason: .userEnded, elapsed: 600)
    }

    @Test func isTheTokensTimesTheModelsPrice() throws {
        let estimate = ReportCostEstimator.estimate(inputTokens: 12_000, choice: Self.opus)
        // Output at high: 400 + 12,000 / 4 = 3,400. Opus: $4 in, $20 out per million.
        #expect(estimate.outputTokens == 3_400)
        guard case .dollars(let low, let typical, let high) = estimate.price else {
            Issue.record("Opus has a price")
            return
        }
        #expect(abs(typical - (12_000 * 4 + 3_400 * 20) / 1_000_000) < 1e-9)
        #expect(abs(low - (12_000 * 4 + 2_720 * 20) / 1_000_000) < 1e-9)
        #expect(abs(high - (12_000 * 4 + 4_420 * 20) / 1_000_000) < 1e-9)
        #expect(estimate.modelName == "Claude Opus 5.5")
        #expect(estimate.short == "about $0.12")
        #expect(estimate.buttonTitle() == "Write the report (about $0.12)")
        #expect(estimate.detail == "Claude Opus 5.5 · $0.10–$0.14", "the model and the price, not the tokens behind them")
    }

    @Test func effortScalesTheOutputAndACheaperModelCostsLess() {
        let low = ReportCostEstimator.estimate(inputTokens: 12_000, choice: RoleModel(model: "claude-opus-5-5", effort: .low))
        let max = ReportCostEstimator.estimate(inputTokens: 12_000, choice: RoleModel(model: "claude-opus-5-5", effort: .max))
        #expect(low.outputTokens == 1_700)
        #expect(max.outputTokens == 6_800)
        let sonnet = ReportCostEstimator.estimate(inputTokens: 12_000, choice: RoleModel(model: "claude-sonnet-5-5", effort: .high))
        guard case .dollars(_, let sonnetTypical, _) = sonnet.price,
              case .dollars(_, let opusTypical, _) = ReportCostEstimator.estimate(inputTokens: 12_000, choice: Self.opus).price
        else {
            Issue.record("both are priced")
            return
        }
        #expect(abs(sonnetTypical - opusTypical / 2) < 1e-9, "Sonnet is half Opus's price on both sides")
    }

    @Test func aModelWithoutAPriceSaysSo() {
        let groq = ReportCostEstimator.estimate(
            inputTokens: 12_000, choice: RoleModel(provider: .groq, model: "llama-3.3-70b-versatile", effort: .high))
        #expect(groq.price == .unknown)
        #expect(groq.short == "price unknown")
        #expect(groq.buttonTitle() == "Write the report", "no made-up number on the button")
        #expect(groq.detail.contains("no price known"))

        // A custom server elsewhere is unknown even for an id `Pricing` knows: it may bill anything.
        var servers = ProviderSettings()
        servers.localBaseURL = "https://inference.example.com/v1"
        let custom = ReportCostEstimator.estimate(
            inputTokens: 12_000, choice: RoleModel(provider: .custom, model: "claude-opus-5-5", effort: .high), provider: servers)
        #expect(custom.price == .unknown)
    }

    @Test func aModelOnThisMacIsFree() {
        for provider in [ModelProvider.ollama, .lmStudio] {
            let local = ReportCostEstimator.estimate(inputTokens: 12_000, choice: RoleModel(provider: provider, model: "qwen3:4b", effort: .high))
            #expect(local.price == .onThisMac)
            #expect(local.short == "free, runs on your Mac")
            #expect(local.buttonTitle() == "Write the report (free)")
        }
        // The custom server's default address is this Mac.
        let custom = ReportCostEstimator.estimate(
            inputTokens: 12_000, choice: RoleModel(provider: .custom, model: "mlx-community/Qwen3-4B", effort: .high))
        #expect(custom.price == .onThisMac)
    }

    @Test func promptTokensCountTheWholeRequest() throws {
        let generator = try OpenGrindSettings().reportGenerator()
        let input = Self.input()
        let tokens = try ReportCostEstimator.promptTokens(for: input, generator: generator)
        let request = try generator.request(for: input)
        let text = request.system.map(\.text).joined().count + request.messages.map(\.text).joined().count
        #expect(tokens > text / 4, "the schema and the overhead are counted too")

        var longer = input
        longer.transcript += Array(repeating: input.transcript.last!, count: 40)
        #expect(try ReportCostEstimator.promptTokens(for: longer, generator: generator) > tokens + 500)
    }

    @Test func tinyAmountsDontRoundToZero() {
        #expect(ReportCostEstimate.dollars(0.001) == "<$0.01")
        #expect(ReportCostEstimate.dollars(0.123) == "$0.12")
    }

    /// The fit against real reports. Runs only with `OPENGRIND_REPORT_CALIBRATION` pointing at a
    /// copy of a sessions folder (each session's `report-input.json` and `events.jsonl`); prints
    /// each report's estimated and real tokens and cost. Never pointed at the live folder.
    @Test(.enabled(if: ProcessInfo.processInfo.environment["OPENGRIND_REPORT_CALIBRATION"] != nil))
    func calibrationAgainstRealReports() throws {
        let root = URL(fileURLWithPath: ProcessInfo.processInfo.environment["OPENGRIND_REPORT_CALIBRATION"]!)
        let generator = try OpenGrindSettings().reportGenerator()
        var rows: [String] = []
        var inputErrors: [Double] = []
        var costErrors: [Double] = []
        for directory in try FileManager.default.contentsOfDirectory(at: root, includingPropertiesForKeys: nil).sorted(by: { $0.path < $1.path }) {
            guard let input = try? SessionJSON.read(ReportInput.self, from: directory.appending(path: "report-input.json")),
                  let log = try? String(contentsOf: directory.appending(path: "events.jsonl"), encoding: .utf8)
            else { continue }
            let calls = log.split(separator: "\n").compactMap { line -> (String, Usage)? in
                guard let event = try? JSONDecoder().decode(SessionEvent.self, from: Data(line.utf8)),
                      case .modelCall(let purpose, let model, let usage, _, _, _) = event.kind, purpose == .report
                else { return nil }
                return (model, usage)
            }
            guard let (model, usage) = calls.last else { continue }
            let tokens = try ReportCostEstimator.promptTokens(for: input, generator: generator)
            let estimate = ReportCostEstimator.estimate(inputTokens: tokens, choice: RoleModel(model: model, effort: .high))
            let realInput = usage.inputTokens + usage.cacheReadTokens + usage.cacheWriteTokens
            let realCost = Pricing.cost(of: usage, model: model) ?? 0
            guard case .dollars(let low, let typical, let high) = estimate.price else { continue }
            inputErrors.append(Double(tokens - realInput) / Double(realInput))
            costErrors.append((typical - realCost) / realCost)
            rows.append(String(
                format: "%@  in %d est %d (%+.0f%%)  out %d est %d (%+.0f%%)  cost $%.3f est $%.3f (%+.0f%%) range $%.3f–$%.3f %@",
                directory.lastPathComponent, realInput, tokens, 100 * inputErrors.last!, usage.outputTokens, estimate.outputTokens,
                100 * Double(estimate.outputTokens - usage.outputTokens) / Double(usage.outputTokens), realCost, typical,
                100 * costErrors.last!, low, high, (low...high).contains(realCost) ? "inside" : "OUTSIDE"))
        }
        let meanAbs = { (xs: [Double]) in xs.map(abs).reduce(0, +) / Double(max(xs.count, 1)) }
        print("Report estimate calibration, \(rows.count) reports\n" + rows.joined(separator: "\n")
            + String(format: "\nmean |input error| %.1f%%, mean |cost error| %.1f%%", 100 * meanAbs(inputErrors), 100 * meanAbs(costErrors)))
        #expect(!rows.isEmpty)
    }
}
