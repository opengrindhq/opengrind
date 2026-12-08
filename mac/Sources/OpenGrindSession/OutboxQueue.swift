import Foundation
import OpenGrindData

/// Putting writes in the outbox from the screens' side. The record the person sees (`my_post`, `my_tap`) is saved with
/// `UserProgressStore`; this is the request that follows it.
public struct OutboxQueue: Sendable {
    public let outbox: Outbox
    public init(outbox: Outbox) { self.outbox = outbox }

    /// The negative number a post has on this Mac until the API gives it a real one.
    public static func localID(for clientID: String) -> Int { -Int(truncatingIfNeeded: abs(PostBody.stableHash(clientID) % 1_000_000_000) + 1) }

    /// A post, as the API's `Post`. The same client id again changes nothing.
    @discardableResult
    public func post(_ experience: Experience, clientID: String) throws -> Bool {
        guard let body = PostBody.body(from: experience, clientID: clientID) else { throw UserProgressError.unsavable("a post to \(experience.company)") }
        return try outbox.enqueue(id: clientID, kind: "createPost", target: "post:\(clientID)", body: body)
    }

    /// "I was asked this too": one per person, question, company and month; the API answers a repeat with 200.
    @discardableResult
    public func tap(question: String, company: String, month: String, stage: String?, family: String? = nil, band: String? = nil) throws -> Bool {
        var body: [String: Any] = ["question_id": question, "company_id": company, "month": month]
        if let stage { body["stage"] = PostBody.stage(for: stage) }
        if let family { body["family"] = family }
        if let band { body["band"] = band }
        let data = try JSONSerialization.data(withJSONObject: body, options: [.sortedKeys])
        return try outbox.enqueue(id: "tap:\(question):\(company):\(month)", kind: "tap", target: "tap:\(question)", body: String(decoding: data, as: UTF8.self))
    }

    /// A helpful vote on a post, or taking it back. A later vote on the same post waits behind an earlier one that is waiting to retry.
    @discardableResult
    public func vote(post: Int, up: Bool, nonce: String = UUID().uuidString.lowercased()) throws -> Bool {
        try outbox.enqueue(id: "vote:\(post):\(nonce)", kind: up ? "vote" : "unvote", target: "post-vote:\(post)", body: "{\"id\":\(post)}")
    }

    /// A report on a post.
    @discardableResult
    public func flag(post: Int, reason: String?) throws -> Bool {
        var body: [String: Any] = ["id": post]
        if let reason, !reason.isEmpty { body["reason"] = String(reason.prefix(300)) }
        let data = try JSONSerialization.data(withJSONObject: body, options: [.sortedKeys])
        return try outbox.enqueue(id: "flag-post:\(post)", kind: "flagPost", target: "post-flag:\(post)", body: String(decoding: data, as: UTF8.self))
    }
}
