import AppKit
import Foundation
import OpenGrindSession
import SwiftUI

/// Fundamentals cards open in a panel beside the list on screen. The open card is part of the page's memo, not the
/// path: Back never walks through cards, and Back and Forward find the panel open on that card with its answer hidden.
extension AppModel {
    nonisolated static let openCardKey = "openCard"

    /// A page's open card and the token of the order it steps through, as its memo holds them.
    struct OpenCard: Equatable {
        let id: String
        let deck: String?

        init?(memo: [String: String]) {
            guard let id = memo[AppModel.openCardKey] else { return nil }
            self.id = id
            deck = memo[QuestionDeck.memoKey]
        }
    }

    /// The card open in the panel on this page.
    var openCardID: String? { openCard?.id }

    /// The order the open card steps through.
    var openCardDeck: QuestionDeck? { openCard.map { deck($0.id, token: $0.deck) } }

    func isCard(_ id: String) -> Bool { workKind(id) == .fundamentals }
    func isStory(_ id: String) -> Bool { workKind(id) == .behavioural }

    /// What a page keeps for a card open among `shown`, whose order the panel steps through. Only cards are stepped to. `places` are the
    /// numbers a list with no sections shows on its rows, which the panel's counter then says.
    private func cardMemo(_ id: String, among shown: [String], title: String?, places: [String: Int] = [:]) -> [String: String] {
        let cards = shown.filter(isCard)
        return [Self.openCardKey: id, QuestionDeck.memoKey: keepDeck(QuestionDeck(cards, current: id, title: title, showsBar: false, places: places))]
    }

    /// Opens a card in this page's panel, `shown` being the rows on screen in their order.
    func showCard(_ id: String, among shown: [String], title: String?, places: [String: Int] = [:]) {
        for (key, value) in cardMemo(id, among: shown, title: title, places: places) { setMemo(key, value) }
        noteRecentPlace(.question(id))
        // A card goes through no `arrive`, which is where a question opened from a list makes it the list worked in.
        if progress.goal == nil, case .list(let worked)? = path.last, progress.lastList != worked { progress.lastList = worked }
    }

    func closeCard() {
        setMemo(Self.openCardKey, nil)
        setMemo(QuestionDeck.memoKey, nil)
    }

    /// A mark given in the card's help room: saved as the panel saves it, the list steps on as a mark there does, and help ends, so
    /// the panel comes back on the next card with its answer hidden. A mark that couldn't be saved leaves help on.
    func markCardInHelp(_ mark: CardMark, card id: String) async {
        guard rooms.mark(mark, card: id) else { return }
        if openCardID == id {
            if let next = deck(for: id).after(id) { setMemo(Self.openCardKey, next) } else { closeCard() }
        }
        await turnOffHelp()
        cardRevealedInHelp = nil
    }

    /// The card before or after the open one, in the order it was opened among. The ends stop it.
    func stepCard(by step: Int) {
        guard let id = openCardID else { return }
        let deck = deck(for: id)
        if let target = step < 0 ? deck.before(id) : deck.after(id) { setMemo(Self.openCardKey, target) }
    }

    /// Saves the mark, then the next card opens with its answer hidden, under the set's count for a moment after Knew it. After the
    /// last the panel stays on the set's end: its card when every card is known, else the plain count. A mark that couldn't be saved
    /// leaves the card open. The second click of a double-click marks nothing: Reveal sits under the marks, and they under the next
    /// card's Reveal. `set` names the set and the one after it.
    func markCard(_ mark: CardMark, in panel: CardPanelModel, set: CardSetNaming = CardSetNaming(), click: NSEvent? = nil) {
        let click = click ?? NSApplication.shared.currentEvent
        guard !RowClick.isSecond(of: click), let id = openCardID, panel.mark(mark, card: id, rooms: rooms) else { return }
        let deck = deck(for: id)
        let marks = rooms.marks.mapValues(\.mark)
        if let next = deck.after(id) {
            panel.noteStep(mark, count: CardSetCount(ids: deck.ids, marks: marks))
            setMemo(Self.openCardKey, next)
        } else {
            panel.end(SolveMoment.cardSetEnd(ids: deck.ids, marks: marks, pass: panel.pass, name: set.name ?? deck.title, next: set.next?.name))
        }
    }

