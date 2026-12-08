import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// Companies: one calm list. The ones you pinned in a card of their own, then every company with questions in one
/// column, in the order chosen. A company shows its name and how many questions it has, and nothing else. Companies with no
/// questions aren't listed, but the search still finds them.
struct CompaniesView: View {
    @Bindable var app: AppModel
    /// Who is in the Pinned card. Taken when the page is reached and when the choices change, not on every pin, so a row never
    /// jumps from under the pointer: a pin lights in All, an unpinned row stays in Pinned unlit.
    @State private var shownPins: Set<String>

    init(app: AppModel) {
        self.app = app
        _shownPins = State(initialValue: Set(app.progress.pinnedCompanies))
    }

    /// The choices live in the page memo (`AppModel.companiesChoices`), not here: Back from a company finds them as they were
    /// left, and a visit from the sidebar starts afresh.
    private var choices: CompanyBrowse.Choices { app.companiesChoices }

    private var show: Binding<CompanyBrowse.Show> {
        Binding(get: { app.companiesChoices.show }, set: { value in app.chooseCompanies { $0.show = value } })
    }

    private var search: Binding<String> {
        Binding(get: { app.companiesChoices.search }, set: { value in app.chooseCompanies { $0.type(value) } })
    }

    private var query: String { choices.query }

    var body: some View {
        // The header stays above the rows, as Explore's controls do: a person deep in two thousand rows still reaches the
        // choices and the search without scrolling back up.
        VStack(alignment: .leading, spacing: 0) {
            header
                .pageMargins()
                .padding(.top, Metrics.pageTop)
                .padding(.bottom, 18)
            ScrollView {
                VStack(alignment: .leading, spacing: 18) {
                    if app.companyDirectory.isEmpty {
                        EmptyNote(systemImage: "building.2", title: "No companies yet", message: "They appear here once the questions have downloaded.")
                            .frame(maxWidth: .infinity)
                    } else {
                        cards
                    }
                }
                .pageMargins()
                .padding(.bottom, 26)
            }
            .keepsScrollPlace(app, key: "scrollY.companies")
        }
        .onChange(of: app.companiesChoices) { shownPins = Set(app.progress.pinnedCompanies) }
        .onChange(of: app.companiesArrivals) { shownPins = Set(app.progress.pinnedCompanies) }
    }

    /// What the page says when neither card has a row. Nothing pinned comes before the search: no name could match then.
    static func emptyNote(show: CompanyBrowse.Show, query: String, nothingPinned: Bool) -> (systemImage: String, title: String, message: String)? {
        if show == .pinned, nothingPinned || query.isEmpty {
            return ("pin", "Nothing pinned yet", "Pin a company with the pin on its row. It waits here and in the sidebar.")
        }
        guard !query.isEmpty else { return nil }
        return ("magnifyingglass", show == .pinned ? "No pinned company matches “\(query)”" : "No company matches “\(query)”", "Try another name.")
    }

    /// A card heading's count, in words as Lists' headings have it.
    static func countLabel(_ count: Int) -> String { Format.count(count, "company", "companies") }

    // MARK: Header

    private var header: some View {
        HStack(alignment: .top, spacing: 0) {
            ScreenTitle(title: "Companies", subtitle: Format.count(app.companiesWithQuestions.count, "company", "companies"))
                .fixedSize()
            Spacer(minLength: 16)
            HStack(alignment: .center, spacing: 10) {
                ChoiceTrack(options: CompanyBrowse.Show.allCases, selection: show, title: \.title,
                            help: { [app] option in option == .pinned && app.progress.pinnedCompanies.isEmpty ? "Nothing pinned yet" : nil },
                            compact: true)
                    .fixedSize()
                // The face says the order the rows are in: during a search that is the closest name first, until an order is picked.
                // As wide as its longest face, so a change of order doesn't move All and Pinned.
                FilterMenu(title: "Order", value: choices.orderTitle, showsTitle: false, marksChoice: false,
                           sizedFor: ["Best match"] + CompanyBrowse.Order.allCases.map(\.title)) {
                    if !query.isEmpty {
                        Toggle("Best match", isOn: Binding(get: { choices.sortsByBestMatch },
                                                           set: { if $0 { app.chooseCompanies { $0.pickBestMatch() } } }))
                    }
                    ForEach(CompanyBrowse.Order.allCases, id: \.self) { choice in
                        Toggle(choice.title, isOn: Binding(get: { !choices.sortsByBestMatch && choices.order == choice },
                                                           set: { if $0 { app.chooseCompanies { $0.pick(choice) } } }))
                    }
                }
                SearchWell(text: search, focusPending: $app.searchFocusPending, prompt: "Search companies", helpText: "Search companies (⌘F)")
                    .frame(minWidth: 140, maxWidth: 260)
                    .layoutPriority(-1)
            }
        }
    }

