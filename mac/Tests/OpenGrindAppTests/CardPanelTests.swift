import AppKit
import Foundation
import OpenGrindDossier
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("Card text")
struct CardTextTests {
    @Test func plainTextIsOneParagraph() {
        #expect(CardText.blocks("Just a sentence.") == [.paragraph("Just a sentence.")])
        #expect(CardText.blocks("") == [])
    }

    @Test func bulletsAreSeparatedFromParagraphs() {
        #expect(CardText.blocks("Before.\n\n- one\n- two\n\nAfter.") == [.paragraph("Before."), .bullets(["one", "two"]), .paragraph("After.")])
        #expect(CardText.blocks("* star\n* star two") == [.bullets(["star", "star two"])])
    }

    @Test func aListCanFollowALineWithNoBlank() {
        #expect(CardText.blocks("Three kinds:\n- a\n- b") == [.paragraph("Three kinds:"), .bullets(["a", "b"])])
    }

    @Test func aBlankLineDoesNotEndAList() {
        #expect(CardText.blocks("- a\n\n- b") == [.bullets(["a", "b"])])
    }

    @Test func numbersAreKept() {
        #expect(CardText.blocks("2. second\n3) third") == [.numbered([.init(number: "2", text: "second"), .init(number: "3", text: "third")])])
    }

    @Test func aLineUnderAnItemBelongsToIt() {
        #expect(CardText.blocks("- starts here\n  and goes on\n\nNew paragraph.") == [.bullets(["starts here and goes on"]), .paragraph("New paragraph.")])
    }

    @Test func inlineMarksAreLeftForTheInlinePass() {
        #expect(CardText.blocks("- **bold** and `code`") == [.bullets(["**bold** and `code`"])])
        #expect(CardText.blocks("**Bold start** of a sentence.") == [.paragraph("**Bold start** of a sentence.")])
    }

    @Test func aFigureAtTheStartIsNotAList() {
        #expect(CardText.blocks("1.5 seconds is too long.") == [.paragraph("1.5 seconds is too long.")])
        #expect(CardText.blocks("2024. A year.") == [.paragraph("2024. A year.")])
    }
}

/// Counts what opening a card reads.
private final class CountingCards: RoomsSource, @unchecked Sendable {
    var cardReads = 0

    func story(id: String) throws -> StoryQuestion { throw CocoaError(.fileNoSuchFile) }

    func card(id: String) throws -> Card {
        cardReads += 1
        guard id != "gone" else { throw CocoaError(.fileNoSuchFile) }
        return Card(id: id, title: id, statement: "What is \(id)?", answer: "Answer \(id)", points: [], theme: "os", difficulty: .easy)
    }
}

@MainActor
@Suite("A card's panel")
struct CardPanelModelTests {
    private func rooms(_ source: CountingCards) -> RoomsModel {
        RoomsModel(source: { source }, store: RoomsMemoryStore())
    }

    @Test("Opening a card reads that one card, with its answer hidden")
    func oneRead() {
        let source = CountingCards()
        let panel = CardPanelModel()
        panel.show("a", rooms: rooms(source))
        #expect(source.cardReads == 1, "opening a card must never load the catalog")
        #expect(panel.card?.id == "a" && !panel.isRevealed && !panel.isMissing)
    }

    @Test("A mark needs the answer seen")
    func markNeedsReveal() {
        let rooms = rooms(CountingCards())
        let panel = CardPanelModel()
        panel.show("a", rooms: rooms)
        #expect(!panel.mark(.knew, card: "a", rooms: rooms))
        #expect(rooms.marks["a"] == nil)
        panel.toggleReveal()
        #expect(panel.mark(.partly, card: "a", rooms: rooms))
        #expect(rooms.marks["a"]?.mark == .partly)
    }

    @Test("Moving to another card hides the answer again; a card the catalog lost says so")
    func movesAndMissing() {
        let rooms = rooms(CountingCards())
        let panel = CardPanelModel()
        panel.show("a", rooms: rooms)
        panel.toggleReveal()
        panel.show("b", rooms: rooms)
        #expect(panel.card?.id == "b" && !panel.isRevealed)
        panel.show("gone", rooms: rooms)
        #expect(panel.isMissing && panel.card == nil)
        panel.show(nil, rooms: rooms)
        #expect(!panel.isMissing && panel.card == nil)
    }

