import AppKit
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("Search box and stepping on from Practice, the rules")
struct SearchBoxRulesTests {
    @Test("Keys: the moving keys and Return are the box's, the field keeps its editing keys, any other command closes the box")
    func keys() {
        #expect(SearchKey.of(keyCode: 126, command: false, characters: nil) == .up)
        #expect(SearchKey.of(keyCode: 125, command: false, characters: nil) == .down)
        #expect(SearchKey.of(keyCode: 36, command: false, characters: "\r") == .open)
        #expect(SearchKey.of(keyCode: 36, command: true, characters: "\r") == .practice)
        #expect(SearchKey.of(keyCode: 53, command: false, characters: nil) == .close)
        #expect(SearchKey.of(keyCode: 0, command: false, characters: "a") == .none)
        #expect(SearchKey.of(keyCode: 0, command: true, characters: "a") == .none)
        #expect(SearchKey.of(keyCode: 40, command: true, characters: "k") == .none, "⌘K is the box's own toggle")
        #expect(SearchKey.of(keyCode: 45, command: true, characters: "n") == .leave)
        for code: UInt16 in [123, 124, 51, 117] {
            #expect(SearchKey.of(keyCode: code, command: true, characters: nil) == .none, "⌘ with an arrow or delete edits the line: the box stays open")
        }
    }

    @Test("Recent places: newest first, once each, kept short, and they survive being stored")
    func recent() {
        var places = RecentPlaces()
        for n in 0..<12 { places.note(.question("q\(n)")) }
        places.note(.list("l"))
        places.note(.question("q10"))
        #expect(places.targets.count == RecentPlaces.limit)
        #expect(places.targets.first == .question("q10"))
        #expect(places.targets[1] == .list("l"))
        #expect(places.targets.filter { $0 == .question("q10") }.count == 1)
        #expect(RecentPlaces(stored: places.stored) == places)
        #expect(RecentPlaces(stored: ["c:acme:east", "nonsense"]).targets == [.company("acme:east")])
    }

    @Test("A page you can name is a recent place; a post is not")
    func recentRoutes() {
        #expect(AppModel.Route.story("s").searchTarget == .question("s"))
        #expect(AppModel.Route.company("c").searchTarget == .company("c"))
        #expect(AppModel.Route.experience(3).searchTarget == nil)
    }

    @Test("What is marked: the start of a word and nothing else, any case; a known name only when the title lacks the words")
    func marks() {
        let text = "Least Damage to Amazon"
        let marked = SearchBoxModel.marks(in: text, query: "ama").map { String(text[$0]) }
        #expect(marked == ["Ama"], "the word that starts so, not the middle of Damage")
        #expect(SearchBoxModel.marks(in: "Damage", query: "ama").isEmpty, "the letters inside a longer word are not what was looked for")
        #expect(SearchBoxModel.marks(in: "What network protocols are", query: "work").isEmpty)
        #expect(SearchBoxModel.marks(in: "What multithreading is", query: "thread").isEmpty)
        #expect(SearchBoxModel.marks(in: "3sum", query: "sum").isEmpty, "a number joins a word, as every name search reads it")
        #expect(SearchBoxModel.marks(in: "Two Sum", query: "sum two").count == 2)
        #expect(SearchBoxModel.marks(in: "Two Sum", query: "  ").isEmpty)
        #expect(SearchBoxModel.matchingName(["Amazon Locker"], title: "Package Locker", query: "ama") == "Amazon Locker")
        #expect(SearchBoxModel.matchingName(["Amazon Locker"], title: "Amazon", query: "ama") == nil)
    }

    @Test("A list's Next opens the next room unless the last language can't run or isn't known yet")
    func start() {
        #expect(PracticeStart.decide(isSQL: false, preferred: .java, installed: [.python, .java]) == .room(.java))
        #expect(PracticeStart.decide(isSQL: false, preferred: .java, installed: [.python]) == .sheet, "a missing toolchain is a choice to make")
        #expect(PracticeStart.decide(isSQL: false, preferred: .python, installed: nil) == .sheet, "toolchains not looked for yet")
        #expect(PracticeStart.decide(isSQL: true, preferred: .java, installed: []) == .room(.sql), "SQL has one language and runs anywhere")
    }

    @Test("Next is the next question still to do, going round to the start, and nothing once all are done")
    func nextToDo() {
        let deck = QuestionDeck(["a", "b", "c", "d"], current: "b")
        #expect(deck.nextToDo(after: "b") { _ in true } == "c")
        #expect(deck.nextToDo(after: "b") { $0 == "d" } == "d")
        #expect(deck.nextToDo(after: "b") { $0 == "a" } == "a")
        #expect(deck.nextToDo(after: "b") { $0 == "b" } == nil, "not itself")
        #expect(deck.nextToDo(after: "b") { _ in false } == nil)
    }
}

