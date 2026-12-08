import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

@Suite struct StackTests {
    @Test func theAppKnowsTheThreeStacks() {
        #expect(Stacks.all.map(\.id).sorted() == ["django", "express", "spring-boot"])
        let spring = try! #require(Stacks.named("spring-boot"))
        #expect(spring.language == .java)
        #expect(spring.packages.contains { $0.name == "org.junit.platform:junit-platform-console-standalone" })
        #expect(Stacks.named("express")?.packages.allSatisfy { $0.path != nil } == true)
        #expect(Stacks.named("django")?.packages.contains { $0.name.lowercased() == "django" } == true)
    }

    /// The same hash jobs/verify/apps_run.py makes, so the two share one package folder.
    @Test func listHashIsVerifysToo() {
        let stack = Self.stack(packages: [
            .init(name: "a", version: "1", file: "a-1.jar", size: 1, sha256: String(repeating: "a", count: 64), upstream: "https://x/a-1.jar"),
            .init(name: "b", version: "1", file: "b-1.tgz", size: 1, sha256: String(repeating: "b", count: 64), upstream: "https://x/b-1.tgz",
                  path: "node_modules/b"),
        ])
        #expect(stack.listHash == "e455237f5c1daefe906955d89a7c0c60e8f4fe404d9f623e779e32e22b8016a4")
    }

    @Test func acceptsARuntimeAtOrPastItsMinimum() {
        let java = Self.stack(language: .java, runtime: "17")
        #expect(java.accepts(Toolchain(language: .java, version: "Java 26.0.2.1", executable: "/j")))
        #expect(java.accepts(Toolchain(language: .java, version: "Java 17", executable: "/j")))
        #expect(!java.accepts(Toolchain(language: .java, version: "Java 11.0.2", executable: "/j")))
        #expect(!java.accepts(Toolchain(language: .java, version: "Java 1.8.0_402", executable: "/j")))
        #expect(!java.accepts(Toolchain(language: .python, version: "Python 3.14.7", executable: "/p")))
        let python = Self.stack(language: .python, runtime: "3.10")
        #expect(python.accepts(Toolchain(language: .python, version: "Python 3.14.7", executable: "/p")))
        #expect(python.accepts(Toolchain(language: .python, version: "Python 3.10.0", executable: "/p")))
        #expect(!python.accepts(Toolchain(language: .python, version: "Python 3.9.18", executable: "/p")))
        #expect(!python.accepts(Toolchain(language: .python, version: "Python", executable: "/p")))
    }

    @Test func expressNeedsANodeThatCanRequireModules() throws {
        let express = try #require(Stacks.named("express"))
        #expect(express.accepts(Toolchain(language: .javascript, version: "Node 26.13.1", executable: "/n")))
        #expect(express.accepts(Toolchain(language: .javascript, version: "Node 22.12.0", executable: "/n")))
        #expect(!express.accepts(Toolchain(language: .javascript, version: "Node 22.11.0", executable: "/n")))
        #expect(!express.accepts(Toolchain(language: .javascript, version: "Node 20.17.0", executable: "/n")))
    }

    static func stack(language: CodeLanguage = .java, runtime: String = "17", packages: [Stack.Package] = []) -> Stack {
        Stack(id: "test", name: "Test", language: language, version: "1", runtime: runtime,
              limits: .init(compileMs: 60_000, runMs: 60_000, memoryMB: 512), packages: packages)
    }
}