    @Test("An answer typed before revealing stays through the reveal and goes with the card")
    func typedAnswerStaysForComparison() {
        let rooms = rooms(CountingCards())
        let panel = CardPanelModel()
        panel.show("a", rooms: rooms)
        panel.answer = "It is a cache."
        panel.reveal()
        #expect(panel.isRevealed && panel.answer == "It is a cache.", "shown above the real one, so it is kept through the reveal")
        panel.show("b", rooms: rooms)
        #expect(panel.answer.isEmpty && !panel.isRevealed, "nothing carries to the next card, and nothing was saved")
        #expect(rooms.marks.isEmpty)
    }

    @Test("Command-Return only ever reveals, and needs a card")
    func commandReturnReveals() {
        let rooms = rooms(CountingCards())
        let panel = CardPanelModel()
        panel.reveal()
        #expect(!panel.isRevealed, "no card open")
        panel.show("a", rooms: rooms)
        panel.reveal()
        panel.reveal()
        #expect(panel.isRevealed, "a second press leaves the answer up")
    }

    @Test("The bare keys rest while an answer is being typed, and the marks wait for the reveal")
    func bareKeysRestWhileTyping() {
        let rooms = rooms(CountingCards())
        let panel = CardPanelModel()
        panel.show("a", rooms: rooms)
        #expect(panel.bareKeysAct)
        panel.isTyping = true
        #expect(!panel.bareKeysAct, "1, 2, 3 and Space are letters in the box")
        #expect(!panel.mark(.knew, card: "a", rooms: rooms), "and a mark needs the answer seen")
        panel.reveal()
        #expect(panel.bareKeysAct && !panel.isTyping, "revealing takes the box away, so the keys are back")
        #expect(panel.mark(.knew, card: "a", rooms: rooms))
        panel.show("b", rooms: rooms)
        panel.isTyping = true
        panel.show("c", rooms: rooms)
        #expect(panel.bareKeysAct, "another card starts with no box focused")
    }

    @Test("A list's order for a card is its rows section by section, without the filtered ones")
    func orderOnScreen() {
        let tree = ListOutline.tree([
            ListOutlineTests.placed("loose"), ListOutlineTests.placed("a", "A"), ListOutlineTests.placed("hidden", "A"),
            ListOutlineTests.placed("b", "A", "B"), ListOutlineTests.placed("c", "C"),
        ])
        #expect(ListDetailView.shownRows(tree) { $0.item.id != "hidden" }.map(\.item.id) == ["loose", "a", "b", "c"])
    }
}

