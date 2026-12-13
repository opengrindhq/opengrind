import SwiftUI

/// A question's Solutions tab: one card that says what the solution holds, step by step, and opens it. Opening reads it across the
/// whole window, at the place the page kept; where that is past the first step, the card offers to continue from there.
struct SolutionCard: View {
    /// What it is the solution of: "DSA", "SQL", "System design", "Build", "Codebase".
    let category: String
    /// The steps as the card lists them. Empty where the solution is loaded only once it is opened (Codebase).
    let steps: [ChapterStep]
    let place: SolutionPlace
    /// The hints' step, for Just the hints. Nil where there are none.
    var hintsStep: Int?
    /// The small print at the right of the buttons.
    var fine: String?
    /// Read was pressed and the solution is still loading.
    var isOpening = false
    /// Opens the reader at the place; `place` is set first.
    let open: () -> Void

    var body: some View {
        ScrollView {
            card
                .frame(maxWidth: 640)
                .padding(.horizontal, 26)
                .padding(.top, 28)
                .padding(.bottom, 32)
                .frame(maxWidth: .infinity)
        }
        // The tour picks a step and opens the reader from here.
        .onChange(of: QuestionTabRequest.shared.solutionStep, initial: true) { _, step in
            if let step { place.step = step; place.showsAll = false }
        }
        .onChange(of: QuestionTabRequest.shared.opensFullWindow, initial: true) { _, opens in
            if QuestionTabRequest.shared.scrollsAllTo != nil { place.showsAll = true }
            if opens { open() }
        }
    }

    /// The kept place, where it is past the first step.
    private var stopped: ChapterStep? {
        guard !place.showsAll, let kept = place.step, let first = steps.first, kept != first.number else { return nil }
        return steps.first { $0.number == kept }
    }

    private var card: some View {
        let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
        return VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 6) {
                Image(systemName: "book").font(.ui(10.5, .semibold))
                Text("The solution · \(category)".uppercased()).font(.ui(10.5, .semibold)).tracking(0.8)
            }
            .foregroundStyle(Palette.accentText)
            Text("Read it a step at a time")
                .font(.ui(19, .semibold))
                .foregroundStyle(Palette.label)
                .padding(.top, 10)
            Text("The question first, then the steps in order.")
                .font(.ui(13))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 4)
            if let stopped {
                HStack(spacing: 12) {
                    Text(stopped.mark.isEmpty || stopped.mark == "Q" ? "You stopped at \(stopped.title)" : "You stopped at step \(stopped.mark), \(stopped.title)")
                        .font(.ui(13, .medium))
                        .foregroundStyle(Palette.accentText)
                        .lineLimit(1)
                    Spacer(minLength: 8)
                    Button("Continue", action: open)
                        .buttonStyle(.opengrind(.primary, .small))
                        .fixedSize()
                }
                .padding(.leading, 14)
                .padding(.trailing, 8)
                .frame(height: 42)
                .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
                .padding(.top, 16)
            }
            if !steps.isEmpty {
                VStack(spacing: 0) {
                    ForEach(steps) { step in
                        Hairline()
                        // A row opens the reader at its step.
                        SolutionCardRow(step: step) {
                            place.step = step.number
                            place.showsAll = false
                            open()
                        }
                        .disabled(isOpening)
                    }
                    Hairline()
                }
                .padding(.top, 18)
            }
            HStack(spacing: 10) {
                Button {
                    // With a place to continue from, Read starts again from the top.
                    if stopped != nil { place.step = nil }
                    open()
                } label: {
                    HStack(spacing: 6) {
                        if isOpening { ProgressView().controlSize(.small) }
                        Text("Read the solution")
                    }
                }
                .buttonStyle(.opengrind(stopped == nil ? .primary : .secondary, .medium))
                .fixedSize()
                .disabled(isOpening)
                if let hintsStep {
                    Button("Just the hints") {
                        place.step = hintsStep
                        place.showsAll = false
                        open()
                    }
                    .buttonStyle(.opengrind(.secondary, .medium))
                    .fixedSize()
                }
                Spacer(minLength: 12)
                if let fine {
                    Text(fine)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .multilineTextAlignment(.trailing)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            .padding(.top, 20)
        }
        .padding(.horizontal, 26)
        .padding(.vertical, 24)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.panel, in: shape)
        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
    }
}

/// One step on the Solutions card: its number, name and detail. Pressed, it opens the reader there.
private struct SolutionCardRow: View {
    let step: ChapterStep
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 7, style: .continuous)
        Button(action: action) {
            HStack(spacing: 12) {
                Text(step.mark)
                    .font(.mono(12, .semibold))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 18, alignment: .leading)
                Text(step.title)
                    .font(.ui(13.5))
                    .foregroundStyle(Palette.label)
                    .lineLimit(1)
                Spacer(minLength: 12)
                if let detail = step.detail {
                    Text(detail).font(.mono(11.5)).foregroundStyle(Palette.label3).lineLimit(1)
                }
            }
            .padding(.horizontal, 8)
            .frame(height: 38)
            .background(hovering ? Palette.fill : .clear, in: shape)
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .padding(.horizontal, -8)
        .onHover { hovering = $0 }
        .accessibilityLabel(step.detail.map { "\(step.title), \($0)" } ?? step.title)
    }
}
