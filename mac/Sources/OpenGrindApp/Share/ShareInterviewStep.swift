import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Step 1: one answer a line, mostly by tapping. The company, when, the role and level on the company's own ladder, which parts of
/// the process there were, and how it went.
struct ShareInterviewStep: View {
    @Bindable var app: AppModel
    @Binding var draft: ShareDraft

    var body: some View {
        VStack(alignment: .leading, spacing: 22) {
            group("Company") { company }
            group("When") { when }
            if !draft.company.isEmpty {
                group(ladder.isEmpty ? "Role and level" : "Role and level at \(app.companyName(draft.company))", optional: true) { roleAndLevel }
            }
            group("Which parts you did") { parts }
            group("How did it go?", optional: true) { outcome }
        }
    }

    private func group<Content: View>(_ label: String, optional: Bool = false, @ViewBuilder content: () -> Content) -> some View {
        VStack(alignment: .leading, spacing: 9) {
            ShareLabel(label, optional: optional)
            content()
        }
    }

    // MARK: Company

    private var company: some View {
        let name = draft.company.isEmpty ? nil : app.companyName(draft.company)
        return Dropdown(
            title: "Company", items: companyItems, selection: draft.company.isEmpty ? nil : draft.company, listWidth: 280,
            filterable: true, searchesNames: true, identifier: "Share company", chrome: false, onChoose: choose
        ) {
            HStack(spacing: 9) {
                if let name {
                    CompanyTile(name: name, size: 22)
                    Text(name).font(.ui(13, .medium)).foregroundStyle(Palette.label)
                } else {
                    Image(systemName: "magnifyingglass").font(.ui(11.5, .medium)).foregroundStyle(Palette.label3)
                    Text("Choose a company").font(.ui(13)).foregroundStyle(Palette.prompt)
                }
                Spacer(minLength: 8)
                if name != nil { Text("Change").font(.ui(12, .medium)).foregroundStyle(Palette.accentText) }
            }
            .padding(.horizontal, 10)
            .frame(width: 340, height: 36)
            .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 8, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 8, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
        }
    }

    private var companyItems: [DropdownItem<String>] {
        if app.companyDirectory.isEmpty { return [DropdownItem(id: "", kind: .note, title: "No companies yet")] }
        return app.companyDirectory.map { DropdownItem(id: $0.id, title: $0.name, keywords: $0.aliases?.joined(separator: " ")) }
    }

    /// Another company has another ladder: words picked from the old one go, words typed stay.
    private func choose(_ id: String) {
        guard id != draft.company else { return }
        draft.company = id
        draft.leaveLadder()
    }

    // MARK: When

    @ViewBuilder private var when: some View {
        let chosen = ShareFlow.when(of: draft.date)
        HStack(spacing: 6) {
            ForEach(ShareFlow.When.allCases, id: \.self) { option in
                ShareChip(title: option.title, isOn: chosen == option) {
                    guard chosen != option else { return }
                    draft.date = ShareFlow.date(for: option)
                    if draft.precision == "day" { draft.precision = "month" }
                }
            }
            if chosen == .earlier { monthAndYear.padding(.leading, 6) }
        }
    }

    private var monthAndYear: some View {
        let utc = ShareFlow.utc
        let parts = utc.dateComponents([.year, .month], from: draft.date)
        let now = utc.dateComponents([.year, .month], from: Date())
        let year = parts.year ?? now.year ?? 2026
        let months = DateFormatter().monthSymbols ?? []
        // Earlier is two months back or more: this month and last month have their own chips.
        let latest = utc.dateComponents([.year, .month], from: ShareFlow.date(for: .earlier))
        let monthItems = months.enumerated().map { index, name in
            DropdownItem(id: index + 1, title: name, isEnabled: year < (latest.year ?? 0) || index + 1 <= (latest.month ?? 12))
        }
        let yearItems = (0..<4).map { (latest.year ?? 2026) - $0 }.map { DropdownItem(id: $0, title: String($0)) }
        return HStack(spacing: 6) {
            Dropdown(title: "Month", items: monthItems, selection: parts.month, listWidth: 150, filterable: false, identifier: "Share month",
                     onChoose: { setMonth(year: year, month: $0) })
            Dropdown(title: "Year", items: yearItems, selection: year, listWidth: 90, filterable: false, identifier: "Share year",
                     onChoose: { setMonth(year: $0, month: parts.month ?? 1) })
        }
    }