    /// The rows on screen changed under an open card: it closes if its row has gone, and otherwise steps through the new order. Every
    /// page that lists cards tells this to the panel the same way.
    func settleOpenCard(among shown: [String], title: String?, places: [String: Int] = [:]) {
        guard let id = openCardID else { return }
        if shown.contains(id) {
            setMemo(QuestionDeck.memoKey, cardMemo(id, among: shown, title: title, places: places)[QuestionDeck.memoKey])
        } else {
            // A chip's click animates; the panel never does.
            var plain = Transaction()
            plain.disablesAnimations = true
            withTransaction(plain) { closeCard() }
        }
    }

    /// A row of the list on screen: a card opens beside it, a story steps through the list's stories, and anything else opens its page.
    /// A click on the open card's row closes it (`toggles`); a menu's Open only ever opens.
    func openRow(_ id: String, among shown: [String], title: String?, toggles: Bool = true, places: [String: Int] = [:]) {
        if isCard(id) {
            if id != openCardID { showCard(id, among: shown, title: title, places: places) } else if toggles { closeCard() }
        } else if isStory(id) {
            openQuestion(id, deck: shown.filter(isStory), deckTitle: title, places: places)
        } else {
            openQuestion(id)
        }
    }

    /// Random on a list of cards or stories: one you haven't done, if there is one.
    @discardableResult
    func openRandomListed(ids: [String], title: String?, pick: ([String]) -> String? = { $0.randomElement() }) -> String? {
        let notDone = ids.filter { !isDone($0) }
        guard let id = pick(notDone.isEmpty ? ids : notDone) else { return nil }
        openRow(id, among: ids, title: title, toggles: false)
        return id
    }

    /// A row of a list's page. A question that isn't a card or a story keeps the list's order for a finished practice.
    /// `places` are the numbers a list with no sections shows on its rows.
    func openListRow(_ id: String, listID: String, among shown: [String], title: String?, toggles: Bool = true, places: [String: Int] = [:]) {
        if isCard(id) || isStory(id) {
            openRow(id, among: shown, title: title, toggles: toggles, places: places)
        } else {
            openQuestion(id, fromList: listID)
        }
    }

    /// A question on a company's page, which has no panel. A story steps through the stories listed with it, as from any
    /// list. Any other question in a round keeps the round for a finished practice, and shows no bar.
    func openCompanyQuestion(_ id: String, among shown: [String], title: String, inRound: Bool = false) {
        if isStory(id) {
            openQuestion(id, deck: shown.filter(isStory), deckTitle: title)
        } else if inRound {
            openQuestion(id, deck: shown, deckTitle: title, showsBar: false)
        } else {
            openQuestion(id)
        }
    }

    /// A card opened from somewhere that isn't a list on screen (search, recents, a related link, a company): it opens in Explore's
    /// Fundamentals, on its own track. A card already listed on screen just opens; anything else changes the list, so it is a move,
    /// and Back finds Explore's list as it was left.
    func openCardInExplore(_ id: String) {
        let explore = exploreScreenModel()
        if section == .explore, path.isEmpty, explore.kind == .cards, explore.listedIDs().contains(id) {
            return showCard(id, among: explore.listedIDs(), title: explore.categoryName)
        }
        var here = place
        here.explore = explore.choices
        explore.showCard(id)
        let memo = cardMemo(id, among: explore.listedIDs(), title: explore.categoryName)
        navigate(to: LibraryPlace(section: .explore, memo: memo, explore: explore.choices), from: here)
        noteRecentPlace(.question(id))
    }
}
