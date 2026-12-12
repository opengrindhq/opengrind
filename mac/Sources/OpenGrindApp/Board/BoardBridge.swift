import Foundation
import OpenGrindCore

/// A message the board page posts to `window.webkit.messageHandlers.opengrind`
/// (docs/mac/modules/board.md § Messages to Swift). Parsing is separate from the web view so the
/// contract is unit-tested.
enum BoardMessage: Equatable {
    case ready
    /// The scene as `.excalidraw` JSON, debounced (500 ms, at least every 5 s while drawing).
    case change(scene: String, elementCount: Int)
    /// A picture for the models, sent once the board has been still for 2 s and only if it
    /// changed since the last one.
    case snapshot(BoardSnapshot)
    /// The candidate's first stroke, then at most one every 5 s.
    case activity
    /// An uncaught page error, or a bad starting setting. Diagnostic only.
    case error(message: String, source: String?, line: Int?)
    /// The board engine's answer to a call that asked for it to be posted too (`formats/board.schema.json` response).
    /// The app awaits its calls, so it only names the message.
    case board(id: String)

    /// Nil for anything that isn't a well-formed message (an unknown type, a missing field, a
    /// picture that isn't base64 or is bigger than the models are promised): the controller
    /// logs and ignores it rather than guessing.
    init?(body: Any) {
        guard let object = body as? [String: Any], let type = object["type"] as? String else { return nil }
        func int(_ key: String) -> Int? { (object[key] as? NSNumber)?.intValue }
        switch type {
        case "ready":
            self = .ready
        case "change":
            guard let scene = object["scene"] as? String, let count = int("elementCount") else { return nil }
            self = .change(scene: scene, elementCount: count)
        case "snapshot":
            guard let base64 = object["png"] as? String, let png = Data(base64Encoded: base64), !png.isEmpty,
                  let width = int("width"), let height = int("height"), let count = int("elementCount"),
                  width > 0, height > 0, max(width, height) <= BoardSnapshot.maxLongEdge, count >= 0
            else { return nil }
            // A page from before the interviewer drew doesn't say; every picture was the candidate's.
            let byCandidate = (object["byCandidate"] as? NSNumber)?.boolValue ?? true
            // Likewise unsaid before the page counted; a count that makes no sense is no count.
            let candidateElements = int("candidateElements").flatMap { $0 >= 0 && $0 <= count ? $0 : nil }
            self = .snapshot(BoardSnapshot(png: png, width: width, height: height, elementCount: count, byCandidate: byCandidate,
                                           candidateElements: candidateElements))
        case "activity":
            self = .activity
        case "board":
            guard let id = object["id"] as? String else { return nil }
            self = .board(id: id)
        case "error":
            self = .error(message: object["message"] as? String ?? "unknown error", source: object["source"] as? String, line: int("line"))
        default:
            return nil
        }
    }
}

/// The app's own Reduce animations, as `AppModel` last set it, for a board opened now. Written on the main thread only, as
/// `ThemeState` is; the Windows twin reads `Motion.Reduced`.
final class BoardMotion: @unchecked Sendable {
    static let shared = BoardMotion()
    var reduced = false
}

/// What the board starts with, injected as `window.opengrindConfig` before the page's script runs,
/// so the first frame already has the right colours and drawing.
struct BoardConfiguration: Equatable {
    /// A scene to open with (`.excalidraw` JSON): the demo's sample. Nil for an empty board.
    var scene: String?
    var appIsDark = false
    /// Room for the interview's floating dock over the board's bottom edge, in points.
    var bottomInset: Double = 0
    /// What an empty board says.
    var hint = BoardHint.interview(interviewer: "the interviewer")
    /// The app's colour theme as the page opens; `BoardController` sends the new one when it changes.
    var colorTheme: ColorTheme = .current
    /// The app's own Reduce animations as the page opens: figures then come in, change stage and leave without moving.
    /// The system's Reduce Motion reaches the page by itself.
    var reduceMotion: Bool = BoardMotion.shared.reduced

    var userScriptSource: String {
        var object: [String: Any] = [
            "theme": appIsDark ? "dark" : "light",
            "accent": colorTheme.boardAccent,
            "bottomInset": bottomInset,
            "hint": ["title": hint.title, "detail": hint.detail],
            "reduceMotion": reduceMotion,
        ]
        if let scene { object["scene"] = scene }
        let data = (try? JSONSerialization.data(withJSONObject: object, options: [.sortedKeys])) ?? Data("{}".utf8)
        return "window.opengrindConfig = \(String(decoding: data, as: UTF8.self));"
    }
}

extension ColorTheme {
    /// What the board page takes as the accent (`mac/board/src/accent.js` `checkAccent`): for each appearance, the colours its chrome
    /// and the interviewer's ink are made from. The page works the rest out.
    var boardAccent: [String: [String: String]] {
        func tones(_ t: Tones) -> [String: String] {
            ["accent": t.accent.css, "text": t.accentText.css, "tint": t.accentTint.css, "ring": t.accentRing.css, "stroke": t.accentStroke.css]
        }
        return ["light": tones(light), "dark": tones(dark)]
    }
}

/// The empty board's two lines.
struct BoardHint: Equatable {
    var title: String
    var detail: String

    static func interview(interviewer: String) -> BoardHint {
        BoardHint(title: "Whiteboard", detail: "Sketch arrays, trees and pointers. \(interviewer) sees the board when you pause.")
    }

    /// Learn: the mentor draws here too.
    static func learn(mentor: String) -> BoardHint {
        BoardHint(title: "Whiteboard", detail: "Sketch it out; \(mentor) sees the board when you pause, and draws here too.")
    }

    /// System design practice: draw the system, then compare it with the solution.
    static let systemDesign = BoardHint(title: "Whiteboard", detail: "Draw the system: clients, services, stores and the lines between them. It's kept on this Mac.")

    /// A system design session: the board is where the design goes.
    static func designRoom(with name: String, learn: Bool) -> BoardHint {
        BoardHint(title: "Whiteboard", detail: learn
            ? "Draw the system here as you work it out; \(name) sees it when you pause, and draws here too."
            : "Draw the system: clients, services, stores and the lines between them. \(name) sees it when you pause.")
    }

    /// A Build round: the board is for the classes and how they connect, not arrays and pointers.
    static func buildRoom(with name: String, learn: Bool) -> BoardHint {
        BoardHint(title: "Whiteboard", detail: learn
            ? "Sketch the classes and the lines between them as you work it out; \(name) sees it when you pause, and draws here too."
            : "Sketch the classes, what each holds, and the lines between them. \(name) sees the board when you pause.")
    }

    static let practice = BoardHint(title: "Whiteboard", detail: "Sketch arrays, trees and pointers. It's saved with the attempt.")
}
