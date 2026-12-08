import Foundation
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// What a story's page and a card's panel share: the story question on screen with your stories for it, and every card's latest
/// mark. Both categories are in Explore like the others; a story opens as a page (`StoryPage`) and a card in a panel
/// beside its list (`CardPanel`). The engines are in OpenGrindSession.
@MainActor @Observable
final class RoomsModel {
    private(set) var problem: String?

    // A story question
    private(set) var story: StoryQuestion?
    /// The story question asked for isn't in the catalog.
    private(set) var missingStory: String?
    private(set) var attached: [Story] = []
    private(set) var suggestions: [Story] = []
    private(set) var myStories: [Story] = []
    /// The first story just saved on the question on screen, for the page's card; nil once it is dismissed or the page moves on.
    private(set) var written: StoryWritten? { didSet { if written != oldValue { writtenDrawn = false } } }
    /// The card has drawn its moment, so coming back to the page doesn't play it again.
    @ObservationIgnored var writtenDrawn = false
    /// The questions with a story of yours on them, for the rows that list them.
    private(set) var questionsWithStory: Set<String> = [] { didSet { revision &+= 1 } }
    /// When a story was last put on each of those questions, for "when last done".
    private(set) var storyDates: [String: Date] = [:]
    /// Moves whenever a story or a card mark changes what counts as done.
    @ObservationIgnored private(set) var revision = 0
    /// A story being written and not saved yet, by question, kept while the app runs and in user.db after a pause in typing, so
    /// going back and coming again, or quitting, finds it. Whoever changes one calls `keepDraftsSoon()`.
    @ObservationIgnored var drafts: [String: StoryDraft] = [:]
    /// Changes to a saved story not saved yet, by story, kept the same way.
    @ObservationIgnored var edits: [String: Story] = [:]

    // Cards
    /// Every card's latest mark.
    private(set) var marks: [String: CardMarkRecord] = [:] { didSet { revision &+= 1 } }

    /// Called after a story or a mark is saved, so Explore's status column reads it again.
    @ObservationIgnored var changed: () -> Void = {}

    private let source: () -> (any RoomsSource)?
    private let store: any StoryStoring & CardMarkStoring
    /// Where unsaved stories wait between visits; nil keeps them only while the app runs.
    private let draftStore: (any StoryDraftStoring)?
    /// What the store holds of `drafts` and `edits` (an edit as its four fields), so a pause in typing writes only what changed.
    @ObservationIgnored private var keptDrafts: [String: StoryDraft] = [:]
    @ObservationIgnored private var keptEdits: [String: StoryDraft] = [:]
    /// The questions and stories whose draft the store has been asked for, so a draft cleared by saving is not read back.
    @ObservationIgnored private var draftsRead: Set<String> = []
    @ObservationIgnored private var editsRead: Set<String> = []
    @ObservationIgnored private var keepTask: Task<Void, Never>?
    /// The time a draft is kept at. Tests replace it.
    @ObservationIgnored var now: () -> Date = { Date() }

    /// `source` is the catalog (nil while it is not open); every question's page is in it, so reading never waits on the network.
    /// `draftStore` defaults to `store` when that keeps drafts too, as user.db and the memory store do.
    init(source: @escaping () -> (any RoomsSource)?, store: any StoryStoring & CardMarkStoring, draftStore: (any StoryDraftStoring)? = nil) {
        self.source = source; self.store = store
        self.draftStore = draftStore ?? (store as? any StoryDraftStoring)
    }

    /// Reads the marks again; call when the catalog or user.db changes.
    func reload() {
        do {
            marks = try store.allMarks()
            storyDates = try store.storyDates()
            questionsWithStory = Set(try store.uses().map(\.questionID))
        } catch { fail(error) }
    }

    private func fail(_ error: Error) { problem = "Could not read your saved data: \(error.localizedDescription)"; Log.error("rooms: \(error)") }
    private func failToSave(_ error: Error) { problem = "Could not save that: \(error.localizedDescription)"; Log.error("rooms: \(error)") }

    // MARK: Stories

    /// Your stories with a question each is used on, for the search box. A story used on none has no page to open.
    func storiesInUse() -> [(story: Story, question: String)] {
        guard let stories = try? StoryBook(store: store).stories(), let uses = try? store.uses() else { return [] }
        var first: [String: String] = [:]
        for use in uses where first[use.storyID] == nil { first[use.storyID] = use.questionID }
        return stories.compactMap { story in first[story.id].map { (story, $0) } }
    }

