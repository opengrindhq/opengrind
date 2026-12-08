import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// Whatever the candidate's code returns or prints, a test's result must reach the runner: a
/// result line it couldn't read used to vanish, and the run said "The runner failed".
@Suite("Reading results")
struct ResultReadingTests {
    private func read(_ line: String) -> HarnessRecord? {
        ResultsLog.record(from: Data(line.utf8), decoder: JSONDecoder())
    }

    private func read(bytes: [UInt8]) -> HarnessRecord? {
        ResultsLog.record(from: Data(bytes), decoder: JSONDecoder())
    }

    @Test func bytesThatAreNotUTF8BecomeReplacementCharacters() throws {
        // C++ output cut inside "→" (E2 86 92) at the capture limit, then a stray byte.
        let line = Array(#"{"event":"case","index":1,"ok":true,"actual":[0,1],"stdout":"ab"#.utf8) + [0xE2, 0x86]
            + Array(#"","truncated":true}"#.utf8)
        let record = try #require(read(bytes: line))
        #expect(record.index == 1 && record.ok == true)
        #expect(record.stdout == "ab\u{FFFD}")
        let stray = Array(#"{"event":"case","index":0,"ok":true,"actual":""#.utf8) + [0xC8] + Array(#""}"#.utf8)
        #expect(read(bytes: stray)?.actual == .string("\u{FFFD}"))
    }

    @Test func loneSurrogateEscapesBecomeReplacementCharacters() throws {
        // A reversed "a😀" from JavaScript or Java: the pair's halves in the wrong order.
        let record = try #require(read(#"{"event":"case","index":2,"ok":true,"actual":"\ude00\ud83da"}"#))
        #expect(record.actual == .string("\u{FFFD}\u{FFFD}a"))
        // A real pair and an escaped backslash before "ud800" are left alone.
        #expect(read(#"{"event":"case","index":0,"ok":true,"actual":"😀 \\ud800"}"#)?.actual == .string("😀 \\ud800"))
        #expect(ResultsLog.replacingLoneSurrogateEscapes(in: #""\\\ud800""#) == #""\\�""#)
    }

    @Test func aDeeplyNestedReturnedValueIsReadOnATaskSizedStack() async throws {
        // A parser returning 300 levels of nesting: the line is decoded where the runner decodes it.
        let depth = 300
        let value = String(repeating: "[", count: depth) + "1" + String(repeating: "]", count: depth)
        let line = Data(#"{"event":"case","index":4,"ok":true,"actual":\#(value),"stdout":""}"#.utf8)
        let record: HarnessRecord? = await withCheckedContinuation { continuation in
            let thread = Thread { continuation.resume(returning: ResultsLog.record(from: line, decoder: JSONDecoder())) }
            thread.stackSize = 512 << 10
            thread.start()
        }
        var expected = JSONValue.int(1)
        for _ in 0..<depth { expected = .array([expected]) }
        let read = try #require(record)
        #expect(read.ok == true && read.actual == expected)
    }

    @Test func aReturnedValueThatCantBeReadFailsOnlyItsTest() throws {
        // Past Double's range: JSONDecoder can't hold it.
        let huge = try #require(read(#"{"event":"case","index":3,"ok":true,"actual":2\#(String(repeating: "0", count: 320)),"stdout":""}"#))
        #expect(huge.event == .case && huge.index == 3 && huge.ok == false && huge.kind == "exception")
        #expect(huge.error?.hasPrefix("The runner couldn't read the returned value") == true, "\(huge.error ?? "nil")")
        // Nested past JSONDecoder's limit: the parser gives up before any key is read.
        let deep = String(repeating: "[", count: 600) + String(repeating: "]", count: 600)
        let nested = try #require(read(#"{"event":"case","index":4,"ok":true,"actual":\#(deep)}"#))
        #expect(nested.index == 4 && nested.ok == false)
        #expect(nested.error?.contains("nested") == true, "\(nested.error ?? "nil")")
        // Not a case record: nothing to attribute it to.
        #expect(read("not json") == nil)
    }

    // MARK: - End to end

    static let reverseText = makeDossier("reverse-text", function("reverse_text", [("s", "string")], returns: "string"))

    /// Reverses UTF-16 units (Java, JavaScript) or bytes (C++); Python reverses characters.
    static func naiveReverse(_ language: CodeLanguage) -> String {
        switch language {
        case .sql: ""
        case .python: "def reverse_text(s):\n    return s[::-1]\n"
        case .cpp: "class Solution {\npublic:\n    string reverseText(string s) { reverse(s.begin(), s.end()); return s; }\n};\n"
        case .java:
            """
            class Solution {
                public String reverseText(String s) {
                    StringBuilder out = new StringBuilder();
                    for (int i = s.length() - 1; i >= 0; i--) out.append(s.charAt(i));
                    return out.toString();
                }
            }
            """
        case .javascript: "function reverseText(s) {\n    return s.split('').reverse().join('');\n}\n"
        }
    }

    @Test(arguments: CodeLanguage.programming)
    func aBrokenStringIsAWrongAnswerNotARunnerFailure(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        let tests = [test("ascii", ["abc"], "cba"), test("emoji", ["a😀"], "😀a")]
        let result = await sharedRunner.run(code: Self.naiveReverse(language), language: language, dossier: Self.reverseText, tests: tests)
        #expect(result.cases.count == 2, "\(result.debugText)")
        #expect(result.cases.first?.passed == true, "\(result.debugText)")
        #expect(result.cases.allSatisfy { $0.error == nil }, "\(result.debugText)")
        if language == .python {
            #expect(result.status == .passed, "\(result.debugText)")
        } else {
            #expect(result.status == .failed, "\(result.debugText)")
            #expect(result.cases.last?.actual?.stringValue?.contains("\u{FFFD}") == true, "\(result.debugText)")
        }
    }

    @Test(arguments: CodeLanguage.programming)
    func outputCutInsideACharacterKeepsTheResult(_ language: CodeLanguage) async throws {
        try await requireInstalled(language)
        // "a" then 4-byte (2-unit) characters, so the 8192 cap lands inside one in C++, Java and JavaScript.
        let code = switch language {
        case .sql: ""
        case .python: "def reverse_text(s):\n    print('a' + '🔥' * 9000)\n    return s[::-1]\n"
        case .cpp: "class Solution {\npublic:\n    string reverseText(string s) {\n        cout << 'a';\n        for (int i = 0; i < 5000; i++) cout << \"🔥\";\n        reverse(s.begin(), s.end());\n        return s;\n    }\n};\n"
        case .java: "class Solution {\n    public String reverseText(String s) {\n        System.out.print(\"a\" + \"🔥\".repeat(5000));\n        return new StringBuilder(s).reverse().toString();\n    }\n}\n"
        case .javascript: "function reverseText(s) {\n    console.log('a' + '🔥'.repeat(5000));\n    return s.split('').reverse().join('');\n}\n"
        }
        let result = await sharedRunner.run(code: code, language: language, dossier: Self.reverseText, tests: [test("t", ["abc"], "cba"), test("u", ["xy"], "yx")])
        #expect(result.status == .passed, "\(result.debugText)")
        let stdout = try #require(result.cases.first?.stdout)
        #expect(stdout.hasPrefix("a🔥🔥") && stdout.hasSuffix("[output truncated]"), "\(stdout.suffix(40))")
        // Capped by characters (Python) or kept off a pair's halves (JavaScript), the cut is clean;
        // byte caps (C++, Java) leave one replacement character.
        if language == .python || language == .javascript { #expect(!stdout.contains("\u{FFFD}"), "\(stdout.suffix(40))") }
    }

    @Test func anInternalErrorSaysWhatItWas() async throws {
        try await requireInstalled(.python)
        let result = await sharedRunner.run(code: TwoSumCode.correct(.python), language: .python, dossier: twoSum,
                                            tests: [test("one-argument", [[2, 7]], [0, 1])])
        #expect(result.status == .internalError, "\(result.debugText)")
        #expect(result.message == "test has 1 arguments but the signature has 2", "\(result.debugText)")
    }

    // MARK: - Python specifics

    /// Climbing stairs with the "modulo 10^9 + 7" forgotten: a wrong answer that grows huge.
    static let climbStairs = makeDossier("climb-stairs", function("count_ways", [("n", "int")], returns: "int"))

    @Test func pythonIntegersOfAnySizeAreWrongAnswers() async throws {
        try await requireInstalled(.python)
        let code = "def count_ways(n):\n    a, b = 1, 1\n    for _ in range(n):\n        a, b = b, a + b\n    return a\n"
        let tests = [
            test("small", [10], 89),
            test("209-digits", [1000], 107_579_939),  // fits a double
            test("1463-digits", [7000], 663_811_256),  // past a double: JSONDecoder couldn't read it
            test("6270-digits", [30000], 992_473_682),  // past Python's 4300-digit str() limit
        ]
        let result = await sharedRunner.run(code: code, language: .python, dossier: Self.climbStairs, tests: tests)
        #expect(result.status == .failed, "\(result.debugText)")
        try #require(result.cases.count == 4, "\(result.debugText)")
        #expect(result.cases.map(\.passed) == [true, false, false, false], "\(result.debugText)")
        #expect(result.cases.allSatisfy { $0.error == nil }, "\(result.debugText)")
        #expect(result.cases[1].actual?.doubleValue.map { $0 > 1e208 } == true)
        #expect(result.cases[2].actual == "<an integer with 1463 digits>")
        #expect(result.cases[3].actual?.stringValue?.hasSuffix(" digits>") == true)
    }

    @Test func pythonPrintingALoneSurrogateKeepsTheRun() async throws {
        try await requireInstalled(.python)
        let code = "def count_ways(n):\n    print('\\ud800', chr(0xDC00))\n    return n\n"
        let result = await sharedRunner.run(code: code, language: .python, dossier: Self.climbStairs, tests: [test("a", [1], 1), test("b", [2], 2)])
        #expect(result.status == .passed, "\(result.debugText)")
        #expect(result.cases.first?.stdout == "\u{FFFD} \u{FFFD}\n")
    }

    @Test func pythonStdoutBufferIsCapturedLikePrint() async throws {
        try await requireInstalled(.python)
        let code = """
        import sys
        out = sys.stdout.buffer
        def count_ways(n):
            out.write(b"debug \\xe2\\x86")
            sys.stdout.buffer.write(b"\\x92 " + sys.stdout.encoding.encode() + b"\\n")
            sys.stdout.buffer.flush()
            return n
        """
        let result = await sharedRunner.run(code: code, language: .python, dossier: Self.climbStairs, tests: [test("a", [1], 1), test("b", [2], 2)])
        #expect(result.status == .passed, "\(result.debugText)")
        // The character split across two writes comes out whole.
        #expect(result.cases.map(\.stdout) == ["debug → utf-8\n", "debug → utf-8\n"], "\(result.debugText)")
    }

    // MARK: - Java specifics

    @Test func javaNestedListNodeLeavesTheHarnessItsOwn() async throws {
        try await requireInstalled(.java)
        let code = """
        class LRUCache {
            class ListNode {
                int key, val;
                ListNode prev, next;
                ListNode(int key, int val) { this.key = key; this.val = val; }
            }
            private final int capacity;
            private final Map<Integer, ListNode> nodes = new HashMap<>();
            private final ListNode head = new ListNode(0, 0), tail = new ListNode(0, 0);
            public LRUCache(int capacity) { this.capacity = capacity; head.next = tail; tail.prev = head; }
            private void unlink(ListNode n) { n.prev.next = n.next; n.next.prev = n.prev; }
            private void front(ListNode n) { n.next = head.next; n.prev = head; head.next.prev = n; head.next = n; }
            public int get(int key) {
                ListNode n = nodes.get(key);
                if (n == null) return -1;
                unlink(n); front(n);
                return n.val;
            }
            public void put(int key, int value) {
                ListNode n = nodes.get(key);
                if (n != null) { n.val = value; unlink(n); front(n); return; }
                if (nodes.size() == capacity) { ListNode last = tail.prev; unlink(last); nodes.remove(last.key); }
                n = new ListNode(key, value); nodes.put(key, n); front(n);
            }
        }
        """
        let signature = Signature.design(DesignSignature(
            className: "LRUCache", constructor: [Param(name: "capacity", type: .int)],
            methods: [.init(name: "get", params: [Param(name: "key", type: .int)], returns: .int),
                      .init(name: "put", params: [Param(name: "key", type: .int), Param(name: "value", type: .int)], returns: .void)]))
        let ops: JSONValue = ["LRUCache", "put", "put", "get", "put", "get", "put", "get", "get", "get"]
        let args: JSONValue = [[2], [1, 1], [2, 2], [1], [3, 3], [2], [4, 4], [1], [3], [4]]
        let expected: JSONValue = [nil, nil, nil, 1, nil, -1, nil, -1, 3, 4]
        let result = await sharedRunner.run(code: code, language: .java, dossier: makeDossier("lru", signature),
                                            tests: [test("example", [ops, args], expected)])
        #expect(result.status == .passed, "\(result.debugText)")
    }
}
