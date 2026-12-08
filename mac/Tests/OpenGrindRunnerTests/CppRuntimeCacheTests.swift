import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindRunner

@Suite("C++ runtime cache")
struct CppRuntimeCacheTests {
    private func temporaryDirectory(_ name: String) -> URL {
        FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-\(name)-\(UUID().uuidString)", isDirectory: true)
    }

    private func entries(in directory: URL) -> [URL] {
        ((try? FileManager.default.contentsOfDirectory(atPath: directory.path)) ?? []).map { directory.appendingPathComponent($0) }
    }

    @Test func warmUpBuildsTheCacheAndRunsUseIt() async throws {
        try await requireInstalled(.cpp)
        let cache = temporaryDirectory("cache"), runs = temporaryDirectory("runs")
        defer { try? FileManager.default.removeItem(at: cache); try? FileManager.default.removeItem(at: runs) }
        let runner = LocalCodeRunner(configuration: .forTests(workDirectory: runs, keepWorkDirectories: true, cacheDirectory: cache))

        #expect(await runner.warmUp(.cpp))
        let entry = try #require(entries(in: cache).first)
        #expect(entries(in: cache).count == 1)
        #expect(FileManager.default.fileExists(atPath: entry.appendingPathComponent("opengrind_runtime.pch").path))
        #expect(FileManager.default.fileExists(atPath: entry.appendingPathComponent("opengrind_runtime.o").path))

        let result = await runner.run(code: TwoSumCode.correct(.cpp), language: .cpp, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .passed, "\(result.debugText)")
        // With the cache, the runtime's source isn't copied into the run directory.
        let run = try #require(entries(in: runs).first)
        #expect(!FileManager.default.fileExists(atPath: run.appendingPathComponent("opengrind_runtime.cpp").path))
        #expect(await runner.warmUp(.python))
    }

    @Test func aDamagedCacheEntryFallsBackAndIsRebuilt() async throws {
        try await requireInstalled(.cpp)
        let cache = temporaryDirectory("cache")
        defer { try? FileManager.default.removeItem(at: cache) }
        let runner = LocalCodeRunner(configuration: .forTests(cacheDirectory: cache))
        #expect(await runner.warmUp(.cpp))
        let entry = try #require(entries(in: cache).first)
        try Data("not a precompiled header".utf8).write(to: entry.appendingPathComponent("opengrind_runtime.pch"))

        let result = await runner.run(code: TwoSumCode.correct(.cpp), language: .cpp, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .passed, "\(result.debugText)")
        // The broken entry was dropped; the next warm-up builds a good one.
        #expect(!FileManager.default.fileExists(atPath: entry.path))
        #expect(await runner.warmUp(.cpp))
        let rebuilt = await runner.run(code: TwoSumCode.correct(.cpp), language: .cpp, dossier: twoSum, tests: twoSumTests)
        #expect(rebuilt.status == .passed)
    }

    @Test func runsWorkWithoutACache() async throws {
        try await requireInstalled(.cpp)
        // A file where the cache directory should be: the cache can't be created.
        let blocker = temporaryDirectory("blocker")
        FileManager.default.createFile(atPath: blocker.path, contents: Data())
        defer { try? FileManager.default.removeItem(at: blocker) }
        let runner = LocalCodeRunner(configuration: .forTests(cacheDirectory: blocker.appendingPathComponent("cache")))
        #expect(await runner.warmUp(.cpp) == false)
        let result = await runner.run(code: TwoSumCode.correct(.cpp), language: .cpp, dossier: twoSum, tests: twoSumTests)
        #expect(result.status == .passed, "\(result.debugText)")
        let broken = await runner.run(code: TwoSumCode.broken(.cpp), language: .cpp, dossier: twoSum, tests: twoSumTests)
        #expect(broken.message?.hasPrefix("Line 3: error: use of undeclared identifier") == true, "\(broken.debugText)")
    }

    @Test func compileErrorsLookTheSameWithTheCache() async throws {
        try await requireInstalled(.cpp)
        let result = await sharedRunner.run(code: TwoSumCode.broken(.cpp), language: .cpp, dossier: twoSum, tests: twoSumTests)
        #expect(result.message?.hasPrefix("Line 3: error: use of undeclared identifier 'undefinedThing'") == true, "\(result.debugText)")
        #expect(result.message?.contains("cpp-runtime") == false)
    }
}
