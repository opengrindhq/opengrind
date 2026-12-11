import Foundation

/// The address of a page, the same on the web and in the app: `https://opengrind.dev/q/two-sum` and `opengrind://q/two-sum`
/// (`formats/links.json`). This reads an address and writes one; what a page means in the app is `AppModel+Links`.
///
/// Reading is done by hand, not by the system's address parser, so the Mac and Windows read every address the same way
/// (`shared/fixtures/core/links.json` holds the cases both apps' tests run).
public struct AppLink: Hashable, Sendable {
    /// A page a link can name. Ids are the catalog's, as they are.
    public enum Page: Hashable, Sendable {
        /// The app as it is: `opengrind://` alone.
        case home
        case question(String)
        /// Explore, on a category or on all of them.
        case questions(category: String?)
        /// Explore on a track.
        case track(String)
        /// Explore on one topic of a track.
        case topic(track: String, topic: String)
        case companies
        /// A company's page, with a role family and a level band chosen. A band comes only with a family.
        case company(String, family: String?, band: String?)
        case lists
        case list(String)
        /// The interview feed.
        case experiences
        case experience(Int)
        /// Share your interview.
        case share

        /// The page's path, with no slash at either end: `q/two-sum`, `companies/google/swe/senior`. Empty for `home`.
        public var path: String {
            switch self {
            case .home: ""
            case .question(let id): "q/\(id)"
            case .questions(let category): category.map { "questions/\($0)" } ?? "questions"
            case .track(let id): "topics/\(id)"
            case .topic(let track, let topic): "topics/\(track)/\(topic)"
            case .companies: "companies"
            case .company(let id, let family, let band):
                (["companies", id] + (family.map { [$0] + (band.map { [$0] } ?? []) } ?? [])).joined(separator: "/")
            case .lists: "lists"
            case .list(let id): "lists/\(AppLink.listNames.first { $0.value == id }?.key ?? id)"
            case .experiences: "experiences"
            case .experience(let id): "experiences/\(id)"
            case .share: "experiences/share"
            }
        }

        /// The address that opens the page in the app.
        public var appAddress: String { "\(AppLink.scheme)://\(path)" }
        /// The page's address on the web: what Copy link copies, and what opens the app where the system hands it over.
        public var webAddress: String { "https://\(AppLink.webHost)/\(path)" }
    }

    public var page: Page
    /// False when part of the address wasn't understood (a path the app doesn't know, an id that can't be one), and `page` is the
    /// nearest page that was. The app then says so. An id that is well formed but not in the catalog is the app's to find out.
    public var isExact: Bool

    public init(_ page: Page, isExact: Bool = true) {
        self.page = page
        self.isExact = isExact
    }

    public static let scheme = "opengrind"
    public static let webHost = "opengrind.dev"
    /// The hosts whose addresses the app takes. Others are not the app's.
    public static let webHosts: Set<String> = ["opengrind.dev", "www.opengrind.dev"]
    /// The first parts of a path on the web that the app claims. The landing page, pricing and the legal pages stay on the web.
    public static let claimed: Set<String> = ["q", "questions", "topics", "companies", "lists", "experiences"]
    /// Lists the site shows under a name of its own (formats/links.json `listNames`): the site's id to the catalog's. A list's
    /// address uses the site's id, and either id opens it.
    public static let listNames: [String: String] = ["core-75": "blind-75"]

    /// Reads an address. Nil when it isn't the app's: another scheme or host, or a web page the app doesn't claim. A query string and
    /// a fragment are ignored; case, a trailing slash, `.html` and percent escapes don't matter.
    public static func parse(_ address: String) -> AppLink? {
        let text = address.trimmingCharacters(in: .whitespacesAndNewlines)
        var rest: Substring
        let web: Bool
        if let after = dropPrefix("\(scheme):", of: text) {
            rest = after
            web = false
        } else if let after = dropPrefix("https://", of: text) ?? dropPrefix("http://", of: text) {
            let end = after.firstIndex { $0 == "/" || $0 == "?" || $0 == "#" } ?? after.endIndex
            var host = asciiLower(String(after[..<end]))
            if let colon = host.firstIndex(of: ":") { host = String(host[..<colon]) }
            guard webHosts.contains(host) else { return nil }
            rest = after[end...]
            web = true
        } else {
            return nil
        }
        if let cut = rest.firstIndex(where: { $0 == "?" || $0 == "#" }) { rest = rest[..<cut] }
        var parts = rest.split(separator: "/").map { piece in asciiLower(percentDecoded(String(piece)) ?? String(piece)) }
        if let last = parts.last, last.hasSuffix(".html") {
            let bare = String(last.dropLast(5))
            if bare.isEmpty { parts.removeLast() } else { parts[parts.count - 1] = bare }
        }
        guard let first = parts.first else { return web ? nil : AppLink(.home) }
        if web, !claimed.contains(first) { return nil }
        return route(first, Array(parts.dropFirst()))
    }

