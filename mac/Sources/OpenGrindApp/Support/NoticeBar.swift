import SwiftUI

/// A line at the top of a page that says something about the app or your data, with its actions.
struct NoticeBar<Actions: View>: View {
    enum Tone { case quiet, warning }
    let tone: Tone
    let text: String
    @ViewBuilder var actions: Actions

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        HStack(alignment: .center, spacing: 12) {
            if tone == .quiet {
                Circle().fill(Palette.brandGradient).frame(width: 7, height: 7)
            } else {
                Image(systemName: "exclamationmark.triangle.fill")
                    .font(.ui(12))
                    .foregroundStyle(Palette.warning)
            }
            Text(text)
                .font(.ui(12.5))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: .infinity, alignment: .leading)
            HStack(spacing: 6) { actions }
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 10)
        .background(tone == .quiet ? Palette.raised : Palette.warningFill, in: shape)
        .overlay(shape.strokeBorder(tone == .quiet ? Palette.line : .clear, lineWidth: 1))
        .accessibilityElement(children: .contain)
    }
}
