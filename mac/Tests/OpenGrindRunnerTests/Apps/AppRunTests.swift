import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

/// The sample apps in `shared/fixtures/apps`, run by the real frameworks in the real sandbox. Each has four tests, one failing on
/// purpose. The packages are kept where jobs/verify/apps_run.py keeps them (`~/.cache/opengrind-packages`, or `OPENGRIND_PACKAGES`),
/// so they are downloaded once per Mac; a test skips, with the reason, when the runtime is missing or the download fails.
@Suite(.serialized) struct AppRunTests {
    static let packages = PackageStore(root: URL(fileURLWithPath: ProcessInfo.processInfo.environment["OPENGRIND_PACKAGES"]
        ?? FileManager.default.homeDirectoryForCurrentUser.appending(path: ".cache/opengrind-packages").path))

    /// `OPENGRIND_KEEP_RUNS=<folder>` keeps each run's folder there, to read its `.opengrind/run.log`.
    static var runner: LocalCodeRunner {
        guard let keep = ProcessInfo.processInfo.environment["OPENGRIND_KEEP_RUNS"], !keep.isEmpty else { return sharedRunner }
        return LocalCodeRunner(configuration: .forTests(workDirectory: URL(fileURLWithPath: keep), keepWorkDirectories: true))
    }

    static let samples = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        .deletingLastPathComponent().deletingLastPathComponent().appending(path: "shared/fixtures/apps")

    /// A sample app's files, path to text.
    static func sample(_ stack: String) throws -> [String: String] {
        let root = samples.appending(path: stack)
        var files: [String: String] = [:]
        let walker = FileManager.default.enumerator(atPath: root.path)
        while let relative = walker?.nextObject() as? String {
            var isFolder: ObjCBool = false
            FileManager.default.fileExists(atPath: root.appending(path: relative).path, isDirectory: &isFolder)
            if !isFolder.boolValue { files[relative] = try String(contentsOf: root.appending(path: relative), encoding: .utf8) }
        }
        return files
    }

    /// Runs, after making sure the runtime and packages are here (skipping otherwise).
    static func run(_ stackID: String, _ files: [String: String], tests: [String], limits: Stack.Limits? = nil) async throws -> AppReport {
        var stack = try #require(Stacks.named(stackID))
        if let limits { stack.limits = limits }
        try await requireInstalled(stack.language)
        do {
            _ = try await packages.provide(stack)
        } catch {
            if TestInputs.noSkips { throw error }
            try Test.cancel("\(stack.name)'s packages couldn't be downloaded: \(error)")
        }
        let report = await runner.run(app: files, stack: stack, tests: tests, packages: packages)
        let times = "compile \(Int(report.compileMs)) ms, run \(Int(report.runMs)) ms"
        FileHandle.standardError.write(Data("\(stack.name) sample: \(times), \(report.tests.filter(\.passed).count)/\(report.tests.count) passed\n".utf8))
        return report
    }

    /// Three tests pass, and the one that fails on purpose says why and where.
    static func expectSampleResults(_ report: AppReport, failing: String, file: String, line: Int, message: String) {
        #expect(report.outcome == .finished, "\(report.message ?? "")")
        #expect(report.compiled)
        #expect(report.tests.count == 4)
        #expect(report.tests.filter(\.passed).count == 3, "\(report.tests)")
        let failed = report.tests.first { !$0.passed }
        #expect(failed?.id == failing)
        #expect(failed?.file == file)
        #expect(failed?.line == line)
        #expect(failed?.message?.contains(message) == true, "\(failed?.message ?? "")")
    }

    // MARK: Spring Boot

    static let springTest = "src/test/java/sample/BookControllerTest.java"

    @Test func springBootSample() async throws {
        let report = try await Self.run("spring-boot", Self.sample("spring-boot"), tests: [Self.springTest])
        Self.expectSampleResults(report, failing: "BookControllerTest.rejectsABookWithNoTitle", file: Self.springTest, line: 47,
                                 message: "Status expected:<422> but was:<400>")
    }

