import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// What a real interviewer's screen would never show (⇧⌘D): the thinker's notebook and
/// playbook, per-turn latency, what the ears made of the room, and token usage and cost so far.
struct DebugDrawer: View {
    let model: InterviewModel
    @State private var tab: Tab

    init(model: InterviewModel) {
        self.model = model
        // The snapshot tour opens it on Hearing when it previews what the ears heard.
        _tab = State(initialValue: model.isDemo && model.previewHearing != nil ? .hearing : .notebook)
    }

    enum Tab: String, CaseIterable, Identifiable {
        case notebook = "Notebook", playbook = "Playbook", latency = "Latency", hearing = "Hearing", usage = "Usage"
        var id: String { rawValue }
    }

    var body: some View {
        VStack(spacing: 0) {
            HStack(spacing: 12) {
                ChoiceTrack(options: Tab.allCases, selection: $tab, title: \.rawValue, compact: true)
                    .fixedSize()
                Spacer()
                SectionLabel("Debug drawer · not part of the interview")
                KeyHint("⇧⌘D")
            }
            .padding(.horizontal, 20)
            .padding(.vertical, 8)
            ScrollView {
                Group {
                    switch tab {
                    case .notebook: NotebookView(notebook: model.snapshot.notebook, hintLevel: model.snapshot.hintLevelGiven)
                    case .playbook: PlaybookView(lines: model.snapshot.notebook?.playbook ?? [])
                    case .latency: LatencyView(latest: model.snapshot.latestLatency, summary: model.latencySummary)
                    case .hearing: HearingView(room: model.roomMeasurement, dropped: model.droppedFragments, usesMicrophone: model.usesMicrophone)
                    case .usage: UsageView(cost: model.costSummary, onPlan: model.runsOnPlan)
                    }
                }
                .padding(.horizontal, 20)
                .padding(.vertical, 10)
                .frame(maxWidth: .infinity, alignment: .leading)
            }
        }
        .font(.ui(12.5))
        .foregroundStyle(Palette.label, Palette.label2, Palette.label3)
        .background(Palette.sunken)
    }
}

private struct NotebookView: View {
    let notebook: Notebook?
    let hintLevel: Int

    var body: some View {
        if let notebook {
            Grid(alignment: .topLeading, horizontalSpacing: 14, verticalSpacing: 6) {
                row("Summary", notebook.summary)
                row("Understanding", "\(notebook.understanding.level.rawValue): \(notebook.understanding.evidence)")
                row("Approach", approach(notebook.approach))
                row("Code", codeReview(notebook.codeReview))
                GridRow {
                    Text("Flags").foregroundStyle(.secondary)
                    FlagsView(flags: notebook.flags)
                }
                row("Cut-in", notebook.cutIn.should
                    ? "\(notebook.cutIn.reason.rawValue) (\(percent(notebook.cutIn.confidence))): \(notebook.cutIn.line ?? "")"
                    : "no")
                row("Hint", "given level \(hintLevel)\(notebook.hint.due ? "; due: level \(notebook.hint.nextLevel.map(String.init) ?? "?") “\(notebook.hint.wording ?? "")”" : "")")
                row("Phase", notebook.phaseAdvice.moveTo.map { "move to \($0.displayName): \(notebook.phaseAdvice.reason)" } ?? "stay (\(notebook.phaseAdvice.reason))")
            }
            .textSelection(.enabled)
        } else {
            Text("The thinker hasn't run yet. It runs in the background after each turn.")
                .foregroundStyle(.secondary)
        }
    }

    private func row(_ label: String, _ value: String) -> some View {
        GridRow {
            Text(label).foregroundStyle(.secondary)
            Text(value.isEmpty ? "n/a" : value)
        }
    }

    private func approach(_ a: Notebook.ApproachAssessment) -> String {
        var parts = ["\(a.current) (\(a.correctness.rawValue))"]
        if !a.description.isEmpty { parts.append(a.description) }
        if let time = a.timeComplexity { parts.append("time \(time)") }
        if let space = a.spaceComplexity { parts.append("space \(space)") }
        if !a.concerns.isEmpty { parts.append("concerns: " + a.concerns.joined(separator: "; ")) }
        return parts.joined(separator: " · ")
    }

    private func codeReview(_ review: Notebook.CodeReview) -> String {
        var parts = [review.status.rawValue]
        parts += review.bugs.map { bug in
            "\(bug.severity.rawValue) bug\(bug.line.map { " on line \($0)" } ?? ""): \(bug.description)"
        }
        if !review.missingEdgeCases.isEmpty { parts.append("missing: " + review.missingEdgeCases.joined(separator: ", ")) }
        return parts.joined(separator: " · ")
    }

    private func percent(_ value: Double) -> String { "\(Int((value * 100).rounded()))%" }
}

private struct FlagsView: View {
    let flags: Notebook.Flags

    var body: some View {
        HStack(spacing: 12) {
            flag("misunderstanding", flags.misunderstanding)
            flag("wrong approach", flags.wrongApproach)
            flag("stuck", flags.stuck)
            flag("rambling", flags.rambling)
            flag("off track", flags.offTrack)
        }
    }