    // MARK: Cards

    @ViewBuilder private var cards: some View {
        let matches = app.companyMatches(for: query)
        let page = CompanyBrowse.page(all: app.companies(in: choices.order), everyone: app.allCompanyEntries, pinned: shownPins,
                                      choices: choices, matches: matches)
        if !page.pinned.isEmpty {
            CompanyCard(app: app, title: "Pinned", entries: page.pinned)
        }
        if !page.all.isEmpty {
            CompanyCard(app: app, title: "All companies", entries: page.all)
        }
        if page.pinned.isEmpty, page.all.isEmpty,
           let note = Self.emptyNote(show: choices.show, query: query, nothingPinned: app.progress.pinnedCompanies.isEmpty) {
            EmptyNote(systemImage: note.systemImage, title: note.title, message: note.message)
                .frame(maxWidth: .infinity)
        }
    }
}

/// Companies in one card under a heading that says how many it holds, as Lists' headings do, a row each, in one lazy column at
/// every width.
private struct CompanyCard: View {
    @Bindable var app: AppModel
    let title: String
    let entries: [CompanyBrowse.Entry]

    var body: some View {
        VStack(alignment: .leading, spacing: 8) {
            HStack(spacing: 8) {
                SectionLabel(title)
                Text(CompaniesView.countLabel(entries.count)).font(.ui(11.5)).foregroundStyle(Palette.label3).monospacedDigit()
            }
            .padding(.horizontal, 2)
            .accessibilityElement(children: .combine)
            .accessibilityAddTraits(.isHeader)
            RowGrid(items: entries, id: \.id, rule: .between(inset: 14), maxColumns: 1) { entry in
                CompanyRow(app: app, entry: entry)
            }
            .padding(4)
            .background(Palette.card, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        }
    }
}

private struct CompanyRow: View {
    /// Fixed, so the lazy list knows how tall it is before drawing it and a kept scroll lands where it was.
    static let height: CGFloat = 52

    @Bindable var app: AppModel
    let entry: CompanyBrowse.Entry
    @State private var hovering = false

    var body: some View {
        let pinned = app.isPinned(company: entry.id)
        HStack(spacing: 14) {
            CompanyTile(name: entry.name, size: 32)
            Text(entry.name).font(.ui(14, .semibold)).foregroundStyle(Palette.label).lineLimit(1).help(entry.name)
                .frame(maxWidth: .infinity, alignment: .leading)
            Text(entry.questions > 0 ? Format.count(entry.questions, "question") : "No questions yet")
                .font(.ui(13)).foregroundStyle(entry.questions > 0 ? Palette.label2 : Palette.label3).monospacedDigit()
            // Always there, quiet until it counts: a pin is one click from any row, by mouse or by VoiceOver.
            Button { app.togglePin(company: entry.id) } label: {
                Image(systemName: pinned ? "pin.fill" : "pin")
                    .font(.ui(13))
                    .foregroundStyle(pinned ? Palette.accentText : hovering ? Palette.label2 : Palette.glyph3)
                    .frame(width: 28, height: 28)
                    .contentShape(Rectangle())
            }
            .buttonStyle(HoverLift())
            .help(pinned ? "Unpin \(entry.name)" : "Pin \(entry.name)")
            .accessibilityLabel(pinned ? "Unpin \(entry.name)" : "Pin \(entry.name)")
        }
        .padding(.leading, 12)
        .padding(.trailing, 10)
        .frame(height: Self.height)
        .background { RowBackground(selected: false, hovering: hovering, radius: 10) }
        .contentShape(Rectangle())
        .onTapGesture { app.open(.company(entry.id)) }
        .onHover { hovering = $0 }
        .contextMenu {
            Button("Open") { app.open(.company(entry.id)) }
            Button(pinned ? "Unpin" : "Pin") { app.togglePin(company: entry.id) }
        }
        .accessibilityElement(children: .combine)
        .accessibilityAddTraits(.isButton)
        .accessibilityAction { app.open(.company(entry.id)) }
        .accessibilityAction(named: pinned ? "Unpin" : "Pin") { app.togglePin(company: entry.id) }
    }
}
