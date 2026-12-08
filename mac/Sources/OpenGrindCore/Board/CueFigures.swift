import Foundation

/// The figures a cue's own text names, makes or clears (`formats/cues.json` reading.shown), read from its args alone. Only what
/// the text says: an address with no figure before a colon is the page's to read, so it names none here.
enum CueFigures {
    enum Cleared: Equatable {
        case all
        case one(String)
    }

    /// The figure a cue shows or puts up, when its text names it: show and add name it; put and see are named after their data
    /// (or named); draw, note and picture only with named. A draw cue has no args (`formats/board.schema.json` cue): its named
    /// is read from its text, as the page reads it.
    static func made(_ cue: Cue) -> String? {
        switch cue.verb {
        case "draw":
            return drawNamed(cue.text)
        case "show", "add":
            return cue.args["figure"]?.stringValue
        case "see":
            return cue.args["named"]?.stringValue ?? cue.args["name"]?.stringValue.map(idFromName)
        case "put":
            guard case .array(let sets)? = cue.args["sets"], let first = sets.first?["name"]?.stringValue else { return nil }
            return idFromName(first)
        case "note", "picture":
            return cue.args["named"]?.stringValue
        default:
            return nil
        }
    }

    /// The figures a mark, a point or an unmark names before a colon in its addresses.
    static func named(_ cue: Cue) -> [String] {
        let addresses: [String]
        switch cue.verb {
        case "point", "highlight", "cross":
            addresses = (cue.args["where"]?.arrayValue ?? []).compactMap(\.stringValue)
        case "pointer", "callout":
            addresses = [cue.args["where"]?.stringValue].compactMap { $0 }
        case "bracket", "arrow":
            addresses = [cue.args["from"]?.stringValue, cue.args["to"]?.stringValue].compactMap { $0 }
        case "unmark":
            return [cue.args["figure"]?.stringValue].compactMap { $0 }
        default:
            return []
        }
        var out: [String] = []
        for address in addresses {
            guard let id = figure(of: address), !out.contains(id) else { continue }
            out.append(id)
        }
        return out
    }

    /// A draw cue's named, read from its text as the page's `drawNamed` reads it: the id after the request's closing quote.
    static func drawNamed(_ text: String) -> String? {
        guard let m = text.firstMatch(of: /"\s+named\s+([a-z][a-z0-9]*(?:-[a-z0-9]+)*)$/) else { return nil }
        return String(m.1)
    }

    /// A draw cue's request: the words inside its quotes, as the reader kept them.
    static func drawRequest(_ text: String) -> String {
        guard let open = text.firstIndex(of: "\""), let close = text.lastIndex(of: "\""), open < close else { return "" }
        return String(text[text.index(after: open)..<close])
    }

    /// The figures a cue reaches by id: what it names before a colon, and the figure a show, an add, a clear or an unmark names.
    static func addressed(_ cue: Cue) -> [String] {
        var out = named(cue)
        if ["show", "add", "clear"].contains(cue.verb), let id = cue.args["figure"]?.stringValue, !out.contains(id) { out.append(id) }
        return out
    }

    /// clear names one figure, or with no name every figure.
    static func cleared(_ cue: Cue) -> Cleared? {
        guard cue.verb == "clear" else { return nil }
        return cue.args["figure"]?.stringValue.map(Cleared.one) ?? .all
    }

    /// The figure before an address's colon: an id, then a colon, outside any quotes.
    static func figure(of address: String) -> String? {
        guard let colon = address.firstIndex(of: ":"), !address[..<colon].contains("\"") else { return nil }
        let id = String(address[..<colon])
        return id.wholeMatch(of: /[a-z][a-z0-9]*(?:-[a-z0-9]+)*/) != nil ? id : nil
    }

    /// A figure named after its data (`formats/cues.json` reading.named): lowered, with _ as -; a name that is then no id, or a
    /// kept word, takes f-. The page's own rule, so both name a made figure alike.
    static func idFromName(_ name: String) -> String {
        var s = name.lowercased().replacingOccurrences(of: "_", with: "-")
        s = s.replacing(/[^a-z0-9-]/, with: "-").replacing(/-+/, with: "-")
        while s.hasPrefix("-") { s.removeFirst() }
        while s.hasSuffix("-") { s.removeLast() }
        if s.wholeMatch(of: /[a-z][a-z0-9]*(?:-[a-z0-9]+)*/) == nil || ["as", "to", "all", "named"].contains(s) {
            s = "f-" + s
            while s.hasSuffix("-") { s.removeLast() }
        }
        return s
    }
}

/// The card put up under a draw's id while its figure is still on the way (`formats/sheet.json` session.sketching):
/// a note of the request's words and a mark that it is being drawn, made by code from the formats' words. The drawer's figure
/// takes its place under the same id when it lands.
enum DrawPlaceholder {
    private struct Words {
        var lines: [String]
        var most: Int
        var ids: [String]
    }

    private static let words: Words = {
        guard let data = try? BoardFormats.data("sheet"),
              let sheet = try? JSONSerialization.jsonObject(with: data) as? [String: Any],
              let session = sheet["session"] as? [String: Any],
              let sketching = session["sketching"] as? [String: Any],
              let lines = sketching["lines"] as? [String], let most = sketching["most"] as? Int,
              let ids = session["sketches"] as? [String]
        else { fatalError("the bundled Formats/sheet.json has no session.sketching or session.sketches") }
        return Words(lines: lines, most: most, ids: ids)
    }()

    /// The first of the formats' sketch ids that `taken` doesn't hold, for a draw written with no named.
    static func freeID(taken: Set<String>) -> String? {
        words.ids.first { !taken.contains($0) }
    }

    /// The request as the card shows it: line breaks as spaces, every number typed in digits left out, and cut at a space to
    /// the formats' most, with an ellipsis where it was cut. A number left out beside other words would leave a hole that reads
    /// garbled, so then the card shows none of the request: empty, and the card is its mark alone (sheet.json session.sketching).
    static func shown(_ request: String) -> String {
        let lines = request.replacingOccurrences(of: "\\x0a", with: " ").replacingOccurrences(of: "\n", with: " ")
            .replacingOccurrences(of: "\"", with: "\\x22")
        let ns = NSMutableString(string: lines)
        let removed = CueGrammar.shared.number.replaceMatches(in: ns, range: NSRange(location: 0, length: ns.length), withTemplate: " ")
        let text = ns as String
        if removed > 0, text.contains(where: { !$0.isWhitespace }) { return "" }
        var kept: [Substring] = []
        var length = 0
        let all = text.split(whereSeparator: \.isWhitespace)
        for word in all {
            let more = (kept.isEmpty ? 0 : 1) + word.count
            guard length + more <= words.most else { break }
            kept.append(word)
            length += more
        }
        var out = kept.joined(separator: " ")
        if kept.count < all.count, !out.isEmpty { out += " \u{2026}" }
        return out
    }

    /// The placeholder's note cue under `named`, its lines from the formats with the request filled in; a line left empty is
    /// left out.
    static func note(request: String, named: String) -> Cue {
        let shown = shown(request)
        let lines = words.lines.map { $0.replacingOccurrences(of: "{request}", with: shown) }
            .filter { !$0.trimmingCharacters(in: .whitespaces).isEmpty }
        let text = "note " + lines.map { "\"\($0)\"" }.joined(separator: " ") + " named \(named)"
        return Cue(verb: "note", text: text, args: CueReader.args(verb: "note", cue: text))
    }
}
