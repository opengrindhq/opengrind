import AppKit
import Foundation
import OpenGrindSession

/// The shell tour's last part (`--shell-tour --tour-others`): moves through the library the way
/// a person would and checks that each back button names the place it returns to and gets
/// there when clicked, then drags two side panels' edges and double-clicks them back. The
/// clicks and drags go through the app's own event queue to wherever AppKit's hit test sends
/// them, so a button that a scroll view covers fails here as it would for a person. The app
/// stays in the background, and the widths it drags are put back as they were. Each check is
/// logged and written to `navigation-check.txt` beside the pictures.
@MainActor
enum NavigationCheck {
    static func run(_ app: AppModel, into directory: URL, snap: (String) async -> Void) async {
        var lines: [String] = []
        func check(_ what: String, _ passed: Bool) {
            lines.append("\(passed ? "PASS" : "FAIL") \(what)")
            if passed { Log.notice("Navigation check: \(what)") } else { Log.error("Navigation check failed: \(what)") }
        }
        func settle() async { try? await Task.sleep(for: .milliseconds(800)) }

        // Home is only there with no goal: the check runs without one, and puts yours back at the end of this part.
        let goalBefore = app.progress.goal
        app.progress.goal = nil

        // A company opened from Home goes back to Home, not to Companies.
        app.go(.home)
        await settle()
        app.open(.company("amazon"), in: .companies)
        await settle()
        check("a company opened from Home says ‹ Home (it says ‹ \(app.backTitle))", app.backTitle == "Home")
        await snap("nav-company-from-home")
        await clickBack(app)
        check("its back button, clicked, shows Home", app.section == .home && app.path.isEmpty)

        // With a goal Home goes: the goal's tile takes its row, Home's place is the Goal page, and Back from a page opened on
        // Home finds the Goal page. Clearing the goal on its page brings Home back and leaves the list open. The goal is put back as it was.
        let goalList = app.createList(named: "Navigation check goal")
        if let first = app.allEntries(limit: 1).first?.id { app.addToMyList(goalList, question: first) }
        app.go(.home)
        app.open(.company("amazon"))
        await settle()
        app.setGoal(title: "Navigation check", list: goalList)
        await settle()
        check("a goal takes Home out of the sidebar", !app.sidebarSections.contains(.home))
        check("a page opened on Home moves to its own section (it is in \(app.section.title))", app.section == .companies)
        check("its Back names the goal (it says ‹ \(app.backTitle))", app.backTitle == "Navigation check")
        await snap("nav-goal-replaces-home")
        await clickBack(app)
        check("its back button, clicked, shows the Goal page", app.sidebarLit == .goal)
        app.go(.home)
        await settle()
        check("Home's place is the Goal page", app.sidebarLit == .goal && app.section == .lists)
        app.goToGoal()
        await settle()
        check("the goal tile opens the Goal page under Lists (it says ‹ \(app.backTitle))", app.sidebarLit == .goal && app.backTitle == "Lists")
        app.clearGoal()
        await settle()
        check("clearing the goal on its page brings Home back and stays on the list", app.sidebarSections.first == .home && app.path == [.list(goalList)] && app.sidebarLit != .goal)
        await snap("nav-goal-cleared")
        app.deleteMyList(goalList)
        app.progress.goal = goalBefore
        await settle()

        // A pinned row says the section the page lives in, wherever it was clicked from.
        app.go(.lists)
        app.goPinned(.company("amazon"), in: .companies)
        await settle()
        check("a pinned company says ‹ Companies (it says ‹ \(app.backTitle))", app.backTitle == "Companies")

        // Companies keeps its choices across a company and Back: Pinned, A to Z and a search, as they were left.
        app.go(.companies)
        app.chooseCompanies { choices in
            choices.show = .pinned
            choices.pick(.name)
            choices.type("am")
        }
        await settle()
        app.open(.company("amazon"))
        await settle()
        await clickBack(app)
        let kept = app.companiesChoices
        check("back to Companies finds Pinned, A to Z and the search as left",
              app.section == .companies && app.path.isEmpty && kept.show == .pinned && kept.order == .name && kept.search == "am" && kept.sortsByBestMatch)
        await snap("nav-companies-kept")

        // A question from a list, then back to the list and back to Lists.
        app.go(.lists)
        app.open(.list("dsa-essential-150"))
        await settle()
        if let list = app.list("dsa-essential-150"), let first = app.placements(in: list).first?.item.id {
            app.open(.question(first))
            await settle()
            check("a question opened from a list names the list (it says ‹ \(app.backTitle))", app.backTitle == app.shortName(of: list))
            await snap("nav-question-from-list")
            await clickBack(app)
            check("back from the question shows the list", app.section == .lists && app.path == [.list(list.id)])
            await clickBack(app)
            check("back from the list shows Lists", app.section == .lists && app.path.isEmpty)
        } else {
            check("the DSA Essential 150 list has questions", false)
        }

        // The company page keeps its tab: Questions, a question, back to Questions.
        app.go(.companies)
        app.open(.company("amazon"))
        await settle()
        CompanyTourRequest.tab = .questions
        await settle()
        if let question = app.repo?.companyQuestions(company: "amazon", category: "dsa", family: nil, band: nil, limit: 1).rows.first?.id {
            app.open(.question(question))
            await settle()
            check("a question from a company names the company (it says ‹ \(app.backTitle))", app.backTitle == app.companyName("amazon"))
            await clickBack(app)
            check("back to the company finds its Questions tab", app.path == [.company("amazon")] && app.memo("tab") == CompanyScreen.Tab.questions.rawValue)
            await snap("nav-company-tab-kept")
        } else {
            check("Amazon has a DSA question", false)
        }
        CompanyTourRequest.tab = nil

        // A behavioural question from a company opens its story page over the company, and Back returns to it.
        if let story = firstQuestion(app, in: "behavioural") {
            app.openQuestion(story)
            await settle()
            check("a behavioural question opens its story page over the company (it says ‹ \(app.backTitle))",
                  app.section == .companies && app.path == [.company("amazon"), .story(story)] && app.backTitle == app.companyName("amazon"))
            await snap("nav-story-from-company")
            await clickBack(app)
            check("back from the story page shows the company", app.section == .companies && app.path == [.company("amazon")])
        } else {
            check("the catalog has a Behavioural question", false)
        }

        // Cards from Explore: the card opens beside the list, ↓ steps, Space then 1 marks and opens the next, Return closes. From a
        // company it opens in Explore, Back returns there and Forward finds the panel open.
        let explore = app.exploreScreenModel()
        let companyPlace = app.place
        app.go(.explore)
        explore.category = "fundamentals"
        await settle()
        let cards = Array(explore.listedIDs().prefix(3))
        if cards.count == 3 {
            let trailBefore = app.trail
            app.showCard(cards[0], among: explore.listedIDs(), title: explore.categoryName)
            await settle()
            check("a card from Explore opens beside the list (open \(app.openCardID ?? "none"))", app.path.isEmpty && app.openCardID == cards[0] && app.trail == trailBefore)
            await snap("nav-card-from-explore")
            await press("\u{F701}", keyCode: 125)
            check("↓ steps to the next card without a new page (memo \(app.pageMemo))", app.path.isEmpty && app.openCardID == cards[1])
            let before = app.rooms.marks[cards[1]]?.seen ?? 0
            await press(" ", keyCode: 49)
            await press("1", keyCode: 18)
            check("Space then 1 marks the card Knew it and opens the next",
                  app.rooms.marks[cards[1]]?.mark == .knew && app.rooms.marks[cards[1]]?.seen == before + 1 && app.openCardID == cards[2])
            await press("\r", keyCode: 36)
            check("Return closes the open card", app.openCardID == nil)
            app.navigate(to: companyPlace)
            await settle()
            app.openQuestion(cards[0])
            await settle()
            check("a card from a company opens in Explore (it says ‹ \(app.backTitle))",
                  app.section == .explore && app.openCardID == cards[0] && app.backTitle == app.companyName("amazon"))
            await clickBack(app)
            check("back from Explore shows the company", app.section == .companies && app.path == [.company("amazon")])
            app.forward()
            await settle()
            check("forward finds the panel open", app.section == .explore && app.path.isEmpty && app.openCardID == cards[0])
        } else {
            check("Fundamentals has three cards", false)
        }
        explore.category = "dsa"

        // A category on Home opens Explore with a way back; Forward undoes the Back.
        app.go(.home)
        await settle()
        app.exploreScreenModel().show(category: "dsa")
        app.show(.explore)
        await settle()
        check("Explore opened from a Home card says ‹ Home", app.canGoBack && app.backTitle == "Home")
        await snap("nav-explore-from-home")
        await clickBack(app)
        check("its back row, clicked, shows Home", app.section == .home && app.path.isEmpty)
        app.forward()
        await settle()
        check("Forward returns to Explore", app.section == .explore && app.canGoBack)

        // ⌘F from another page: Explore comes up with the cursor in its search, from Home and from a question.
        app.go(.home)
        await settle()
        app.focusSearch()
        await settle()
        check("⌘F from Home shows Explore with the cursor in its search (focus: \(focusName()))",
              app.section == .explore && app.path.isEmpty && searchHasFocus())
        if let question = firstQuestion(app, in: "dsa") {
            app.open(.question(question))
            await settle()
            app.focusSearch()
            await settle()
            check("⌘F from a question page does the same (focus: \(focusName()))", app.section == .explore && app.path.isEmpty && searchHasFocus())
        }
        _ = NSApp.windows.first { $0.isVisible && $0.canBecomeMain }?.makeFirstResponder(nil)
        await settle()
        app.focusSearch()
        await settle()
        check("⌘F with Explore on screen puts the cursor back in its search (focus: \(focusName()))", searchHasFocus())

        // ⌘F on Companies searches its companies, where the field stays above the rows.
        app.go(.companies)
        await settle()
        _ = NSApp.windows.first { $0.isVisible && $0.canBecomeMain }?.makeFirstResponder(nil)
        app.focusSearch()
        await settle()
        check("⌘F on Companies puts the cursor in its own search (focus: \(focusName()))",
              app.section == .companies && app.path.isEmpty && searchHasFocus())

        // The start sheet opens over its question and moves nothing; Cancel leaves the page as it was.
        if let question = app.allEntries().first(where: { $0.isPlayable && $0.supports(.practice) })?.id {
            app.go(.explore)
            app.open(.question(question))
            app.startSession(on: question, kind: .practice)
            await settle()
            check("the start sheet opens over its question (path \(app.path))", app.path == [.question(question)] && app.setup?.entry.id == question)
            await snap("nav-start-sheet")
            app.closeStartSheet()
            await settle()
            check("Cancel leaves the question as it was", app.path == [.question(question)] && app.setup == nil)
        }

        // Back in a room: at once with nothing done; after work it asks, Keep practising changes nothing, and Finish saves.
        if let question = app.allEntries().first(where: { $0.isPlayable && $0.supports(.practice) && !$0.isSQL })?.id {
            app.go(.explore)
            app.open(.question(question))
            await settle()
            app.openPracticeRoom(on: question, language: .python)
            for _ in 0..<100 where app.practice == nil { try? await Task.sleep(for: .milliseconds(100)) }
            if app.practice != nil {
                await settle()
                check("a room's Back names the page it came from (it says ‹ \(app.roomBackTitle))", app.roomBackTitle == app.entry(question)?.title)
                await snap("nav-room-back")
                await clickBack(app)
                check("Back with nothing done leaves at once, to the question (path \(app.path))",
                      app.practice == nil && app.roomLeave == nil && app.path == [.question(question)])
                app.openPracticeRoom(on: question, language: .python)
                for _ in 0..<100 where app.practice == nil { try? await Task.sleep(for: .milliseconds(100)) }
                if let practice = app.practice {
                    practice.codeSource = { "# my own start\n" }
                    await settle()
                    await clickBack(app)
                    check("Back after work asks first", app.roomLeave != nil)
                    await snap("nav-room-leave")
                    app.cancelRoomLeave()
                    await settle()
                    check("Keep practising leaves the room as it was", app.practice === practice && app.roomLeave == nil && !practice.isFinished)
                    await app.finishPractice()
                    await settle()
                    check("Finish saves the attempt to History", app.practice == nil && app.history.contains { $0.problem.id == question })
                }
            }
        }

        // The sidebar's row for the section on screen goes to its first page, and Back returns to the page you left.
        app.go(.lists)
        app.open(.list("dsa-essential-150"))
        let listName = app.list("dsa-essential-150")?.name
        app.go(.lists)
        check("the sidebar row of the section on screen shows its first page, and Back names the list (it says ‹ \(app.backTitle))",
              app.path.isEmpty && app.canGoBack && app.backTitle == listName)

        // The sidebar's edge, then the question page's side panel: drag, then double-click back.
        app.go(.home)
        await settle()
        // The sidebar's strip lies over the base beside the panel's edge (`SplitDivider.panelEdge`).
        let edgeStrip = SplitDivider.panelEdge.reach
        await resize(.sidebar, edgeX: { $0 - edgeStrip.side + (edgeStrip.side + edgeStrip.main) / 2 }, by: 60,
                     check: check, snap: snap, picture: "resize-sidebar")
        if let question = app.allEntries(limit: 1).first?.id {
            app.go(.explore)
            app.open(.question(question))
            await settle()
            // The side panel ends at the panel's right edge; its strip is centred on the hairline before it.
            let windowWidth = NSApp.windows.first { $0.isVisible && $0.canBecomeMain }?.frame.width ?? 0
            await resize(.questionSide, edgeX: { windowWidth - Metrics.gutter - $0 - 0.5 }, by: -60,
                         check: check, snap: snap, picture: "resize-question-side")
        }

        let text = lines.joined(separator: "\n") + "\n"
        try? text.write(to: directory.appending(path: "navigation-check.txt"), atomically: true, encoding: .utf8)
    }

