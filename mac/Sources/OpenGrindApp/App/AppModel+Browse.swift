import Foundation
import OpenGrindDossier
import OpenGrindSession

/// A question in a list with the groups it sits under ("Arrays", "Running extremes").
struct ListPlacement: Hashable {
    var item: CatalogLists.Item
    var groups: [String]
}

/// Helpers for Home, Lists and Companies: walking a list in order, what to do next, and the
/// evidence lines those screens share.
extension AppModel {
    /// Every question of a list in order with its groups. A company list's members are grouped
    /// by topic when its rule says so. Questions missing from the catalog are left out.
    func placements(in view: ListView) -> [ListPlacement] {
        var out: [ListPlacement] = []
        if let members = view.members {
            let byTopic = view.list.rule?.groupBy == "topic"
            for member in members.items where workKind(member.id) != nil {
                out.append(.init(item: .init(id: member.id), groups: byTopic ? member.group.map { [topicGroupName($0)] } ?? [] : []))
            }
            return out
        }
        func walk(_ group: CatalogLists.Group, _ trail: [String]) {
            let trail = trail + [group.name]
            for item in group.items ?? [] where workKind(item.id) != nil { out.append(.init(item: item, groups: trail)) }
            for child in group.groups ?? [] { walk(child, trail) }
        }
        for item in view.list.items ?? [] where workKind(item.id) != nil { out.append(.init(item: item, groups: [])) }
        for group in view.list.groups ?? [] { walk(group, []) }
        return out
    }

    /// Done and total over the questions the catalog has (a list may name one it doesn't yet).
    func catalogProgress(of view: ListView, tier: CatalogLists.Tier? = nil) -> (solved: Int, total: Int) {
        progress(of: view, tier: tier)
    }

    /// When you last solved a question: the newest solving session, or a solved mark.
    func lastSolved(_ id: String) -> Date? {
        workFacts.lastSolved(id, history: history, mark: progress.marks[id])
    }

    /// "Microsoft, Amazon, Google": who asks it most, written as Explore writes them; nil with none. The row keeps as many whole names as
    /// its room holds. Every row asks as it draws, so each question is read once per catalog.
    func topCompanies(_ id: String) -> String? {
        if topCompaniesCache.revision != catalogRevision { topCompaniesCache = (catalogRevision, [:]) }
        let names: [String]
        if let known = topCompaniesCache.rows[id] {
            names = known
        } else {
            names = repo?.topCompanies(of: id) ?? []
            topCompaniesCache.rows[id] = names
            topCompaniesReads += 1
        }
        return names.isEmpty ? nil : names.joined(separator: ", ")
    }

    /// A timed interview on an unsolved question from the list, picked at random. The pick
    /// opens on its setup, so it isn't hidden: the screens say so.
    func startAssessment(from shown: [String]) {
        startRandomInterview(from: assessmentPool(shown))
    }

    /// The questions on show that can be the interview: unsolved, and able to be one.
    func assessmentPool(_ shown: [String]) -> [String] {
        shown.filter { !status(of: $0).isSolved && canBeInterview($0) }
    }
}

extension CatalogLists.Rule {
    /// "Last 12 months · by topic", "Last 6 months · ranked".
    var shape: String {
        let span: String
        switch EvidenceWindow(rawValue: window) {
        case .days30?: span = "Last 30 days"
        case .days90?: span = "Last 90 days"
        case .ever?: span = "All time"
        case let window?: span = "Last \(window.months ?? 12) months"
        case nil: span = window
        }
        return "\(span) · \(groupBy == "topic" ? "by topic" : "ranked")"
    }
}
