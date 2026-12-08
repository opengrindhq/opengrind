import CryptoKit
import Foundation

/// A picture of the candidate's whiteboard, taken once it has been still for a moment
/// (docs/mac/modules/board.md). The interviewer's models see it as an image; nothing reads the
/// drawing's structure.
public struct BoardSnapshot: Sendable, Hashable {
    /// PNG bytes, the drawing's bounds plus a margin, long edge at most `maxLongEdge`.
    public var png: Data
    public var width: Int
    public var height: Int
    /// How many things are drawn; 0 is an empty board.
    public var elementCount: Int
    /// The candidate changed the board since the last picture. False when only the interviewer's
    /// own drawing did: the models still see it, but it isn't the candidate's work.
    public var byCandidate: Bool
    /// How many of the drawn things are the candidate's own: everything the interviewer didn't
    /// draw. Nil when the page doesn't say (a page from before it counted); 0 is "they have
    /// drawn nothing", which the models are told so that a drawing is never credited to them.
    public var candidateElements: Int?

    /// Big enough to read handwriting on a full board, small enough to cost ~1,300–1,400 tokens
    /// for a board of the usual 3:2 or 4:3 shape (Claude counts an image as about
    /// width × height / 750).
    public static let maxLongEdge = 1_200

    public init(png: Data, width: Int, height: Int, elementCount: Int, byCandidate: Bool = true, candidateElements: Int? = nil) {
        self.png = png; self.width = width; self.height = height; self.elementCount = elementCount
        self.byCandidate = byCandidate; self.candidateElements = candidateElements
    }

    public var isEmpty: Bool { elementCount == 0 }

    /// The first 12 hex digits of the PNG's SHA-256: what the session log records instead of
    /// the bytes, enough to tell pictures apart.
    public var hash: String { Self.hash(png) }

    static func hash(_ data: Data) -> String {
        SHA256.hash(data: data).prefix(6).map { String(format: "%02x", $0) }.joined()
    }

    /// About what Claude bills for a picture this size: width × height / 750 tokens, rounded up
    /// (the vision guide's rule). Not capped: a square board at the full 1,200 px may be shrunk
    /// by the API and cost less, so this errs high. Other providers count differently; this is
    /// the estimate the app uses for all of them.
    public static func estimatedTokens(width: Int, height: Int) -> Int {
        guard width > 0, height > 0 else { return 0 }
        return (width * height + 749) / 750
    }

    public var estimatedTokens: Int { Self.estimatedTokens(width: width, height: height) }

    /// Width and height from a PNG's header (the IHDR chunk); nil for anything else.
    public static func pngSize(_ data: Data) -> (width: Int, height: Int)? {
        let bytes = [UInt8](data.prefix(24))
        let signature: [UInt8] = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]
        guard bytes.count == 24, Array(bytes[0..<8]) == signature, bytes[12..<16].elementsEqual("IHDR".utf8) else { return nil }
        func int(_ at: Int) -> Int { bytes[at..<at + 4].reduce(0) { $0 << 8 | Int($1) } }
        return (int(16), int(20))
    }
}

/// The whiteboard as the candidate left it, for the report (`ReportInput.board`).
///
/// Only the facts are encoded: the picture is the session folder's `board.png`, so `png` is
/// empty when read back from `report-input.json` until the store fills it in.
public struct BoardPicture: Codable, Sendable, Hashable {
    /// Interview seconds when it last changed.
    public var at: TimeInterval
    public var width: Int
    public var height: Int
    public var elementCount: Int
    public var png = Data()

    enum CodingKeys: String, CodingKey { case at, width, height, elementCount }

    public init(_ snapshot: BoardSnapshot, at: TimeInterval) {
        self.at = at; width = snapshot.width; height = snapshot.height; elementCount = snapshot.elementCount
        png = snapshot.png
    }
}
