import Foundation
import Testing
@testable import OpenGrindCore

/// The places an assistant reply points at, found in its text and made links that open the file at those lines.
@Suite("Codebase citations")
struct CodebaseCitationTests {
    static let files = ["clinic/views/appointments.py", "clinic/services/appointments.py", "clinic/urls.py", "src/Makefile", "README.md", "src/__init__.py"]

    static func found(_ text: String) -> [CodebaseCitation] { CodebaseCitation.find(in: text, files: files) }

    @Test func aPathWithALineOrARangeInEachFormIsACitation() {
        let text = "See clinic/urls.py:14, clinic/services/appointments.py:19-31 and clinic/services/appointments.py:40–44, "
            + "then clinic/urls.py#L3-L5, clinic/urls.py line 7, clinic/urls.py, lines 8–9 and clinic/urls.py (lines 10-12)."
        #expect(Self.found(text) == [
            CodebaseCitation(path: "clinic/urls.py", first: 14, last: 14, written: "clinic/urls.py:14"),
            CodebaseCitation(path: "clinic/services/appointments.py", first: 19, last: 31, written: "clinic/services/appointments.py:19-31"),
            CodebaseCitation(path: "clinic/services/appointments.py", first: 40, last: 44, written: "clinic/services/appointments.py:40–44"),
            CodebaseCitation(path: "clinic/urls.py", first: 3, last: 5, written: "clinic/urls.py#L3-L5"),
            CodebaseCitation(path: "clinic/urls.py", first: 7, last: 7, written: "clinic/urls.py line 7"),
            CodebaseCitation(path: "clinic/urls.py", first: 8, last: 9, written: "clinic/urls.py, lines 8–9"),
            CodebaseCitation(path: "clinic/urls.py", first: 10, last: 12, written: "clinic/urls.py (lines 10-12)"),
        ])
    }

    @Test func aCitationInBackticksKeepsThemAndAFileAloneHasNoLines() {
        #expect(Self.found("The view, `clinic/views/appointments.py:9-12`, and `urls.py` lines 3–4; see README.md.") == [
            CodebaseCitation(path: "clinic/views/appointments.py", first: 9, last: 12, written: "`clinic/views/appointments.py:9-12`"),
            CodebaseCitation(path: "clinic/urls.py", first: 3, last: 4, written: "`urls.py` lines 3–4"),
            CodebaseCitation(path: "README.md", written: "README.md"),
        ])
        #expect(Self.found("src/Makefile:2").map(\.path) == ["src/Makefile"])
    }

    @Test func aNameTwoFilesShareOrNoFileHasStaysPlain() {
        #expect(Self.found("appointments.py:12, views/appointments.py:3, nothing.py:4, Makefile, e.g. this, 0.5 and v1.2").map(\.written)
            == ["views/appointments.py:3"])
    }

    @Test func codeSpansWithMoreThanACitationLinksAndFencedBlocksAreLeftAlone() {
        let text = """
            Run `python clinic/urls.py:3` or read [the urls](clinic/urls.py) first.
            ```
            # clinic/urls.py:14
            ```
            Then clinic/urls.py:14.
            """
        #expect(Self.found(text).map(\.written) == ["clinic/urls.py:14"])
        #expect(CodebaseCitation.linked(text, files: Self.files) == """
            Run `python clinic/urls.py:3` or read [the urls](clinic/urls.py) first.
            ```
            # clinic/urls.py:14
            ```
            Then [clinic/urls.py:14](opengrind-cite:clinic/urls.py#L14).
            """)
    }

    @Test func aReplyIsLinkedWithItsWordsAsWritten() {
        let text = "The service, `clinic/services/appointments.py:19-31`, checks the slot (clinic/urls.py line 14)."
        #expect(CodebaseCitation.linked(text, files: Self.files)
            == "The service, [`clinic/services/appointments.py:19-31`](opengrind-cite:clinic/services/appointments.py#L19-31), checks the slot "
            + "([clinic/urls.py line 14](opengrind-cite:clinic/urls.py#L14)).")
        // A reply still streaming: the range not all there yet still links what is.
        #expect(CodebaseCitation.linked("See clinic/urls.py:1", files: Self.files) == "See [clinic/urls.py:1](opengrind-cite:clinic/urls.py#L1)")
        #expect(CodebaseCitation.linked("No citations here.", files: Self.files) == "No citations here.")
    }

    @Test func aPathsMarkdownCharactersAreEscapedInTheLinkText() {
        #expect(CodebaseCitation.linked("See src/__init__.py:3 and `src/__init__.py:4`.", files: Self.files)
            == "See [src/\\_\\_init\\_\\_.py:3](opengrind-cite:src/__init__.py#L3) and [`src/__init__.py:4`](opengrind-cite:src/__init__.py#L4).")
    }

    @Test func aLineNumberTooLargeIsNoLineNumber() {
        #expect(Self.found("clinic/urls.py:99999999999999999999 and clinic/urls.py:3-99999999999999999999") == [
            CodebaseCitation(path: "clinic/urls.py", written: "clinic/urls.py:99999999999999999999"),
            CodebaseCitation(path: "clinic/urls.py", first: 3, last: 3, written: "clinic/urls.py:3-99999999999999999999"),
        ])
    }

    @Test func aLinkReadsBackAsItsCitation() {
        let cited = CodebaseCitation(path: "src/my file.py", first: 12, last: 40)
        #expect(cited.link == "opengrind-cite:src/my%20file.py#L12-40")
        #expect(CodebaseCitation(link: cited.link) == CodebaseCitation(path: "src/my file.py", first: 12, last: 40))
        #expect(CodebaseCitation(link: "opengrind-cite:a.py#L7") == CodebaseCitation(path: "a.py", first: 7, last: 7))
        #expect(CodebaseCitation(link: "opengrind-cite:a.py") == CodebaseCitation(path: "a.py"))
        #expect(CodebaseCitation(link: "https://example.com/a.py") == nil)
        #expect(CodebaseCitation(link: "opengrind-cite:a.py#L0") == nil)
        #expect(CodebaseCitation(path: "a.py", first: 9, last: 4).lines == CodebaseLines(path: "a.py", first: 4, last: 9))
    }

    @Test func aReadLookupsLineLinksToTheLinesItRead() {
        let project = BuildProject(language: .python, files: Dictionary(uniqueKeysWithValues: Self.files.map { ($0, (1...40).map { "line \($0)" }.joined(separator: "\n")) }),
                                   entry: "clinic/urls.py")
        let read = CodebaseLookup.run(.read(path: "services/appointments.py", from: 19, to: 31), in: project, readLines: 200)
        #expect(CodebaseCitation.linkedSummary(read, files: Self.files)
            == "Read [appointments.py, lines 19–31](opengrind-cite:clinic/services/appointments.py#L19-31)")
        let search = CodebaseLookup.run(.search(pattern: "line", glob: nil), in: project, readLines: 200)
        #expect(CodebaseCitation.linkedSummary(search, files: Self.files).hasPrefix("Searched for [`line`](opengrind-search:line)"))
        let missing = CodebaseLookup.run(.read(path: "nothing.py", from: nil, to: nil), in: project, readLines: 200)
        #expect(CodebaseCitation.linkedSummary(missing, files: Self.files) == missing.summary)
    }

    @Test func aSearchLookupsPatternLinksToASearchForIt() {
        let project = BuildProject(language: .python, files: Dictionary(uniqueKeysWithValues: Self.files.map { ($0, "total = 1") }), entry: "clinic/urls.py")
        let plain = CodebaseLookup.run(.search(pattern: "total", glob: nil), in: project, readLines: 200)
        #expect(CodebaseCitation.linkedSummary(plain, files: Self.files)
            == "Searched for [`total`](opengrind-search:total)" + plain.summary.dropFirst("Searched for `total`".count))
        let scoped = CodebaseLookup.run(.search(pattern: "def \\w+\\(\\)", glob: "*.py"), in: project, readLines: 200)
        let linked = CodebaseCitation.linkedSummary(scoped, files: Self.files)
        #expect(linked.hasPrefix("Searched for [`def \\w+\\(\\)`](opengrind-search:def%20%5Cw%2B%5C%28%5C%29) in `*.py` · "))
        #expect(CodebaseCitation.searchPattern(link: CodebaseCitation.searchLink(of: scoped) ?? "") == "def \\w+\\(\\)")
        let bracket = CodebaseLookup.run(.search(pattern: "[a-z]+", glob: nil), in: project, readLines: 200)
        #expect(CodebaseCitation.searchPattern(link: CodebaseCitation.searchLink(of: bracket) ?? "") == "[a-z]+")
    }

    @Test func aSearchPatternThatCannotSitInACodeSpanStaysPlain() {
        let project = BuildProject(language: .python, files: ["a.py": "x"], entry: "a.py")
        let ticks = CodebaseLookup.run(.search(pattern: "a`b", glob: nil), in: project, readLines: 200)
        #expect(CodebaseCitation.searchLink(of: ticks) == nil)
        #expect(CodebaseCitation.linkedSummary(ticks, files: ["a.py"]) == ticks.summary)
        let read = CodebaseLookup.run(.read(path: "a.py", from: nil, to: nil), in: project, readLines: 200)
        #expect(CodebaseCitation.searchLink(of: read) == nil)
        #expect(CodebaseCitation.searchPattern(link: "opengrind-search:") == nil)
        #expect(CodebaseCitation.searchPattern(link: "opengrind-cite:a.py") == nil)
        #expect(CodebaseCitation(link: "opengrind-search:total") == nil)
    }

    @Test func aClickedLookupTurnsRegexOnAndLeavesTheOtherTogglesAlone() {
        #expect(ProjectSearch.Options().forAssistantPattern == ProjectSearch.Options(matchCase: false, wholeWord: false, regex: true))
        #expect(ProjectSearch.Options(matchCase: true, wholeWord: true, regex: false).forAssistantPattern
            == ProjectSearch.Options(matchCase: true, wholeWord: true, regex: true))
        #expect(ProjectSearch.Options(matchCase: true, wholeWord: false, regex: true).forAssistantPattern
            == ProjectSearch.Options(matchCase: true, wholeWord: false, regex: true))
    }
}
