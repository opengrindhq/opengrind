import AppKit
import Foundation
import OpenGrindSession

/// The click tour's pages: every section, and every kind of page pushed in one, each reached the
/// way a person reaches it so its back button has somewhere to go.
extension ClickTour {
    static func pages(_ app: AppModel) -> [Page] {
        let explore = app.exploreScreenModel()
        func section(_ name: String, _ section: AppModel.Section) -> Page {
            Page(name: name) { app in app.go(section); return true }
        }
        /// Explore on `category`, with no filter and the list in its first order.
        func showExplore(_ app: AppModel, _ category: String) {
            app.go(.explore)
            explore.category = category
            explore.clearFilters()
            if explore.query.sort != .timesAsked || explore.query.reversed { explore.useDefaultOrder() }
        }
        /// A question opened from Explore's list, on `tab` when it has tabs.
        func question(_ name: String, category: String, id: String?, tab: QuestionTabRequest.Tab? = nil,
                      then: ((AppModel, String) async -> Void)? = nil) -> Page {
            Page(name: name) { app in
                guard let id else { return false }
                showExplore(app, category)
                QuestionTabRequest.current = tab
                app.openQuestion(id)
                try? await Task.sleep(for: .milliseconds(250))
                QuestionTabRequest.current = nil
                await then?(app, id)
                return true
            }
        }

        var pages = [section("home", .home)]
        // The Goal page, as the sidebar's goal tile opens it: `prepare` gave the tour a goal.
        pages.append(Page(name: "goal") { app in
            guard app.progress.goal?.list != nil else { return false }
            app.goToGoal()
            return true
        })
        for category in app.shownCategories {
            pages.append(Page(name: "explore-\(category.id)") { app in showExplore(app, category.id); return true })
        }
        pages += [section("lists", .lists), section("companies", .companies)]
        // Companies in each of its states, reached as a person does: the choices made, a company opened, then Back. The pins are put
        // back as they were by the last of them.
        let keptPins = app.progress.pinnedCompanies
        func companies(_ name: String, pins: [String]?, show: CompanyBrowse.Show = .all, order: CompanyBrowse.Order = .mostAsked,
                       search: String = "") -> Page {
            Page(name: name) { app in
                let ids = app.companies(in: .mostAsked).map(\.id)
                guard let open = ids.first else { return false }
                app.progress.pinnedCompanies = pins ?? keptPins
                app.go(.companies)
                app.chooseCompanies { choices in
                    choices.show = show
                    choices.pick(order)
                    choices.type(search)
                }
                app.open(.company(open))
                try? await Task.sleep(for: .milliseconds(200))
                app.back()
                return true
            }
        }
        let twoPins = Array(app.companies(in: .mostAsked).prefix(2).map(\.id))
        pages += [companies("companies-pinned", pins: twoPins, show: .pinned), companies("companies-pinned-none", pins: [], show: .pinned),
                  companies("companies-a-to-z", pins: nil, order: .name), companies("companies-search", pins: nil, search: "am")]
        pages += [section("feed", .feed), section("share", .share)]
        pages.append(Page(name: "share-filled") { app in
            app.progress.draft = ScreensTour.sampleDraft(app)
            app.go(.share)
            return true
        })
        pages.append(section("history", .history))
        for (index, entry) in app.history.prefix(2).enumerated() {
            pages.append(Page(name: "report-\(index + 1)") { app in
                app.go(.history)
                app.openReport(entry.id)
                return true
            })
        }
        for pane in SettingsPane.allCases {
            pages.append(Page(name: "settings-\(pane.rawValue)") { app in
                app.settingsPane = pane
                app.go(.settings)
                return true
            })
        }

        let dsa = NavigationCheck.firstQuestion(app, in: "dsa")
        for tab in QuestionTabRequest.Tab.allCases {
            pages.append(question("question-dsa-\(tab.rawValue)", category: "dsa", id: dsa, tab: tab))
        }
        let sql = NavigationCheck.firstQuestion(app, in: "sql")
        for tab in QuestionTabRequest.Tab.allCases {
            pages.append(question("question-sql-\(tab.rawValue)", category: "sql", id: sql, tab: tab))
        }
        // The start sheet is a sheet over a page, not a page: `--start-sheet-tour` draws it and the app's tests click it.
        let design = app.systemDesign.index?.questions.first(where: \.hasSolution)?.id
        for tab in [QuestionTabRequest.Tab.problem, .askedAt, .solutions, .attempts] {
            pages.append(question("design-\(tab.rawValue)", category: "system-design", id: design, tab: tab))
        }
        pages.append(question("story", category: "behavioural", id: NavigationCheck.firstQuestion(app, in: "behavioural")))
        let card = NavigationCheck.firstQuestion(app, in: "fundamentals")
        pages.append(question("fundamentals", category: "fundamentals", id: card))
        pages.append(question("fundamentals-revealed", category: "fundamentals", id: card) { _, _ in
            CardTourRequest.shared.reveals = true
            try? await Task.sleep(for: .milliseconds(200))
            CardTourRequest.shared.reveals = false
        })
        pages.append(Page(name: "fundamentals-review") { app in
            showExplore(app, "fundamentals")
            let explore = app.exploreScreenModel()
            let cards = explore.listedIDs().prefix(9)
            guard !cards.isEmpty else { return false }
            // Marks under the tour's own data root, so Review has all three groups.
            let now = Date()
            for (index, id) in cards.enumerated() where app.rooms.marks[id] == nil {
                app.rooms.mark(CardMark.allCases[index % 3], card: id, at: now.addingTimeInterval(Double(-86_400 * (index + 1))))
            }
            explore.refreshIfNeeded()
            explore.track = ExploreModel.reviewTrack
            guard let first = explore.listedIDs().first else { return false }
            app.showCard(first, among: explore.listedIDs(), title: nil)
            return true
        })

        // The search box, with nothing typed and with a few letters.
        func search(_ name: String, typed: String) -> Page {
            Page(name: name, open: { app in
                app.recentPlaces = RecentPlaces(targets: [dsa.map(SearchHit.Target.question), .list("dsa-essential-150"), .company("amazon")].compactMap { $0 })
                app.go(.explore)
                app.openSearch()
                app.searchBox?.text = typed
                try? await Task.sleep(for: .milliseconds(300))
                return app.searchBox != nil
            }, inPanel: false)
        }
        pages += [search("search-empty", typed: ""), search("search-typed", typed: "ama")]

        // One list of each kind, opened from Lists.
        var kinds: [String] = []
        for list in app.allLists where !kinds.contains(list.kind.rawValue) {
            kinds.append(list.kind.rawValue)
            pages.append(Page(name: "list-\(list.kind.rawValue)") { app in
                app.go(.lists)
                app.open(.list(list.id))
                return true
            })
        }

        // A company with a page, on each of its tabs; one with an early page; one with none.
        for tab in CompanyScreen.Tab.allCases {
            pages.append(Page(name: "company-\(tab.id.lowercased().replacingOccurrences(of: " ", with: "-"))") { app in
                app.go(.companies)
                app.open(.company("amazon"))
                // The tab the page was left on, as Back would find it.
                app.setMemo("tab", tab.rawValue)
                return true
            })
        }
        // Looked at, not clicked: the page as it opens, a round's See all questions landing below the stuck bar, and the same
        // page narrow enough that the level strip gives way.
        pages.append(Page(name: "company-look", open: { app in
            app.openCompany("amazon", in: .companies)
            return true
        }, clicks: false))
        pages.append(Page(name: "company-see-all", open: { app in
            app.openCompany("amazon", in: .companies)
            try? await Task.sleep(for: .milliseconds(500))
            CompanyTourRequest.shared.seeAll = "system-design"
            try? await Task.sleep(for: .milliseconds(800))
            return true
        }, clicks: false))
        for company in ["google", "stripe"] {
            pages.append(Page(name: "company-\(company)") { app in
                app.go(.companies)
                app.open(.company(company))
                return true
            })
        }

        // A post: the catalog's first, and your own held one (`prepare`).
        if let post = app.feed.first?.id {
            pages.append(Page(name: "post") { app in app.go(.feed); app.open(.experience(post)); return true })
        }
        if let mine = app.progress.myPosts.first?.experience.id {
            pages.append(Page(name: "post-mine") { app in app.go(.feed); app.open(.experience(mine)); return true })
        }

        // The sheets of the list and goal flows, opened as the Lists page and Home's banner open them.
        let curated = app.allLists.first { $0.kind == .path }?.id
        var sheets: [(String, ListSheet)] = [("sheet-new", .combine()), ("sheet-combine", .combine(with: curated)), ("sheet-goal", .setGoal()),
                                             ("sheet-goal-search", .setGoal(search: "ama"))]
        if let curated { sheets.append(("sheet-duplicate", .duplicate(curated))) }
        for (name, sheet) in sheets {
            pages.append(Page(name: name, open: { app in
                if case .setGoal = sheet { app.go(.home) } else { app.go(.lists) }
                app.listSheet = sheet
                try? await Task.sleep(for: .milliseconds(400))
                return true
            }, window: { _ in ClickTour.mainWindow?.sheets.first }, inPanel: false))
        }

        // The sheet a company's page opens, plain and with its tick on.
        for (name, makeGoal) in [("sheet-company", false), ("sheet-company-goal", true)] {
            pages.append(Page(name: name, open: { app in
                app.openCompany("amazon", tab: .questions, in: .companies)
                try? await Task.sleep(for: .milliseconds(400))
                let rung = app.repo?.ladder(company: "amazon").first
                app.listSheet = app.companyListDraft(company: "amazon", family: rung?.family.id, band: rung?.rungs.first { $0.band == "mid" }?.band, makeGoal: makeGoal).map(ListSheet.company)
                try? await Task.sleep(for: .milliseconds(400))
                return true
            }, window: { _ in ClickTour.mainWindow?.sheets.first }, inPanel: false, clicks: false))
        }

        // A company whose role and level are the goal's own: its goal and Open goal in place of the buttons.
        pages.append(Page(name: "company-your-goal", open: { app in
            let rung = app.repo?.ladder(company: "amazon").first
            let band = rung?.rungs.first { $0.band == "mid" }?.band
            guard let draft = app.companyListDraft(company: "amazon", family: rung?.family.id, band: band) else { return false }
            app.createList(from: draft, named: "", makeGoal: true, date: nil)
            app.openCompany("amazon", tab: .questions, family: rung?.family.id, band: band, in: .companies)
            return true
        }, clicks: false))

        // The Goal page of a goal made from a company's role and level: the link beside its name.
        pages.append(Page(name: "goal-company") { app in
            let rung = app.repo?.ladder(company: "amazon").first
            guard let draft = app.companyListDraft(company: "amazon", family: rung?.family.id, band: rung?.rungs.first { $0.band == "mid" }?.band)
            else { return false }
            app.createList(from: draft, named: "", makeGoal: true, date: Calendar.current.date(byAdding: .day, value: 12, to: Date()))
            app.goToGoal()
            return true
        })

        // The Goal page with a tile for each kind of work, then Home's banner in its other states. `prepare` gave the tour a goal on a short
        // list; these set the others, so they come after the pages that need that goal.
        let kindsOf = app.shownCategories.compactMap { NavigationCheck.firstQuestion(app, in: $0.id) }
        let morePlayable = app.allEntries().filter(\.isPlayable).map(\.id).prefix(10)
        pages.append(Page(name: "goal-kinds") { app in
            let list = app.createList(named: "Goal tour list")
            for id in kindsOf + morePlayable { app.addToMyList(list, question: id) }
            app.setGoal(title: "Many kinds", list: list, date: Calendar.current.date(byAdding: .day, value: 40, to: Date()))
            app.goToGoal()
            return true
        })
        pages.append(Page(name: "home-goal-nolist") { app in
            app.setGoal(title: "No list yet", list: nil)
            app.go(.home)
            return true
        })
        pages.append(Page(name: "home-nogoal") { app in
            app.clearGoal()
            app.go(.home)
            return true
        })

        // The first-run sheet.
        pages.append(Page(name: "onboarding", open: { app in
            app.go(.home)
            app.isOnboardingPresented = true
            try? await Task.sleep(for: .milliseconds(400))
            return true
        }, window: { _ in ClickTour.mainWindow?.sheets.first }, inPanel: false))
        // A question of a list whose every test passes, in the real room: the step on to the next one. Looked at, not clicked.
        pages.append(Page(name: "practice-next", open: { app in
            guard app.toolchains?.installed.contains(.python) == true, let view = app.list("dsa-essential-150") else { return false }
            let ids = app.deckIDs(of: view).filter { app.pageRoute(forQuestion: $0) == .question($0) }
            var picked: (id: String, code: String)?
            for id in ids.prefix(12) {
                let code = (try? await app.loadDossier(id: id))?.solutionLadder.first(where: \.optimal)?.referencePython
                if let code, !code.isEmpty { picked = (id, code); break }
            }
            guard let picked else { return false }
            app.go(.lists)
            app.open(.list(view.id))
            app.openQuestion(picked.id, fromList: view.id)
            app.openPracticeRoom(on: picked.id, language: .python)
            for _ in 0..<100 where app.practice == nil { try? await Task.sleep(for: .milliseconds(100)) }
            guard let practice = app.practice else { return false }
            practice.codeSource = { picked.code }
            try? await Task.sleep(for: .seconds(2))
            if let directory = app.options.snapshotDirectory { await WindowSnapshot.saveAll("practice-opened-at-once", into: directory) }
            practice.run()
            for _ in 0..<600 where app.practiceStep == nil { try? await Task.sleep(for: .milliseconds(100)) }
            try? await Task.sleep(for: .milliseconds(500))
            return app.practiceStep != nil
        }, inPanel: false, clicks: false))
        return pages
    }

