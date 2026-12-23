import OpenGrindSession
import SwiftUI

/// The first screen of a new install, over the whole window: what you are preparing for and how long you have worked, which decide what
/// Home opens on. Nothing else is asked here: a key, the voice and the microphone are asked for by the first session that needs them.
struct FirstLaunchView: View {
    @Bindable var app: AppModel
    @State private var chosen: Preparing
    @Environment(\.colorScheme) private var scheme

    init(app: AppModel) {
        self.app = app
        _chosen = State(initialValue: HomeTourRequest.shared.preparing ?? app.settings.preparing)
    }

    private static let columns = Array(repeating: GridItem(.flexible(minimum: 120), spacing: 12), count: 3)

    var body: some View {
        // In the middle of the window, and scrolled only where the window is shorter than it.
        GeometryReader { window in
            ScrollView {
                content
                    .frame(maxWidth: 744, alignment: .leading)
                    .padding(.horizontal, 40)
                    .padding(.vertical, 40)
                    .frame(maxWidth: .infinity, minHeight: window.size.height)
                    .pageTopAsTitleBar()
            }
            .scrollBounceBehavior(.basedOnSize)
            .environment(\.panelTopIsTitleBar, true)
        }
        .background(Palette.base)
        .windowChrome { RoomChromeSpace() }
    }

    private var content: some View {
        VStack(alignment: .leading, spacing: 0) {
            // The app's mark, not Sam's orb: the questions are what OpenGrind is, Sam is one feature.
            BrandMark(size: 44)
            Text("What are you preparing for?").display(32, .bold).foregroundStyle(Palette.label)
                .accessibilityAddTraits(.isHeader)
                .padding(.top, 22)
            Text("Pick one or more. Home opens on the questions you're likely to get.")
                .font(.ui(14.5)).foregroundStyle(Palette.label2)
                .padding(.top, 6)
            LazyVGrid(columns: Self.columns, spacing: 12) {
                ForEach(HomeFile.shared.choices) { choice in
                    ChoiceCard(choice: choice, isOn: chosen.choices.contains(choice.id)) { chosen.toggle(choice.id) }
                }
            }
            .padding(.top, 20)
            Text("How many years have you worked?").font(.ui(19, .semibold)).tracking(-0.47).foregroundStyle(Palette.label)
                .accessibilityAddTraits(.isHeader)
                .padding(.top, 38)
            HStack(spacing: 12) {
                ForEach(HomeFile.shared.years) { years in
                    YearsButton(title: "\(years.name) years", isOn: chosen.years == years.id) { chosen.years = years.id }
                }
            }
            .padding(.top, 14)
            HStack(spacing: 8) {
                Button("Start") { app.completeOnboarding(chosen) }
                    .buttonStyle(.opengrind(.primary, .large))
                    .keyboardShortcut(.defaultAction)
                    .disabled(!chosen.isComplete)
                Button("Just looking around") { app.completeOnboarding() }
                    .buttonStyle(.opengrind(.ghost, .large))
                    .keyboardShortcut(.cancelAction)
                Spacer(minLength: 12)
                Text("You can change this on Home any time.").font(.ui(13)).foregroundStyle(Palette.label2)
            }
            .padding(.top, 38)
        }
        .animation(.easeOut(duration: 0.12), value: chosen)
    }
}

/// The border of a chosen card or button on the first screen, with its glow outside it.
private struct ChosenBorder: ViewModifier {
    let radius: CGFloat
    let isOn: Bool
    let hovering: Bool

    func body(content: Content) -> some View {
        let shape = RoundedRectangle(cornerRadius: radius, style: .continuous)
        content
            .background(Palette.panel, in: shape)
            .overlay(shape.strokeBorder(isOn ? Palette.accent : hovering ? Palette.accentRing : Palette.line2, lineWidth: isOn ? 2 : 1))
            .background {
                if isOn { RoundedRectangle(cornerRadius: radius + 4, style: .continuous).fill(Palette.accentTint).padding(-4) }
                shape.fill(Palette.panel).shadow(color: Palette.panelShadow, radius: 1, y: 1)
            }
            .contentShape(shape)
    }
}

private struct ChoiceCard: View {
    let choice: HomeFile.Choice
    let isOn: Bool
    let toggle: () -> Void
    @State private var hovering = false

    private static let symbols = ["swe": "chevron.left.forwardslash.chevron.right", "frontend": "macwindow", "mobile": "iphone",
                                  "data": "cylinder.split.1x2", "ml": "point.3.connected.trianglepath.dotted", "genai": "sparkles"]

    var body: some View {
        Button(action: toggle) {
            VStack(alignment: .leading, spacing: 0) {
                HStack(alignment: .top) {
                    Image(systemName: Self.symbols[choice.id] ?? "circle.grid.2x2").font(.ui(18))
                        .foregroundStyle(isOn ? Palette.accentText : Palette.label2)
                        .frame(height: 24)
                    Spacer(minLength: 0)
                    ZStack {
                        if isOn {
                            Circle().fill(Palette.accent)
                            Image(systemName: "checkmark").font(.ui(10, .heavy)).foregroundStyle(Palette.onAccent)
                        } else {
                            Circle().strokeBorder(Palette.glyph3, lineWidth: 1.6)
                        }
                    }
                    .frame(width: 20, height: 20)
                }
                Spacer(minLength: 0)
                Text(choice.name).font(.ui(15.5, .semibold)).tracking(-0.28).foregroundStyle(Palette.label).lineLimit(1)
                Text(choice.line).font(.ui(12.5)).foregroundStyle(Palette.label2).lineLimit(1).padding(.top, 3)
            }
            .padding(.vertical, 14)
            .padding(.leading, 16)
            .padding(.trailing, 14)
            .frame(maxWidth: .infinity, alignment: .leading)
            .frame(height: 110)
            .modifier(ChosenBorder(radius: 14, isOn: isOn, hovering: hovering))
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityElement(children: .ignore)
        .accessibilityLabel("\(choice.name). \(choice.line)")
        .accessibilityAddTraits(isOn ? [.isButton, .isToggle, .isSelected] : [.isButton, .isToggle])
    }
}

private struct YearsButton: View {
    let title: String
    let isOn: Bool
    let choose: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: choose) {
            Text(title).font(.ui(14.5, .semibold)).tracking(-0.14).foregroundStyle(Palette.label)
                .frame(maxWidth: .infinity)
                .frame(height: 46)
                .modifier(ChosenBorder(radius: 11, isOn: isOn, hovering: hovering))
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .accessibilityAddTraits(isOn ? .isSelected : [])
    }
}

extension Preparing {
    /// Adds or takes away one of the things you prepare for, kept in the order they are offered.
    mutating func toggle(_ id: String) {
        var made = Set(choices)
        if made.remove(id) == nil { made.insert(id) }
        choices = HomeFile.shared.choices.map(\.id).filter(made.contains)
    }
}
