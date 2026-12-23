import OpenGrindSession
import SwiftUI

/// How many questions a list has, inside a ring that fills as you do them.
struct ListRing: View {
    let done: Int
    let total: Int
    static let track = Color(light: 0xE4E7EE, dark: 0x22232C)

    var body: some View {
        ZStack {
            Circle().inset(by: 2).stroke(Self.track, lineWidth: 2.6)
            if done > 0 {
                // A little done still shows as a little.
                Circle().inset(by: 2).trim(from: 0, to: max(0.04, HomeProgress.fraction(done, of: total)))
                    .stroke(Palette.positive, style: StrokeStyle(lineWidth: 2.6, lineCap: .round))
                    .rotationEffect(.degrees(-90))
            }
            Text(total.formatted(.number.grouping(.never)))
                .font(.ui(11, .semibold)).monospacedDigit().tracking(-0.2)
                .foregroundStyle(Palette.label2)
                .minimumScaleFactor(0.7)
                .padding(.horizontal, 4)
        }
        .frame(width: 34, height: 34)
        .accessibilityHidden(true)
    }
}

/// A catalog list as one line: its ring, its name and its few words, or how much is done. The whole line opens it. `inset` is how far its
/// hover band reaches past its words.
struct ListRingRow: View {
    @Bindable var app: AppModel
    let list: ListView
    var inset: CGFloat = 10
    /// The goal's flag or a pin after the name, where a page doesn't say it another way.
    var marks = false
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        let progress = app.catalogProgress(of: list)
        let name = app.shortName(of: list)
        let line = progress.solved > 0 ? "\(progress.solved.formatted()) of \(progress.total.formatted()) done"
            : HomeFile.shared.lists[list.id]?.line ?? Format.count(progress.total, "question")
        Button { app.open(.list(list.id)) } label: {
            HStack(spacing: 13) {
                ListRing(done: progress.solved, total: progress.total)
                VStack(alignment: .leading, spacing: 3) {
                    HStack(spacing: 6) {
                        Text(name).font(.ui(14, .semibold)).tracking(-0.17).foregroundStyle(Palette.label).lineLimit(1)
                        if marks, let symbol { Image(systemName: symbol).font(.ui(10.5)).foregroundStyle(Palette.label3) }
                    }
                    Text(line).font(.ui(12.5)).monospacedDigit().foregroundStyle(Palette.label2).lineLimit(1)
                }
                .frame(maxWidth: .infinity, alignment: .leading)
            }
            .help(name)
            .padding(.horizontal, inset)
            .frame(height: 51)
            .background(hovering ? Palette.raised : .clear, in: shape)
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel("\(name), \(Format.count(progress.total, "question")). \(line)")
        .accessibilityAddTraits(.isButton)
    }

    private var symbol: String? {
        app.progress.goal?.list == list.id ? "flag.fill" : app.isPinned(list: list.id) ? "pin.fill" : nil
    }
}
