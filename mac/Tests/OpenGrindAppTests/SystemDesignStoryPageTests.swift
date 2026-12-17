import Foundation
import OpenGrindCore
import OpenGrindDossier
import Testing
import WebKit
@testable import OpenGrindApp

/// A design question written as a story, as the solution reader lists and shows it.
@Suite("System design: the story's pages")
struct SystemDesignStoryPageTests {
    static let story = SystemDesignStory(wayIn: "grow-by-pressure", sections: [
        .init(id: "question", kind: .question, title: "The question", html: "<p>Count views.</p>"),
        .init(id: "scope", kind: .scope, title: "What we build", html: "<p>Views.</p>"),
        .init(id: "one-table", kind: .step, title: "Step 1: Count every view", number: 1, html: "<p>One row.</p>", exit: "Why one row?", map: "one-table"),
        .init(id: "batch", kind: .step, title: "Step 2: Batch the writes", number: 2, html: "<p>Batch.</p>", map: "one-table"),
        .init(id: "shards", kind: .step, title: "Step 3: Split the counter", number: 3, html: "<p>Shards.</p>", map: "shards"),
        .init(id: "final", kind: .final, title: "The final design", html: ""),
        .init(id: "recap", kind: .recap, title: "Recap", html: "<ol class=\"check-yourself\"><li data-step=\"shards\">Why split?</li></ol>"),
        .init(id: "go-deeper", kind: .goDeeper, title: "Go deeper", html: ""),
        .init(id: "restart", kind: .deeper, title: "A server restarts", html: "<p>Lost a second.</p>"),
    ], map: .init(figure: "diagram", stages: ["one-table", "shards", "final"]))

