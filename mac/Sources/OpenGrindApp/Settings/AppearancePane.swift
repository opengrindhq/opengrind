import OpenGrindSession
import SwiftUI

/// Settings → Appearance: the app's theme, its colour, the Dock icon's colour, and
/// the editor's theme (which matches the app unless pinned). All apply at once, to every window and
/// to an interview in progress.
struct AppearanceSettingsView: View {
    @Bindable var app: AppModel

    var body: some View {
        Section("Theme") {
            ThemeTiles(selection: $app.appearance)
        }
        Section("Colour") {
            ColorSwatches(selection: $app.colorTheme)
        }
        Section("App icon") {
            Toggle(isOn: $app.settings.appIconMatchesAccent) {
                Text("Icon matches the colour")
                Text("In the Dock and the app switcher. Finder keeps the original icon.")
            }
        }
        Section {
            LabeledContent {
                ChoiceTrack(options: EditorTheme.allCases, selection: $app.settings.editor.theme, title: \.title, compact: true)
            } label: {
                Text("Editor theme")
                Text("Matches the app unless you pin it, say to keep code dark in a light app.")
            }
        } header: {
            Text("Editor")
        }
        // On by default on a low-end Mac (`LowEndMachine`); the system's Reduce Motion stills everything either way.
        Section("Motion") {
            Toggle(isOn: Binding(get: { app.reducesAnimations }, set: { app.settings.reduceAnimations = $0 })) {
                Text("Reduce animations")
                Text(ReduceAnimationsWords.detail)
            }
        }
    }
}

enum ReduceAnimationsWords {
    static let detail = "Keeps Home's drawings and other effects still, which spares a slower computer. It starts on for one with four cores or less than 6 GB of memory."
}

extension EditorTheme {
    var title: String {
        switch self {
        case .system: "Match the app"
        case .light: "Light"
        case .dark: "Dark"
        }
    }
}

/// Three tiles with a small picture of the app in each appearance; "Match the system" is
/// half and half.
struct ThemeTiles: View {
    @Binding var selection: AppAppearance

    var body: some View {
        HStack(spacing: 14) {
            ForEach(AppAppearance.allCases) { option in
                ThemeTile(option: option, selected: option == selection) {
                    withAnimation(.easeOut(duration: 0.2)) { selection = option }
                }
            }
        }
        .padding(.vertical, 6)
    }

    private struct ThemeTile: View {
        let option: AppAppearance
        let selected: Bool
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            Button(action: action) {
                VStack(spacing: 10) {
                    preview
                        .frame(height: 86)
                        .clipShape(RoundedRectangle(cornerRadius: 9, style: .continuous))
                        .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous)
                            .strokeBorder(selected ? Palette.accent : hovering ? Palette.glyph3 : Palette.line2, lineWidth: selected ? 2 : 1))
                        .background(RoundedRectangle(cornerRadius: 9, style: .continuous).inset(by: -4).fill(selected ? Palette.accentTint : .clear))
                    HStack(spacing: 7) {
                        Circle()
                            .strokeBorder(selected ? Palette.accent : Palette.line2, lineWidth: selected ? 4 : 1)
                            .frame(width: 14, height: 14)
                        Text(option.title)
                            .font(.ui(12.5, .medium))
                            .foregroundStyle(Palette.label)
                    }
                }
                .frame(maxWidth: .infinity)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
            .accessibilityLabel("Appearance: \(option.title)")
            .accessibilityAddTraits(selected ? .isSelected : [])
        }

        @ViewBuilder private var preview: some View {
            switch option {
            case .light: MiniWindow(dark: false)
            case .dark: MiniWindow(dark: true)
            case .system:
                MiniWindow(dark: false)
                    .overlay {
                        MiniWindow(dark: true)
                            .mask {
                                GeometryReader { proxy in
                                    Path { path in
                                        path.move(to: CGPoint(x: proxy.size.width * 0.55, y: 0))
                                        path.addLine(to: CGPoint(x: proxy.size.width, y: 0))
                                        path.addLine(to: CGPoint(x: proxy.size.width, y: proxy.size.height))
                                        path.addLine(to: CGPoint(x: proxy.size.width * 0.45, y: proxy.size.height))
                                        path.closeSubpath()
                                    }
                                }
                            }
                    }
            }
        }
    }
}