    /// The page a path names, or the nearest one it reaches. `rest` is the path after its first part.
    private static func route(_ first: String, _ rest: [String]) -> AppLink {
        // Read up to the first part that can't be an id: what comes before it is kept, and the link isn't exact.
        let ids = Array(rest.prefix(while: isID))
        func link(_ page: Page, using count: Int) -> AppLink { AppLink(page, isExact: rest.count == count && ids.count == count) }
        switch first {
        case "q":
            guard let id = ids.first else { return AppLink(.questions(category: nil), isExact: false) }
            return link(.question(id), using: 1)
        case "questions":
            guard let id = ids.first else { return link(.questions(category: nil), using: 0) }
            return link(.questions(category: id), using: 1)
        case "topics":
            switch ids.count {
            case 0: return link(.questions(category: nil), using: 0)
            case 1: return link(.track(ids[0]), using: 1)
            default: return link(.topic(track: ids[0], topic: ids[1]), using: 2)
            }
        case "companies":
            switch ids.count {
            case 0: return link(.companies, using: 0)
            case 1: return link(.company(ids[0], family: nil, band: nil), using: 1)
            case 2: return link(.company(ids[0], family: ids[1], band: nil), using: 2)
            default: return link(.company(ids[0], family: ids[1], band: ids[2]), using: 3)
            }
        case "lists":
            guard let id = ids.first else { return link(.lists, using: 0) }
            return link(.list(listNames[id] ?? id), using: 1)
        case "experiences":
            guard let id = ids.first else { return link(.experiences, using: 0) }
            if id == "share" { return link(.share, using: 1) }
            guard let number = postNumber(id) else { return AppLink(.experiences, isExact: false) }
            return link(.experience(number), using: 1)
        default:
            return AppLink(.questions(category: nil), isExact: false)
        }
    }

    /// A post's number: digits only, more than 0, small enough for both apps' whole numbers.
    static func postNumber(_ text: String) -> Int? {
        guard !text.isEmpty, text.count <= 10, text.unicodeScalars.allSatisfy({ ("0"..."9").contains($0) }),
              let number = Int(text), number > 0, number <= Int(Int32.max) else { return nil }
        return number
    }

    /// A catalog id: lower-case letters, digits, `-`, `_` and `.`, starting with a letter or a digit, at most 120 characters.
    static func isID(_ text: String) -> Bool {
        let scalars = text.unicodeScalars
        guard let first = scalars.first, scalars.count <= 120, isLetterOrDigit(first) else { return false }
        return scalars.allSatisfy { isLetterOrDigit($0) || $0 == "-" || $0 == "_" || $0 == "." }
    }

    private static func isLetterOrDigit(_ s: Unicode.Scalar) -> Bool { ("a"..."z").contains(s) || ("0"..."9").contains(s) }

    /// `%XX` escapes as UTF-8 bytes. Nil for a broken escape or bytes that aren't UTF-8; the part is then read as it is.
    static func percentDecoded(_ text: String) -> String? {
        guard text.contains("%") else { return text }
        var bytes: [UInt8] = []
        var utf8 = Array(text.utf8)[...]
        while let byte = utf8.popFirst() {
            guard byte == UInt8(ascii: "%") else { bytes.append(byte); continue }
            guard utf8.count >= 2, let high = hexValue(utf8.popFirst()!), let low = hexValue(utf8.popFirst()!) else { return nil }
            bytes.append(high << 4 | low)
        }
        return String(validating: bytes, as: UTF8.self)
    }

    private static func hexValue(_ byte: UInt8) -> UInt8? {
        switch byte {
        case UInt8(ascii: "0")...UInt8(ascii: "9"): byte - UInt8(ascii: "0")
        case UInt8(ascii: "a")...UInt8(ascii: "f"): byte - UInt8(ascii: "a") + 10
        case UInt8(ascii: "A")...UInt8(ascii: "F"): byte - UInt8(ascii: "A") + 10
        default: nil
        }
    }

    /// A–Z to a–z, nothing else: the same on both apps whatever the system's language.
    static func asciiLower(_ text: String) -> String {
        String(String.UnicodeScalarView(text.unicodeScalars.map { ("A"..."Z").contains($0) ? Unicode.Scalar($0.value + 32)! : $0 }))
    }

    private static func dropPrefix(_ prefix: String, of text: String) -> Substring? {
        guard text.unicodeScalars.count >= prefix.unicodeScalars.count,
              asciiLower(String(text.unicodeScalars.prefix(prefix.unicodeScalars.count))) == prefix else { return nil }
        return Substring(text.unicodeScalars.dropFirst(prefix.unicodeScalars.count))
    }
}
