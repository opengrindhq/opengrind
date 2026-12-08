import AppKit
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The tour's sample sessions: every sample is saved and read back by History, and the pages that aren't a session's (Your progress,
/// an online assessment's) are named by their tokens.
@Suite("Report-look tour")
@MainActor
struct ReportLookTourTests {
    @Test func everySampleIsSavedAndHistoryReadsIt() throws {
        let store = SessionStore(paths: OpenGrindPaths(root: TemporaryDirectory("opengrind-report-look").url))
        let ids = ReportLookTour.saveAllSamples(store)
        #expect(ids.keys.sorted() == [
            "assessment-run", "build-interview", "build-practice", "codebase", "codebase-own", "codebase-review", "coding", "design", "design-ml",
            "learn", "learn-short", "practice", "practice-help", "progress",
        ])
        #expect(ids.values.allSatisfy { !$0.isEmpty })
        let history = store.history()
        for (_, id) in ids {
            if let page = HistoryPage(token: id) {
                #expect(page.exists(in: history), "a page's token names something History has")
            } else {
                #expect(history.contains { $0.id == id })
            }
        }
        #expect(ids["progress"] == HistoryPage.progressToken)
        let run = try #require(ids["assessment-run"].flatMap(HistoryPage.init(token:)))
        guard case .run(let runID) = run else { Issue.record("the run's token"); return }
        #expect(history.filter { $0.record.run?.id == runID }.compactMap(\.record.run?.part).sorted() == [1, 2], "one run with its two parts")
    }

    @Test func theSampleDesignIsADrawingAtTwiceItsSize() throws {
        for build in [false, true] {
            let diagram = ReportLookTour.sampleDiagram(build: build)
            let picture = try #require(NSBitmapImageRep(data: ReportLookTour.sampleDesignPicture(build: build)))
            #expect(CGFloat(picture.pixelsWide) == diagram.size.width * 2 && CGFloat(picture.pixelsHigh) == diagram.size.height * 2)
            for box in diagram.boxes {
                #expect(box.x + ReportLookTour.sampleBoxWidth(box.label) <= diagram.size.width && box.y + 56 <= diagram.size.height, "\(box.label) is on the board")
            }
        }
    }
}
