import OpenGrindSession
import SwiftUI

/// An interview coming up: find the company, and its page has the rounds and makes the goal. Or a goal with no company.
struct InterviewComing: View {
    @Bindable var app: AppModel
    @State private var query = ""
    /// The list of names was closed, by Escape or a click elsewhere, since the last letter.
    @State private var isClosed = false
    /// The name Return opens.
    @State private var lit = 0
    @FocusState private var focused: Bool
    /// The page has been up for a moment. Until then the system may hand the keyboard to the page's one field, which nobody asked for.
    @State private var isSettled = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
        VStack(alignment: .leading, spacing: 0) {
            Text("Interview coming up?").font(.ui(15, .semibold)).tracking(-0.22).foregroundStyle(Palette.label)
                .accessibilityAddTraits(.isHeader)
            Text("See any company's rounds and set a goal.").font(.ui(13)).foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 4.5)
            field.padding(.top, 13)
            ChipFlow(spacing: 6) {
                ForEach(CompanyShortcuts.of(app), id: \.id) { company in
                    CompanyChip(name: company.name) { app.openCompany(company.id) }
                }
            }
            .padding(.top, 11)
            Button { app.listSheet = .setGoal() } label: {
                Text("Set a goal without a company").font(.ui(12.5, .medium)).foregroundStyle(Palette.accentText).contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .disabled(app.progressIsReadOnly)
            .padding(.top, 14)
        }
        .padding(.init(top: 18, leading: 16, bottom: 16, trailing: 16))
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
        .onChange(of: HomeTourRequest.shared.box, initial: true) { was, box in
            if case .company(let text) = box {
                query = text
                focused = true
            } else if case .company = was { query = "" }
        }
        .onChange(of: focused) { if focused, !isSettled, query.isEmpty { focused = false } }
        .task {
            try? await Task.sleep(for: .milliseconds(500))
            isSettled = true
        }
    }

    private var typed: String { query.trimmingCharacters(in: .whitespaces) }
    private var found: [CompanyBrowse.Entry] { Array((app.companyMatches(for: typed) ?? []).prefix(5)) }

    private var field: some View {
        FieldChrome(height: 34, onPage: true) {
            HStack(spacing: 8) {
                Image(systemName: "magnifyingglass").font(.ui(12)).foregroundStyle(Palette.label3)
                PromptedField("Find a company", text: $query, prompt: "Find a company", well: false)
                    .accessibilityLabel("Find a company")
                    .focused($focused)
                    .onSubmit { if found.indices.contains(lit) { open(found[lit]) } }
                    .onKeyPress(.downArrow) { move(1) }
                    .onKeyPress(.upArrow) { move(-1) }
            }
        }
        .onChange(of: query) {
            isClosed = false
            lit = 0
        }
        .cardPopover(isPresented: Binding(get: { !typed.isEmpty && !isClosed }, set: { isClosed = !$0 }), gap: 8, matchesWidth: true) {
            VStack(alignment: .leading, spacing: 0) {
                if found.isEmpty {
                    Text("No company by that name").font(.ui(13)).foregroundStyle(Palette.label2)
                        .padding(.horizontal, 9).frame(height: 38)
                }
                ForEach(Array(found.enumerated()), id: \.element.id) { index, company in
                    CompanyLine(name: company.name, isLit: index == lit, enter: { lit = index }) { open(company) }
                }
            }
            .padding(6)
            .frame(maxWidth: .infinity, alignment: .leading)
        }
    }

    private func move(_ step: Int) -> KeyPress.Result {
        guard !typed.isEmpty, !isClosed, !found.isEmpty else { return .ignored }
        lit = min(max(0, lit + step), found.count - 1)
        return .handled
    }

    private func open(_ company: CompanyBrowse.Entry) {
        query = ""
        app.openCompany(company.id)
    }
}

/// The companies a chip opens: the four most people ask about, that the catalog has.
enum CompanyShortcuts {
    static let ids = ["amazon", "google", "microsoft", "meta"]

    @MainActor static func of(_ app: AppModel) -> [CompanyBrowse.Entry] {
        let known = app.companies(in: .mostAsked)
        return ids.compactMap { id in known.first { $0.id == id } }
    }
}

private struct CompanyChip: View {
    let name: String
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            Text(name).font(.ui(12.5, .medium)).foregroundStyle(Palette.label).lineLimit(1).fixedSize()
                .padding(.horizontal, 11)
                .frame(height: 28)
                .pillSurface(hovering ? Palette.raised2 : Palette.panel, border: hovering ? Palette.accentRing : Palette.line2, height: 28)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
    }
}

private struct CompanyLine: View {
    let name: String
    let isLit: Bool
    let enter: () -> Void
    let action: () -> Void

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Button(action: action) {
            HStack(spacing: 10) {
                CompanyTile(name: name, size: 24)
                Text(name).font(.ui(13.5, .medium)).foregroundStyle(Palette.label).lineLimit(1)
                Spacer(minLength: 0)
            }
            .padding(.horizontal, 9)
            .frame(height: 38)
            .background(isLit ? Palette.fill : .clear, in: shape)
            .contentShape(shape)
        }
        .buttonStyle(.plain)
        .onHover { if $0 { enter() } }
        .accessibilityAddTraits(isLit ? .isSelected : [])
    }
}