    func openStory(_ id: String) async {
        // The same question again (Back to it): its stories may have changed on another question's page.
        if story?.id == id {
            do { try refreshStories() } catch { fail(error) }
            return
        }
        problem = nil
        story = nil
        written = nil
        missingStory = nil
        attached = []
        suggestions = []
        guard let source = source() else { missingStory = id; return }
        do {
            story = try source.story(id: id)
        } catch {
            missingStory = id
            Log.error("rooms: no story question \(id): \(error)")
            return
        }
        readDraft(question: id)
        do { try refreshStories() } catch { fail(error) }
    }

    private func refreshStories() throws {
        guard let story else { return }
        let book = StoryBook(store: store)
        attached = try book.stories(answering: story.id)
        for saved in attached { readEdit(of: saved) }
        suggestions = try book.suggestions(forThemes: story.themes, questionID: story.id)
        myStories = try book.stories()
        storyDates = (try? store.storyDates()) ?? storyDates
        if attached.isEmpty { questionsWithStory.remove(story.id) } else { questionsWithStory.insert(story.id) }
    }

    /// Saves a new story and uses it on the open question. False when it couldn't be saved: the page keeps what was typed. The first
    /// story on a question puts up the page's card (`written`); a change saved later doesn't.
    @discardableResult
    func saveNewStory(title: String, situation: String, action: String, result: String) -> Bool {
        guard let story else { return false }
        problem = nil
        let first = attached.isEmpty
        do {
            let book = StoryBook(store: store)
            let made = try book.save(title: title.isEmpty ? story.title : title, situation: situation, action: action, result: result, themes: story.themes)
            try book.attach(made, to: story.id)
            drafts[story.id] = nil
            keepDraftsNow()
            try refreshStories()
            if first {
                written = SolveMoment.storyWritten(question: story.id, title: made.title, situation: situation, action: action, result: result,
                                                   stories: myStories.count, uses: uses(of: made))
            }
            changed()
            return true
        } catch {
            failToSave(error)
            return false
        }
    }

    /// The story's card goes, and the story under it comes back to full.
    func dismissWritten() { written = nil }

    /// True when it was saved; the page says so only then.
    @discardableResult
    func update(_ story: Story) -> Bool {
        problem = nil
        do {
            try StoryBook(store: store).update(story)
            edits[story.id] = nil
            keepDraftsNow()
            try refreshStories()
            return true
        } catch {
            failToSave(error)
            return false
        }
    }

    func attach(_ story: Story) {
        guard let current = self.story else { return }
        problem = nil
        do { try StoryBook(store: store).attach(story, to: current.id); try refreshStories(); changed() } catch { failToSave(error) }
    }

    func detach(_ story: Story) {
        guard let current = self.story else { return }
        problem = nil
        edits[story.id] = nil
        written = nil
        keepDraftsNow()
        do { try StoryBook(store: store).detach(story, from: current.id); try refreshStories(); changed() } catch { failToSave(error) }
    }

    /// How many questions a story is on, for the question before it is deleted.
    func uses(of story: Story) -> Int {
        ((try? store.uses()) ?? []).filter { $0.storyID == story.id }.count
    }

    /// Deletes a story, from every question it is on.
    func delete(_ story: Story) {
        problem = nil
        do {
            try StoryBook(store: store).delete(story)
            edits[story.id] = nil
            written = nil
            keepDraftsNow()
            // It may have been on other questions, and `refreshStories` only updates the one on screen.
            questionsWithStory = Set(try store.uses().map(\.questionID))
            try refreshStories()
            changed()
        } catch {
            failToSave(error)
        }
    }

    // MARK: Drafts

    /// The draft kept for a question's story, once, when its page opens: what is in memory is newer and stays.
    private func readDraft(question id: String) {
        guard draftsRead.insert(id).inserted, drafts[id] == nil, let kept = try? draftStore?.keptStoryDraft(.new, target: id) else { return }
        drafts[id] = kept
        keptDrafts[id] = kept
    }

    /// The change kept for a saved story, once: the story as saved with the kept fields in place.
    private func readEdit(of saved: Story) {
        guard editsRead.insert(saved.id).inserted, edits[saved.id] == nil, let kept = try? draftStore?.keptStoryDraft(.edit, target: saved.id) else { return }
        keptEdits[saved.id] = kept
        let story = Self.story(saved, with: kept)
        if Self.draft(of: story) != Self.draft(of: saved) { edits[saved.id] = story }
    }

    static func draft(of story: Story) -> StoryDraft {
        StoryDraft(title: story.title, situation: story.situation, action: story.action, result: story.result)
    }

    static func story(_ saved: Story, with draft: StoryDraft) -> Story {
        var story = saved
        story.title = draft.title; story.situation = draft.situation; story.action = draft.action; story.result = draft.result
        return story
    }

