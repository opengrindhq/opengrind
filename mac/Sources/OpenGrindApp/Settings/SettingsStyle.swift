import SwiftUI

// How every Settings pane looks, applied once by the Settings shell (`SettingsPaneView`), so a
// pane is written as a plain SwiftUI `Form` of `Section`s and controls and comes out in
// OpenGrind's style: each section a card with a small header, rows split by hairlines, the label
// (and an optional second line) on the left and the control on the right.
//
// What reaches a pane through these styles and what doesn't, found by rendering one:
// - `Section` header, rows and footer: yes (`OpenGrindFormStyle`).
// - `LabeledContent`, and the labels of `Picker`, `Slider`, `Stepper`: yes, they are laid out
//   as labeled content (`OpenGrindRowStyle`).
// - `Toggle`: yes (`OpenGrindSwitchStyle`). A field draws its own well (`PromptedField`); its title
//   isn't shown, so a field that needs a visible label goes inside `LabeledContent`.
// - `Button`: yes (`.secondary`), unless it sets its own style.
// - A menu `Picker`'s button: no. AppKit draws it and ignores custom button styles; use
//   `MenuPicker` or `ChoiceTrack` (inside `LabeledContent`) where the look matters.

/// A form as cards: Settings' sections.
struct OpenGrindFormStyle: FormStyle {
    func makeBody(configuration: Configuration) -> some View {
        ScrollView {
            // Past one column, cards side by side: fields keep their widths and the page is used. A card with the width to itself lays its rows across.
            PageMasonry(minimum: 480, spacing: 26, maxColumns: 3) {
                ForEach(sections: configuration.content) { section in
                    SettingsSectionCard(section: section)
                        .keepsWithPrevious(section.containerValues.settingsKeepsWithPrevious)
                }
            }
            .pageMargins()
            .padding(.top, 22)
            .padding(.bottom, 44)
        }
        .scrollEdgeEffectStyle(.soft, for: .top)
    }
}

private struct SettingsSectionCard: View {
    /// A label and its control. A card as wide as two of these, which is one with the width to itself, lays its rows across, with a line between them
    /// so that a control is read with its own label and not the next one along.
    private static let rowMinimum: CGFloat = 460

    let section: SectionConfiguration

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            if !section.header.isEmpty {
                section.header
                    .font(.ui(10, .semibold))
                    .tracking(0.8)
                    .textCase(.uppercase)
                    .foregroundStyle(Palette.label3)
                    .padding(.leading, 2)
            }
            if section.containerValues.settingsBare {
                // Drawn by the section itself, with no card: a header of the pane's own, a button, a warning box.
                VStack(alignment: .leading, spacing: 8) {
                    ForEach(section.content) { row in row }
                }
                .frame(maxWidth: .infinity, alignment: .leading)
            } else {
                RowGrid(items: Array(section.content), id: \.id, rule: .between(inset: 16, trailing: 0), minimum: Self.rowMinimum, spacing: 0, columnRule: true, fillsWidth: true) { row in
                    row
                        .frame(maxWidth: .infinity, alignment: .leading)
                        .padding(.horizontal, 16)
                        .padding(.vertical, 11)
                        .frame(minHeight: 50)
                }
                .background(Palette.card, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                .shadow(color: Palette.panelShadow.opacity(0.5), radius: 2, y: 1)
            }
            if !section.footer.isEmpty {
                section.footer
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .lineSpacing(2)
                    .fixedSize(horizontal: false, vertical: true)
                    .padding(.horizontal, 2)
            }
        }
    }
}

/// A row: the label (and any second line under it) on the left, the content on the right.
struct OpenGrindRowStyle: LabeledContentStyle {
    func makeBody(configuration: Configuration) -> some View {
        HStack(alignment: .center, spacing: 16) {
            SettingLabel { configuration.label }
            Spacer(minLength: 16)
            configuration.content
                .font(.ui(13))
                .foregroundStyle(Palette.label2)
        }
    }
}

/// A setting's label: the first view as the name, any after it as a quieter line beneath.
/// `Toggle("Captions") { Text("Captions"); Text("What it does") }` reads as two lines.
struct SettingLabel<Label: View>: View {
    @ViewBuilder var label: Label

    var body: some View {
        VStack(alignment: .leading, spacing: 2) {
            Group(subviews: label) { subviews in
                if let name = subviews.first {
                    name
                        .font(.ui(13, .medium))
                        .foregroundStyle(Palette.label)
                }
                ForEach(subviews.dropFirst()) { line in
                    line
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
        }
    }
}

extension View {
    /// OpenGrind's controls for everything inside: rows, switches, fields, buttons, and the
    /// palette as the hierarchical text colours (`.secondary` is `label2`).
    func settingsControls() -> some View {
        labeledContentStyle(OpenGrindRowStyle())
            .toggleStyle(OpenGrindSwitchStyle())
            .buttonStyle(.secondary)
            .tint(Palette.accent)
            .foregroundStyle(Palette.label, Palette.label2, Palette.label3)
            .font(.ui(13))
    }
}

extension ContainerValues {
    /// A Settings section drawn without its card (`settingsBare()`).
    @Entry var settingsBare = false
    /// A Settings section that stays in the column of the one before it (`settingsKeepsWithPrevious()`).
    @Entry var settingsKeepsWithPrevious = false
}

extension View {
    /// Draws this Settings section's rows as they are, with no card around them: Account's header, Sign out, a warning box.
    func settingsBare() -> some View { containerValue(\.settingsBare, true) }

    /// Keeps this Settings section under the one before it, in the same column, however many columns the page has: Account's plan,
    /// sign-ins and Sign out read as one with the header above them.
    func settingsKeepsWithPrevious() -> some View { containerValue(\.settingsKeepsWithPrevious, true) }
}
