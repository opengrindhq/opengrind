import OpenGrindCore
import SwiftUI

/// The verdict as five steps (No hire, Lean no hire, Lean hire, Hire, Strong hire): this one lit, the last one on the same question
/// outlined dashed, with a note saying what the dashes are.
///
///     VerdictScale(current: report.overall, earlier: earlier?.overall)
///
/// Strong no hire lights No hire: the scale has five steps, as the skills do.
struct VerdictScale: View {
    let current: Report.HireSignal
    /// The verdict of the last report on this question (`EarlierScores.overall`); nil draws no dashes and no note.
    var earlier: Report.HireSignal? = nil
    var width: CGFloat = 430

    static let names = ["No hire", "Lean no hire", "Lean hire", "Hire", "Strong hire"]
    static let earlierNote = "last time on this question"

    /// Which of the five steps a verdict lights, 0 to 4.
    static func step(_ signal: Report.HireSignal) -> Int { signal.scoreOutOfFive - 1 }

    var body: some View {
        let lit = Self.step(current)
        let before = earlier.map(Self.step)
        HStack(alignment: .top, spacing: 12) {
            Grid(horizontalSpacing: 4, verticalSpacing: 5) {
                GridRow {
                    ForEach(Self.names.indices, id: \.self) { index in
                        Capsule()
                            .fill(index == lit ? Palette.accent : Palette.line)
                            .frame(height: 8)
                            .overlay {
                                if index == before {
                                    RoundedRectangle(cornerRadius: 6, style: .continuous)
                                        .strokeBorder(Palette.label3, style: StrokeStyle(lineWidth: 1.5, dash: [3, 2.5]))
                                        .padding(.horizontal, -1)
                                        .padding(.vertical, -4)
                                }
                            }
                    }
                }
                GridRow {
                    ForEach(Self.names.indices, id: \.self) { index in
                        Text(Self.names[index])
                            .font(.ui(11, index == lit ? .bold : .regular))
                            .foregroundStyle(index == lit ? Palette.accentText : Palette.label3)
                            .lineLimit(1)
                            .minimumScaleFactor(0.85)
                            .frame(maxWidth: .infinity, alignment: .leading)
                    }
                }
            }
            .frame(width: width)
            if before != nil {
                HStack(spacing: 5) {
                    Path { p in p.move(to: CGPoint(x: 0, y: 1)); p.addLine(to: CGPoint(x: 14, y: 1)) }
                        .stroke(Palette.label3, style: StrokeStyle(lineWidth: 1.5, dash: [3, 2.5]))
                        .frame(width: 14, height: 2)
                    Text(Self.earlierNote)
                        .font(.ui(11))
                        .foregroundStyle(Palette.label3)
                }
                .padding(.top, 13)
            }
        }
        .padding(.top, 4)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel("Verdict")
        .accessibilityValue(current.displayName + (earlier.map { ", last time \($0.displayName)" } ?? ""))
    }
}
