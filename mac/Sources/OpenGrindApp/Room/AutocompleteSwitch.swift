import SwiftUI

/// The editor's Autocomplete switch, in the line under the code beside the cursor's line and column: off until the candidate turns it on, and
/// remembered as an editor setting (Settings › Editor lists it too). On, the editor offers the words of the open files and the
/// language's keywords as the candidate types, and nothing more (docs/mac/modules/editor.md).
struct AutocompleteSwitch: View {
    let app: AppModel
    /// "Autocomplete" beside the switch.
    var showsLabel = true

    private var isOn: Bool { app.settings.editor.autocomplete }

    var body: some View {
        Button {
            withAnimation(.spring(duration: 0.25, bounce: 0.25)) { app.settings.editor.autocomplete.toggle() }
        } label: {
            HStack(spacing: 6) {
                if showsLabel {
                    Text("Autocomplete")
                        .font(.mono(11))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                }
                ZStack(alignment: isOn ? .trailing : .leading) {
                    Capsule()
                        .fill(isOn ? AnyShapeStyle(Palette.brandGradient) : AnyShapeStyle(Palette.fillStrong))
                        .overlay(Capsule().strokeBorder(isOn ? .clear : Palette.line, lineWidth: 1))
                    Circle()
                        .fill(isOn ? Palette.onAccent : Color.white)
                        .shadow(color: .black.opacity(0.25), radius: 1, y: 0.5)
                        .padding(2)
                }
                .frame(width: 26, height: 15)
            }
            .fixedSize()
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .help(isOn ? "Autocomplete is on: words from your code and the language's keywords. Click to turn it off."
                   : "Autocomplete is off. Click to suggest words from your code and the language's keywords as you type.")
        .accessibilityLabel("Autocomplete")
        .accessibilityAddTraits(.isToggle)
        .accessibilityValue(isOn ? "On" : "Off")
    }
}

/// The slim line under the code: "Saved" where the room keeps the code as it is typed, then the cursor's line and column and the
/// Autocomplete switch at the right. Off the tab row, so the tabs, the layout buttons and Run keep its width.
struct EditorStatus: View {
    let app: AppModel
    let cursor: (line: Int, column: Int)?
    /// "Saved" when the room has kept the code as it is now; nil where it doesn't keep code while it is written.
    var saved: Bool? = nil

    var body: some View {
        HStack(spacing: 12) {
            if saved == true {
                Label("Saved", systemImage: "checkmark")
                    .labelStyle(.titleAndIcon)
                    .font(.ui(11))
                    .foregroundStyle(Palette.label3)
                    .help("Your code is kept as you type: it comes back when you open this question again")
            }
            Spacer(minLength: 8)
            if let cursor {
                Text("Ln \(cursor.line), Col \(cursor.column)")
                    .font(.mono(11))
                    .foregroundStyle(Palette.label3)
                    .lineLimit(1)
                    .fixedSize()
            }
            AutocompleteSwitch(app: app)
        }
        .padding(.leading, 16)
        .padding(.trailing, 14)
        .frame(height: 26)
        .frame(maxWidth: .infinity)
        .overlay(alignment: .top) { Hairline() }
    }
}