    @Test("The reader lists the question, then a page per section; steps keep their number, the rest a dot, and the deep dives a heading")
    func steps() {
        let steps = SystemDesignStoryPage.steps(Self.story)
        #expect(steps.map(\.title) == ["The question", "What we build", "Count every view", "Batch the writes", "Split the counter",
                                       "The final design", "Recap", "A server restarts"])
        #expect(steps.map(\.mark) == ["Q", "", "1", "2", "3", "", "", ""])
        #expect(steps.map(\.heading) == [nil, nil, nil, nil, nil, nil, nil, "Go deeper"])
        #expect(steps[2].help == "Step 1 of 3 · Count every view")
        #expect(SystemDesignStoryPage.pageNumbers(Self.story)["shards"] == 4)
    }

    @Test("A step shows its own stage of the map or the latest before it; the final design and after, the whole map")
    func stages() {
        let at = Dictionary(uniqueKeysWithValues: Self.story.sections.map { section in
            let stage = SystemDesignStoryPage.stage(of: section, in: Self.story)
            return (section.id, "\(stage.index)\(stage.owns ? "+" : "")")
        })
        #expect(at == ["question": "-1", "scope": "-1", "one-table": "0+", "batch": "0", "shards": "1+", "final": "2", "recap": "2",
                       "go-deeper": "-1", "restart": "2"])
    }

    @Test("A page carries its stage, holds answers back under Think first, and the recap names each question's step")
    func page() {
        let step = SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: 4, thinking: true, still: false)
        #expect(step.contains("<body class=\"story wide thinking\">"))
        #expect(step.contains("data-id=\"shards\" data-number=\"3\" data-stage=\"1\" data-owns=\"1\""))
        #expect(step.contains("<p class=\"eyebrow\">Step 3 of 3</p><h2>Split the counter</h2>"))
        let first = SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: 2, thinking: false, still: true)
        #expect(first.contains("<body class=\"story wide still\">") && first.contains("<p class=\"k\">Before you go on</p><p>Why one row?</p>"))
        let recap = SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: 6, thinking: false, still: false)
        #expect(recap.contains("<li data-step=\"shards\">Why split? <span class=\"to\">Step 3</span></li>"))
        let all = SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: nil, thinking: false, still: false)
        #expect(all.components(separatedBy: "<section class=\"page\"").count - 1 == 7)
        #expect(SystemDesignStoryPage.page(Self.story, title: "View Counter", statement: "Count views.", at: 0, thinking: false, still: false).contains("<p>Count views.</p>"))
    }
    /// A Build question's story: a deep dive one format keeps to itself, code in two languages, and the reference project.
    static let buildStory = SystemDesignStory(wayIn: "grow-by-requirement", sections: [
        .init(id: "question", kind: .question, title: "The question", html: "<p>Hang coats.</p>"),
        .init(id: "rack", kind: .step, title: "Step 1: One rack owns the hooks", number: 1,
              html: "<pre class=\"code\" data-lang=\"java\"><code>int hang() {}</code></pre><pre class=\"code\" data-lang=\"python\"><code>def hang():</code></pre>",
              map: "rack"),
        .init(id: "go-deeper", kind: .goDeeper, title: "Go deeper", html: ""),
        .init(id: "plan", kind: .deeper, title: "A two-hour round", html: "<p>The rack first.</p>", formats: ["machine-coding"]),
    ], map: .init(figure: "classes-map", stages: ["rack"]))

    @Test("A Build question's story shows a format its own pages, its code in the reader's language, and the reference project last")
    func buildStoryPages() {
        let code = SystemDesignStoryPage.Code(language: "java", reference: ["Rack.java": "class Rack {}", "CoatCheck.java": "class CoatCheck {}"],
                                              entry: "CoatCheck.java")
        let classic = Self.buildStory.shown(in: "classic")
        #expect(SystemDesignStoryPage.steps(classic, code: code).map(\.title) == ["The question", "One rack owns the hooks", "Reference code"])
        #expect(SystemDesignStoryPage.steps(Self.buildStory.shown(in: "machine-coding"), code: code).map(\.title)
                    == ["The question", "One rack owns the hooks", "A two-hour round", "Reference code"])
        #expect(SystemDesignStoryPage.followed(classic, code: code).map(\.index) == [0, 1])
        func page(_ at: Int?) -> String {
            SystemDesignStoryPage.page(classic, title: "Coat check", statement: "", at: at, thinking: false, still: false, code: code)
        }
        #expect(page(1).contains("<body class=\"story wide\" data-lang=\"java\">"))
        #expect(page(1).contains("data-lang=\"python\"><code><span class=\"ln\""), "a line of code wraps in the column")
        #expect(!page(1).contains("data-kind=\"reference\""))
        let last = page(2)
        #expect(last.contains("data-kind=\"reference\"") && last.contains("data-stage=\"0\" data-owns=\"0\""), "beside the whole design")
        #expect(last.range(of: "<code>CoatCheck.java</code>")!.lowerBound < last.range(of: "<code>Rack.java</code>")!.lowerBound, "the entry file first")
        #expect(page(nil).components(separatedBy: "<section class=\"page\"").count - 1 == 2)
    }

    @MainActor @Test("The solution reader reads a Build question's story in the round's format and the reader's language")
    func buildStoryBook() {
        let solution = PageSolution.solution(parts: [], reference: ["python": ["solution.py": "x"]], code: ["python": "x"], language: "cpp")
        let book = PageSolution.book(Self.buildStory, title: "Coat check", statement: "", format: .classic, solution: solution, reader: "cpp",
                                     languages: ["python"], pages: SolutionPageCache(), thinking: true, still: true)
        #expect(book.format == BuildFormat.classic.title && book.language == "python" && book.thinksFirst && book.question == 0)
        #expect(book.lacks == BuildSolution.lacksNote(reader: "cpp", shown: "python"))
        #expect(book.steps.last?.title == "Reference code" && book.pageOfSection == ["rack": 1])
        #expect(book.page(2).contains("<code>solution.py</code>"))
    }

    // MARK: - The design at a step's end, in the web view the reader uses

    /// A map far wider than its column: a phone calls a server, step 2 adds a store a long way to the right, step 3 adds nothing
    /// and step 4 adds a line across the whole drawing.
    static let wideMap: String = {
        func box(_ x: Int) -> String {
            "<path d=\"M\(x) 100 L\(x + 120) 100 L\(x + 120) 160 L\(x) 160 Z\" fill=\"#e4e8f6\"/><path d=\"M\(x) 100 L\(x + 120) 100 L\(x + 120) 160 L\(x) 160 L\(x) 100\" fill=\"none\" stroke=\"#2c2a33\"/>"
        }
        func line(_ from: Int, _ to: Int, y: Int) -> String { "<path d=\"M\(from) \(y) L\(to) \(y + 1)\" fill=\"none\" stroke=\"#2c2a33\"/>" }
        return "<figure class=\"sketch\"><div class=\"plate\"><svg class=\"sd sketch\" viewBox=\"0 0 1500 600\" data-stages=\"a b d\"><g>"
            + box(40) + line(160, 600, y: 130) + box(600) + "<path d=\"M40 500 L1440 500\" fill=\"none\" stroke=\"#2c2a33\"/></g>"
            + "<g data-in=\"1\">" + line(720, 900, y: 130) + box(900) + "<path id=\"struck\" d=\"M900 100 L1020 160\" fill=\"none\" stroke=\"#e03131\"/></g>"
            + "<g data-in=\"2\">" + line(160, 1400, y: 400) + "</g></svg></div></figure>"
    }()

    static let mapped = SystemDesignStory(wayIn: "grow-by-pressure", sections: [
        .init(id: "question", kind: .question, title: "The question", html: "<p>Count views.</p>"),
        .init(id: "a", kind: .step, title: "Step 1: A server", number: 1, html: "<p>One.</p>", map: "a"),
        .init(id: "b", kind: .step, title: "Step 2: A store", number: 2, html: "<p class=\"think\">Where?</p><div class=\"after-think\"><p>Two.</p></div>", map: "b"),
        .init(id: "c", kind: .step, title: "Step 3: A rule", number: 3, html: "<p>Three.</p>", map: "b"),
        .init(id: "d", kind: .step, title: "Step 4: Across", number: 4, html: "<p>Four.</p>", map: "d"),
    ], map: .init(figure: "diagram", stages: ["a", "b", "d"], html: wideMap))

    /// The reader's page at a step, run as the reader runs it, and what `ask` says of it.
    @MainActor static func read(at page: Int, thinking: Bool = false, _ ask: String) async throws -> [String: Any] {
        let configuration = WKWebViewConfiguration()
        configuration.websiteDataStore = .nonPersistent()
        configuration.defaultWebpagePreferences.allowsContentJavaScript = false
        let web = WKWebView(frame: NSRect(x: 0, y: 0, width: 1240, height: 860), configuration: configuration)
        web.loadHTMLString(SystemDesignStoryPage.page(mapped, title: "View Counter", statement: "Count views.", at: page, thinking: thinking, still: true), baseURL: nil)
        for _ in 0 ..< 500 where web.isLoading { try await Task.sleep(for: .milliseconds(20)) }
        // The page's own message handler is the app's; here the script keeps what Expand would send.
        let script = "window.webkit = { messageHandlers: { expandFigure: { postMessage: (m) => { window.sent = m; } } } };\n" + SystemDesignStoryPage.script
        _ = try await web.callAsyncJavaScript(script + "\nreturn true;", contentWorld: .defaultClient)
        let said = try await web.callAsyncJavaScript("""
            const map = document.querySelector('section.sofar[data-stage]'), svg = map && map.querySelector('.sofar-fig svg');
            const frame = (text) => text.split(' ').map(Number);
            const ink = (el) => getComputedStyle(el).stroke;
            \(ask)
            """, contentWorld: .defaultClient)
        return try #require(said as? [String: Any])
    }

    @MainActor @Test("A step ends with the whole design so far, with what the step adds in the accent; Expand opens the same")
    func mapWhole() async throws {
        let got = try await Self.read(at: 2, """
            const view = svg.getAttribute('viewBox');
            map.querySelector('.big').click();
            const sent = new DOMParser().parseFromString(window.sent.svg, 'text/html').querySelector('svg');
            return { wide: frame(view)[2], same: sent.getAttribute('viewBox') === view, newer: map.querySelector('.sub').textContent,
                     lit: ink(svg.querySelector('g.fresh path[stroke="#2c2a33"]')), cross: ink(svg.querySelector('#struck')),
                     old: ink(svg.querySelector('g > path[stroke]')) };
            """)
        #expect(try #require(got["wide"] as? Double) > 1400)
        #expect(got["same"] as? Bool == true && got["newer"] as? String == "The parts in purple are new in this step.")
        #expect(got["lit"] as? String == "rgb(75, 68, 214)")
        #expect(got["cross"] as? String == "rgb(224, 49, 49)", "a cross stays red")
        #expect(got["old"] as? String == "rgb(44, 42, 51)")
    }

    @MainActor @Test("Nothing is marked where a step adds nothing", arguments: [1, 3])
    func mapUnmarked(page: Int) async throws {
        let got = try await Self.read(at: page, "return { wide: frame(svg.getAttribute('viewBox'))[2], fresh: svg.querySelectorAll('g.fresh').length };")
        #expect(got["fresh"] as? Int == 0)
        #expect(try #require(got["wide"] as? Double) > 1400)
    }

    @MainActor @Test("Under Think first a step's picture waits with its answer, and comes with Show the answer")
    func mapWaits() async throws {
        let got = try await Self.read(at: 2, thinking: true, """
            const before = map.getBoundingClientRect().height;
            document.querySelector('.reveal').click();
            return { before, after: map.getBoundingClientRect().height, drawn: !!map.querySelector('.sofar-fig svg') };
            """)
        #expect(got["before"] as? Double == 0)
        #expect(try #require(got["after"] as? Double) > 0 && got["drawn"] as? Bool == true)
    }

    @Test("What we're building ends with the steps; a step ends with its picture's place, before its exit question")
    func pageParts() {
        let scope = SystemDesignStory(wayIn: "grow-by-pressure", sections: [.init(id: "scope", kind: .scope, title: "What we're building", html: "<p>Build.</p>")] + Self.mapped.sections.dropFirst(),
                                      map: Self.mapped.map)
        let first = SystemDesignStoryPage.page(scope, title: "T", statement: "", at: 1, thinking: false, still: true)
        #expect(first.contains("<h4>The way through</h4>") && first.contains("<li><span>4</span>Across</li>"))
        let two = SystemDesignStoryPage.page(Self.mapped, title: "T", statement: "", at: 2, thinking: false, still: true)
        #expect(two.contains("data-stage=\"1\" data-owns=\"1\"><h4>The design after step 2</h4>"))
        #expect(!two.contains("aside class=\"rmap") && two.contains("<div class=\"story-map\" hidden>"))
    }
}
