import SwiftUI

/// On the goal company's page: "Interviewed at Acme? Share what they asked.", the way in where people already are.
struct ShareGoalCard: View {
    let company: String
    let share: () -> Void

    var body: some View {
        HStack(spacing: 12) {
            Image(systemName: "text.bubble")
                .font(.ui(17, .regular))
                .foregroundStyle(Palette.accentText)
                .frame(width: 24)
            VStack(alignment: .leading, spacing: 2) {
                Text("Interviewed at \(company)?")
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
                Text("Share what they asked. It takes 2 minutes and helps the next person.")
                    .font(.ui(12))
                    .foregroundStyle(Palette.label2)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            Button("Share your interview", action: share)
                .buttonStyle(.opengrind(.primary, .small))
                .fixedSize()
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 11)
        .background(Palette.accentTint.opacity(0.55), in: RoundedRectangle(cornerRadius: 11, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 11, style: .continuous).strokeBorder(Palette.accentRing.opacity(0.7), lineWidth: 1))
    }
}
