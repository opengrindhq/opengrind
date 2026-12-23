import OpenGrindSession
import SwiftUI

/// Under Home's and Lists' titles: who the page is for, and the box that changes it. The page behind follows each click.
struct PreparingLine: View {
    @Bindable var app: AppModel
    @State private var isOpen = false

    var body: some View {
        let line = HomeFile.shared.line(for: app.settings.preparing)
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            Text(line ?? "Everyday software rounds.").foregroundStyle(Palette.label2)
                .contentTransition(.opacity)
            Button(line == nil ? "Say what you're preparing for" : "Change") { isOpen.toggle() }
                .buttonStyle(.plain)
                .fontWeight(.medium)
                .foregroundStyle(Palette.accentText)
                .accessibilityLabel(line == nil ? "Say what you're preparing for" : "Change what you're preparing for")
        }
        .font(.ui(13))
        .lineLimit(1)
        .cardPopover(isPresented: $isOpen, gap: 10) { PreparingBox(app: app) }
        .onChange(of: HomeTourRequest.shared.box, initial: true) { _, box in isOpen = box == .change }
    }
}

/// The six things to prepare for, and the years worked.
struct PreparingBox: View {
    @Bindable var app: AppModel

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            heading("Preparing for")
            VStack(spacing: 0) {
                ForEach(HomeFile.shared.choices) { choice in
                    CheckLine(title: choice.name, isOn: app.settings.preparing.choices.contains(choice.id), offInk: Palette.label2) { app.settings.preparing.toggle(choice.id) }
                }
            }
            .padding(.horizontal, -8)
            .padding(.top, 6)
            .padding(.bottom, 14)
            heading("Years worked")
            ChoiceTrack(options: HomeFile.shared.years.map(\.id), selection: $app.settings.preparing.years,
                        title: { id in HomeFile.shared.years.first { $0.id == id }?.name ?? id }, fills: true)
                .padding(.top, 9)
        }
        .padding(16)
        .frame(width: 296, alignment: .leading)
    }

    private func heading(_ title: String) -> some View {
        Text(title).font(.ui(12.5, .semibold)).foregroundStyle(Palette.label2).accessibilityAddTraits(.isHeader)
    }
}
