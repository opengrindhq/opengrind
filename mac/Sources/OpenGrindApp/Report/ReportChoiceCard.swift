import OpenGrindSession
import SwiftUI

/// The end screen's question, where the verdict will go: write the report now, at about this
/// much, or skip it for now. A quiet card, not a dialog: everything else on the page (time per
/// phase, the final code and runs, the transcript) needs no AI and is already
/// below it.
struct ReportChoiceCard: View {
    let interviewer: String
    var learn = false
    let estimate: ReportCostEstimate?
    let write: () -> Void
    let skip: () -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 10) {
                SamOrb(mood: .idle, size: 22)
                SectionLabel(learn ? "Session over · the summary is next" : "Interview over · the report is next")
            }
            Text(learn ? "Write the summary?" : "Write the report?")
                .font(.ui(26, .bold))
                .foregroundStyle(Palette.label)
                .padding(.top, 12)
            Text(learn
                 ? "\(interviewer) reads the session and writes down what to keep: the pattern, the key insight, the mistakes along the way and what to practice next. It takes about a minute, and can be written later from History."
                 : "\(interviewer) reads the transcript, your code and its runs, and gives a verdict with what to work on. It takes about a minute, and can be written later from History.")
                .font(.ui(14))
                .lineSpacing(3)
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: 560, alignment: .leading)
                .padding(.top, 8)
            HStack(spacing: 10) {
                Button(action: write) {
                    Text(estimate?.buttonTitle(learn ? "Write the summary" : "Write the report") ?? (learn ? "Write the summary" : "Write the report"))
                }
                .buttonStyle(.opengrind(.primary, .large))
                .keyboardShortcut(.defaultAction)
                Button("Skip for now", action: skip)
                    .buttonStyle(.opengrind(.ghost, .large))
            }
            .padding(.top, 20)
            if let estimate {
                ReportEstimateLine(estimate: estimate)
                    .padding(.top, 12)
            }
        }
        .padding(24)
        .frame(maxWidth: 680, alignment: .leading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 16, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 16, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
    }
}

/// The model and its likely price, in one quiet mono line: "Claude Opus 5.5 · $0.10–$0.14". On the plan it is the plan's words,
/// set as the note under Start is, so the two read as one family.
struct ReportEstimateLine: View {
    let estimate: ReportCostEstimate

    var body: some View {
        Text(estimate.detail)
            .font(estimate.price == .onPlan ? .ui(12) : .mono(11))
            .foregroundStyle(Palette.label3)
            .textSelection(.enabled)
    }
}