/// One swatch per colour theme, in the theme file's order: the theme's accent into its partner,
/// its name beneath, a ring round the chosen one. A theme added to the file shows here as it is.
struct ColorSwatches: View {
    @Binding var selection: ColorTheme

    var body: some View {
        HStack(alignment: .top, spacing: 6) {
            ForEach(ColorTheme.all) { theme in
                Swatch(theme: theme, selected: theme.id == selection.id) {
                    withAnimation(.easeOut(duration: 0.2)) { selection = theme }
                }
            }
        }
        .padding(.vertical, 4)
    }

    private struct Swatch: View {
        let theme: ColorTheme
        let selected: Bool
        let action: () -> Void
        @State private var hovering = false

        var body: some View {
            Button(action: action) {
                VStack(spacing: 6) {
                    Circle()
                        .fill(LinearGradient(colors: [Color(nsColor: theme.light.accent.nsColor), Color(nsColor: theme.light.accent2.nsColor)],
                                             startPoint: .topLeading, endPoint: .bottomTrailing))
                        .overlay(Circle().strokeBorder(Color.black.opacity(0.12), lineWidth: 1))
                        .overlay {
                            Circle().fill(Color.white.opacity(0.95)).padding(9).opacity(selected ? 1 : 0)
                        }
                        .frame(width: 30, height: 30)
                        .padding(4)
                        .overlay(Circle().strokeBorder(selected ? Palette.accent : hovering ? Palette.line2 : .clear, lineWidth: 2))
                    Text(theme.name)
                        .font(.ui(11.5, selected ? .semibold : .regular))
                        .foregroundStyle(selected ? Palette.label : Palette.label2)
                }
                .padding(.vertical, 4)
                .frame(maxWidth: .infinity)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
            .accessibilityLabel("Colour: \(theme.name)")
            .accessibilityAddTraits(selected ? .isSelected : [])
        }
    }
}

/// The app in miniature, in its appearance's fixed colours (it shows an appearance, not the
/// current one) and the colour theme's gradient.
private struct MiniWindow: View {
    let dark: Bool

    var body: some View {
        let tones = ColorTheme.current.tones(dark: dark)
        let brand = [Color(nsColor: tones.accent.nsColor), Color(nsColor: tones.accent2.nsColor)]
        HStack(spacing: 0) {
            VStack(alignment: .leading, spacing: 4) {
                Circle().fill(LinearGradient(colors: brand, startPoint: .topLeading, endPoint: .bottomTrailing))
                    .frame(width: 7, height: 7)
                    .padding(.bottom, 3)
                ForEach(0..<3, id: \.self) { index in
                    RoundedRectangle(cornerRadius: 1.5).fill(bar.opacity(index == 0 ? 1.6 : 1)).frame(width: index == 0 ? 22 : 18, height: 3)
                }
            }
            .padding(8)
            .frame(width: 44, alignment: .topLeading)
            .frame(maxHeight: .infinity, alignment: .top)
            VStack(alignment: .leading, spacing: 5) {
                Capsule().fill(LinearGradient(colors: brand, startPoint: .leading, endPoint: .trailing))
                    .frame(width: 34, height: 4)
                Capsule().fill(bar).frame(height: 4)
                Capsule().fill(bar).frame(width: 52, height: 4)
                Spacer(minLength: 0)
            }
            .padding(9)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            .background(panel, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 5, style: .continuous).strokeBorder(dark ? Color.white.opacity(0.07) : Color.black.opacity(0.07), lineWidth: 0.5))
            .padding([.vertical, .trailing], 6)
        }
        .background(base)
    }

    private var base: Color { dark ? Color(red: 0.043, green: 0.047, blue: 0.063) : Color(red: 0.93, green: 0.933, blue: 0.953) }
    private var panel: Color { dark ? Color(red: 0.075, green: 0.078, blue: 0.098) : .white }
    private var bar: Color { dark ? Color.white.opacity(0.12) : Color.black.opacity(0.09) }
}
