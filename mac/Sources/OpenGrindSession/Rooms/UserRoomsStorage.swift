import Foundation
import OpenGrindCore
import OpenGrindData

/// Stories, their uses, card marks, custom tests and unsaved story drafts in user.db, through the data layer's own handle (`UserStore`): the tables come from
/// `formats/user.sql` with the rest of the schema, every write is one transaction, and nothing is written while saving is paused
/// (a newer app made the file, an upgrade failed, no room). Reads work whenever the file is open.
public final class UserRoomsStorage: StoryStoring, CardMarkStoring, CustomTestStoring, StoryDraftStoring, @unchecked Sendable {
    private let user: UserStore

    public init(user: UserStore) { self.user = user }

    private func writable() throws -> SQLiteDatabase {
        guard user.canWrite, let db = user.database else { throw UserProgressError.savingPaused }
        return db
    }

    // MARK: Stories

    public func allStories() throws -> [Story] {
        guard let db = user.database else { return [] }
        var themes: [String: [String]] = [:]
        try db.forEachRow("SELECT story_id, theme_id FROM story_theme ORDER BY theme_id") { themes[$0.text(0), default: []].append($0.text(1)) }
        var stories: [Story] = []
        try db.forEachRow("SELECT id, title, situation, action, result, created_at, updated_at FROM story") { row in
            stories.append(Story(
                id: row.text(0), title: row.text(1), situation: row.text(2), action: row.text(3), result: row.text(4),
                themes: themes[row.text(0)] ?? [], createdAt: UserTime.date(row.text(5)) ?? Date(timeIntervalSince1970: 0),
                updatedAt: UserTime.date(row.text(6)) ?? Date(timeIntervalSince1970: 0)))
        }
        return stories
    }

    public func save(_ story: Story) throws {
        let db = try writable()
        try db.transaction {
            try db.execute("""
                INSERT INTO story (id, title, situation, action, result, created_at, updated_at) VALUES (?, ?, ?, ?, ?, ?, ?)
                ON CONFLICT(id) DO UPDATE SET title = excluded.title, situation = excluded.situation, action = excluded.action,
                  result = excluded.result, updated_at = excluded.updated_at
                """, [.t(story.id), .t(story.title), .t(story.situation), .t(story.action), .t(story.result),
                      .t(UserTime.string(story.createdAt)), .t(UserTime.string(story.updatedAt))])
            try db.execute("DELETE FROM story_theme WHERE story_id = ?", [.t(story.id)])
            for theme in Set(story.themes).sorted() {
                try db.execute("INSERT INTO story_theme (story_id, theme_id) VALUES (?, ?)", [.t(story.id), .t(theme)])
            }
        }
    }

    public func delete(storyID: String) throws {
        let db = try writable()
        try db.transaction {
            // Spelled out, so it does not depend on the connection enforcing foreign keys.
            try db.execute("DELETE FROM story_use WHERE story_id = ?", [.t(storyID)])
            try db.execute("DELETE FROM story_theme WHERE story_id = ?", [.t(storyID)])
            try db.execute("DELETE FROM story_draft WHERE kind = 'edit' AND target = ?", [.t(storyID)])
            try db.execute("DELETE FROM story WHERE id = ?", [.t(storyID)])
        }
    }

    public func attach(storyID: String, questionID: String, at: Date) throws {
        let db = try writable()
        try db.transaction {
            try db.execute("""
                INSERT OR IGNORE INTO story_use (story_id, question_id, at)
                SELECT id, ?, ? FROM story WHERE id = ?
                """, [.t(questionID), .t(UserTime.string(at)), .t(storyID)])
        }
    }

    public func detach(storyID: String, questionID: String) throws {
        let db = try writable()
        try db.transaction { try db.execute("DELETE FROM story_use WHERE story_id = ? AND question_id = ?", [.t(storyID), .t(questionID)]) }
    }

    public func uses() throws -> [(storyID: String, questionID: String)] {
        guard let db = user.database else { return [] }
        var out: [(storyID: String, questionID: String)] = []
        try db.forEachRow("SELECT story_id, question_id FROM story_use ORDER BY story_id, question_id") { out.append(($0.text(0), $0.text(1))) }
        return out
    }

