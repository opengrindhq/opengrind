import SwiftUI

/// A long wait, said by Sam's orb breathing over a line of what is happening and, muted under it, how far along it is or how long
/// it takes: the first launch while the question library is made, a session connecting. The orb is the shader's settled picture
/// (`SamOrb`, `animated: false`), breathing in scale and light; with Reduce Motion it stays still. The lines come from what the
/// code is really doing, never from steps made up for the screen.
struct LoadingOrb: View {
    let status: String
    var detail: String?
    var size: CGFloat = 64
    /// Centred in the space it is given, or laid out in a row with the lines beside it (a card's header).
    var compact = false
    var delay = LoadingTiming.appearsAfter

    @State private var shown = false
    @Environment(\.accessibilityReduceMotion) private var reduceMotion

    var body: some View {
        Group {
            if compact {
                HStack(spacing: 12) {
                    orb
                    lines(alignment: .leading)
                }
            } else {
                VStack(spacing: 22) {
                    orb
                    lines(alignment: .center)
                }
                .frame(maxWidth: .infinity, maxHeight: .infinity)
            }
        }
        .opacity(shown ? 1 : 0)
        .task {
            if delay > 0 { try? await Task.sleep(for: .seconds(delay)) }
            guard !Task.isCancelled else { return }
            withAnimation(.easeOut(duration: 0.3)) { shown = true }
        }
        .accessibilityElement(children: .combine)
    }

    @ViewBuilder private var orb: some View {
        let still = SamOrb(mood: .thinking, size: size, showsAura: !compact, animated: false)
        if reduceMotion {
            still
        } else {
            TimelineView(.animation(minimumInterval: 1.0 / 30)) { context in
                let level = LoadingTiming.breathLevel(at: context.date.timeIntervalSinceReferenceDate)
                still
                    .scaleEffect(0.88 + 0.12 * level)
                    .opacity(0.72 + 0.28 * level)
            }
        }
    }

    private func lines(alignment: HorizontalAlignment) -> some View {
        VStack(alignment: alignment, spacing: 5) {
            Text(status)
                .font(.ui(compact ? 15 : 16, .semibold))
                .tracking(-0.2)
                .foregroundStyle(Palette.label)
            if let detail {
                Text(detail)
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label3)
            }
        }
        .multilineTextAlignment(alignment == .center ? .center : .leading)
        .fixedSize(horizontal: false, vertical: true)
    }
}