    private func setMonth(year: Int, month: Int) {
        let utc = ShareFlow.utc
        guard let date = utc.date(from: DateComponents(year: year, month: month, day: 1)) else { return }
        draft.date = min(date, ShareFlow.date(for: .earlier))
        draft.precision = "month"
    }

    // MARK: Role and level

    private var ladder: [(family: CatalogRepository.Family, rungs: [CatalogRepository.Rung])] {
        draft.company.isEmpty ? [] : app.repo?.ladder(company: draft.company) ?? []
    }

    @ViewBuilder private var roleAndLevel: some View {
        let families = ladder
        if families.isEmpty {
            // A company with no ladder: the words, typed.
            HStack(spacing: 10) {
                PromptedField("Software engineer", text: $draft.role, prompt: "Software engineer").frame(width: 200)
                PromptedField("SDE II, L4, Senior…", text: $draft.level, prompt: "SDE II, L4, Senior…").frame(width: 160)
            }
        } else {
            let current = families.first { $0.family.id == draft.family } ?? families.first
            VStack(alignment: .leading, spacing: 8) {
                if families.count > 1 {
                    WrappingRow(spacing: 6) {
                        ForEach(families, id: \.family.id) { entry in
                            ShareChip(title: entry.family.name, isOn: entry.family.id == current?.family.id && draft.family != nil) { pickFamily(entry) }
                        }
                    }
                }
                WrappingRow(spacing: 6) {
                    ForEach(current?.rungs ?? [], id: \.band) { rung in
                        ShareChip(title: rung.label, isOn: draft.band == rung.band && draft.family == current?.family.id) { pickBand(rung, in: current) }
                    }
                    ShareChip(title: "Not sure", isOn: draft.family != nil && draft.band == nil) { notSure(current) }
                }
            }
        }
    }

    private func pickFamily(_ entry: (family: CatalogRepository.Family, rungs: [CatalogRepository.Rung])) {
        draft.family = entry.family.id
        draft.role = entry.family.name
        if !entry.rungs.contains(where: { $0.band == draft.band }) {
            draft.band = nil
            draft.level = ""
        }
    }

    private func pickBand(_ rung: CatalogRepository.Rung, in entry: (family: CatalogRepository.Family, rungs: [CatalogRepository.Rung])?) {
        guard let entry else { return }
        if draft.band == rung.band, draft.family == entry.family.id {
            draft.band = nil
            draft.level = ""
            return
        }
        draft.family = entry.family.id
        draft.role = entry.family.name
        draft.band = rung.band
        draft.level = rung.label
    }

    private func notSure(_ entry: (family: CatalogRepository.Family, rungs: [CatalogRepository.Rung])?) {
        guard let entry else { return }
        draft.family = entry.family.id
        draft.role = entry.family.name
        draft.band = nil
        draft.level = ""
    }

    // MARK: Parts and outcome

    private var parts: some View {
        HStack(spacing: 6) {
            ForEach(ShareFlow.parts, id: \.id) { part in
                let on = (draft.parts ?? []).contains(part.id)
                ShareChip(title: part.name, isOn: on, systemImage: on ? "checkmark" : nil) {
                    var ticked = draft.parts ?? []
                    if on { ticked.removeAll { $0 == part.id } } else { ticked.append(part.id) }
                    draft.parts = ShareFlow.parts.map(\.id).filter(ticked.contains)
                    ShareFlow.applyStages(&draft)
                }
            }
        }
    }

    private var outcome: some View {
        HStack(spacing: 6) {
            ForEach(ShareFlow.outcomes, id: \.id) { option in
                ShareChip(title: option.title, isOn: draft.outcome == option.id) {
                    draft.outcome = draft.outcome == option.id ? nil : option.id
                }
            }
        }
    }
}
