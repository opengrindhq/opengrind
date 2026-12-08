import AppKit
import Foundation
import OpenGrindData
import OpenGrindDossier
import OpenGrindSession

/// `--shell-tour --snapshots=<dir>`: Home and Explore (each category, a search, a filter, a
/// sort), the progress notice, a problem banner, the update banner and the required-update screen, in light and
/// dark at a small and a large window. Saved by `WindowSnapshot`, then the app quits. The
/// notices are put on screen for the picture and taken off again; nothing is saved. Every
/// picture also checks that the controls in the toolbar row take clicks (`BandCheck`).
@MainActor
enum ShellTour {
    /// The narrowest window the library allows, and a wide one.
    static let sizes = [(NSSize(width: 1800, height: 1000), "large"), (NSSize(width: 1100, height: 700), "small")]

    static func run(_ app: AppModel) async {
        // The tour presses keys that save a mark, adds a list and moves the panels' stored widths.
        app.options.refuseUnsafeTour()
        try? await Task.sleep(for: .seconds(1.5))
        guard let directory = app.options.snapshotDirectory else { return NSApp.terminate(nil) }
        func snap(_ name: String) async {
            try? await Task.sleep(for: .milliseconds(700))
            await WindowSnapshot.saveAll(name, into: directory)
            BandCheck.log(name, into: directory)
        }
        let window = NSApp.windows.first { $0.isVisible && $0.canBecomeMain }
        if app.options.tourOthers {
            for (size, label) in sizes {
                window?.setContentSize(size)
                for appearance in [AppAppearance.light, .dark] {
                    app.appearance = appearance
                    let suffix = "\(label)-\(appearance == .light ? "light" : "dark")"
                    for section in [AppModel.Section.lists, .companies, .feed, .share, .history, .settings] {
                        if section == .settings { app.settingsPane = .account }
                        app.go(section)
                        await snap("\(section.rawValue)-\(suffix)")
                    }
                    app.go(.explore)
                    if let first = app.repo?.exploreIDs(app.exploreScreenModel().query).first,
                       let row = app.repo?.exploreRows(rids: [first], for: app.exploreScreenModel().query).first {
                        app.open(.question(row.id))
                        await snap("question-\(suffix)")
                        QuestionTabRequest.current = .askedAt
                        await snap("question-asked-\(suffix)")
                        QuestionTabRequest.current = nil
                        app.startSession(on: row.id, kind: .practice)
                        await snap("setup-\(suffix)")
                    }
                    let keptDraft = app.progress.draft
                    var draft = ShareDraft()
                    draft.company = "amazon"
                    app.progress.draft = draft
                    app.go(.share)
                    await snap("share-ladder-\(suffix)")
                    app.progress.draft = keptDraft
                    app.go(.lists)
                    app.open(.list("blind-75"))
                    await snap("list-path-\(suffix)")
                    app.go(.companies)
                    app.open(.company("amazon"))
                    await snap("company-\(suffix)")
                    CompanyTourRequest.tab = .questions
                    await snap("company-questions-\(suffix)")
                    CompanyTourRequest.tab = nil
                    CompanyTourRequest.band = "senior"
                    await snap("company-contributed-\(suffix)")
                    CompanyTourRequest.band = "entry"
                    await snap("company-wider-\(suffix)")
                    CompanyTourRequest.band = nil
                    app.go(.companies)
                    app.open(.company("google"))
                    await snap("company-early-\(suffix)")
                    // A Behavioural question and a Fundamentals card, opened from Explore as a person would.
                    let explore = app.exploreScreenModel()
                    for category in ["behavioural", "fundamentals"] {
                        app.go(.explore)
                        explore.category = category
                        guard let first = explore.listedIDs().first else { continue }
                        app.openRow(first, among: explore.listedIDs(), title: explore.categoryName)
                        await snap("\(category == "behavioural" ? "story" : "card")-\(suffix)")
                        if category == "fundamentals" {
                            CardTourRequest.shared.reveals = true
                            await snap("card-revealed-\(suffix)")
                            CardTourRequest.shared.reveals = false
                        }
                    }
                    explore.category = "dsa"
                    // A round practised from the company page: first, middle and last of its questions.
                    app.go(.companies)
                    app.open(.company("amazon"))
                    if let round = app.repo?.loopPage(company: "amazon", family: "swe", band: "mid")?.stages.flatMap(\.rounds).first(where: { $0.questions.lazy.filter { !app.isCard($0.id) }.count > 2 }) {
                        let ids = round.questions.map(\.id).filter { !app.isCard($0) }
                        app.openQuestion(ids[0], deck: ids, deckTitle: round.kindName)
                        await snap("round-first-\(suffix)")
                        app.stepDeck(to: ids[1])
                        await snap("round-next-\(suffix)")
                        app.stepDeck(to: ids[ids.count - 1])
                        await snap("round-last-\(suffix)")
                    }
                    // Each category in one list, so the rows can be compared; and the side panel of a question in many lists.
                    let kept = app.progress.myLists
                    let rows = ["dsa", "system-design", "behavioural", "fundamentals"].flatMap { category -> [CatalogLists.Item] in
                        var query = CatalogRepository.ExploreQuery()
                        query.category = category
                        query.limit = 2
                        return (app.repo.map { $0.questionIDs(rids: $0.exploreIDs(query)) } ?? []).map { CatalogLists.Item(id: $0) }
                    }
                    app.progress.myLists.append(.init(id: "tour-mixed", name: "Tour: every category", kind: .mine, description: "", items: rows))
                    app.go(.lists)
                    app.open(.list("tour-mixed"))
                    await snap("list-mixed-\(suffix)")
                    app.back()
                    app.progress.myLists = kept
                    if let busiest = ["alien-dictionary", "two-sum", "lru-cache"].first(where: { app.entry($0) != nil }) {
                        app.go(.explore)
                        app.openQuestion(busiest)
                        await snap("question-many-lists-\(suffix)")
                        QuestionTabRequest.current = .askedAt
                        await snap("question-many-asked-\(suffix)")
                        QuestionTabRequest.current = nil
                    }
                    app.go(.companies)
                    app.open(.company("stripe"))
                    await snap("company-no-page-\(suffix)")
                }
            }
            app.appearance = .light
            window?.setContentSize(sizes[0].0)
            await NavigationCheck.run(app, into: directory, snap: snap)
            return NSApp.terminate(nil)
        }
        let explore = app.exploreScreenModel()
        for (size, label) in sizes {
            window?.setContentSize(size)
            for appearance in [AppAppearance.light, .dark] {
                app.appearance = appearance
                let suffix = "\(label)-\(appearance == .light ? "light" : "dark")"
                app.go(.home)
                await snap("home-\(suffix)")
                if app.progress.goal?.list != nil {
                    app.goToGoal()
                    await snap("goal-\(suffix)")
                }
                app.go(.explore)
                try? await Task.sleep(for: .milliseconds(300))
                explore.refreshIfNeeded()
                for category in explore.categories.map(\.id) {
                    explore.category = category
                    await snap("explore-\(category)-\(suffix)")
                }
                explore.category = "dsa"
                explore.search = "longest sub"
                await snap("explore-search-\(suffix)")
                // A search in a column of subjects stays in the subject lit, and keeps going when another is chosen.
                explore.show(category: "system-design")
                explore.search = "recommendation"
                await snap("explore-subject-search-\(suffix)")
                if let other = explore.subjects.first(where: { $0.id != explore.track && explore.shownCount($0) > 0 }) {
                    explore.chooseSubject(other.id)
                    await snap("explore-subject-search-moved-\(suffix)")
                }
                explore.show(category: "fundamentals")
                explore.chooseSubject("python")
                explore.search = "tcp handshake"
                await snap("explore-subject-search-elsewhere-\(suffix)")
                explore.show(category: "dsa")
                explore.level = 3
                explore.sort(by: .title)
                await snap("explore-hard-by-title-\(suffix)")
                explore.clearFilters()
                explore.useDefaultOrder()
                explore.search = "zzzz no such words"
                await snap("explore-nothing-\(suffix)")
                explore.search = ""
                if label == "large" {
                    let notice = app.userNotice
                    app.userNotice = UserNoticeText.text(.restoredFromSnapshot(date: Date(timeIntervalSince1970: 1_793_000_000), damagedFile: "user.db.damaged"))
                    app.updateStatus = .available(latest: "9.9.0", notes: "Example notes for the picture.")
                    app.appProblem = "Your progress couldn't be saved: an example for the picture."
                    app.go(.home)
                    await snap("notices-\(suffix)")
                    app.userNotice = notice
                    app.appProblem = nil
                    app.updateStatus = .required(minimum: "9.9.0", notes: nil)
                    await snap("required-\(suffix)")
                    app.refreshUpdateStatus()
                    app.isImportingProgress = true
                    await snap("importing-\(suffix)")
                    app.isImportingProgress = false
                    app.tourShowsRecovery = true
                    await snap("recovery-\(suffix)")
                    app.tourShowsRecovery = false
                }
            }
        }
        NSApp.terminate(nil)
    }
}