    public func storyDates() throws -> [String: Date] {
        guard let db = user.database else { return [:] }
        var out: [String: Date] = [:]
        try db.forEachRow("SELECT question_id, max(at) FROM story_use GROUP BY question_id") { out[$0.text(0)] = UserTime.date($0.text(1)) ?? .distantPast }
        return out
    }

    // MARK: Card marks

    public func allMarks() throws -> [String: CardMarkRecord] {
        guard let db = user.database else { return [:] }
        var out: [String: CardMarkRecord] = [:]
        try db.forEachRow("SELECT question_id, mark, seen, at FROM card_mark") { row in
            guard let mark = CardMark(rawValue: row.text(1)) else { return }
            out[row.text(0)] = CardMarkRecord(questionID: row.text(0), mark: mark, seen: row.int(2), at: UserTime.date(row.text(3)) ?? Date(timeIntervalSince1970: 0))
        }
        return out
    }

    public func setMark(_ mark: CardMark, questionID: String, at: Date) throws {
        let db = try writable()
        try db.transaction {
            try db.execute("""
                INSERT INTO card_mark (question_id, mark, seen, at) VALUES (?, ?, 1, ?)
                ON CONFLICT(question_id) DO UPDATE SET mark = excluded.mark, seen = seen + 1, at = excluded.at
                """, [.t(questionID), .t(mark.rawValue), .t(UserTime.string(at))])
        }
    }

    // MARK: Custom tests

    public func customTests(question: String) throws -> [CustomTest] {
        guard let db = user.database else { return [] }
        var text: String?
        try db.forEachRow("SELECT tests FROM custom_test WHERE question_id = ?", [.t(question)]) { text = $0.text(0) }
        guard let text else { return [] }
        return try JSONDecoder().decode([CustomTest].self, from: Data(text.utf8))
    }

    public func saveCustomTests(_ tests: [CustomTest], question: String, at: Date) throws {
        let db = try writable()
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        let text = String(decoding: try encoder.encode(tests), as: UTF8.self)
        try db.transaction {
            if tests.isEmpty {
                try db.execute("DELETE FROM custom_test WHERE question_id = ?", [.t(question)])
            } else {
                try db.execute("""
                    INSERT INTO custom_test (question_id, tests, at) VALUES (?, ?, ?)
                    ON CONFLICT(question_id) DO UPDATE SET tests = excluded.tests, at = excluded.at
                    """, [.t(question), .t(text), .t(UserTime.string(at))])
            }
        }
    }

    // MARK: Story drafts

    public func keptStoryDraft(_ kind: StoryDraftKind, target: String) throws -> StoryDraft? {
        guard let db = user.database else { return nil }
        var draft: StoryDraft?
        try db.forEachRow("SELECT title, situation, action, result FROM story_draft WHERE kind = ? AND target = ?", [.t(kind.rawValue), .t(target)]) {
            draft = StoryDraft(title: $0.text(0), situation: $0.text(1), action: $0.text(2), result: $0.text(3))
        }
        return draft
    }

    public func saveStoryDraft(_ draft: StoryDraft, kind: StoryDraftKind, target: String, at: Date) throws {
        let db = try writable()
        try db.transaction {
            try db.execute("""
                INSERT INTO story_draft (kind, target, title, situation, action, result, at) VALUES (?, ?, ?, ?, ?, ?, ?)
                ON CONFLICT(kind, target) DO UPDATE SET title = excluded.title, situation = excluded.situation, action = excluded.action,
                  result = excluded.result, at = excluded.at
                """, [.t(kind.rawValue), .t(target), .t(draft.title), .t(draft.situation), .t(draft.action), .t(draft.result), .t(UserTime.string(at))])
        }
    }

    public func clearStoryDraft(_ kind: StoryDraftKind, target: String) throws {
        let db = try writable()
        try db.transaction { try db.execute("DELETE FROM story_draft WHERE kind = ? AND target = ?", [.t(kind.rawValue), .t(target)]) }
    }
}
