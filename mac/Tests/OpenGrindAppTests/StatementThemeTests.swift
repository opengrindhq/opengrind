import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The colour theme on the pages the app hosts: the statement's tokens, the chapters' accent, and what the
/// editor and the board are given. Themes are passed in, never set: the theme on screen is global state.
@Suite struct StatementThemeTests {
    private func tokens(_ list: [(String, String)]) -> [String: String] { Dictionary(list, uniquingKeysWith: { first, _ in first }) }

    @Test func everyThemesAccentTokensAreItsTones() {
        for theme in ColorTheme.all {
            for (dark, list) in [(false, StatementHTML.lightTokens(for: theme)), (true, StatementHTML.darkTokens(for: theme))] {
                let t = theme.tones(dark: dark)
                let css = tokens(list)
                #expect(css["accent"] == t.accent.css, "\(theme.id) accent")
                #expect(css["accent2"] == t.accent2.css)
                #expect(css["accent-text"] == t.accentText.css)
                #expect(css["accent-tint"] == t.accentTint.css)
                #expect(css["fig-token"] == t.accentTint.css)
                #expect(css["fig-accent"] == t.accentStroke.css)
                #expect(css["fig-water"] == PageTheme.rgba(t.accent2, dark ? 0.42 : 0.26), "water is the second colour at the alphas it had")
                #expect(css["fig-water-edge"] == PageTheme.rgba(t.accent2, dark ? 0.8 : 0.7))
            }
        }
    }

    @Test func theDefaultThemeKeepsTheSecondColoursAlphasAsTheyWere() {
        let light = ColorTheme.default.light.accent2
        #expect(PageTheme.rgba(light, 0.26) == "rgba(31, 165, 238, 0.26)")
        #expect(PageTheme.rgba(ColorTheme.default.dark.accent2, 0.8) == "rgba(47, 182, 245, 0.8)")
    }

    @Test func neutralTokensDoNotDependOnTheTheme() {
        let first = tokens(StatementHTML.lightTokens(for: ColorTheme.all[0]))
        for theme in ColorTheme.all {
            let other = tokens(StatementHTML.lightTokens(for: theme))
            for name in ["panel", "raised", "line", "label", "label2", "fill", "code-keyword", "fig-bar"] { #expect(other[name] == first[name], "\(theme.id) \(name)") }
        }
    }

    @Test func theThemesStyleHoldsOnlyTheAccentForBothAppearances() throws {
        for theme in ColorTheme.all {
            let css = StatementHTML.themeCSS(for: theme)
            for (dark, list) in [(false, StatementHTML.lightTokens(for: theme)), (true, StatementHTML.darkTokens(for: theme))] {
                for name in ["accent", "accent2", "accent-text", "accent-tint", "fig-water", "fig-water-edge", "fig-token", "fig-accent"] {
                    let value = try #require(tokens(list)[name])
                    #expect(css.contains("--\(name): \(value);"), "\(theme.id) \(dark ? "dark" : "light") \(name)")
                }
            }
            #expect(css.contains("@media (prefers-color-scheme: dark)"))
            #expect(!css.contains("--panel") && !css.contains("--label"), "the page's neutrals are not the theme's to set")
        }
    }

    @Test func aPageHoldsASlotNotTheTheme() throws {
        let page = StatementHTML.page(StatementContent(markdown: "Text"), style: .pane)
        #expect(page.components(separatedBy: PageTheme.slot).count == 2, "one slot, in the head")
        for theme in ColorTheme.all.dropFirst() {
            #expect(!page.contains(StatementHTML.themeCSS(for: theme)), "the same page in every theme, so a theme change never reloads it")
        }
        let filled = PageTheme.fill(page, css: "X")
        #expect(filled.contains("<style id=\"og-theme\">X</style>") && !filled.contains(PageTheme.slot))
        #expect(PageTheme.fill("<p>no slot</p>", css: "X") == "<p>no slot</p>")
        #expect(StatementHTML.css.contains("--accent: \(ColorTheme.default.light.accent.css);"), "before the app speaks, the default theme's")
    }

    @Test func chapterPagesTakeTheThemesAccentAndTheDefaultLeavesThemAsTheyWere() {
        #expect(SystemDesignChapter.themeCSS(for: .default) == "")
        let page = SystemDesignChapter.page("<p>x</p>")
        #expect(page.contains(PageTheme.slot))
        #expect(SystemDesignChapter.figurePage("<svg></svg>").contains(PageTheme.slot))
        for theme in ColorTheme.all where theme != .default {
            let css = SystemDesignChapter.themeCSS(for: theme)
            #expect(css.contains("--accent: \(theme.light.accentText.css);"), "\(theme.id) light")
            #expect(css.contains("--accent: \(theme.dark.accentText.css);"), "\(theme.id) dark")
            #expect(css.contains("--accent-soft: #") && css.contains("--select: rgba("))
            #expect(css.components(separatedBy: "--lit: ").count == 2 && css.contains("--lit: \(theme.light.accentText.css);"),
                    "a drawing is inverted in dark mode, so it takes the light accent in both")
            #expect(!css.contains("--good") && !css.contains("--bad"), "a verdict colour is never the theme's")
        }
    }