    /// Keeps the drafts a moment after the last change to one.
    func keepDraftsSoon() {
        keepTask?.cancel()
        keepTask = Task { [weak self] in
            try? await Task.sleep(for: .milliseconds(400))
            guard !Task.isCancelled else { return }
            self?.keepDraftsNow()
        }
    }

    /// Writes what changed in the drafts and clears what was saved or dropped. Leaving the page and quitting come here; so does a
    /// story's save, before the page reads the drafts again.
    func keepDraftsNow() {
        keepTask?.cancel()
        keepTask = nil
        guard let draftStore else { return }
        let wanted = edits.mapValues(Self.draft(of:))
        sync(drafts, kept: &keptDrafts, kind: .new, with: draftStore)
        sync(wanted, kept: &keptEdits, kind: .edit, with: draftStore)
    }

    private func sync(_ wanted: [String: StoryDraft], kept: inout [String: StoryDraft], kind: StoryDraftKind, with draftStore: any StoryDraftStoring) {
        for (target, draft) in wanted where kept[target] != draft {
            do { try draftStore.saveStoryDraft(draft, kind: kind, target: target, at: now()); kept[target] = draft } catch { Log.error("rooms: draft not kept: \(error)") }
        }
        for target in kept.keys where wanted[target] == nil {
            do { try draftStore.clearStoryDraft(kind, target: target); kept[target] = nil } catch { Log.error("rooms: draft not cleared: \(error)") }
        }
    }

    // MARK: Cards

    /// A card as published, answer included: the panel shows the answer only once it is revealed.
    func card(_ id: String) -> Card? {
        try? source()?.card(id: id)
    }

    /// Saves how well you knew a card. True when it was saved; the page moves on only then.
    @discardableResult
    func mark(_ mark: CardMark, card id: String, at date: Date = Date()) -> Bool {
        problem = nil
        do {
            try store.setMark(mark, questionID: id, at: date)
            marks[id] = CardMarkRecord(questionID: id, mark: mark, seen: (marks[id]?.seen ?? 0) + 1, at: date)
            changed()
            return true
        } catch {
            failToSave(error)
            return false
        }
    }
}

/// The questions a page steps through, each once and in order: a round's questions.
struct QuestionDeck: Equatable {
    /// Where a page keeps its deck's token (`AppModel.openQuestion`).
    static let memoKey = "deck"

    let ids: [String]
    /// What is being gone through, when it has a name: a round, a list.
    var title: String?
    /// The question's page shows where it is in the deck. A list's does not: there, only a finished practice steps on.
    var showsBar = true
    /// Each question's number on a list with no sections, and the largest. The rows show these numbers whatever the
    /// filters hide, so where they exist the counter says them too: a deck holds only the rows the filters leave, and its own count
    /// would put a second number beside the row's.
    private(set) var places: [String: Int] = [:]
    private(set) var placeCount = 0

    /// The deck always holds `current`: a list that lost it since shows the question alone. `placeCount` is for a deck made again from
    /// a kept one, whose places are only its own questions'.
    init(_ ids: [String], current: String, title: String? = nil, showsBar: Bool = true, places: [String: Int] = [:], placeCount: Int? = nil) {
        var seen = Set<String>()
        let unique = ids.filter { seen.insert($0).inserted }
        self.ids = unique.contains(current) ? unique : [current]
        self.title = title
        self.showsBar = showsBar
        if !places.isEmpty {
            let held = Set(self.ids)
            self.places = places.filter { held.contains($0.key) }
            self.placeCount = placeCount ?? places.values.max() ?? 0
        }
    }

    func position(of id: String) -> Int? { ids.firstIndex(of: id) }

    /// Where a question is, as its counter says it: "9 of 140", the number its row shows, on a numbered list; its place among the
    /// deck's questions otherwise.
    func counter(of id: String) -> (place: Int, count: Int)? {
        if let place = places[id] { return (place, placeCount) }
        return position(of: id).map { ($0 + 1, ids.count) }
    }

    func before(_ id: String) -> String? {
        guard let index = position(of: id), index > 0 else { return nil }
        return ids[index - 1]
    }

    func after(_ id: String) -> String? {
        guard let index = position(of: id), index + 1 < ids.count else { return nil }
        return ids[index + 1]
    }

    /// What comes after `id` that is still to do, going round to the start: nil once nothing else is.
    func nextToDo(after id: String, isToDo: (String) -> Bool) -> String? {
        guard let index = position(of: id) else { return nil }
        return (ids[(index + 1)...] + ids[..<index]).first(where: isToDo)
    }
}
