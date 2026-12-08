import Foundation
import Testing
@testable import OpenGrindCore

/// A room's Search view and Go to file: the hits grouped by file with their lines, the three toggles, the cap, and the ranking of paths.
@Suite("Project search and Go to file")
struct ProjectSearchTests {
    @Test func aSearchGroupsHitsByFileInPathOrder() {
        let files = ["b/two.py": "x = 1\ny = x + x\n", "a.py": "nothing\n", "c.py": "X\n"]
        let found = ProjectSearch.run("x", files: files)
        #expect(found.files.map(\.path) == ["b/two.py", "c.py"])
        #expect(found.total == 4 && found.fileCount == 2 && !found.capped && found.problem == nil)
        #expect(found.summary == "4 results in 2 files")
        let two = found.files[0]
        #expect(two.name == "two.py" && two.folder == "b" && two.count == 3)
        #expect(two.matches.map(\.line) == [1, 2])
        #expect(two.matches[1].preview == "y = x + x")
        #expect(two.matches[1].spans == [.init(start: 4, length: 1), .init(start: 8, length: 1)])
        #expect(two.matches[1].column == 4 && two.matches[1].length == 1)
        #expect(found.files[1].folder == "")
        #expect(ProjectSearch.run("y =", files: files).summary == "1 result in 1 file")
    }

    @Test func matchCaseWholeWordAndRegexNarrowIt() {
        let files = ["a.py": "total = Total + subtotal\n"]
        func hits(_ query: String, _ options: ProjectSearch.Options) -> Int { ProjectSearch.run(query, options: options, files: files).total }
        #expect(hits("total", .init()) == 3)
        #expect(hits("total", .init(matchCase: true)) == 2)
        #expect(hits("total", .init(wholeWord: true)) == 2)
        #expect(hits("total", .init(matchCase: true, wholeWord: true)) == 1)
        #expect(hits("t[a-z]+l", .init(regex: true)) == 3)
        #expect(hits("sub\\w+", .init(wholeWord: true, regex: true)) == 1)
        #expect(hits("t[a-z]+l", .init()) == 0, "without regex the brackets are text")
        let bad = ProjectSearch.run("to(", options: .init(regex: true), files: files)
        #expect(bad.problem == "Not a valid regular expression" && bad.summary == "Not a valid regular expression" && bad.files.isEmpty)
        #expect(ProjectSearch.run("to(", files: files).summary == "No results")
    }

    @Test func aLongLineIsCutAroundItsFirstHit() {
        let long = "    " + String(repeating: "a", count: 100) + "needle" + String(repeating: "b", count: 300)
        let match = ProjectSearch.run("needle", files: ["a.py": long + "\n    find me\n"]).files[0].matches
        #expect(match[0].column == 104 && match[0].length == 6)
        #expect(match[0].preview.hasPrefix("…a") && match[0].preview.hasSuffix("b…"))
        #expect(match[0].preview.utf16.count == 202)
        #expect(match[0].spans == [.init(start: 11, length: 6)])
        let indented = ProjectSearch.run("find", files: ["a.py": "    find me\n"]).files[0].matches[0]
        #expect(indented.preview == "find me" && indented.column == 4 && indented.spans == [.init(start: 0, length: 4)])
    }

    @Test func aHitOfNoLengthIsNoHitInTheSearchView() {
        let found = ProjectSearch.run("^$", options: .init(regex: true), files: ["a.py": "a\n\nb\n"])
        #expect(found.total == 0 && found.files.isEmpty && found.summary == "No results")
    }

    @Test func aSearchThatTakesTooLongStopsAndSaysSo() {
        let files = ["a.py": String(repeating: "a", count: 30) + "!\n"]
        let found = ProjectSearch.run("(a+)+$", options: .init(regex: true), files: files, budget: 0.05)
        #expect(found.problem == "The search took too long" && found.summary == "The search took too long" && found.files.isEmpty)
    }

