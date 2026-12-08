import Foundation

/// `POST /v1/match` (formats/api.yaml): which catalog questions a person's rough description means, picked by the API from a shortlist
/// the app found in its own catalog. Live, never through the outbox: on any error the box falls back to its own search.
public protocol QuestionMatching: Sendable {
    func match(_ request: CommunityClient.MatchRequest, session: String) async throws -> CommunityClient.MatchResult
}

extension CommunityClient: QuestionMatching {
    public struct MatchRequest: Codable, Sendable, Hashable {
        public struct Candidate: Codable, Sendable, Hashable {
            public var id: String
            public var title: String
            public var summary: String?

            public init(id: String, title: String, summary: String?) {
                self.id = id; self.title = title; self.summary = summary
            }
        }

        public var text: String
        public var shortlist: [Candidate]

        /// The limits the API holds the request to: at most 300 UTF-16 units of text, at most 30 candidates, each summary cut to 200.
        /// The server counts UTF-16 units, so the cuts do too, never splitting a character.
        public static let textLimit = 300
        public static let shortlistLimit = 30
        public static let summaryLimit = 200

        public init(text: String, shortlist: [Candidate]) {
            self.text = Self.prefixUTF16(text.trimmingCharacters(in: .whitespacesAndNewlines), Self.textLimit)
            self.shortlist = shortlist.prefix(Self.shortlistLimit).map { candidate in
                var cut = candidate
                cut.id = Self.prefixUTF16(candidate.id, 120)
                cut.title = Self.prefixUTF16(candidate.title, 200)
                cut.summary = candidate.summary.map { Self.prefixUTF16($0, Self.summaryLimit) }.flatMap { $0.isEmpty ? nil : $0 }
                return cut
            }
        }

        /// The longest start of `text` that is at most `limit` UTF-16 units, whole characters only.
        public static func prefixUTF16(_ text: String, _ limit: Int) -> String {
            guard text.utf16.count > limit else { return text }
            var units = 0
            var kept = ""
            for character in text {
                units += character.utf16.count
                if units > limit { break }
                kept.append(character)
            }
            return kept
        }
    }

    public struct MatchResult: Codable, Sendable, Hashable {
        public struct Pick: Codable, Sendable, Hashable {
            public var id: String
            /// `high`, `medium` or `low`.
            public var confidence: String

            public init(id: String, confidence: String) { self.id = id; self.confidence = confidence }
        }

        public var picks: [Pick]
        public var cached: Bool

        public init(picks: [Pick], cached: Bool = false) { self.picks = picks; self.cached = cached }
    }

    /// A 429 or 503 from the matcher: wait `retryAfter`, or with none, ask no more this session.
    public struct MatchBusy: Error, Sendable, Equatable {
        public var status: Int
        public var retryAfter: TimeInterval?
        public init(status: Int, retryAfter: TimeInterval?) { self.status = status; self.retryAfter = retryAfter }

        /// Retry-After in seconds, or as an HTTP date.
        public static func seconds(_ header: String?, now: Date = Date()) -> TimeInterval? {
            guard let header = header?.trimmingCharacters(in: .whitespaces), !header.isEmpty else { return nil }
            if let seconds = TimeInterval(header) { return max(0, seconds) }
            let format = DateFormatter()
            format.locale = Locale(identifier: "en_US_POSIX")
            format.timeZone = TimeZone(identifier: "GMT")
            format.dateFormat = "EEE, dd MMM yyyy HH:mm:ss zzz"
            return format.date(from: header).map { max(0, $0.timeIntervalSince(now)) }
        }
    }

    public func match(_ request: MatchRequest, session: String) async throws -> MatchResult {
        let (data, response) = try await perform(try self.request("POST", "v1/match", body: request, token: session))
        let status = response?.statusCode ?? 0
        if status == 429 || status == 503 {
            throw MatchBusy(status: status, retryAfter: MatchBusy.seconds(response?.value(forHTTPHeaderField: "Retry-After")))
        }
        guard (200..<300).contains(status) else {
            throw CommunityError.server(status: status, message: Self.errorMessage(in: data) ?? "OpenGrind answered \(status).")
        }
        return try JSONDecoder().decode(MatchResult.self, from: data)
    }
}