    @Test func springBootCompileError() async throws {
        var files = try Self.sample("spring-boot")
        let controller = "src/main/java/sample/BookController.java"
        files[controller] = files[controller]?.replacingOccurrences(of: "return books.findAll();", with: "return books.findEverything();")
        let report = try await Self.run("spring-boot", files, tests: [Self.springTest])
        #expect(!report.compiled)
        #expect(report.tests.isEmpty)
        #expect(report.compileErrors.first?.file == controller)
        #expect(report.compileErrors.first?.line == 23)
    }

    /// What the code prints and logs comes back with the test that ran it, and in the run's whole output, without the JVM's and
    /// Spring's own lines.
    @Test func springBootPrintedOutput() async throws {
        var files = try Self.sample("spring-boot")
        let controller = "src/main/java/sample/BookController.java"
        files[controller] = files[controller]?.replacingOccurrences(of: "return books.findAll();", with: """
        System.out.println("listing " + books.count() + " books");
                System.err.println("to stderr");
                org.slf4j.LoggerFactory.getLogger(BookController.class).info("listed at info");
                return books.findAll();
        """)
        let report = try await Self.run("spring-boot", files, tests: [Self.springTest])
        let listed = try #require(report.tests.first { $0.id == "BookControllerTest.listsTheSeededBooks" })
        let output = try #require(listed.output)
        #expect(output.contains("listing 2 books"), "\(output)")
        #expect(output.contains("to stderr"))
        #expect(output.contains("listed at info"), "the project's own logging is at INFO")
        #expect(report.tests.first { $0.id == "BookControllerTest.missingBookIs404" }?.output == nil)
        let whole = try #require(report.output)
        #expect(whole.contains("listing 2 books"))
        for noise in ["sun.misc.Unsafe", "VM warning", "Test run finished", "tests successful", "INFO org.springframework", "Started "] {
            #expect(!whole.contains(noise), "\(noise) in \(whole)")
        }
    }

    // MARK: Django

    static let djangoTest = "books/tests/test_books.py"

    @Test func djangoSample() async throws {
        let report = try await Self.run("django", Self.sample("django"), tests: [Self.djangoTest])
        Self.expectSampleResults(report, failing: "BookTests.test_rejects_a_book_with_no_title", file: Self.djangoTest, line: 27,
                                 message: "400 != 422")
    }

    @Test func djangoSyntaxError() async throws {
        var files = try Self.sample("django")
        files["books/views.py"] = files["books/views.py"]?.replacingOccurrences(of: "def book(request, book_id):", with: "def book(request, book_id)")
        let report = try await Self.run("django", files, tests: [Self.djangoTest])
        #expect(!report.compiled)
        #expect(report.compileErrors.first?.file == "books/views.py")
        #expect(report.compileErrors.first?.line == 21)
    }

    @Test func djangoPrintedOutput() async throws {
        var files = try Self.sample("django")
        files["books/views.py"] = files["books/views.py"].map {
            "import logging\nimport sys\n" + $0.replacingOccurrences(of: "    return JsonResponse([b.as_json()", with: """
                print("listing", Book.objects.count(), "books")
                print("to stderr", file=sys.stderr)
                logging.getLogger(__name__).warning("listed at warning")
                return JsonResponse([b.as_json()
            """)
        }
        let report = try await Self.run("django", files, tests: [Self.djangoTest])
        let listed = try #require(report.tests.first { $0.id == "BookTests.test_lists_the_seeded_books" })
        let output = try #require(listed.output)
        #expect(output.contains("listing 2 books"), "\(output)")
        #expect(output.contains("to stderr"))
        #expect(output.contains("listed at warning"))
        #expect(report.tests.first { $0.id == "BookTests.test_missing_book_is_404" }?.output == nil)
        let whole = try #require(report.output)
        #expect(whole.contains("listing 2 books"))
        #expect(!whole.contains("Ran 4 tests"), "unittest's own summary isn't the app's output")
    }

