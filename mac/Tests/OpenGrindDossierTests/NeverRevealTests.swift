import Foundation
import OpenGrindCore
import OpenGrindRunner
import Testing
@testable import OpenGrindDossier

/// The bundled dossiers against the output filter, the code guarantee that a `neverReveal`
/// phrase stays unsaid until the hint ladder reaches it.
/// The builder scripts in tools/problems check their own text with a mirror of the filter's
/// matching; these run the real filter, on the starter code the runner adds too. The rules
/// themselves are `CatalogSafety`'s, which `opengrind check-questions` runs from source.
@Suite("Never-reveal phrases in the bundled dossiers")
struct NeverRevealTests {
    /// One question alone: reading the whole bundle for each made this suite take most of an hour on a full catalog.
    static func dossier(_ id: String) throws -> ProblemDossier { try BuiltCatalog.library().load(id: id) }

    /// Records each of `rule`'s issues in every bundled dossier, read one at a time. Only the invariants read hidden tests.
    static func expectNoIssues(_ rule: CatalogSafety.Rule, sourceLocation: SourceLocation = #_sourceLocation) async throws {
        let issues = try await BuiltCatalog.eachDossier(hiddenTests: rule == .invariants) { dossier in
            CatalogSafety.issues(for: dossier, rule: rule).map { "\(dossier.id): \($0)" }
        }
        for issue in issues.joined() {
            Issue.record("\(issue)", sourceLocation: sourceLocation)
        }
    }

    /// Agent note 2a: a `ListNode` starter says "Definition for singly-linked list." in every
    /// language, which unlocked "linked list" while the editor counted whole.
    @Test("a ListNode starter's definition comment doesn't unlock \"linked list\"", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func listNodeStarterUnlocksNothing() throws {
        var dossier = try Self.dossier("coin-change")
        dossier.signature = .function(FunctionSignature(
            name: "reverse_list", params: [Param(name: "head", type: .listNode)], returns: .listNode))
        dossier.neverReveal = ["linked list"]
        let filter = OutputFilter(dossier: dossier)
        for language in CodeLanguage.programming {
            let starter = LocalCodeRunner.starterCode(for: dossier, language: language)
            #expect(!filter.leaks("Is it a linked list?", context: OutputFilter.Context(phase: .coding, candidateText: starter)))
            // Every session passes its starter, so only their own line counts.
            let own = OutputFilter.ownCode(starter + "prev = None\n", starter: starter)
            #expect(filter.leaks("Is it a linked list?", context: OutputFilter.Context(phase: .coding, candidateText: own)), "\(language.rawValue)")
        }
    }

    @Test("nothing the interviewer may say before a hint speaks a locked phrase", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func spokenLinesSayNoLockedPhrase() async throws {
        try await Self.expectNoIssues(.spokenLines)
    }

    @Test("no phrase is in what the candidate sees, figures included, as the filter reads it", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func candidateFacingTextHasNoPhrase() async throws {
        try await Self.expectNoIssues(.candidateText)
    }

    /// The usual spoken forms of each problem's key insight, from the review (findings
    /// cc2-loop-order-not-blocked, kth-top-k-unlocked-at-level-0, coin-change-dp-memo-bfs-unlocked),
    /// with the hint level that may say them; nil for words only the candidate can unlock.
    static let paraphrases: [(id: String, line: String, level: Int?)] = [
        ("coin-change-ii", "Think about your loop order.", 3),
        ("coin-change-ii", "Does the order of your loops matter?", 3),
        ("coin-change-ii", "What happens if you swap the loops?", 3),
        ("coin-change-ii", "Have you tried swapping your loops?", 3),
        ("coin-change-ii", "Try putting the coins outside.", 3),
        ("coin-change-ii", "This is a DP problem, so what would you store?", nil),
        ("kth-largest-element-in-a-stream", "What if you only kept the top k values?", 2),
        ("kth-largest-element-in-a-stream", "Could you keep just the k largest values?", 2),
        ("kth-largest-element-in-a-stream", "What if you kept the k largest values seen so far?", 2),
        ("kth-largest-element-in-a-stream", "JavaScript gives you a MinPriorityQueue.", 4),
        ("coin-change", "This looks like a DP problem.", 3),
        ("coin-change", "Could you memoize the remainders?", 3),
        ("coin-change", "What about memoisation?", 3),
        ("coin-change", "Have you thought about a breadth-first search over amounts?", nil),
        ("coin-change", "What about BFS over the amounts?", nil),
        ("trapping-rain-water", "Could you precompute the prefix maxima?", 3),
        ("trapping-rain-water", "What about a two-pointer approach?", 4),
        ("trapping-rain-water", "Put pointers at each end.", 4),
    ]

    @Test("the usual spoken forms of each key insight stay locked until their hint", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func paraphrasesAreLocked() throws {
        for (id, line, level) in Self.paraphrases {
            let filter = OutputFilter(dossier: try Self.dossier(id))
            let below = (level ?? 5) - 1
            #expect(filter.leaks(line, context: OutputFilter.Context(phase: .approach, hintLevelReached: below)), "\(id) at \(below): \(line)")
            if let level {
                #expect(!filter.leaks(line, context: OutputFilter.Context(phase: .approach, hintLevelReached: level)), "\(id) at \(level): \(line)")
            }
        }
        // The statement's own words stay sayable.
        let kth = OutputFilter(dossier: try Self.dossier("kth-largest-element-in-a-stream"))
        #expect(!kth.leaks("You're returning the k-th largest after each add.", context: OutputFilter.Context(phase: .approach)))
        #expect(!kth.leaks("Is the top key unique?", context: OutputFilter.Context(phase: .approach)))
    }

    @Test("hint triggers and interviewer notes don't count minutes", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func paceIsRelative() async throws {
        try await Self.expectNoIssues(.pace)
    }
}
