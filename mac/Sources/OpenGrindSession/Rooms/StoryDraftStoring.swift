import Foundation

/// A story being written or changed and not saved yet: what a person typed in its four fields.
public struct StoryDraft: Sendable, Hashable {
    public var title: String
    public var situation: String
    public var action: String
    public var result: String

    public init(title: String = "", situation: String = "", action: String = "", result: String = "") {
        self.title = title; self.situation = situation; self.action = action; self.result = result
    }

    /// Nothing written in the three parts (a name alone is not a story).
    public var isEmpty: Bool { situation.isEmpty && action.isEmpty && result.isEmpty }
}

/// Which story a draft belongs to.
public enum StoryDraftKind: String, Sendable {
    /// A story not written yet, on a question (the target is the question).
    case new
    /// A change to a saved story (the target is the story).
    case edit
}

/// Where unsaved stories wait between visits (`story_draft` in user.db), one draft to a kind and target.
public protocol StoryDraftStoring: Sendable {
    func keptStoryDraft(_ kind: StoryDraftKind, target: String) throws -> StoryDraft?
    func saveStoryDraft(_ draft: StoryDraft, kind: StoryDraftKind, target: String, at: Date) throws
    /// Forgets the draft; none kept is no error.
    func clearStoryDraft(_ kind: StoryDraftKind, target: String) throws
}