@MainActor
@Suite("Cards beside their list", .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
struct CardPanelAppTests {
    private func app() async throws -> (AppModel, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        return (app, temp)
    }

    private func questions(_ app: AppModel, in category: String, limit: Int) throws -> [String] {
        var query = CatalogRepository.ExploreQuery()
        query.category = category
        query.limit = limit
        let repo = try #require(app.repo)
        let found = repo.questionIDs(rids: repo.exploreIDs(query))
        try #require(found.count == limit)
        return found
    }

    /// Explore on Fundamentals, and the first few cards it lists.
    private func exploreCards(_ app: AppModel, count: Int) throws -> (ExploreModel, [String]) {
        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "fundamentals")
        let cards = Array(explore.listedIDs().prefix(count))
        try #require(cards.count == count)
        return (explore, cards)
    }

    @Test("Stepping follows the order given, keeps only cards and stops at the ends")
    func stepping() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 3)
        let code = try questions(app, in: "dsa", limit: 1)[0]
        app.go(.explore)
        app.showCard(cards[0], among: [cards[0], code, cards[1], cards[2]], title: nil)
        #expect(app.deck(for: cards[0]).ids == cards, "what isn't a card is skipped")
        app.stepCard(by: -1)
        #expect(app.openCardID == cards[0])
        app.stepCard(by: 1)
        #expect(app.openCardID == cards[1])
        app.stepCard(by: 1)
        app.stepCard(by: 1)
        #expect(app.openCardID == cards[2], "the end of the list stops it")
        #expect(app.path.isEmpty)
    }

    @Test("A mark opens the next card; Knew it says the set's count; the last card ends the set with its count")
    func marking() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        app.go(.explore)
        app.showCard(cards[0], among: cards, title: nil)
        let panel = CardPanelModel()
        panel.show(cards[0], rooms: app.rooms)
        app.markCard(.knew, in: panel)
        #expect(app.openCardID == cards[0] && app.rooms.marks[cards[0]] == nil, "the answer is still hidden")
        panel.toggleReveal()
        app.markCard(.knew, in: panel)
        #expect(app.rooms.marks[cards[0]]?.mark == .knew && app.openCardID == cards[1])
        #expect(panel.knewStrip?.count == CardSetCount(known: 1, total: 2))
        panel.show(cards[1], rooms: app.rooms)
        #expect(panel.knewStrip != nil, "the strip is over the next card")
        panel.toggleReveal()
        app.markCard(.not, in: panel)
        #expect(app.openCardID == cards[1], "the panel stays on the set's end")
        #expect(panel.ending == .partly(CardSetCount(known: 1, total: 2)) && panel.knewStrip == nil)
        #expect(!panel.isRevealed, "no mark key acts on the ended set")
        panel.toggleReveal()
        app.markCard(.knew, in: panel)
        #expect(app.rooms.marks[cards[1]]?.mark == .not, "an ended set takes no mark")
        app.closeCard()
        panel.show(nil, rooms: app.rooms)
        #expect(panel.ending == nil && panel.pass == CardPass(), "closing ends the pass")
    }

    @Test("A set whose every card is known ends on its card: the ones that needed a second look, the ones known first time, the next set")
    func setDone() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 3)
        app.go(.explore)
        app.showCard(cards[0], among: cards, title: "Fundamentals")
        let panel = CardPanelModel()
        let naming = CardSetNaming(name: "Networks", next: CardNextSet(name: "Databases") {})
        func mark(_ mark: CardMark) {
            panel.show(app.openCardID, rooms: app.rooms)
            panel.toggleReveal()
            app.markCard(mark, in: panel, set: naming)
        }
        mark(.partly)
        #expect(panel.knewStrip == nil, "Partly gets no strip")
        app.stepCard(by: -1)
        mark(.knew)
        mark(.knew)
        mark(.knew)
        guard case .done(let done)? = panel.ending else { Issue.record("no set card: \(String(describing: panel.ending))"); return }
        #expect(done.known == "3 of 3 known" && done.name == "Networks" && done.next == "Databases")
        #expect(done.facts == ["1 needed a second look", "2 knew it first time"])
    }

    @Test("A double-click on Reveal or on a mark does one thing: its second click lands on what took its place and does nothing")
    func doubleClickInTheFooter() async throws {
        let (app, temp) = try await app()
        _ = temp
        func mouse(clicks: Int) -> NSEvent? {
            NSEvent.mouseEvent(with: .leftMouseUp, location: .zero, modifierFlags: [], timestamp: 0, windowNumber: 0, context: nil,
                               eventNumber: 0, clickCount: clicks, pressure: 1)
        }
        let cards = try questions(app, in: "fundamentals", limit: 2)
        app.go(.explore)
        app.showCard(cards[0], among: cards, title: nil)
        let panel = CardPanelModel()
        panel.show(cards[0], rooms: app.rooms)

        panel.toggleReveal(click: mouse(clicks: 1))
        #expect(panel.isRevealed)
        app.markCard(.knew, in: panel, click: mouse(clicks: 2))
        #expect(app.rooms.marks[cards[0]] == nil && app.openCardID == cards[0], "the second click of Reveal would have marked the card unread")

        app.markCard(.knew, in: panel, click: mouse(clicks: 1))
        #expect(app.rooms.marks[cards[0]]?.mark == .knew && app.openCardID == cards[1])
        panel.show(cards[1], rooms: app.rooms)
        panel.toggleReveal(click: mouse(clicks: 2))
        #expect(!panel.isRevealed, "the second click of a mark would have shown the next card's answer")

        let space = NSEvent.keyEvent(with: .keyDown, location: .zero, modifierFlags: [], timestamp: 0, windowNumber: 0, context: nil,
                                     characters: " ", charactersIgnoringModifiers: " ", isARepeat: false, keyCode: 49)
        panel.toggleReveal(click: space)
        #expect(panel.isRevealed, "keys are never a second click")
    }

    @Test("The round's line leaves out the name when Back beside it says the same")
    func deckLineDoesNotRepeatBack() {
        #expect(DeckBar.line(position: 3, of: 222, title: "Behavioural Complete", backTitle: "Behavioural Complete") == "Question 3 of 222")
        #expect(DeckBar.line(position: 3, of: 222, title: "Behavioural", backTitle: "Explore") == "Question 3 of 222 · Behavioural", "from Explore it says something Back doesn't")
    }

    @Test("Next can't be pressed while the question it would open is already open, and says so")
    func nextWhileOpen() {
        #expect(ListNextButton.isEnabled(next: "a", open: nil))
        #expect(ListNextButton.isEnabled(next: "a", open: "b"))
        #expect(!ListNextButton.isEnabled(next: "a", open: "a"))
        #expect(!ListNextButton.isEnabled(next: nil, open: nil))
        #expect(ListNextButton.help(next: "a", open: "a") == "It's open beside the list")
        #expect(ListNextButton.help(next: "a", open: "b") == "Open the first question you haven't done")
        #expect(ListNextButton.help(next: nil, open: "b") == "Nothing left to do here")
    }

    @Test("A click on the open row closes it")
    func clickCloses() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        app.go(.explore)
        app.openRow(cards[0], among: cards, title: nil)
        #expect(app.openCardID == cards[0])
        app.openRow(cards[0], among: cards, title: nil)
        #expect(app.openCardID == nil)
    }

    @Test("Review is Didn't know, then Partly, then the longest ago; it holds still while you mark and is reordered when you come back")
    func reviewOrder() async throws {
        let (app, temp) = try await app()
        _ = temp
        let (explore, cards) = try exploreCards(app, count: 4)
        let start = Date(timeIntervalSince1970: 1_000_000)
        app.rooms.mark(.knew, card: cards[0], at: start)
        app.rooms.mark(.not, card: cards[1], at: start.addingTimeInterval(1))
        app.rooms.mark(.partly, card: cards[2], at: start.addingTimeInterval(2))
        app.rooms.mark(.not, card: cards[3], at: start.addingTimeInterval(3))
        explore.refreshIfNeeded()
        #expect(explore.reviewCount == 4)
        explore.track = ExploreModel.reviewTrack
        let order = [cards[1], cards[3], cards[2], cards[0]]
        #expect(explore.listedIDs() == order)
        #expect(explore.count == 4)
        #expect(explore.arrow(for: .title) == nil, "Review has its own order")
        #expect(explore.orderNote == nil, "and says nothing about most asked")

        app.rooms.mark(.knew, card: cards[1], at: start.addingTimeInterval(4))
        explore.refreshIfNeeded()
        #expect(explore.listedIDs() == order, "the row under your eye doesn't jump")

        explore.track = try #require(explore.subjects.first?.id)
        explore.track = ExploreModel.reviewTrack
        #expect(explore.listedIDs() == [cards[3], cards[2], cards[0], cards[1]], "coming back, it is in its new place")
    }

    @Test("With nothing marked Review is there, and empty")
    func noMarksEmptyReview() async throws {
        let (app, temp) = try await app()
        _ = temp
        let (explore, _) = try exploreCards(app, count: 1)
        #expect(explore.reviewCount == 0)
        explore.track = ExploreModel.reviewTrack
        #expect(explore.track == ExploreModel.reviewTrack && explore.isReview)
        #expect(explore.count == 0 && explore.isReviewUnused, "the page says what Review is for")
        explore.level = 1
        #expect(explore.isReviewUnused, "a filter doesn't change that nothing is marked")
    }

    @Test("A filter that hides the open card closes the panel; one that keeps it gives it the new order")
    func filterAndPanel() async throws {
        let (app, temp) = try await app()
        _ = temp
        let (explore, cards) = try exploreCards(app, count: 2)
        app.showCard(cards[0], among: explore.listedIDs(), title: explore.categoryName)
        let track = try #require(app.entry(cards[0])?.topics.first?.split(separator: "/").first.map(String.init))
        explore.track = track
        #expect(explore.listedIDs().contains(cards[0]) && app.openCardID == cards[0])
        #expect(app.deck(for: cards[0]).ids == explore.listedIDs())
        explore.search = "zzzz no such card anywhere"
        #expect(app.openCardID == nil)
    }

    @Test("Another category closes the panel")
    func categoryCloses() async throws {
        let (app, temp) = try await app()
        _ = temp
        let (explore, cards) = try exploreCards(app, count: 1)
        app.showCard(cards[0], among: cards, title: nil)
        explore.category = "dsa"
        #expect(app.openCardID == nil)
    }

    @Test("A card opened from a list makes it the list worked in; on a goal's list it doesn't")
    func listWorkedIn() async throws {
        let (app, temp) = try await app()
        _ = temp
        let cards = try questions(app, in: "fundamentals", limit: 2)
        let mine = app.createList(named: "Mine")
        app.open(.list(mine), in: .lists)
        app.openListRow(cards[0], listID: mine, among: cards, title: "Mine")
        #expect(app.path == [.list(mine)] && app.openCardID == cards[0], "the list stays on screen")
        #expect(app.progress.lastList == mine)

        let goal = app.createList(named: "Goal")
        app.setGoal(title: "Onsite", list: goal)
        let before = app.progress.lastList
        app.open(.list(goal), in: .lists)
        app.openListRow(cards[1], listID: goal, among: cards, title: "Goal")
        #expect(app.openCardID == cards[1])
        #expect(app.progress.lastList == before)
    }

    @Test("A story from a list, a goal's list, Explore or a company page steps through the stories there")
    func storySteps() async throws {
        let (app, temp) = try await app()
        _ = temp
        let stories = try questions(app, in: "behavioural", limit: 3)
        let card = try questions(app, in: "fundamentals", limit: 1)[0]
        let mine = app.createList(named: "Mine")
        app.open(.list(mine), in: .lists)
        app.openListRow(stories[0], listID: mine, among: [stories[0], card, stories[1]], title: "Mine")
        var deck = app.deck(for: stories[0])
        #expect(deck.ids == [stories[0], stories[1]] && deck.showsBar && deck.title == "Mine")

        let goal = app.createList(named: "Goal")
        app.setGoal(title: "Onsite", list: goal)
        app.open(.list(goal), in: .lists)
        app.openListRow(stories[1], listID: goal, among: stories, title: "Goal")
        deck = app.deck(for: stories[1])
        #expect(deck.ids == stories && deck.showsBar && deck.title == "Goal")

        let explore = app.exploreScreenModel()
        app.go(.explore)
        explore.show(category: "behavioural")
        let firstRow = try #require(explore.table.ids.first)
        let row = try #require(app.repo?.exploreRows(rids: [firstRow], for: explore.query).first)
        explore.open(row)
        deck = app.deck(for: row.id)
        #expect(deck.showsBar && deck.title == "Behavioural" && deck.ids.count > 1)

        let code = try questions(app, in: "dsa", limit: 2)
        app.go(.companies)
        app.open(.company("amazon"))
        app.openCompanyQuestion(stories[2], among: [stories[2], code[0], stories[0]], title: "Amazon, Behavioural")
        deck = app.deck(for: stories[2])
        #expect(deck.ids == [stories[2], stories[0]] && deck.showsBar && deck.title == "Amazon, Behavioural")

        app.go(.companies)
        app.open(.company("amazon"))
        app.openCompanyQuestion(stories[1], among: stories, title: "Phone screen, behavioural", inRound: true)
        deck = app.deck(for: stories[1])
        #expect(deck.ids == stories && deck.showsBar, "a story in a round steps too")

        app.go(.companies)
        app.open(.company("amazon"))
        app.openCompanyQuestion(code[0], among: code, title: "Coding", inRound: true)
        deck = app.deck(for: code[0])
        #expect(deck.ids == code && !deck.showsBar, "a question in a round keeps the round for a finished practice")

        app.go(.companies)
        app.open(.company("amazon"))
        app.openCompanyQuestion(code[1], among: code, title: "Amazon, DSA")
        #expect(app.deck(for: code[1]).ids == [code[1]], "a coding row on the Questions tab has no order")
    }

    @Test("A question's deck leaves cards out, so nothing steps onto a page a card doesn't have")
    func deckDropsCards() async throws {
        let (app, temp) = try await app()
        _ = temp
        let code = try questions(app, in: "dsa", limit: 2)
        let card = try questions(app, in: "fundamentals", limit: 1)[0]
        app.go(.companies)
        app.open(.company("amazon"))
        app.openQuestion(code[0], deck: [code[0], card, code[1]], deckTitle: "Round")
        #expect(app.deck(for: code[0]).ids == code)
    }
}