    @Test func aWashIsTheTintLaidOverThePaper() {
        let tint = ColorTheme.default.light.accentTint
        #expect(PageTheme.mixed(tint, over: "#FFFFFF", 0) == "#FFFFFF")
        #expect(PageTheme.mixed(CSSColor(css: "#000000")!, over: "#FFFFFF", 0.5) == "#808080")
        #expect(PageTheme.mixed(tint, over: "not a colour", 0.3) == tint.hex)
    }

    // MARK: - The editor and the board

    private func accentObject(_ source: String) throws -> [String: [String: String]] {
        let json = String(source.dropFirst("window.opengrindConfig = ".count).dropLast())
        let object = try #require(try JSONSerialization.jsonObject(with: Data(json.utf8)) as? [String: Any])
        return try #require(object["accent"] as? [String: [String: String]])
    }

    @Test func theEditorStartsWithTheThemesAccentAndTheBoardToo() throws {
        for theme in ColorTheme.all {
            let editor = try accentObject(EditorConfiguration(code: "", language: .python, settings: EditorSettings(), colorTheme: theme).userScriptSource)
            let board = try accentObject(BoardConfiguration(colorTheme: theme).userScriptSource)
            for dark in [false, true] {
                let t = theme.tones(dark: dark)
                let key = dark ? "dark" : "light"
                #expect(editor[key] == ["stroke": t.accentStroke.css, "text": t.accentText.css, "tint": t.accentTint.css], "\(theme.id) editor \(key)")
                #expect(board[key] == ["accent": t.accent.css, "text": t.accentText.css, "tint": t.accentTint.css, "ring": t.accentRing.css, "stroke": t.accentStroke.css],
                        "\(theme.id) board \(key)")
            }
        }
    }

    /// What `EditorController` and `BoardController` stand on: told once per change of the theme on screen, with the new one.
    @MainActor @Test func theObserverHearsEachChangeOfTheThemeOnScreenOnce() async throws {
        // A state of its own: an app made by a test running beside this one sets the shared one.
        let state = ThemeState()
        let original = state.current
        let other = try #require(ColorTheme.all.first { $0 != original })
        var heard: [String] = []
        let observer = ColorThemeObserver(state: state) { heard.append($0.id) }
        func settle() async { for _ in 0..<20 { await Task.yield(); try? await Task.sleep(for: .milliseconds(5)) } }

        state.current = other
        await settle()
        state.current = other
        await settle()  // quiet: the same theme set again is no change
        state.current = original
        try await eventually("the observer heard the change back") { heard.count == 2 }
        #expect(heard == [other.id, original.id], "each change once, and the same theme set again is no change")
        observer.stop()
        state.current = other
        await settle()  // quiet: a stopped observer says nothing more
        #expect(heard.count == 2, "a stopped observer says nothing more")
    }

    @Test func theAccentTheEditorAndBoardAreSentIsWhatTheirPagesAccept() throws {
        // The pages' own checks (mac/editor/src/theme.js, mac/board/src/accent.js) take #RRGGBB or rgba(r, g, b, a) for every tone.
        let colour = try Regex(#"^(#[0-9A-Fa-f]{6}|rgba\(\d{1,3}, \d{1,3}, \d{1,3}, [0-9.]+\))$"#)
        for theme in ColorTheme.all {
            for accent in [theme.editorAccent, theme.boardAccent] {
                #expect(Set(accent.keys) == ["light", "dark"])
                for tones in accent.values { for value in tones.values { #expect(value.wholeMatch(of: colour) != nil, "\(theme.id): \(value)") } }
            }
        }
    }
}
