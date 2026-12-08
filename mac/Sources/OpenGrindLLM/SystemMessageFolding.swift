import OpenGrindCore

/// How a client sends `ChatMessage`s whose role is `.system` (mid-conversation operator
/// messages). Ordered from most to least native; a client only ever
/// moves forward along it.
public enum SystemMessageMode: Int, Sendable, Comparable, CaseIterable {
    /// `role: "system"` messages, turn-scoped ones with `clear_at` and the beta header.
    case native
    /// Durable system messages stay native; turn-scoped ones are folded into the user
    /// turn they follow. For accounts where the `clear_at` beta is not enabled.
    case foldTurnScoped
    /// Every system message is folded into the user turn it follows. For models or
    /// servers without mid-conversation system messages.
    case foldAll

    public static func < (a: Self, b: Self) -> Bool { a.rawValue < b.rawValue }

    func folds(_ message: WireMessage) -> Bool {
        guard message.role == .system else { return false }
        switch self {
        case .native: return false
        case .foldTurnScoped: return message.turnScoped
        case .foldAll: return true
        }
    }
}

/// A content block plus whether a cache breakpoint sits on it. `ChatMessage` marks
/// breakpoints per message; on the wire they belong to one block, and folding moves
/// blocks between messages, so the renderers work on this flatter form.
struct WireBlock: Sendable {
    var content: ContentBlock
    var cache: Bool = false
}

struct WireMessage: Sendable {
    var role: ChatMessage.Role
    var blocks: [WireBlock]
    var turnScoped: Bool
}

enum SystemMessageFolding {
    /// The wrapper used for operator text that has to travel inside a user turn. Earlier
    /// copies stay in the history, so the model has to be told (the talker prompt's job) that
    /// a wrapped block is never the candidate's words and only the newest one is current. The
    /// tag name is part of that sentence: change both together.
    static func wrap(_ text: String) -> String {
        "<interviewer_state>\n\(text)\n</interviewer_state>"
    }

    /// Converts messages to wire form, placing each message's cache breakpoint on its last
    /// block that can carry one. A breakpoint asked for on a turn-scoped system message
    /// moves to the user turn before it: the API rejects `cache_control` on a turn-scoped
    /// message and documents the preceding user turn as the place for it.
    static func wireMessages(_ messages: [ChatMessage]) -> [WireMessage] {
        var out: [WireMessage] = []
        for message in messages {
            var wire = WireMessage(
                role: message.role, blocks: message.content.map { WireBlock(content: $0) },
                turnScoped: message.role == .system && message.turnScoped)
            if message.cacheBreakpoint {
                if wire.turnScoped {
                    if let u = out.lastIndex(where: { $0.role == .user }) { markLastCacheable(&out[u]) }
                } else {
                    markLastCacheable(&wire)
                }
            }
            out.append(wire)
        }
        return out
    }

    /// Folds the system messages `mode` selects into the user turn they follow, as a text
    /// block wrapped in `<interviewer_state>`. Earlier copies stay where they were, so the
    /// history stays append-only and the prompt cache keeps matching (the documented
    /// no-beta form of a per-turn reminder). Adjacent user turns produced by folding are
    /// merged so roles still alternate.
    static func fold(_ messages: [WireMessage], mode: SystemMessageMode) -> [WireMessage] {
        guard mode != .native else { return messages }
        var out: [WireMessage] = []
        for message in messages {
            if mode.folds(message) {
                let text = plainText(message.blocks.map(\.content))
                let cache = message.blocks.contains(where: \.cache)
                let block = WireBlock(content: .text(wrap(text)), cache: cache)
                if out.last?.role == .user {
                    out[out.count - 1].blocks.append(block)
                } else {
                    out.append(WireMessage(role: .user, blocks: [block], turnScoped: false))
                }
            } else if message.role == .user, out.last?.role == .user {
                out[out.count - 1].blocks.append(contentsOf: message.blocks)
            } else {
                out.append(message)
            }
        }
        return out
    }

    /// The text of a message: `.text` blocks and raw blocks of type `text`, in order.
    static func plainText(_ blocks: [ContentBlock]) -> String {
        blocks.compactMap { block -> String? in
            switch block {
            case .text(let t): return t
            case .image: return nil
            case .raw(let json):
                guard json["type"]?.stringValue == "text" else { return nil }
                return json["text"]?.stringValue
            }
        }.joined()
    }

    private static func markLastCacheable(_ message: inout WireMessage) {
        if let i = message.blocks.lastIndex(where: { canCarryCacheControl($0.content) }) {
            message.blocks[i].cache = true
        }
    }

    /// Thinking blocks must be replayed byte-for-byte, so a breakpoint never goes on one;
    /// empty text blocks are dropped by the renderer, so it can't go there either.
    static func canCarryCacheControl(_ block: ContentBlock) -> Bool {
        switch block {
        case .text(let t): return !t.isEmpty
        case .image: return true
        case .raw(let json):
            let type = json["type"]?.stringValue
            return json.objectValue != nil && type != "thinking" && type != "redacted_thinking"
        }
    }
}