@MainActor
@Suite("Search box and stepping on from Practice, in the app")
struct SearchAndPracticeStepTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    private func playable(_ app: AppModel, count: Int) throws -> [String] {
        let ids = app.allEntries(limit: 80).filter { $0.isPlayable && $0.supports(.practice) && app.pageRoute(forQuestion: $0.id) == .question($0.id) }.prefix(count).map(\.id)
        try #require(ids.count == count)
        return Array(ids)
    }

    private func room(_ app: AppModel, on id: String) throws -> PracticeModel {
        app.enterPractice(problem: AppFixtures.dossier(id: id), language: .python, isRandom: false)
        let practice = try #require(app.practice)
        practice.startTimer()  // something to save
        return practice
    }

    @Test("A name is matched by whole words and the starts of words, never inside a word")
    func nameMatching() {
        typealias Match = CatalogRepository.NameMatch
        #expect(CatalogRepository.nameMatch("Networks", words: ["two"]) == nil)
        #expect(CatalogRepository.nameMatch("Two Sum", words: ["two", "sum"]) == Match.exact)
        #expect(CatalogRepository.nameMatch("Two-Sided Marketplace", words: ["two"]) == Match.wholeWords)
        #expect(CatalogRepository.nameMatch("Twofold Paths", words: ["TWO"]) == Match.wordStarts)
        #expect(CatalogRepository.nameMatch("Two Sum", words: ["two", "net"]) == nil, "every word must be there")
        #expect(CatalogRepository.nameMatch("Éléments", words: ["elem"]) == Match.wordStarts, "accents don't count")

        func list(_ name: String) -> CatalogLists.List { .init(id: name, name: name, kind: .mine, description: "") }
        let mine = [list("Twofold"), list("My networks"), list("Round two"), list("Two")]
        #expect(SearchBoxModel.yourLists(mine, matching: "two").map(\.name) == ["Two", "Round two", "Twofold"])
    }

    @Test("The box's lists leave out a match inside a word, and its companies follow the number they show", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func listsAndCompaniesInTheBox() async throws {
        let (app, temp) = try await app()
        _ = temp
        let repo = try #require(app.repo)
        for typed in ["two", "net", "work", "sys"] {
            let words = SearchBoxModel.words(typed)
            for list in repo.quickSearch(typed, companies: 3, lists: 10, questions: 1).lists {
                #expect(CatalogRepository.nameMatch(list.name, words: words) != nil, "\(typed) in \(list.name)")
            }
        }
        var sawSeveral = false
        for typed in ["a", "s", "tech", "bank"] {
            let words = SearchBoxModel.words(typed)
            func rank(_ row: CatalogRepository.CompanyRow) -> Int { CatalogRepository.nameMatch(row.name, words: words)?.rawValue ?? Int.max }
            let found = repo.quickSearch(typed, companies: 3, lists: 0, questions: 1).companies
            sawSeveral = sawSeveral || found.count > 1
            for (a, b) in zip(found, found.dropFirst()) {
                #expect(rank(a) < rank(b) || (rank(a) == rank(b) && a.questions >= b.questions), "\(typed): \(a.name), then \(b.name)")
            }
            let every = repo.companies(search: typed)
            let best = try #require(every.map(rank).min())
            #expect(found.first?.questions == every.filter { rank($0) == best }.map(\.questions).max(), "the cut keeps the closest name, then the biggest")
        }
        #expect(sawSeveral)
    }

    @Test("A company's full name finds it first in the box, however small it is", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func exactCompanyFirst() async throws {
        let (app, temp) = try await app()
        _ = temp
        let repo = try #require(app.repo)
        let small = repo.companies().filter { $0.questions > 0 }.sorted { $0.questions < $1.questions }.prefix(40)
        for company in small {
            let first = try #require(repo.quickSearch(company.name, companies: 3, lists: 0, questions: 1).companies.first, "\(company.name)")
            #expect(CatalogRepository.nameMatch(first.name, words: SearchBoxModel.words(company.name)) == .exact, "\(company.name): \(first.name)")
        }
    }

    @Test("Explore's company filter puts the name typed first, above bigger companies that start with it", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func companyFilterClosestFirst() async throws {
        let (app, temp) = try await app()
        _ = temp
        let repo = try #require(app.repo)
        let small = repo.companies().filter { $0.questions > 0 }.sorted { $0.questions < $1.questions }.prefix(40)
        for company in small {
            let first = try #require(repo.closestCompanies(search: company.name, limit: 60).first, "\(company.name)")
            #expect(CatalogRepository.nameMatch(first.name, words: SearchBoxModel.words(company.name)) == .exact, "\(company.name): \(first.name)")
        }
        #expect(repo.closestCompanies(search: "", limit: 60).count == 60, "an empty box lists the biggest")
    }

    @Test("Name searches keep the closest first and leave out a match inside a word")
    func closestNames() {
        let names = ["Twofold", "My networks", "Round two", "Two"]
        let same: (String) -> String = { $0 }
        #expect(CatalogRepository.closestNamesFirst(names, words: ["two"], name: same) == ["Two", "Round two", "Twofold"])
        #expect(CatalogRepository.closestNamesFirst(names, words: ["two"], keepingOthers: true, name: same) == ["Two", "Round two", "Twofold", "My networks"], "another name found it, so it stays, last")
    }

    @Test("A story is found by the words it says, never inside a word")
    func storyWords() {
        let story = Story(title: "Moved the team", situation: "Our network kept failing", action: "Split it in two", result: "")
        #expect(SearchBoxModel.storyHolds(story, words: ["two", "fail"]))
        #expect(!SearchBoxModel.storyHolds(Story(title: "Network outage", situation: "It went down"), words: ["two"]))
    }

    @Test("A name known elsewhere shows when the title only has the word inside another")
    func knownAsInsideAWord() {
        #expect(SearchBoxModel.matchingName(["Two Pointer Flow"], title: "Network Flow", query: "two") == "Two Pointer Flow")
    }

    @Test("Every kind answers on each keystroke, in a few milliseconds", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func keystrokes() async throws {
        let (app, temp) = try await app()
        _ = temp
        let repo = try #require(app.repo)
        let found = repo.quickSearch("amazon", companies: 3, lists: 3, questions: 6)
        #expect(found.companies.contains { $0.name.localizedCaseInsensitiveContains("amazon") })
        #expect(found.lists.isEmpty, "a company has no list of its own, even in a catalog that still holds them")
        var slowest = 0.0
        for typed in ["a", "am", "ama", "amaz", "t", "tw", "two", "two s", "two su", "graph", "e"] {
            let start = Date()
            _ = repo.quickSearch(typed, companies: 3, lists: 3, questions: 6)
            slowest = max(slowest, Date().timeIntervalSince(start))
        }
        print("quickSearch slowest keystroke: \(Int(slowest * 1000)) ms")
        withinBudget(slowest < 0.25, "it runs off the main thread, but a keystroke must still feel immediate")
    }

    @Test("The box finds things, moves, and opens the row; it closes when the page changes", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func box() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.explore)
        app.openSearch()
        let box = try #require(app.searchBox)
        box.text = "amazon"
        try await eventually { !box.groups.isEmpty }
        #expect(box.groups.first?.title == "Companies")
        #expect(box.selected?.target == .company("amazon"))
        box.move(by: 1)
        #expect(box.selected?.id == box.hits[1].id)
        box.move(by: -5)
        #expect(box.selected?.id == box.hits[0].id, "it stops at the top")
        for hit in box.hits where hit.kind != .question { #expect(hit.detail?.contains("report") != true, "the only count is questions") }

        app.open(try #require(box.selected))
        #expect(app.searchBox == nil)
        #expect(app.path == [.company("amazon")] && app.section == .companies)
        #expect(app.backTitle == "Explore", "Back returns to where the box was opened")

        app.openSearch()
        let next = try #require(app.searchBox)
        #expect(next.groups.first?.title == nil || next.hits.allSatisfy { $0.target != .company("amazon") }, "the page on screen is not offered")
        app.go(.home)
        #expect(app.searchBox == nil, "any move closes it")
    }

    @Test("Keys typed before the field has the keyboard are in the query, and none are lost after", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func typingBeforeTheFieldIsLive() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.explore)
        app.openSearch()
        let box = try #require(app.searchBox)
        for letter in "coin chnge" { #expect(box.typeBeforeFieldIsLive(String(letter), keyCode: 0)) }
        #expect(box.text == "coin chnge")
        #expect(box.typeBeforeFieldIsLive("\u{7F}", keyCode: 51), "Delete works on what was typed early")
        #expect(box.text == "coin chng")
        #expect(!box.typeBeforeFieldIsLive("\r", keyCode: 36) && !box.typeBeforeFieldIsLive("\u{F700}", keyCode: 126), "Return and the arrows are not text")
        #expect(box.text == "coin chng")
        box.fieldIsNowLive()
        #expect(!box.typeBeforeFieldIsLive("x", keyCode: 7), "once the field is live, its own keys are not taken")
        #expect(box.text == "coin chng")
    }

    @Test("The early key filter takes plain keys on the library's key window and nothing else", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func earlyKeyFilter() async throws {
        let (app, temp) = try await app()
        _ = temp
        _ = NSApplication.shared
        let library = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 200, height: 100), styleMask: [.titled], backing: .buffered, defer: false)
        let other = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 200, height: 100), styleMask: [.titled], backing: .buffered, defer: false)
        for window in [library, other] { window.isReleasedWhenClosed = false }
        other.orderFront(nil)
        library.orderFront(nil)
        defer { app.libraryWindow = nil; library.close(); other.close() }
        app.libraryWindow = library
        app.go(.explore)
        app.openSearch()
        let box = try #require(app.searchBox)
        func key(_ characters: String, code: UInt16 = 0, flags: NSEvent.ModifierFlags = [], in window: NSWindow? = library) throws -> NSEvent {
            try #require(NSEvent.keyEvent(with: .keyDown, location: .zero, modifierFlags: flags, timestamp: 0, windowNumber: window?.windowNumber ?? 0,
                                          context: nil, characters: characters, charactersIgnoringModifiers: characters.lowercased(), isARepeat: false, keyCode: code))
        }
        var keyOne: NSWindow? = library   // a test run has no active app, so no window is truly key
        box.keyWindow = { keyOne }
        #expect(box.takeEarlyKey(try key("c")))
        #expect(box.takeEarlyKey(try key("O", flags: .shift)))
        #expect(box.text == "cO")
        #expect(box.takeEarlyKey(try key("\u{7F}", code: 51)), "plain Delete takes the last letter back")
        #expect(box.text == "c")
        for (name, flags) in [("Option", NSEvent.ModifierFlags.option), ("Command", .command), ("Control", .control)] {
            #expect(!box.takeEarlyKey(try key("x", flags: flags)), "\(name) goes on untouched")
            #expect(!box.takeEarlyKey(try key("\u{7F}", code: 51, flags: flags)), "\(name)-Delete goes on untouched")
        }
        let returnKey = try key("\r", code: 36), downArrow = try key("\u{F701}", code: 125)
        #expect(!box.takeEarlyKey(returnKey) && !box.takeEarlyKey(downArrow), "Return and arrows are not text")
        #expect(!box.takeEarlyKey(try key("z", in: other)), "another window's keys are its own")
        #expect(!box.takeEarlyKey(try key("z", in: nil)), "a key with no window is not the box's")
        #expect(box.text == "c")
        keyOne = other
        #expect(!box.takeEarlyKey(try key("z")), "the library window is not key")
        keyOne = library
        box.fieldIsNowLive()
        #expect(!box.takeEarlyKey(try key("z")), "once the field is live, nothing is taken")
        #expect(box.text == "c")
    }

    @Test("See all shows only when a group has more, opens it in place, and the box stays open", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func seeAll() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.explore)
        app.openSearch()
        let box = try #require(app.searchBox)
        box.text = "array"
        func questions() -> [SearchHit] { box.groups.first { $0.title == "Questions" }?.hits ?? [] }
        try await eventually { !questions().isEmpty }
        #expect(questions().count == SearchBoxModel.questions + 1)
        let more = try #require(questions().last)
        #expect(more.kind == .more && !more.canPractice)
        for group in box.groups where group.hits.last?.kind != .more { #expect(group.hits.allSatisfy { $0.kind != .more }, "\(group.title) has no more to show") }

        app.open(more)
        #expect(app.searchBox === box, "it stays open")
        try await eventually { questions().count > SearchBoxModel.questions + 1 }
        #expect(questions().last?.kind != .more, "See all leaves nothing behind another See all")
        #expect(questions().count > 100, "every match, not the first hundred")
        #expect(box.selected?.id == questions()[SearchBoxModel.questions].id, "the selection lands on the first new row")

        box.text = "arrays"
        #expect(box.expanded.isEmpty, "new words start over")
    }

    @Test("Moving the pointer selects a row, and a still pointer under a scrolling list doesn't", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func pointerSelects() async throws {
        let (app, temp) = try await app()
        _ = temp
        app.go(.explore)
        app.openSearch()
        let box = try #require(app.searchBox)
        box.text = "amazon"
        try await eventually { box.hits.count > 2 }
        let first = box.hits[0].id, other = box.hits[2].id
        #expect(!box.hits[0].canPractice, "a company offers no Practice")
        box.pointerMoved(to: CGPoint(x: 10, y: 10), over: other)
        #expect(box.selected?.id == first, "the box opening under a resting pointer takes nothing")
        box.pointerMoved(to: CGPoint(x: 10, y: 10), over: other)
        #expect(box.selected?.id == first, "the list moved, the pointer didn't")
        box.pointerMoved(to: CGPoint(x: 12, y: 40), over: other)
        #expect(box.selected?.id == other)
    }

    @Test("The box doesn't open over a room", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func notOverARoom() async throws {
        let (app, temp) = try await app()
        _ = temp
        let id = try playable(app, count: 1)[0]
        _ = try room(app, on: id)
        app.openSearch()
        #expect(app.searchBox == nil)
    }

    @Test("From a list: every test passed, the attempt is saved and Next names the next question; Back goes to the list", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func stepFromList() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try playable(app, count: 3)
        app.setMyListForTest(id: "mine", name: "Week one", questions: ids)
        app.go(.lists)
        app.open(.list("mine"))
        app.openQuestion(ids[0], fromList: "mine")
        #expect(app.path == [.list("mine"), .question(ids[0])])
        #expect(app.deck(for: ids[0]).showsBar == false, "the question's page looks as it always does")

        let practice = try room(app, on: ids[0])
        await app.practicePassed(practice)
        #expect(practice.isFinished && practice.savedSessionID != nil, "saved to History")
        let step = try #require(app.practiceStep)
        #expect(step.listName == "Week one" && step.position == 1 && step.total == 3)
        #expect(step.next?.id == ids[1] && step.next?.title == app.entry(ids[1])?.title)
        #expect(step.backLabel == "Back to list")

        app.practiceBackToList()
        #expect(app.practice == nil && app.practiceStep == nil)
        #expect(app.path == [.list("mine")])
    }

    @Test("Next moves the page under the room to the next question, the list kept", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func stepOn() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try playable(app, count: 2)
        // With the last language's toolchain known, Next needs no choice: the next room opens at once, with no sheet.
        await app.detectToolchains()
        try #require(app.toolchains?.installed.contains(.python) == true, "Python 3 is needed on this Mac")
        app.settings.interview.language = .python
        app.setMyListForTest(id: "mine", name: "Week one", questions: ids)
        app.go(.lists)
        app.open(.list("mine"))
        app.openQuestion(ids[0], fromList: "mine")
        let practice = try room(app, on: ids[0])
        await app.practicePassed(practice)
        app.practiceGoNext()
        let page: [AppModel.Route] = [.list("mine"), .question(ids[1])]
        try await eventually { app.practice?.problem.id == ids[1] }
        #expect(app.path == page && app.setup == nil, "the room, not the start sheet")
        #expect(app.practice?.language == .python)
        #expect(app.deck(for: ids[1]).title == "Week one")
    }

    @Test("A pass on the examples alone, with the hidden tests missing, does not finish the question", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func examplesOnlyDoNotFinish() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try playable(app, count: 2)
        app.setMyListForTest(id: "mine", name: "Week one", questions: ids)
        app.go(.lists)
        app.open(.list("mine"))
        app.openQuestion(ids[0], fromList: "mine")
        let practice = try room(app, on: ids[0])
        app.testsMissing.insert(ids[0])
        await app.practicePassed(practice)
        #expect(!practice.isFinished && app.practiceStep == nil)
    }

    @Test("A question of the goal's list, or one opened on its own, has no step", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func noStepForAGoal() async throws {
        let (app, temp) = try await app()
        _ = temp
        let ids = try playable(app, count: 2)
        app.setMyListForTest(id: "mine", name: "Week one", questions: ids)
        app.setGoal(on: "mine", title: "Interview")
        app.go(.lists)
        app.open(.list("mine"))
        app.openQuestion(ids[0], fromList: "mine")
        let practice = try room(app, on: ids[0])
        await app.practicePassed(practice)
        #expect(!practice.isFinished, "it goes on as a room with nothing to step through does")
        #expect(app.practiceStep == nil)
    }
}

extension AppModel {
    /// A list of your own holding `questions`, in this order.
    fileprivate func setMyListForTest(id: String, name: String, questions: [String]) {
        var list = CatalogLists.List(id: id, name: name, kind: .mine, description: "")
        list.items = questions.map { CatalogLists.Item(id: $0) }
        progress.myLists.append(list)
    }
}