    /// Things to click that a fresh data root lacks, all kept under it: two sample reports (as
    /// `ReportLookTour` makes them), a list of your own with two questions, and a post of your own
    /// held for its check. None of it is sent anywhere: the tour never signs in.
    static func prepare(_ app: AppModel) async {
        _ = ReportLookTour.saveSamples(app.store)
        await app.reloadHistory()
        let ids = app.allEntries().filter(\.isPlayable).map(\.id)
        let list = app.createList(named: "Click tour list")
        for id in ids.prefix(2) { app.addToMyList(list, question: id) }
        // A goal on that list, which is the tile however it is pinned, and another list pinned as a row.
        app.togglePin(list)
        app.togglePin("dsa-essential-150")
        app.setGoal(title: "Sample goal", list: list, date: Calendar.current.date(byAdding: .day, value: 12, to: Date()))
        let draft = ScreensTour.sampleDraft(app)
        app.togglePin(company: draft.company)
        let post = Experience(
            id: -2, company: draft.company, role: draft.role, level: draft.level, location: draft.location, date: Date(),
            precision: "month", outcome: draft.outcome, notes: draft.notes, postedAt: Date(),
            rounds: draft.rounds.enumerated().map { index, round in
                Experience.Round(position: index + 1, kind: round.kind, minutes: round.minutes, notes: round.notes.isEmpty ? nil : round.notes,
                                 questions: round.questions, stage: round.stage, category: round.category)
            })
        app.progress.myPosts.append(.init(experience: post, status: "held"))
    }
}
