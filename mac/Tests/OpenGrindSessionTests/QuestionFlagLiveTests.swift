import Foundation
import Testing
@testable import OpenGrindSession

/// The real client and outbox against a real server, to check what the app does with its
/// answers. Skipped unless `OPENGRIND_E2E_API` names the server and `OPENGRIND_E2E_SESSION` holds a
/// session for it. `OPENGRIND_E2E_QUESTION` picks the question (`two-sum` otherwise), which this
/// account must have no open flag on; `OPENGRIND_E2E_TEST_ID` makes it a flag on that test;
/// `OPENGRIND_E2E_NOTE` sets the note, and an empty one means none.
@Suite("Flagging a question on a real server", .enabled(if: ProcessInfo.processInfo.environment["OPENGRIND_E2E_API"] != nil))
struct QuestionFlagLiveTests {
    private let environment = ProcessInfo.processInfo.environment

    @Test("Stored while the server can't be reached, then sent; the note goes; a repeat adds nothing; /me reports it")
    func flagThroughTheOutbox() async throws {
        let base = try #require(environment["OPENGRIND_E2E_API"].flatMap(URL.init(string:)))
        let session = try #require(environment["OPENGRIND_E2E_SESSION"])
        let question = environment["OPENGRIND_E2E_QUESTION"] ?? "two-sum"
        let test = environment["OPENGRIND_E2E_TEST_ID"]
        let note = environment["OPENGRIND_E2E_NOTE"] ?? "The second example looks off by one."

        var flags: [LocalQuestionFlag] = []
        let id = flags.save(question: question, kind: test == nil ? .statement : .test, note: note, failedTest: test)
        func flush(through client: CommunityClient) async -> FlagOutcome? {
            await QuestionFlagOutbox.flush(
                canPost: true, pending: { flags },
                send: { await QuestionFlagOutbox.send($0, with: client, session: session) },
                record: { flags.apply($1, to: $0) })
        }

        // Nothing listens on port 1: the same failure as a server that is down.
        let down = URL(string: "http://127.0.0.1:1")!
        #expect(await flush(through: CommunityClient(apiBase: down, githubClientID: "")) == nil)
        #expect(flags[0].isUnsent && flags[0].note == (note.isEmpty ? nil : note), "kept, with its note")

        let client = CommunityClient(apiBase: base, githubClientID: "")
        #expect(await flush(through: client) == nil)
        #expect(flags[0].status == LocalQuestionFlag.open, "the server has it")
        #expect(flags[0].note == nil, "and the note is gone from this Mac")

        // A lost reply: the same id again answers 200 and adds nothing.
        #expect(await QuestionFlagOutbox.send(LocalQuestionFlag(clientID: id, questionID: question, kind: "statement", note: note), with: client, session: session) == .sent)

        let state = try await client.me(session)
        let listed = try #require(state.flags)
        #expect(listed.filter { $0.clientID == id }.count == 1)
        flags.merge(listed)
        #expect(flags.first { $0.clientID == id }?.status == LocalQuestionFlag.open)
        print("question flag sent: \(id)")
    }
}