    // MARK: Express

    static let expressTest = "test/books.test.js"

    @Test func expressSample() async throws {
        let report = try await Self.run("express", Self.sample("express"), tests: [Self.expressTest])
        Self.expectSampleResults(report, failing: "books > rejects a book with no title", file: Self.expressTest, line: 27, message: "400 !== 422")
    }

    @Test func expressPrintedOutput() async throws {
        var files = try Self.sample("express")
        files["src/app.js"] = files["src/app.js"]?.replacingOccurrences(of: "  res.json(store.all());", with: """
          console.log('listing', store.all().length, 'books');
          console.error('to stderr');
          res.json(store.all());
        """)
        files["test/books.test.js"] = (files["test/books.test.js"] ?? "") + """

            console.log('loaded the tests');
            describe('other', { concurrency: 2 }, () => {
              it('lists the seeded books', async () => { await new Promise((r) => setTimeout(r, 30)); console.log('late from other'); });
              it('runs beside it', async () => { console.log('beside'); await new Promise((r) => setTimeout(r, 60)); });
            });

            """
        let report = try await Self.run("express", files, tests: [Self.expressTest])
        let listed = try #require(report.tests.first { $0.id == "books > lists the seeded books" })
        let output = try #require(listed.output)
        #expect(output.contains("listing 2 books"), "\(output)")
        #expect(output.contains("to stderr"))
        #expect(report.tests.first { $0.id == "books > returns 404 for a missing book" }?.output == nil)
        #expect(!output.contains("late from other"), "a test of the same name in another suite keeps its own output")
        #expect(report.tests.first { $0.id == "other > lists the seeded books" }?.output == "late from other")
        #expect(report.tests.first { $0.id == "other > runs beside it" }?.output == "beside", "tests that run at once keep their own")
        let whole = try #require(report.output)
        #expect(whole.contains("loaded the tests"), "output outside a test is the run's")
        #expect(whole.contains("listing 2 books"))
    }

    @Test func expressLoadError() async throws {
        var files = try Self.sample("express")
        files["src/store.js"] = files["src/store.js"]?.replacingOccurrences(of: "exports.all = () => books.slice();", with: "exports.all = () => books.slice(;")
        let report = try await Self.run("express", files, tests: [Self.expressTest])
        #expect(!report.compiled)
        #expect(report.compileErrors.first?.file == "src/store.js")
        #expect(report.compileErrors.first?.line == 7)
    }

    @Test func expressRunThatNeverEndsIsStopped() async throws {
        var files = try Self.sample("express")
        files["test/books.test.js"] = (files["test/books.test.js"] ?? "") + "\nit('spins', () => { for (;;) {} });\n"
        let limits = Stack.Limits(compileMs: 0, runMs: 3000, memoryMB: 768)
        let report = try await Self.run("express", files, tests: [Self.expressTest], limits: limits)
        #expect(report.outcome == .timedOut)
    }

    /// The sandbox: a test that reaches for the network fails.
    @Test func expressSandboxHasNoNetwork() async throws {
        try await Self.expectSandboxTest("""
        // 192.0.2.1 is an address for documentation, routed nowhere: outside a sandbox the attempt waits; inside one it is refused at once.
        it('cannot connect out', async () => {
          const net = require('node:net');
          const outcome = await new Promise((resolve) => {
            const socket = net.connect(80, '192.0.2.1');
            socket.once('error', (error) => resolve('refused: ' + error.code));
            socket.once('connect', () => { socket.destroy(); resolve('connected'); });
            setTimeout(() => { socket.destroy(); resolve('waited'); }, 3000);
          });
          assert.match(outcome, /^refused/);
        });
        """)
    }

