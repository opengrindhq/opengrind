import AppKit
import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import SwiftUI
import Testing
@testable import OpenGrindApp

/// The app reading as one thing: what each of these got wrong was on screen, so they draw it or read what is drawn from.
@MainActor @Suite("One look")
struct OneLookTests {
    /// Draws a view in light mode and hands back its bitmap.
    private func draw(_ content: some View, size: CGSize) throws -> NSBitmapImageRep {
        let host = NSHostingView(rootView: content.frame(width: size.width, height: size.height))
        let window = NSWindow(contentRect: CGRect(origin: .zero, size: size), styleMask: .borderless, backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        window.appearance = NSAppearance(named: .aqua)
        window.contentView = host
        host.layoutSubtreeIfNeeded()
        let rep = try #require(host.bitmapImageRepForCachingDisplay(in: host.bounds))
        host.cacheDisplay(in: host.bounds, to: rep)
        window.close()
        return rep
    }

    /// The darkest thing drawn: how strong a line of text is.
    private func darkest(_ rep: NSBitmapImageRep) -> CGFloat {
        var low: CGFloat = 1
        for x in 0..<rep.pixelsWide {
            for y in 0..<rep.pixelsHigh {
                guard let seen = rep.colorAt(x: x, y: y)?.usingColorSpace(.sRGB), seen.alphaComponent > 0.9 else { continue }
                low = min(low, (seen.redComponent + seen.greenComponent + seen.blueComponent) / 3)
            }
        }
        return low
    }

    /// The colour of the strongest ink in a picture.
    private func ink(_ rep: NSBitmapImageRep) -> NSColor? {
        var found: NSColor?
        var low: CGFloat = 9
        for x in 0..<rep.pixelsWide {
            for y in 0..<rep.pixelsHigh {
                guard let seen = rep.colorAt(x: x, y: y)?.usingColorSpace(.sRGB), seen.alphaComponent > 0.9 else { continue }
                let level = seen.redComponent + seen.greenComponent + seen.blueComponent
                if level < low { (low, found) = (level, seen) }
            }
        }
        return found
    }

    /// The first and last column and row holding something darker than the threshold, in points.
    private func inkBounds(_ rep: NSBitmapImageRep, width: CGFloat, darkerThan level: CGFloat = 0.82) -> (left: CGFloat, right: CGFloat, top: CGFloat, bottom: CGFloat)? {
        let scale = CGFloat(rep.pixelsWide) / width
        var bounds: (Int, Int, Int, Int)?
        for x in 0..<rep.pixelsWide {
            for y in 0..<rep.pixelsHigh {
                guard let seen = rep.colorAt(x: x, y: y)?.usingColorSpace(.sRGB), seen.alphaComponent > 0.5,
                      (seen.redComponent + seen.greenComponent + seen.blueComponent) / 3 < level else { continue }
                bounds = bounds.map { (min($0.0, x), max($0.1, x), min($0.2, y), max($0.3, y)) } ?? (x, x, y, y)
            }
        }
        return bounds.map { (CGFloat($0.0) / scale, CGFloat($0.1) / scale, CGFloat($0.2) / scale, CGFloat($0.3) / scale) }
    }

    private func bare(_ text: String, prompt: String = "Optional", axis: Axis = .horizontal) -> some View {
        PromptedField(prompt, text: .constant(text), prompt: prompt, axis: axis, well: false).font(.ui(13)).frame(width: 220, alignment: .leading).padding(10)
    }

    @Test("An empty field shows the prompt in the prompt's colour, in the app's own drawing, and what is typed in the strongest")
    func promptsAreFainterThanTypedText() throws {
        let size = CGSize(width: 260, height: 60)
        func field(_ text: String) -> some View { PromptedField("Title goes unseen", text: .constant(text), prompt: "Optional").frame(width: 220).padding(10) }
        let prompt = try #require(ink(try draw(field(""), size: size)))
        let typed = try #require(ink(try draw(field("Optional"), size: size)))
        let light = try #require(NSColor(hex: 0x9A9EAC).usingColorSpace(.sRGB), "Palette.prompt in light")
        #expect(abs(prompt.redComponent - light.redComponent) < 0.1 && abs(prompt.blueComponent - light.blueComponent) < 0.1, "\(prompt) against \(light)")
        #expect(darkest(try draw(field("Optional"), size: size)) < 0.25, "typed text is the strongest colour: \(typed)")
        #expect(darkest(try draw(field(""), size: size)) > 0.45, "a prompt can't pass for a value")
    }

    @Test("The prompt starts where the first typed letter will")
    func promptSitsWhereTextWill() throws {
        let size = CGSize(width: 260, height: 60)
        let prompt = try #require(inkBounds(try draw(bare(""), size: size), width: size.width))
        let typed = try #require(inkBounds(try draw(bare("Optional"), size: size), width: size.width, darkerThan: 0.5))
        #expect(abs(prompt.left - typed.left) <= 2.5, "\(prompt.left) against \(typed.left)")
        #expect(abs(prompt.top - typed.top) <= 1.5, "\(prompt.top) against \(typed.top)")
    }

    @Test("A field of several lines keeps its prompt off the well's top edge")
    func aTallFieldHasRoomAtTheTop() throws {
        let size = CGSize(width: 260, height: 90)
        let view = PromptedField("x", text: .constant(""), prompt: "How they were", axis: .vertical).lineLimit(2...6).frame(width: 220)
            .frame(maxHeight: .infinity, alignment: .top)
        let bounds = try #require(inkBounds(try draw(view, size: size), width: size.width, darkerThan: 0.72))
        #expect(bounds.top >= 6, "\(bounds.top)")
    }

    @Test("Every field in the app draws its own prompt; only a system alert's can't")
    func noFieldLeavesItsPromptToTheSystem() throws {
        var bare: [String] = []
        let opening = try Regex(#"\b(?:TextField|SecureField)\("#)
        for (name, text) in try appSources() where name != "Components.swift" {
            for match in text.matches(of: opening) {
                let line = text[match.range.lowerBound...].prefix { $0 != "\n" }
                if !(name == "VoicePane.swift" && line.hasPrefix("TextField(\"Name\"")) { bare.append("\(name): \(line.prefix(50))") }
            }
        }
        #expect(bare.isEmpty, "\(bare)")
    }

    /// Every source file of the app, by name.
    private func appSources() throws -> [(String, String)] {
        let sources = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
            .appendingPathComponent("Sources/OpenGrindApp")
        let files = try #require(FileManager.default.enumerator(at: sources, includingPropertiesForKeys: nil))
        var out: [(String, String)] = []
        for case let url as URL in files where url.pathExtension == "swift" {
            out.append((url.lastPathComponent, try String(contentsOf: url, encoding: .utf8)))
        }
        return out
    }

    private func source(_ name: String) throws -> String {
        try #require(try appSources().first { $0.0 == name }?.1)
    }

    @Test("Back's chevron stands on the page's margin, and a ghost button at the right ends on the column")
    func ghostButtonsSitOnTheColumn() throws {
        let size = CGSize(width: 300, height: 50)
        let back = VStack(alignment: .leading) { BackLink(title: "Amazon") {} }.padding(20).frame(maxWidth: .infinity, alignment: .leading)
        let left = try #require(inkBounds(try draw(back, size: size), width: size.width, darkerThan: 0.6))
        #expect(left.left >= 19 && left.left <= 23, "\(left.left)")
        let pin = HStack { Spacer(); PinButton(isPinned: true, name: "Amazon", flush: .trailing) {} }.padding(20)
        let right = try #require(inkBounds(try draw(pin, size: size), width: size.width, darkerThan: 0.6))
        #expect(right.right >= size.width - 23 && right.right <= size.width - 18, "\(right.right)")
    }

    @Test("A link in a line of text is in the accent colour, though its window isn't key")
    func linksLookLikeLinks() throws {
        let view = Button("Add it in Keys") {}.buttonStyle(TextLinkStyle()).padding(10)
        let seen = try #require(ink(try draw(view, size: CGSize(width: 160, height: 40))))
        #expect(seen.blueComponent > seen.redComponent + 0.3, "\(seen)")
        for (name, text) in try appSources() { #expect(!text.contains(".buttonStyle(.link)"), "\(name)") }
    }

    @Test("The last row of Explore leaves its rule to the footer")
    func theFootersRuleIsTheOnlyOne() throws {
        func ruleInk(isLast: Bool) throws -> CGFloat {
            let view = ExploreRowView(frame: CGRect(x: 0, y: 0, width: 600, height: ExploreLayout.rowHeight))
            view.configure(rows: [nil], grid: ExploreGrid(width: 600), hovered: nil, current: nil, isLast: isLast)
            let rep = try #require(view.bitmapImageRepForCachingDisplay(in: view.bounds))
            view.cacheDisplay(in: view.bounds, to: rep)
            return rep.colorAt(x: rep.pixelsWide / 2, y: rep.pixelsHigh - 1)?.alphaComponent ?? 0
        }
        #expect(try ruleInk(isLast: false) > 0)
        #expect(try ruleInk(isLast: true) == 0)
    }

    /// The full-page setup this also pinned went with the start sheet; the session tiles keep their words whole.
    @Test("No session tile's words are cut")
    func sessionTilesAreWhole() throws {
        let tiles = try source("PracticeSetup.swift")
        #expect(!tiles.contains(".lineLimit(1)") && !tiles.contains("minimumScaleFactor"), "a session tile's description is whole")
    }

    @Test("Settings rows that were squeezed by a narrow card give way between their parts")
    func narrowCardsBreakCleanly() throws {
        #expect(try source("AdvancedPane.swift").contains("MiddotFlow(parts: Self.figures(recognizer)"), "a line breaks between measurements, never inside one")
        #expect(try source("ModelsPane.swift").contains("ViewThatFits(in: .horizontal)"), "what a model is goes above the warning before it wraps to a narrow column")
        let languages = try source("SettingsView.swift")
        let footer = try #require(languages.range(of: "} footer: {\n            // Under the card"))
        #expect(try #require(languages.range(of: "ToolchainCheck(app: app)")).lowerBound > footer.lowerBound, "Check again is about all the rows and doesn't take a language's place")
    }

    @Test("Long names can be read in full, and pages say only what helps")
    func smallWords() throws {
        #expect(try source("ListsView.swift").contains(".lineLimit(2).help(list.name)"))
        let post = try source("ExperienceView.swift")
        #expect(post.components(separatedBy: ".lineLimit(2).help(full)").count == 3)
        #expect(post.contains(".help(hoverText(app.entry(id)))") && !post.contains("Open the question"))
        #expect(try source("ExploreScreen.swift").contains("ScreenTitle(title: \"Explore\")"))
        #expect(try !source("ExploreScreen.swift").contains("Every question, in one place"))
        #expect(try source("ListsView.swift").contains("ScreenTitle(title: \"Lists\")"))
        #expect(try !source("HistoryView.swift").contains("Nothing here yet"))
        #expect(try !source("SamPane.swift").contains("The transcript appears here"))
        #expect(try source("StoryPage.swift").contains("Hairline().padding(.horizontal, Metrics.pageMargin)"), "the header's rule stops at the column, as a question's does")
        #expect(try !source("ListDetailView.swift").contains("else { DifficultyPill(difficulty: entry.difficulty) }\n                    if !entry.isPlayable"), "difficulty is a column, not straight after the title")
    }

    @Test("Difficulty is one pill, whether a row knows a difficulty or Explore's level")
    func oneDifficultyPill() throws {
        let size = CGSize(width: 90, height: 24)
        for (level, difficulty) in [(1, Difficulty.easy), (2, .medium), (3, .hard)] {
            let byLevel = try draw(DifficultyPill(level: level), size: size)
            let byDifficulty = try draw(DifficultyPill(difficulty: difficulty), size: size)
            #expect(byLevel.tiffRepresentation == byDifficulty.tiffRepresentation, "\(difficulty)")
        }
    }

    @Test("A model's missing key is said once per provider, by the first role on it")
    func modelNoticeOnce() {
        var models = ModelSettings()
        let first = ModelRole.allCases[0], last = ModelRole.allCases[ModelRole.allCases.count - 1]
        for role in ModelRole.allCases { models.switchProvider(of: role, to: .anthropic) }
        #expect(ModelRole.allCases.filter { ModelNotices.isShown(for: $0, in: models) } == [first])
        models.switchProvider(of: last, to: .gemini)
        #expect(ModelRole.allCases.filter { ModelNotices.isShown(for: $0, in: models) } == [first, last])
    }

    @Test("A long list hides rows only when a button would be worth it")
    func shortLists() {
        #expect(ShortList.count(of: 3, short: 4) == 3)
        #expect(ShortList.count(of: 5, short: 4) == 5, "Show 1 more would take the room of the one row")
        #expect(ShortList.count(of: 6, short: 4) == 6)
        #expect(ShortList.count(of: 7, short: 4) == 4)
    }

    @Test("Variants asked has nothing to say until a sighting names one")
    func railVariants() {
        let date = Date(timeIntervalSince1970: 0)
        #expect(QuestionSidePanel.variants(in: nil).isEmpty, "still loading")
        #expect(QuestionSidePanel.variants(in: [Sighting(company: "a", date: date, precision: "day"), Sighting(company: "b", date: date, precision: "day", variant: "  ")]).isEmpty)
        let found = QuestionSidePanel.variants(in: [Sighting(company: "a", date: date, precision: "day", variant: "in place"), Sighting(company: "b", date: date, precision: "day", variant: "In place")])
        #expect(found.map(\.text) == ["In place"] && found.first?.count == 2)
    }

    @Test("Space and times read as a person would say them")
    func settingsValues() {
        #expect(AccountPane.usedLine(bytes: 0, limit: 500 * 1024 * 1024) == "0 MB of 500 MB")
        #expect(AccountPane.usedLine(bytes: 0, limit: nil) == "0 MB, no limit")
        #expect(AccountPane.usedLine(bytes: 12 * 1024 * 1024, limit: 500 * 1024 * 1024) == "12 MB of 500 MB")
        let line = ToolchainCheck.checkedLine(Date(timeIntervalSince1970: 1_800_000_000))
        #expect(line.filter { $0 == ":" }.count == 1, "no seconds: \(line)")
    }

    @Test("A company's question list names its columns as Explore does")
    func companySectionHeadings() {
        #expect(CompanyPageWords.middleColumn(nil) == "Difficulty")
        #expect(CompanyPageWords.middleColumn(.story(written: false)) == "Story")
        #expect(CompanyPageWords.middleColumn(.card(nil)) == "Mark")
    }

    @Test("Tried is the same mark everywhere: a ring, filled on the left to its edge")
    func theTriedMarkMatchesExplores() throws {
        let rep = try draw(StatusGlyph(status: .attempted, size: 40), size: CGSize(width: 40, height: 40))
        func alpha(_ x: Int, _ y: Int) -> CGFloat { rep.colorAt(x: x * rep.pixelsWide / 40, y: y * rep.pixelsHigh / 40)?.alphaComponent ?? 0 }
        #expect(alpha(10, 20) > 0.9, "filled on the left")
        #expect(alpha(30, 20) < 0.1, "empty on the right")
        #expect(alpha(10, 12) > 0.5 && alpha(10, 28) > 0.5, "the fill reaches the top and bottom of the left half alike")
    }

    private func failure(_ kind: ModelFailureKind, provider: String = "anthropic-talker") -> ModelFailure {
        ModelFailure(purpose: .talker, kind: kind, providerName: provider, model: "m", detail: "")
    }

    @Test("A key that stops a room can be reached from the room")
    func aPausedRoomOpensTheKeysPane() {
        #expect(SettingsPane.holdingKey(for: failure(.keyRejected)) == .keys)
        #expect(SettingsPane.holdingKey(for: failure(.outOfCredit)) == .keys)
        #expect(SettingsPane.holdingKey(for: failure(.keyRejected, provider: "custom-talker")) == .advanced, "a custom server's key sits with its address")
        for other in [ModelFailureKind.temporary, .modelUnavailable, .tooLarge, .blocked, .localServerDown, .unknown] {
            #expect(SettingsPane.holdingKey(for: failure(other)) == nil, "a key wouldn't fix \(other)")
        }
    }

    @Test("A phase divider waits for a line to divide")
    func noLoneDividerInAnEmptyTranscript() {
        let starts: [(phase: Phase, at: TimeInterval)] = [(.intro, 0), (.clarify, 5)]
        #expect(TranscriptItem.merge(lines: [], phaseStarts: starts).isEmpty)
        let line = TranscriptEntry(speaker: .interviewer, text: "Hello.", start: 6, end: 7)
        #expect(TranscriptItem.merge(lines: [line], phaseStarts: starts) == [.phase(.clarify, at: 5), .line(line)])
    }

    @Test("A category's only track has no chip: it would filter nothing")
    func aLoneTrackHasNoChip() {
        func track(_ id: String) -> CatalogRepository.Track { .init(id: id, name: id, categoryID: "c", count: 3) }
        #expect(ExploreModel.trackChips([track("lld")], chosen: nil).isEmpty)
        #expect(ExploreModel.trackChips([track("lld")], chosen: "lld").count == 1, "a track already chosen can still be seen and undone")
        #expect(ExploreModel.trackChips([track("a"), track("b")], chosen: nil).count == 2)
    }

    @Test("With nothing to pick between, there is no All chip either")
    func aLoneAllChipGoes() {
        func track(_ id: String) -> CatalogRepository.Track { .init(id: id, name: id, categoryID: "c", count: 3) }
        #expect(!ExploreModel.showsTrackChips([track("lld")], chosen: nil))
        #expect(ExploreModel.showsTrackChips([track("lld")], chosen: "x"), "what's chosen can be undone")
        #expect(ExploreModel.showsTrackChips([track("a"), track("b")], chosen: nil))
    }

    @Test("Build's track goes by the category's name; others keep theirs")
    func buildsTrackIsNamedBuild() {
        #expect(CatalogRepository.shownTrackName(id: "lld", catalogName: "Low-Level Design") == "Build")
        #expect(CatalogRepository.shownTrackName(id: "hld", catalogName: "High-Level Design") == "High-Level Design")
    }

    @Test("A design statement has a DSA statement's width and reading size")
    func designStatementsReadLikeDSAStatements() {
        let width = Int(Metrics.readingWidth) + 2 * Int(Metrics.pageMargin)
        #expect(SystemDesignChapter.css.contains("body.bare article { margin: 0; max-width: \(width)px;"))
        // The question page shows a DSA statement at its reading size, so a design statement there matches that.
        #expect(SystemDesignChapter.css.contains("font-size: 15.5px; line-height: 1.68; }"))
        #expect(StatementHTML.readingCSS.contains("body.reading { font-size: 15.5px; line-height: 1.68; }"), "the size it matches")
        #expect(SystemDesignChapter.css.contains("body.bare .statement h2 { font-size: 18.5px; }"))
        #expect(StatementHTML.readingCSS.contains("body.reading .statement h2 { font-size: 18.5px; }"))
    }

    @Test("Sentence case, in the words that were left")
    func sentenceCase() {
        #expect(SettingsPane.voice.title == "Voice & turn-taking")
        #expect(PanelLayout.sideBySide.title == "Side by side")
    }

    @Test("Random offers one thing where a list has no rooms")
    func randomInEveryCategory() {
        #expect(ExploreText.openOneAtRandom(.stories) == "Open a story")
        #expect(ExploreText.openOneAtRandom(.cards) == "Open a card")
    }

    @Test("Sharing says share, even when the server's reason says post")
    func sharingSaysShare() {
        let young = CommunityClient.Account(session: "s", login: "l", since: "2026-11-01", canPost: false,
                                            waitReason: "GitHub accounts younger than 30 days can't post yet. This one can from 1 December 2026.")
        #expect(young.shareWaitReason == "GitHub accounts younger than 30 days can't share yet. This one can from 1 December 2026.")
        #expect(CommunityClient.Account(session: "s", login: "l", since: "2016-01-01", canPost: true).shareWaitReason == nil)
    }
}
