import AppKit
import Foundation
import SwiftUI
import Testing
@testable import OpenGrindApp
@testable import OpenGrindSession

/// "Never show made-up numbers" (AGENTS.md). The rank score sorts and is never shown; how many tags a question has
/// is never shown; a tag's band is shown only when the data has one. The values the screens read from the catalog can't
/// carry the first two, and the app's code never fills in a band.
@Suite("Numbers a screen may show")
struct ShownNumbersTests {
    static let forbidden = ["score", "rank", "taggedcount", "tagcount", "tags"]

    static func fields(of value: Any) -> [String] {
        Mirror(reflecting: value).children.compactMap { $0.label?.lowercased() }
    }

    @Test func theAskedAtTabCountsWhatItsPageShows() {
        let evidence = QuestionEvidence(total: 31, last: nil, months: [:], companies: [:], windowCounts: ["6mo": 9, "12mo": 14, "all": 31])
        #expect(QuestionAskedAtTab.tabCount(evidence, stored: .months12) == 14)
        #expect(QuestionAskedAtTab.tabCount(evidence, stored: .ever) == 31)
        #expect(QuestionAskedAtTab.tabCount(evidence, stored: .days90) == 14, "a window no longer offered reads as the default, as the page does")
        #expect(QuestionAskedAtTab.tabCount(nil, stored: .months12) == 0)
    }

    @MainActor @Test func aQuestionNoCompanyAskedLeavesNoGapOnItsPage() {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let fact = CatalogRepository.CompanyFact(id: "c", name: "C", total: 2, last6mo: 2, last12mo: 2, lastOn: "2026-10", tagged: false, tagBand: nil)
        func height(_ read: AskedAtRead?, place: AskedAtSection.Place) -> CGFloat {
            let view = NSHostingView(rootView: VStack(spacing: 24) {
                Text("Above")
                AskedAtSection(app: app, id: "q", read: read, place: place).padding(.top, 4)
                Text("Below")
            }.frame(width: 280))
            view.layoutSubtreeIfNeeded()
            return view.fittingSize.height
        }
        let bare = NSHostingView(rootView: VStack(spacing: 24) { Text("Above"); Text("Below") }.frame(width: 280)).fittingSize.height
        for place in [AskedAtSection.Place.side, .card] {
            #expect(height(nil, place: place) == bare, "not read yet")
            #expect(height(.init(question: "q", companies: []), place: place) == bare, "no company has it")
            #expect(height(.init(question: "another", companies: [fact]), place: place) == bare, "the last question's companies don't show on this one")
            #expect(height(.init(question: "q", companies: [fact]), place: place) > bare + 24)
        }
    }

    @Test func theValuesScreensReadHaveNoScoreAndNoCountOfTags() {
        let row = CatalogRepository.ExploreRow(
            id: "q", title: "Q", difficulty: .easy, category: "dsa", topic: "t", answer: "code", status: .none, companies: "",
            lastOn: nil, modes: [], catalogStatus: "verified")
        let company = CatalogRepository.CompanyRow(id: "c", name: "C", tier: 1, reports: 0, questions: 0, times: 0, lastOn: nil)
        let fact = CatalogRepository.CompanyFact(id: "c", name: "C", total: 0, last6mo: 0, last12mo: 0, lastOn: nil, tagged: true, tagBand: nil)
        let asked = CatalogRepository.CompanyQuestion(id: "q", title: "Q", level: 1, category: "dsa", reports: 0, lastOn: nil, tagged: true,
                                                      tagWindow: nil, tagBand: nil, status: .none)
        let samples: [(String, Any)] = [("ExploreRow", row), ("CompanyRow", company), ("QuestionFacts", CatalogRepository.QuestionFacts()),
                                        ("CompanyFact", fact), ("CompanyQuestion", asked)]
        for (name, value) in samples {
            let shown = Self.fields(of: value)
            for word in Self.forbidden {
                #expect(!shown.contains(word), "\(name) carries \(word)")
            }
        }
        #expect(Self.fields(of: fact).contains("tagged"), "a tag is a yes or no on one company, which may show")
    }

    /// The app's own code never puts a band where the data has none, and never reads a score or a count of tags.
    @Test func theAppNeverFillsInABandOrReadsAScore() throws {
        let sources = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../Sources/OpenGrindApp").standardized
        let files = FileManager.default.enumerator(at: sources, includingPropertiesForKeys: nil)?.compactMap { $0 as? URL }.filter { $0.pathExtension == "swift" } ?? []
        #expect(files.count > 100)
        let patterns = [#"tagBand\s*\?\?"#, #"tag_band\s*\?\?"#, #"taggedCount"#, #"\bqc\.score"#, #"\bs\.score"#, #"\bq_stats\.score"#]
        for file in files {
            let text = try String(contentsOf: file, encoding: .utf8)
            for pattern in patterns {
                #expect(text.range(of: pattern, options: .regularExpression) == nil, "\(file.lastPathComponent) matches \(pattern)")
            }
        }
    }

    @Test func aTagSaysOnlyWhatTheListSaid() {
        #expect(KnownAt.detail(band: nil) == nil, "no band is filled in")
        #expect(KnownAt.detail(band: "high") == "often")
        #expect(KnownAt.detail(band: "low") == "rarely")
    }
}
