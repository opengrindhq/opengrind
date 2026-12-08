import Foundation
import Testing
@testable import OpenGrindApp

/// Solution code in the editor's colours: each language's words marked, text escaped, and no mark across a line end.
@Suite struct CodeColoursTests {
    static func has(_ html: String, _ kind: String, _ text: String) -> Bool { html.contains("<span class=\"tok-\(kind)\">\(text)</span>") }

    @Test func pythonWords() {
        let html = CodeColours.html("def go(x):\n    if x is None:  # why\n        return f\"a{x}\" + 'it\\'s' + 4.5\n", language: "python")
        #expect(Self.has(html, "k", "def") && Self.has(html, "f", "go") && Self.has(html, "k", "if") && Self.has(html, "k", "None"))
        #expect(Self.has(html, "c", "# why") && Self.has(html, "n", "4.5"))
        #expect(Self.has(html, "s", "f&quot;a{x}&quot;".replacingOccurrences(of: "&quot;", with: "\"")))
        #expect(Self.has(html, "s", "'it\\'s'"))
        #expect(CodeColours.html("x", language: "py") == "x")
    }

    @Test func aTripleQuotedStringNeverCrossesALineEnd() {
        let html = CodeColours.html("a = \"\"\"one\n   two\nthree\"\"\"\nb = 1", language: "python")
        for line in html.components(separatedBy: "\n") {
            #expect(line.components(separatedBy: "<span").count == line.components(separatedBy: "</span>").count, "\(line)")
        }
        #expect(html.contains("\n   <span class=\"tok-s\">two</span>\n"), "the indent stays outside the mark")
        #expect(Self.has(html, "s", "\"\"\"one") && Self.has(html, "s", "three\"\"\""))
    }

    @Test func pythonDecoratorAndPrefixes() {
        let html = CodeColours.html("@cache\ndef f(): return rb'a' + 1", language: "python")
        #expect(Self.has(html, "p", "@cache") && Self.has(html, "s", "rb'a'"))
    }

    @Test func javaWords() {
        let html = CodeColours.html("@Override\npublic int get(List<Integer> xs) { // note\n  String s = \"a\\\"b\"; char c = 'x'; return 10L; }", language: "java")
        #expect(Self.has(html, "p", "@Override") && Self.has(html, "k", "public") && Self.has(html, "k", "int") && Self.has(html, "f", "get"))
        #expect(html.contains("<span class=\"tok-t\">List</span>&lt;<span class=\"tok-t\">Integer</span>&gt;"))
        #expect(Self.has(html, "c", "// note") && Self.has(html, "s", "\"a\\\"b\"") && Self.has(html, "s", "'x'") && Self.has(html, "n", "10L"))
    }

    @Test func cppIncludeAndTypes() {
        let html = CodeColours.html("#include <vector>\nint main() {\n  /* a\n b */ std::vector<int> v; return 0x1F; }", language: "cpp")
        #expect(Self.has(html, "p", "#include &lt;vector&gt;"))
        #expect(Self.has(html, "f", "main") && Self.has(html, "t", "vector") && Self.has(html, "n", "0x1F"))
        #expect(Self.has(html, "c", "/* a") && Self.has(html, "c", "b */"))
        #expect(CodeColours.html("x", language: "c++") == "x" && CodeColours.knows("hpp"))
    }

    @Test func javascriptTemplateAndFunction() {
        let html = CodeColours.html("function add(a, b) {\n  return `sum ${a +\n b}`; // done\n}", language: "js")
        #expect(Self.has(html, "k", "function") && Self.has(html, "f", "add") && Self.has(html, "k", "return"))
        #expect(Self.has(html, "s", "`sum ${a +") && Self.has(html, "s", "b}`") && Self.has(html, "c", "// done"))
        #expect(CodeColours.knows("ts"))
    }

    @Test func textIsEscapedAndUnknownIsPlain() {
        #expect(CodeColours.html("if (a < b && c > d)", language: "java").contains("a &lt; b &amp;&amp; c &gt; d"))
        #expect(CodeColours.html("a < b & \"c\"", language: "brainfuck") == "a &lt; b &amp; \"c\"")
        #expect(!CodeColours.knows("brainfuck"))
    }

    @Test func sqlIsTheSQLColouring() {
        let sql = "SELECT 1 -- hi\nFROM t"
        #expect(CodeColours.html(sql, language: "sql") == SQLStatementHTML.highlighted(sql))
    }

    @Test func markdownColoursEveryKnownLanguage() {
        #expect(MarkdownHTML.render("```python\ndef f(): pass\n```").contains("<span class=\"tok-k\">def</span>"))
        #expect(MarkdownHTML.render("```text\ndef f(): pass\n```").contains("tok-") == false)
    }

    @Test func coloredCodeStillWrapsOneSpanPerLine() {
        let colored = CodeColours.html("def f(x):\n    s = \"\"\"a b\n    c d\"\"\"\n\n    return x - len(s) or 1", language: "python")
        let wrapped = BuildChapterPage.wrapCode("<pre class=\"code\" data-lang=\"python\"><code>\(colored)</code></pre>")
        func visible(_ html: String) -> String { html.replacingOccurrences(of: #"<[^>]+>"#, with: "", options: .regularExpression) }
        let lines = wrapped.components(separatedBy: "<span class=\"ln\"").dropFirst()
        #expect(lines.count == 5)
        let expected = visible(colored).components(separatedBy: "\n").map { $0.isEmpty ? " " : $0 }.joined()
        #expect(visible(wrapped) == expected)
        #expect(wrapped.components(separatedBy: "<span").count == wrapped.components(separatedBy: "</span>").count)
        #expect(!wrapped.contains("\u{E000}"))
    }

    @Test func theChapterColoursItsCodeByTheBlocksOwnLanguage() {
        let html = BuildChapterPage.colourCode(#"<pre class="code" data-lang="java"><code>int a = 1 &lt; 2;</code></pre><pre class="code" data-lang="python"><code><b>x</b></code></pre>"#, language: "python")
        #expect(html.contains("<span class=\"tok-k\">int</span> a = <span class=\"tok-n\">1</span> &lt; <span class=\"tok-n\">2</span>;"))
        #expect(html.contains("<code><b>x</b></code>"))
    }
}