    /// Drags a side panel's edge by `distance` and checks the width it keeps, then double-clicks
    /// the edge and checks it is back to the panel's own width. `edgeX` gives the strip's centre
    /// in the window for a width. What was stored before is put back.
    static func resize(_ panel: SidePanelWidth, edgeX: (CGFloat) -> CGFloat, by distance: CGFloat,
                       check: (String, Bool) -> Void, snap: (String) async -> Void, picture: String) async {
        guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }) else { return }
        let defaults = UserDefaults.standard
        let kept = defaults.object(forKey: panel.key)
        defaults.removeObject(forKey: panel.key)
        try? await Task.sleep(for: .milliseconds(400))
        let y = window.contentLayoutRect.midY
        let start = CGPoint(x: edgeX(panel.ideal), y: y)
        let steps = 12
        post([(.leftMouseDown, start, 1)] + (1...steps).map { step in
            (.leftMouseDragged, CGPoint(x: start.x + distance * CGFloat(step) / CGFloat(steps), y: y), 1)
        } + [(.leftMouseUp, CGPoint(x: start.x + distance, y: y), 1)], in: window)
        try? await Task.sleep(for: .milliseconds(900))
        let stored = defaults.double(forKey: panel.key)
        // Both drags widen their panel: the sidebar's edge to the right, the side panel's to the left.
        check("dragging the edge of \(panel.key) \(Int(abs(distance))) pt keeps \(Int(stored)) (from \(Int(panel.ideal)))",
              abs(CGFloat(stored) - (panel.ideal + abs(distance))) < 2)
        await snap(picture)
        let edge = CGPoint(x: edgeX(CGFloat(stored)), y: y)
        post([(.leftMouseDown, edge, 1), (.leftMouseUp, edge, 1), (.leftMouseDown, edge, 2), (.leftMouseUp, edge, 2)], in: window)
        try? await Task.sleep(for: .milliseconds(900))
        let reset = defaults.double(forKey: panel.key)
        check("a double-click on its edge puts \(panel.key) back to \(Int(panel.ideal)) (it is \(Int(reset)))", abs(CGFloat(reset) - panel.ideal) < 1)
        if let kept { defaults.set(kept, forKey: panel.key) } else { defaults.removeObject(forKey: panel.key) }
    }

    /// The search field has the keyboard: the window's field editor works for it.
    static func searchHasFocus() -> Bool {
        guard let editor = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain })?.firstResponder as? NSTextView, editor.isFieldEditor,
              let field = editor.delegate as? NSTextField else { return false }
        return field.isEditable    // Explore's one field; its prompt is the app's own text, so the field has no placeholder to read
    }

    /// What has the keyboard, for the log.
    static func focusName() -> String {
        guard let responder = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain })?.firstResponder else { return "nothing" }
        if let editor = responder as? NSTextView, editor.isFieldEditor, let field = editor.delegate as? NSTextField {
            return "the field \"\(field.placeholderString ?? field.placeholderAttributedString?.string ?? "")\""
        }
        return String(describing: type(of: responder))
    }

    /// The first question listed in a category.
    static func firstQuestion(_ app: AppModel, in category: String) -> String? {
        var query = CatalogRepository.ExploreQuery()
        query.category = category
        query.limit = 1
        return app.repo.flatMap { $0.questionIDs(rids: $0.exploreIDs(query)).first }
    }

    /// A key with no modifier, as the window's key equivalents see it: a page's keyboard
    /// shortcuts (a card's Space, 1 to 3, ← and →) answer it while the app is in the background.
    static func press(_ characters: String, keyCode: UInt16) async {
        guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }) else { return }
        let special: [UInt16: String] = [123: "\u{F702}", 124: "\u{F703}"]
        let text = special[keyCode] ?? characters
        guard let event = NSEvent.keyEvent(with: .keyDown, location: .zero, modifierFlags: [], timestamp: ProcessInfo.processInfo.systemUptime,
                                           windowNumber: window.windowNumber, context: nil, characters: text, charactersIgnoringModifiers: text,
                                           isARepeat: false, keyCode: keyCode) else { return }
        if !window.performKeyEquivalent(with: event) { Log.error("Navigation check: nothing took the key \(characters)") }
        try? await Task.sleep(for: .milliseconds(700))
    }

    private static func post(_ events: [(NSEvent.EventType, CGPoint, Int)], in window: NSWindow) {
        var time = ProcessInfo.processInfo.systemUptime
        for (type, point, clicks) in events {
            time += 0.016
            guard let event = NSEvent.mouseEvent(with: type, location: point, modifierFlags: [], timestamp: time,
                                                 windowNumber: window.windowNumber, context: nil, eventNumber: 0, clickCount: clicks,
                                                 pressure: type == .leftMouseUp ? 0 : 1) else { continue }
            NSApp.postEvent(event, atStart: false)
        }
    }

    /// Clicks the page's back button: the leftmost control in the toolbar row right of the
    /// sidebar, or right of the window's own buttons in a room, through the app's event queue.
    static func clickBack(_ app: AppModel) async {
        guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }),
              let back = BandCheck.run().filter({ $0.frame.minX >= 140 }).min(by: { $0.frame.minX < $1.frame.minX }) else {
            Log.error("Navigation check: no back button in the toolbar row")
            return
        }
        let time = ProcessInfo.processInfo.systemUptime
        for (type, offset) in [(NSEvent.EventType.leftMouseDown, 0.0), (.leftMouseUp, 0.05)] {
            guard let event = NSEvent.mouseEvent(with: type, location: back.center, modifierFlags: [], timestamp: time + offset,
                                                 windowNumber: window.windowNumber, context: nil, eventNumber: 0, clickCount: 1,
                                                 pressure: type == .leftMouseDown ? 1 : 0) else { continue }
            NSApp.postEvent(event, atStart: false)
        }
        try? await Task.sleep(for: .milliseconds(800))
    }
}