    private func flag(_ name: String, _ value: Double) -> some View {
        VStack(alignment: .leading, spacing: 2) {
            Text(name).font(.caption).foregroundStyle(.secondary).lineLimit(1).fixedSize()
            ProgressView(value: min(max(value, 0), 1))
                .tint(value >= 0.7 ? .red : value >= 0.4 ? .orange : .secondary)
                .frame(width: 80)
        }
    }
}

private struct PlaybookView: View {
    let lines: [Notebook.PlaybookLine]

    var body: some View {
        if lines.isEmpty {
            Text("No playbook yet.").foregroundStyle(.secondary)
        } else {
            Grid(alignment: .topLeading, horizontalSpacing: 14, verticalSpacing: 6) {
                ForEach(Array(lines.enumerated()), id: \.offset) { _, line in
                    GridRow {
                        Text("If \(line.condition)").foregroundStyle(.secondary)
                        Text("“\(line.say)”")
                    }
                }
            }
            .textSelection(.enabled)
        }
    }
}

/// The latest reply's stages as a waterfall, and the medians so far.
private struct LatencyView: View {
    let latest: TurnLatency?
    let summary: LatencySummary

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            if let latest {
                let bars = LatencyBar.bars(for: latest)
                let total = max(bars.last.map { $0.start + $0.duration } ?? 0, 0.001)
                Text("Latest turn (\(latest.trigger)\(latest.speculative ? ", speculative" : "")): \(latest.total.map(Format.latency) ?? "not measured")")
                    .font(.headline)
                ForEach(bars) { bar in
                    HStack(spacing: 8) {
                        Text(bar.name)
                            .frame(width: 110, alignment: .trailing)
                            .foregroundStyle(.secondary)
                        GeometryReader { proxy in
                            let width = proxy.size.width
                            RoundedRectangle(cornerRadius: 2)
                                .fill(Palette.brandGradient)
                                .frame(width: max(2, width * bar.duration / total), height: 10)
                                .offset(x: width * bar.start / total)
                        }
                        .frame(height: 12)
                        Text(Format.latency(bar.duration))
                            .font(.caption.monospacedDigit())
                            .frame(width: 64, alignment: .trailing)
                    }
                }
            } else {
                Text("No reply has been timed yet.").foregroundStyle(.secondary)
            }
            Divider()
            HStack(spacing: 18) {
                stat("Replies timed", "\(summary.measuredTurns)")
                stat("Median", summary.medianTotal.map(Format.latency) ?? "n/a")
                stat("p90", summary.p90Total.map(Format.latency) ?? "n/a")
                stat("Worst", summary.worstTotal.map(Format.latency) ?? "n/a")
                stat("To first token", summary.medianTimeToFirstToken.map(Format.latency) ?? "n/a")
                stat("Network baseline", summary.connectionRoundTrip.map(Format.latency) ?? "n/a")
            }
        }
    }

    private func stat(_ label: String, _ value: String) -> some View {
        VStack(alignment: .leading, spacing: 2) {
            Text(label).font(.caption).foregroundStyle(.secondary)
            Text(value).monospacedDigit()
        }
    }
}

struct UsageView: View {
    let cost: CostSummary
    /// On the plan no amount is shown, of money or of tokens, not even a zero: the plan's use is a percentage and nothing else.
    var onPlan = false

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            Grid(alignment: .leading, horizontalSpacing: 16, verticalSpacing: 4) {
                GridRow {
                    ForEach(onPlan ? ["Purpose", "Calls"] : ["Purpose", "Calls", "Input", "Cache read", "Cache write", "Output", "Cost"], id: \.self) {
                        Text($0).font(.caption).foregroundStyle(.secondary)
                    }
                }
                ForEach(cost.lines, id: \.purpose) { line in
                    GridRow {
                        Text(line.purpose.rawValue)
                        Text("\(line.calls)").monospacedDigit()
                        if !onPlan {
                            Text(Format.tokens(line.usage.inputTokens)).monospacedDigit()
                            Text(Format.tokens(line.usage.cacheReadTokens)).monospacedDigit()
                            Text(Format.tokens(line.usage.cacheWriteTokens)).monospacedDigit()
                            Text(Format.tokens(line.usage.outputTokens)).monospacedDigit()
                            Text(Format.cost(line.costUSD)).monospacedDigit()
                        }
                    }
                }
            }
            if onPlan {
                Text("This session runs on your plan.").font(.caption).foregroundStyle(.secondary)
            } else {
                Text("Total \(Format.cost(cost.totalUSD))").font(.headline)
                if !cost.unpricedModels.isEmpty {
                    Text("Not priced (counted as free): \(cost.unpricedModels.joined(separator: ", "))")
                        .font(.caption).foregroundStyle(.secondary)
                }
                Text(CostSummary.caveat).font(.caption).foregroundStyle(.tertiary)
            }
        }
        .textSelection(.enabled)
    }
}
