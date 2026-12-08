import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The pieces of a framework run that read what the tools write.
@Suite struct FrameworkRunTests {
    @Test func readsJavacErrors() {
        let log = """
        src/main/java/sample/Book.java:12: error: cannot find symbol
            return titel;
                   ^
          symbol:   variable titel
        src/test/java/sample/BookTest.java:3: error: ';' expected
        Note: some input files use unchecked operations.
        2 errors
        """
        #expect(FrameworkRun.javacErrors(log) == [
            .init(file: "src/main/java/sample/Book.java", line: 12, message: "cannot find symbol"),
            .init(file: "src/test/java/sample/BookTest.java", line: 3, message: "';' expected"),
        ])
    }

    @Test func readsJUnitsReport() {
        let xml = """
        <?xml version="1.0" encoding="UTF-8"?>
        <testsuite name="JUnit Jupiter" tests="3">
        <testcase name="listsBooks()" classname="sample.BookTest" time="0.25"/>
        <testcase name="rejectsEmpty()" classname="sample.BookTest" time="0.012">
        <failure message="Status expected:&lt;422&gt; but was:&lt;400&gt;" type="java.lang.AssertionError">java.lang.AssertionError: Status expected:&lt;422&gt; but was:&lt;400&gt;
        \tat org.springframework.test.util.AssertionErrors.fail(AssertionErrors.java:61)
        \tat sample.BookTest.rejectsEmpty(BookTest.java:47)
        </failure>
        </testcase>
        <testcase name="later()" classname="sample.BookTest" time="0"><skipped message="not yet"/></testcase>
        </testsuite>
        """
        let tests = FrameworkRun.junitTests(xml: Data(xml.utf8), files: ["src/test/java/sample/BookTest.java", "src/main/java/sample/Book.java"])
        #expect(tests == [
            .init(id: "BookTest.listsBooks", passed: true, ms: 250),
            .init(id: "BookTest.rejectsEmpty", passed: false, message: "AssertionError: Status expected:<422> but was:<400>",
                  file: "src/test/java/sample/BookTest.java", line: 47, ms: 12),
            .init(id: "BookTest.later", passed: true, message: "Skipped: not yet", ms: 0),
        ])
    }

    @Test func readsEachTestsOutputFromJUnitsReport() {
        let xml = """
        <?xml version="1.0" encoding="UTF-8"?>
        <testsuite name="JUnit Jupiter" tests="2">
        <testcase name="listsBooks()" classname="sample.BookTest" time="0.25">
        <system-out><![CDATA[
        unique-id: [engine:junit-jupiter]/[class:sample.BookTest]/[method:listsBooks()]
        display-name: listsBooks()
        ]]></system-out>
        <system-out><![CDATA[
        listing 2 books
        ]]></system-out>
        <system-err><![CDATA[
        WARNING: sun.misc.Unsafe::objectFieldOffset has been called by a library
        to stderr
        ]]></system-err>
        </testcase>
        <testcase name="quiet()" classname="sample.BookTest" time="0.01">
        <system-out><![CDATA[
        unique-id: [engine:junit-jupiter]/[class:sample.BookTest]/[method:quiet()]
        display-name: quiet()
        ]]></system-out>
        </testcase>
        </testsuite>
        """
        let tests = FrameworkRun.junitTests(xml: Data(xml.utf8), files: [])
        #expect(tests.map(\.output) == ["listing 2 books\nto stderr", nil])
    }

    @Test func leavesOutTheRuntimesOwnLines() {
        let java = """
        WARNING: Final field allParameters in class org.junit.platform.console.options.MainCommand has been mutated reflectively
        13:05:37.775 [main] INFO org.springframework.test.context.support.AnnotationConfigContextLoaderUtils -- Could not detect default configuration
        13:05:37.811 [Test worker] INFO org.springframework.boot.test.context.SpringBootTestContextBootstrapper -- Found @SpringBootConfiguration
        OpenJDK 64-Bit Server VM warning: Sharing is only supported for boot loader classes because bootstrap classpath has been appended
        listing books
        WARNING: my own warning
        Failures (1):
          JUnit Jupiter:BookTest:rejectsEmpty()
        Test run finished after 1588 ms
        [         4 tests found           ]
        """
        #expect(FrameworkRun.withoutNoise(java, language: .java) == "listing books\nWARNING: my own warning")
        let python = "System check identified no issues (0 silenced).\nlisting 2"
        #expect(FrameworkRun.withoutNoise(python, language: .python) == "listing 2")
        let node = "(node:42) ExperimentalWarning: something new\n(Use `node --trace-warnings ...` to show where the warning was created)\nlisting 2"
        #expect(FrameworkRun.withoutNoise(node, language: .javascript) == "listing 2")
    }

    @Test func collapsesMockMvcsDumpToItsResponse() {
        let body = String(repeating: "x", count: 320)
        let dump = """
        book: doctor 1

        MockHttpServletRequest:
              HTTP Method = POST
                     Body = {"secret":"request"}

        MockHttpServletResponse:
                   Status = 409
                  Headers = [Content-Type:"application/json"]
                     Body = \(body)
                  Cookies = []
        after
        """
        #expect(FrameworkRun.withoutNoise(dump, language: .java)
            == "book: doctor 1\n\nMockMvc response: status 409, body \(String(repeating: "x", count: 300))…\nafter")
    }

    @Test func cutsLongOutputAndSaysHowMuch() {
        #expect(FrameworkRun.cut("\n\n  \n", lines: 5, bytes: 100) == nil)
        #expect(FrameworkRun.cut("\none\ntwo\n\n", lines: 5, bytes: 100) == "one\ntwo")
        let many = (1...10).map { "line \($0)" }.joined(separator: "\n")
        #expect(FrameworkRun.cut(many, lines: 3, bytes: 1000) == "line 1\nline 2\nline 3\n[… 7 more lines not shown]")
        #expect(FrameworkRun.cut("abcdefghij\nk", lines: 10, bytes: 6) == "abcde…\n[… 2 more lines not shown]")
        #expect(FrameworkRun.cut("abc\ndefghij", lines: 10, bytes: 6) == "abc\nd…\n[… 1 more line not shown]")
    }

    @Test func namesTheProjectsPackagesForItsLogging() {
        let files = ["src/main/java/com/clinic/web/BookingController.java": "", "src/main/java/com/clinic/App.java": "",
                     "src/main/java/sample/A.java": "", "src/test/java/org/x/T.java": "", "src/main/java/Top.java": ""]
        #expect(FrameworkRun.projectPackages(files: files) == ["com.clinic", "sample"])
    }

    @Test func aFailuresMessageEndsWithItsRootCause() {
        let trace = """
        java.lang.IllegalStateException: Failed to load ApplicationContext for [a very long description]
        \tat org.springframework.test.context.cache.DefaultCacheAwareContextLoaderDelegate.loadContext(X.java:1)
        Caused by: org.springframework.beans.factory.BeanCreationException: Error creating bean
        Caused by: org.h2.jdbc.JdbcSQLSyntaxErrorException: Table "BOOK" not found
        Caused by: [CIRCULAR REFERENCE: something]
        """
        let message = FrameworkRun.javaFailureMessage(
            type: "java.lang.IllegalStateException", message: "Failed to load ApplicationContext for [a very long description]\nmore", trace: trace)
        #expect(message == "IllegalStateException: Failed to load ApplicationContext for [a very long description]\n"
            + "Caused by: org.h2.jdbc.JdbcSQLSyntaxErrorException: Table \"BOOK\" not found")
    }

    @Test func findsTheFirstProjectFrame() {
        let trace = """
        \tat java.base/java.util.Objects.requireNonNull(Objects.java:259)
        \tat sample.service.Booking$Inner.book(Booking.java:42)
        \tat sample.BookTest.books(BookTest.java:9)
        """
        let place = FrameworkRun.javaPlace(trace: trace, files: ["src/main/java/sample/service/Booking.java", "src/test/java/sample/BookTest.java"])
        #expect(place?.file == "src/main/java/sample/service/Booking.java")
        #expect(place?.line == 42)
        #expect(FrameworkRun.javaPlace(trace: "\tat java.base/java.util.Objects.requireNonNull(Objects.java:259)", files: ["a.java"]) == nil)
    }

    @Test func namesTestsAsTheirRunnersDo() {
        #expect(FrameworkRun.javaClass(testFile: "src/test/java/com/clinic/BookingTest.java") == "com.clinic.BookingTest")
        #expect(FrameworkRun.pythonLabel("books/tests/test_api.py") == "books.tests.test_api")
        #expect(FrameworkRun.argfileLine(#"C:\Users\a b\x.jar"#) == #""C:\\Users\\a b\\x.jar""#)
    }

    @Test func refusesAProjectOverTheAppRules() {
        let ok = ["src/app.js": "x", "test/a.test.js": "y"]
        #expect(FrameworkRun.projectProblem(files: ok, tests: ["test/a.test.js"]) == nil)
        #expect(FrameworkRun.projectProblem(files: ok, tests: ["test/b.test.js"]) != nil)
        #expect(FrameworkRun.projectProblem(files: ok, tests: []) != nil)
        #expect(FrameworkRun.projectProblem(files: ok.merging(["node_modules/x/index.js": ""]) { a, _ in a }, tests: ["test/a.test.js"]) != nil)
        let many = Dictionary(uniqueKeysWithValues: (0...FrameworkRun.maxFiles).map { ("f\($0).js", "") })
        #expect(FrameworkRun.projectProblem(files: many, tests: ["f0.js"]) != nil)
        let deep = (0...FrameworkRun.maxDepth).map { "d\($0)" }.joined(separator: "/") + "/a.js"
        #expect(FrameworkRun.projectProblem(files: [deep: ""], tests: [deep]) != nil)
        #expect(FrameworkRun.projectProblem(files: ["big.js": String(repeating: "x", count: FrameworkRun.maxBytes + 1)], tests: ["big.js"]) != nil)
    }

    @Test func aRunThatWroteNothingSaysWhy() {
        let limits = Stack.Limits(compileMs: 1000, runMs: 60_000, memoryMB: 512)
        #expect(FrameworkRun.ending(.killed(.timeout), log: "", limits: limits, what: FrameworkRun.testing).outcome == .timedOut)
        #expect(FrameworkRun.ending(.killed(.memory(bytes: 600 << 20)), log: "", limits: limits, what: FrameworkRun.testing).outcome == .outOfMemory)
        #expect(FrameworkRun.ending(.finished(.exited(3)), log: "java.lang.OutOfMemoryError: Java heap space", limits: limits,
                                    what: FrameworkRun.testing).outcome == .outOfMemory)
        let crash = FrameworkRun.ending(.finished(.exited(1)), log: "Error: boom", limits: limits, what: FrameworkRun.testing)
        #expect(crash.outcome == .crashed)
        #expect(crash.message?.contains("boom") == true)
    }
}
