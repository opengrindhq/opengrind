import Foundation
import OpenGrindSession
import SwiftUI

/// What a stop opens on Home beyond its page: a box over it, or letters typed. Nothing but a tour sets it.
@MainActor @Observable
final class HomeTourRequest {
    static let shared = HomeTourRequest()

    enum Box: Equatable { case change, more, company(String) }
    var box: Box?
    /// The first screen's answers.
    @ObservationIgnored var preparing: Preparing?
}

/// The shared tour's stops for the first screen, Home and Lists: who they are for, what is open over them, and what a few weeks of use
/// leave on them.
@MainActor
extension SharedTour {
    /// `swe+ml@3-5`: choices and years by their ids in shared/home.json; `none` for neither.
    static func preparing(_ text: Substring) -> Preparing? {
        guard text != "none" else { return Preparing() }
        let parts = text.split(separator: "@")
        guard parts.count == 2, let years = HomeFile.shared.years.first(where: { $0.id == parts[1] }) else { return nil }
        let choices = parts[0].split(separator: "+").map(String.init)
        guard choices.allSatisfy({ id in HomeFile.shared.choices.contains { $0.id == id } }) else { return nil }
        return Preparing(choices: choices, years: years.id)
    }

    /// `home:<who>[/<round>[/<box>]]` and `lists:<who>`.
    static func openHome(_ screen: String, _ argument: String, _ app: AppModel) -> Bool {
        let parts = argument.split(separator: "/")
        guard let first = parts.first, let who = preparing(first) else { return false }
        app.settings.preparing = who
        app.go(screen == "lists" ? .lists : .home)
        guard screen == "home", parts.count > 1 else { return true }
        guard HomeFile.shared.tabs(for: who).contains(where: { $0.id == parts[1] }) else { return false }
        app.setMemo("round", String(parts[1]))
        guard parts.count > 2 else { return true }
        switch parts[2] {
        case "change": HomeTourRequest.shared.box = .change
        case "more": HomeTourRequest.shared.box = .more
        default:
            let company = parts[2].split(separator: "=")
            guard company.count == 2, company[0] == "company" else { return false }
            HomeTourRequest.shared.box = .company(String(company[1]))
        }
        return true
    }

    /// `random:<question id>`: the question as Home's Random question opens it.
    static func openRandom(_ id: String, _ app: AppModel) -> Bool {
        guard app.entry(id) != nil else { return false }
        app.go(.home)
        app.openQuestion(id)
        app.setMemo(AppModel.randomMemoKey, "coding")
        return true
    }

    /// The names of the sample lists, by what `list:` calls them after `weeks`, `own` or `goal`.
    static let sampleLists = ["own-graphs": "Graphs I keep missing", "own-designs": "Weekend designs", "own-onsite": "Google onsite", "own-empty": "January interviews"]

    /// `weeks:<open>`, `own:<open>` and `goal:<open>`: a stop after a few weeks of use, each adding to the one before. Questions done and
    /// tried; two pinned lists and lists of your own; a goal two weeks away. What was there before comes back after the picture.
    static func addSampleUse(_ level: String, _ app: AppModel) {
        let coding = app.list("blind-75")?.items.map(\.id) ?? []
        let designs = app.list("system-design-hld-core")?.items.map(\.id) ?? []
        var progress = app.progress
        for index in [0, 1, 2, 4, 10, 11, 13, 14, 16, 22, 23, 25, 28] where coding.indices.contains(index) { progress.marks[coding[index]] = .init(status: .solved) }
        for index in [3, 12] where coding.indices.contains(index) { progress.marks[coding[index]] = .init(status: .attempted) }
        for id in designs.prefix(3) { progress.marks[id] = .init(status: .solved) }
        app.progress = progress
        guard level != "weeks" else { return }
        let graphs = "number-of-islands clone-graph course-schedule pacific-atlantic-water-flow alien-dictionary graph-valid-tree rotting-oranges word-ladder network-delay-time"
        app.createList(named: sampleLists["own-empty"]!)
        app.createList(named: sampleLists["own-designs"]!, sections: [("System design", Array(designs.dropFirst(4).prefix(8)))])
        app.createList(named: sampleLists["own-graphs"]!, sections: [("Coding", graphs.split(separator: " ").map(String.init).filter { app.entry($0) != nil })])
        // Under the topics of the list they come from, as bringing that list in leaves them.
        let asked = Set(coding.prefix(28))
        let topics = (app.list("blind-75")?.list.groups ?? []).map { (name: $0.name, questions: $0.allItems.map(\.id).filter(asked.contains)) }.filter { !$0.questions.isEmpty }
        let onsite = app.createList(named: sampleLists["own-onsite"]!, sections: topics + [("System design", Array(designs.prefix(14)))])
        for id in ["blind-75", "system-design-hld-core"] where app.list(id) != nil && !app.isPinned(list: id) { app.togglePin(id) }
        guard level == "goal" else { return }
        app.setGoal(title: sampleLists["own-onsite"]!, list: onsite, date: Calendar.current.date(byAdding: .day, value: 14, to: .now), company: "google", family: "swe", band: "mid")
    }
}
