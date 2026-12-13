import OpenGrindDossier
import SwiftUI

/// A story question's checkpoints at Finish practice (`practice.yaml`): the cases a finished board should pass. The learner ticks
/// the ones their board passes, opens a checkpoint's hints one at a time, reads the step that teaches it, or asks Sam to check the
/// board against them all. Nothing is graded or kept: the ticks last for this visit.
struct DesignChecks: Equatable {
    /// The checkpoints ticked as passing, by id.
    private(set) var ticked: Set<String> = []
    /// How many of a checkpoint's hints are open, by id.
    private(set) var hintsOpen: [String: Int] = [:]

    mutating func toggle(_ id: String) {
        if ticked.contains(id) { ticked.remove(id) } else { ticked.insert(id) }
    }

    /// Opens the checkpoint's next hint, up to its last.
    mutating func nextHint(_ checkpoint: SystemDesignStory.Practice.Checkpoint) {
        hintsOpen[checkpoint.id] = min(hintsOpen[checkpoint.id, default: 0] + 1, checkpoint.hints.count)
    }

    /// The hints open for a checkpoint, gentlest first.
    func hints(_ checkpoint: SystemDesignStory.Practice.Checkpoint) -> [String] {
        Array(checkpoint.hints.prefix(hintsOpen[checkpoint.id, default: 0]))
    }

    /// Whether the checkpoint has a hint not yet open.
    func hasMoreHints(_ checkpoint: SystemDesignStory.Practice.Checkpoint) -> Bool {
        hintsOpen[checkpoint.id, default: 0] < checkpoint.hints.count
    }

    /// The count line: "2 of 5 pass", or a nudge while none is ticked.
    func summary(of checkpoints: [SystemDesignStory.Practice.Checkpoint]) -> String {
        let passing = checkpoints.filter { ticked.contains($0.id) }.count
        return passing == 0 ? "Tick each case your board handles" : "\(passing) of \(checkpoints.count) pass"
    }

    /// The checkpoints as Sam is asked to check them: each case, then what passing looks like.
    static func helpLines(_ checkpoints: [SystemDesignStory.Practice.Checkpoint]) -> [String] {
        checkpoints.map { "\($0.case) Passes when: \($0.passes)" }
    }
}

/// The checkpoints under the finished card.
struct DesignCheckpointsView: View {
    let checkpoints: [SystemDesignStory.Practice.Checkpoint]
    @Binding var checks: DesignChecks
    /// The title of the step a checkpoint's first step names, for its Read link; nil when the page has no such step.
    let stepTitle: (String) -> String?
    let read: (String) -> Void
    /// Ask Sam to check the board against them; nil when help isn't offered here.
    let askSam: (() -> Void)?

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            HStack(alignment: .firstTextBaseline) {
                Text("Check your design").font(.ui(14, .semibold)).foregroundStyle(Palette.label)
                Spacer(minLength: 8)
                Text(checks.summary(of: checkpoints)).font(.ui(12.5)).foregroundStyle(Palette.label2).monospacedDigit()
            }
            VStack(alignment: .leading, spacing: 0) {
                ForEach(Array(checkpoints.enumerated()), id: \.element.id) { i, checkpoint in
                    if i > 0 { Palette.line.frame(height: 1) }
                    row(checkpoint)
                }
            }
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            if let askSam {
                Button(action: askSam) {
                    HStack(spacing: 7) {
                        Image(systemName: "checklist").font(.ui(11))
                        Text("Ask Sam to check my board").lineLimit(1)
                    }
                    .frame(maxWidth: .infinity)
                }
                .buttonStyle(.opengrind(.secondary, .regular))
                .help("Sam looks at your drawing and goes through each case with you")
            }
        }
        .padding(.leading, 18)
        .padding(.trailing, 16)
        .padding(.vertical, 14)
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    private func row(_ checkpoint: SystemDesignStory.Practice.Checkpoint) -> some View {
        let ticked = checks.ticked.contains(checkpoint.id)
        return HStack(alignment: .top, spacing: 10) {
            Button { checks.toggle(checkpoint.id) } label: {
                Image(systemName: ticked ? "checkmark.circle.fill" : "circle")
                    .font(.ui(15))
                    .foregroundStyle(ticked ? Palette.positive : Palette.label3)
            }
            .buttonStyle(.plain)
            .accessibilityLabel(ticked ? "Passes. Click to untick" : "Tick if your board passes")
            VStack(alignment: .leading, spacing: 5) {
                Text(checkpoint.case).font(.ui(13)).foregroundStyle(Palette.label).fixedSize(horizontal: false, vertical: true)
                if ticked {
                    Text("Passes when: \(checkpoint.passes)").font(.ui(12)).foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
                ForEach(Array(checks.hints(checkpoint).enumerated()), id: \.offset) { _, hint in
                    HStack(alignment: .firstTextBaseline, spacing: 6) {
                        Image(systemName: "lightbulb").font(.ui(10.5)).foregroundStyle(Palette.warning)
                        Text(hint).font(.ui(12)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
                    }
                }
                HStack(spacing: 14) {
                    if checks.hasMoreHints(checkpoint) {
                        Button(checks.hints(checkpoint).isEmpty ? "Hint" : "Another hint") { checks.nextHint(checkpoint) }
                            .buttonStyle(TextLinkStyle()).font(.ui(12))
                    }
                    if let step = checkpoint.steps.first, let title = stepTitle(step) {
                        Button("Read: \(title)") { read(step) }
                            .buttonStyle(TextLinkStyle()).font(.ui(12)).lineLimit(1)
                            .help("Open the solution at the step that teaches this")
                    }
                }
            }
            .frame(maxWidth: .infinity, alignment: .leading)
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 10)
    }
}