    @Test func theListStopsAt500LinesAndSaysSo() {
        let many = String(repeating: "hit\n", count: 600)
        let found = ProjectSearch.run("hit", files: ["a.py": many, "b.py": "hit hit\n"])
        #expect(found.capped && found.total == 602 && found.fileCount == 2)
        #expect(found.files.map(\.path) == ["a.py"] && found.files[0].matches.count == 500 && found.files[0].count == 600)
        #expect(found.cappedNote == "Only the first 500 lines are listed. Narrow the search to see the rest.")
        #expect(ProjectSearch.run("b", files: ["a.py": many]).cappedNote == nil)
    }

    @Test func anEmptyQueryFindsNothing() {
        let found = ProjectSearch.run("", files: ["a.py": "x\n"])
        #expect(found.files.isEmpty && found.total == 0 && found.summary == "No results")
    }

    @Test func findUsagesListsTheUsesByFileWithEachLineOnce() {
        let line = "        return a.overlaps(b) || b.overlaps(a);"
        let found = ProjectSearch.usages([
            .init(path: "src/Slot.java", line: 9, column: 34, length: 8, text: line),
            .init(path: "src/Slot.java", line: 9, column: 17, length: 8, text: line),
            .init(path: "src/Booking.java", line: 4, column: 4, length: 8, text: "    overlaps();"),
            .init(path: "src/Booking.java", line: 2, column: 0, length: 0, text: "overlaps"),
        ])
        #expect(found.files.map(\.path) == ["src/Booking.java", "src/Slot.java"])
        #expect(found.total == 3 && found.fileCount == 2 && found.usageSummary == "3 usages in 2 files")
        let slot = found.files[1]
        #expect(slot.count == 2 && slot.matches.count == 1)
        #expect(slot.matches[0].line == 9 && slot.matches[0].column == 17 && slot.matches[0].length == 8)
        #expect(slot.matches[0].preview == "return a.overlaps(b) || b.overlaps(a);")
        #expect(slot.matches[0].spans == [.init(start: 9, length: 8), .init(start: 26, length: 8)])
        #expect(ProjectSearch.usages([]).usageSummary == "No usages")
        let one = ProjectSearch.usages([.init(path: "a.py", line: 1, column: 0, length: 1, text: "f()")])
        #expect(one.usageSummary == "1 usage in 1 file")
    }

    @Test func findUsagesStopsAt500LinesAsASearchDoes() {
        let many = (1...600).map { ProjectSearch.Usage(path: "a.py", line: $0, column: 0, length: 1, text: "f") }
        let found = ProjectSearch.usages(many + [.init(path: "b.py", line: 1, column: 0, length: 1, text: "f")])
        #expect(found.capped && found.total == 601 && found.fileCount == 2)
        #expect(found.files.map(\.path) == ["a.py"] && found.files[0].matches.count == 500 && found.files[0].count == 600)
    }

    static let paths = [
        "src/main/java/com/example/clinic/booking/BookingService.java",
        "src/main/java/com/example/clinic/booking/BookingController.java",
        "src/test/java/BookingServiceTest.java",
        "README.md",
        "src/bs/Other.java",
    ]

    @Test func goToFilePrefersTheFilesOwnName() {
        #expect(QuickOpen.rank("BookingService", paths: Self.paths).first == Self.paths[0])
        #expect(QuickOpen.rank("bookser", paths: Self.paths).prefix(2) == [Self.paths[0], Self.paths[2]])
        #expect(QuickOpen.rank("bc", paths: Self.paths).first == Self.paths[1])
        #expect(QuickOpen.rank("readme", paths: Self.paths) == ["README.md"])
        #expect(QuickOpen.rank("test/", paths: Self.paths) == [Self.paths[2]], "a slash matches on the whole path")
        #expect(QuickOpen.rank("zzz", paths: Self.paths).isEmpty)
    }

    @Test func goToFileWithNothingTypedKeepsTheOrderGiven() {
        #expect(QuickOpen.rank("", paths: Self.paths) == Self.paths)
        #expect(QuickOpen.rank(" ", paths: Self.paths, limit: 2) == Array(Self.paths.prefix(2)))
    }
}
