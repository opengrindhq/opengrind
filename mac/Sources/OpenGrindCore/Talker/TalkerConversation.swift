import Foundation

/// The talker's message history: append-only, alternating user and assistant turns, with
/// one turn-scoped system message before each interviewer reply.
///
/// Rules it keeps:
/// - Nothing already sent is ever rewritten, so the prompt cache keeps matching. The
///   interviewer's line is appended only once it is known what the candidate actually heard
///   (barge-in truncation happens before the append, not after).
/// - Candidate speech and bracketed events go in user turns; consecutive user content is
///   merged into one user message as separate text blocks.
/// - Each request ends with a user message (cache breakpoint on its last block) followed by
///   the turn-scoped system message with the live state. A system message is never first
///   and is always last or followed by an assistant message.
/// - A turn-scoped system message is kept in history only if an interviewer reply follows
///   it. After `[WAIT]` it is dropped: it was going to be cleared anyway, it sits after the
///   cache breakpoint, and keeping it would leave a system message followed by a user one.
/// - A turn may keep a shorter form of its state in history (`historyState`): a Codebase round's
///   state carries the whole project, and kept whole it grew every later prompt by its size.
/// - The whiteboard travels as an attachment: only the newest one waits, it goes at the end
///   of the next user turn, and it stays waiting until a request carrying it is committed.
///   Pictures already in history stay there.
public struct TalkerConversation: Sendable {
    public private(set) var messages: [ChatMessage] = []
    /// Content for the next user turn that no committed request has consumed yet.
    public private(set) var pending: [String] = []
    /// What the next user turn ends with, until a request carrying it is committed.
    public private(set) var attachment: Attachment?

    /// Content that only matters in its newest form (the whiteboard as it is now): a newer one
    /// replaces it rather than following it.
    public struct Attachment: Sendable, Hashable {
        /// The caller's tag, to tell one attachment from the next (the board's revision).
        public var id: Int
        public var content: [ContentBlock]
        public init(id: Int, content: [ContentBlock]) { self.id = id; self.content = content }
    }

    /// What a talker request was built from, so the engine can commit or abandon it later.
    public struct PreparedTurn: Sendable {
        /// The request messages: history + this turn's user content + the state message.
        public let messages: [ChatMessage]
        /// The user content this turn adds, exactly as sent.
        public let userContent: [ContentBlock]
        public let stateMessage: ChatMessage
        /// What history keeps of the state once the turn is committed: the state itself unless a shorter form was given.
        public let historyMessage: ChatMessage
        let consumedPending: Int
        let extra: String?
        let attachmentID: Int?
    }

    /// Placeholder user content when a turn has nothing new (keeps the placement rules).
    public static let noNewInput = "[no new input]"

    public init() {}

    /// Adds candidate speech or an event (`[ran the tests: 5/7 passed]`) to the next user turn.
    public mutating func add(_ text: String) {
        let t = text.trimmed
        if !t.isEmpty { pending.append(t) }
    }

    /// Takes back the last pending `text` no request has consumed: a take-over's `[cuts in]`
    /// once the sound that cut the line turned out not to be speech. Only with no request in
    /// flight: a prepared turn counts the pending items it consumed.
    public mutating func withdraw(_ text: String) {
        if let i = pending.lastIndex(of: text.trimmed) { pending.remove(at: i) }
    }

    /// Sets what the next user turn ends with, replacing an attachment no committed request
    /// has carried yet; nil drops it.
    public mutating func attach(_ attachment: Attachment?) {
        self.attachment = attachment
    }

    /// Whether history holds a picture (a committed turn carried one).
    public var hasImages: Bool {
        messages.contains { $0.content.contains { if case .image = $0 { true } else { false } } }
    }

    /// Builds the messages for a talker request without changing the history.
    /// `extra` is the candidate turn being answered, which only becomes history on commit.
    /// `historyState` is what history keeps of the state if the turn is committed; nil keeps the state whole.
    public func prepare(state: String, historyState: String? = nil, extra: String? = nil) -> PreparedTurn {
        var texts = pending
        if let extra, !extra.trimmed.isEmpty { texts.append(extra.trimmed) }
        var blocks = texts.map(ContentBlock.text) + (attachment?.content ?? [])
        if blocks.isEmpty && messages.last?.role != .user { blocks = [.text(Self.noNewInput)] }

        var request = messages
        Self.appendUserContent(blocks, to: &request)
        if let i = request.indices.last(where: { request[$0].role == .user }) {
            request[i].cacheBreakpoint = true
        }
        let stateMessage = ChatMessage.system(state, turnScoped: true)
        request.append(stateMessage)
        return PreparedTurn(
            messages: request, userContent: blocks, stateMessage: stateMessage,
            historyMessage: historyState.map { ChatMessage.system($0, turnScoped: true) } ?? stateMessage,
            consumedPending: pending.count, extra: extra?.trimmed.isEmpty == false ? extra!.trimmed : nil,
            attachmentID: attachment?.id)
    }

    /// Makes a prepared turn history. `interviewerSaid` is what the candidate heard; nil or
    /// empty for `[WAIT]` or a line cut off before any word was heard.
    public mutating func commit(_ turn: PreparedTurn, interviewerSaid: String?) {
        pending.removeFirst(min(turn.consumedPending, pending.count))
        // A newer attachment that arrived after this turn was prepared still waits.
        if let id = turn.attachmentID, attachment?.id == id { attachment = nil }
        Self.appendUserContent(turn.userContent, to: &messages)
        if let said = interviewerSaid?.trimmed, !said.isEmpty {
            messages.append(turn.historyMessage)
            messages.append(.assistant(said))
        }
    }

    /// Abandons a prepared turn that was never answered, keeping its candidate text for the
    /// next turn (in order, ahead of anything that arrived since).
    public mutating func restore(_ turn: PreparedTurn) {
        guard let extra = turn.extra else { return }
        pending.insert(extra, at: min(turn.consumedPending, pending.count))
    }

    private static func appendUserContent(_ content: [ContentBlock], to messages: inout [ChatMessage]) {
        guard !content.isEmpty else { return }
        if let last = messages.indices.last, messages[last].role == .user {
            messages[last].content += content
        } else {
            messages.append(ChatMessage(role: .user, content: content))
        }
    }
}