    /// The sandbox: a run can't start a process. On Windows the job's one-process limit leaves Node waiting on the child it asked
    /// for, so the run is stopped at its limit instead; either way nothing ran.
    @Test func expressSandboxStartsNoProcess() async throws {
        try await Self.expectSandboxTest("""
        it('cannot start a process', async () => {
          const { spawn } = require('node:child_process');
          const outcome = await new Promise((resolve) => {
            let child;
            try {
              child = spawn(process.platform === 'win32' ? 'C:\\\\Windows\\\\System32\\\\whoami.exe' : '/bin/echo', ['hi']);
            } catch (error) {
              resolve('refused: ' + error.code);
              return;
            }
            child.once('error', (error) => resolve('refused: ' + error.code));
            child.once('exit', (code) => resolve('ran: ' + code));
            setTimeout(() => resolve('waited'), 3000);
          });
          assert.doesNotMatch(outcome, /^ran: 0/);
        });
        """, mayTimeOut: true)
    }

    static func expectSandboxTest(_ body: String, mayTimeOut: Bool = false) async throws {
        var files = try sample("express")
        files["test/sandbox.test.js"] = "const { it } = require('node:test');\nconst assert = require('node:assert/strict');\n" + body + "\n"
        let limits = Stack.Limits(compileMs: 0, runMs: 10_000, memoryMB: 768)
        let report = try await run("express", files, tests: ["test/sandbox.test.js"], limits: limits)
        if mayTimeOut, report.outcome == .timedOut { return }
        #expect(report.outcome == .finished, "\(report.message ?? "")")
        #expect(report.tests.count == 1)
        #expect(report.tests.allSatisfy { $0.passed }, "\(report.tests)")
    }

    /// Any app project through the app's own runner: `OPENGRIND_APP_PROJECT=<folder> OPENGRIND_APP_STACK=spring-boot` runs every test
    /// file in it (`src/test/java/**/*.java`, `test_*.py` anywhere under a `tests` folder, or `**/tests.py`, `**/*.test.js`). Not set, it does nothing.
    @Test func anAppProjectFromTheEnvironment() async throws {
        let environment = ProcessInfo.processInfo.environment
        guard let folder = environment["OPENGRIND_APP_PROJECT"], let stackID = environment["OPENGRIND_APP_STACK"] else { return }
        let root = URL(fileURLWithPath: folder)
        var files: [String: String] = [:]
        let walker = FileManager.default.enumerator(atPath: root.path)
        while let relative = walker?.nextObject() as? String {
            var isFolder: ObjCBool = false
            FileManager.default.fileExists(atPath: root.appending(path: relative).path, isDirectory: &isFolder)
            if !isFolder.boolValue, let text = try? String(contentsOf: root.appending(path: relative), encoding: .utf8) { files[relative] = text }
        }
        let tests = files.keys.filter { path in
            (path.hasPrefix("src/test/java/") && path.hasSuffix(".java"))
                || (path.hasSuffix(".py") && ((path.contains("/tests/") && path.split(separator: "/").last?.hasPrefix("test_") == true)
                    || path.hasSuffix("/tests.py")))
                || path.hasSuffix(".test.js")
        }.sorted()
        let report = try await Self.run(stackID, files, tests: tests)
        for test in report.tests {
            FileHandle.standardError.write(Data("  \(test.passed ? "pass" : "FAIL") \(test.id) \(test.message ?? "")\n".utf8))
            if let output = test.output { FileHandle.standardError.write(Data("    | \(output.replacingOccurrences(of: "\n", with: "\n    | "))\n".utf8)) }
        }
        FileHandle.standardError.write(Data("  the run's output: \(report.output?.split(separator: "\n").count ?? 0) lines\n".utf8))
        #expect(report.outcome == .finished, "\(report.message ?? "")")
        #expect(report.compiled, "\(report.compileErrors)")
    }
}
