import SwiftUI

/// One kind of work on a company's Questions tab: how many are done and a thin bar. Compact, the count goes under the name.
struct KindTile: View {
    let title: String
    let count: (done: Int, total: Int)?
    let selected: Bool
    let compact: Bool
    let choose: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        Button(action: choose) {
            face(done: count?.done ?? 0, total: count?.total ?? 0)
                .opacity(count == nil ? 0 : 1)
                .overlay(alignment: .leading) {
                    if count == nil { Text(title).font(.ui(compact ? 13 : 14, .semibold)).foregroundStyle(Palette.label) }
                }
                .padding(.horizontal, compact ? 12 : 14)
                .padding(.top, 11).padding(.bottom, 12)
                .background(selected ? Palette.accentTint : hovering ? Palette.raised2 : Palette.raised, in: shape)
                .overlay(shape.strokeBorder(selected ? Palette.accentRing : Palette.line, lineWidth: 1))
                .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(count.map { "\(title), \($0.done) of \($0.total) done" } ?? title)
        .accessibilityAddTraits(selected ? [.isButton, .isSelected] : .isButton)
    }

    private func face(done: Int, total: Int) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            ZStack(alignment: .leading) {
                // Both shapes take the taller one's height, so a tile changing shape moves nothing under it.
                Group {
                    short(done: done, total: total)
                    long(done: done, total: total)
                }
                .fixedSize()
                .frame(width: 0)
                .hidden()
                .accessibilityHidden(true)
                if compact { short(done: done, total: total) } else { long(done: done, total: total) }
            }
            ZStack(alignment: .leading) {
                GeometryReader { proxy in
                    Capsule().fill(Palette.fillStrong)
                    Capsule().fill(Palette.accent).frame(width: proxy.size.width * HomeProgress.fraction(done, of: total))
                }
            }
            .frame(height: 3)
            .padding(.top, 8)
        }
    }

    /// The name over the count, for a narrow tile.
    private func short(done: Int, total: Int) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(title).font(.ui(13, .semibold)).foregroundStyle(Palette.label).lineLimit(1).minimumScaleFactor(0.85).help(title)
            Text("\(Text(done.formatted()).fontWeight(.semibold).foregroundStyle(Palette.label)) of \(total.formatted())")
                .font(.ui(12.5)).monospacedDigit().foregroundStyle(Palette.label2).lineLimit(1).padding(.top, 2)
        }
    }

    /// The name and the count on one line.
    private func long(done: Int, total: Int) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            Text(title).font(.ui(14, .semibold)).foregroundStyle(Palette.label).lineLimit(1).minimumScaleFactor(0.85).help(title)
            Spacer(minLength: 2)
            HStack(alignment: .firstTextBaseline, spacing: 0) {
                Text(done.formatted()).font(.ui(20, .bold)).tracking(-0.4).foregroundStyle(Palette.label)
                Text(" of \(total.formatted())").font(.ui(13)).foregroundStyle(Palette.label2)
            }
            .monospacedDigit().fixedSize()
        }
    }
}
