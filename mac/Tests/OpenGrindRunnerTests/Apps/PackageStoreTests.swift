import CryptoKit
import Foundation
import OpenGrindCore
import Synchronization
import Testing
@testable import OpenGrindRunner

@Suite struct PackageStoreTests {
    /// Two jars of made-up bytes, served by a stand-in for the registry that counts its fetches.
    final class Registry: Sendable {
        let files: [String: Data]
        let fetches = Mutex<[String]>([])
        let directory: URL

        init(_ files: [String: Data]) {
            self.files = files
            directory = TestCaches.directory.appending(path: "registry-\(UUID().uuidString)", directoryHint: .isDirectory)
            try? FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
        }

        func fetch(_ url: URL) async throws -> URL {
            fetches.withLock { $0.append(url.lastPathComponent) }
            try await Task.sleep(for: .milliseconds(20))
            guard let data = files[url.lastPathComponent] else { throw URLError(.fileDoesNotExist) }
            let file = directory.appending(path: UUID().uuidString)
            try data.write(to: file)
            return file
        }
    }

    static func package(_ file: String, _ data: Data) -> Stack.Package {
        .init(name: file, version: "1", file: file, size: Int64(data.count),
              sha256: SHA256.hash(data: data).map { String(format: "%02x", $0) }.joined(), upstream: "https://registry.test/\(file)")
    }

    static let one = Data("first jar".utf8), two = Data("second jar, longer".utf8)
    static let stack = StackTests.stack(packages: [package("a-1.jar", one), package("b-1.jar", two)])

    static func store(_ registry: Registry) -> PackageStore {
        PackageStore(root: TestCaches.directory.appending(path: "packages-\(UUID().uuidString)", directoryHint: .isDirectory),
                     fetch: { try await registry.fetch($0) })
    }

    @Test func fetchesChecksAndUnpacksOnce() async throws {
        let registry = Registry(["a-1.jar": Self.one, "b-1.jar": Self.two])
        let store = Self.store(registry)
        #expect(await store.state(of: Self.stack) == .missing(bytes: Int64(Self.one.count + Self.two.count)))
        let heard = Mutex<[PackageState]>([])
        let folder = try await store.provide(Self.stack) { state in heard.withLock { $0.append(state) } }
        #expect(FileManager.default.contents(atPath: folder.appending(path: "jars/a-1.jar").path) == Self.one)
        #expect(FileManager.default.contents(atPath: folder.appending(path: "jars/b-1.jar").path) == Self.two)
        #expect(await store.state(of: Self.stack) == .ready(folder))
        let total = Int64(Self.one.count + Self.two.count)
        #expect(heard.withLock { $0 }.contains(.downloading(received: total, total: total)))
        #expect(heard.withLock { $0.last } == .ready(folder))
        // Asked again, nothing is fetched.
        _ = try await store.provide(Self.stack)
        #expect(registry.fetches.withLock { $0.sorted() } == ["a-1.jar", "b-1.jar"])
    }

    @Test func callersAtOnceShareOneFetch() async throws {
        let registry = Registry(["a-1.jar": Self.one, "b-1.jar": Self.two])
        let store = Self.store(registry)
        async let first = store.provide(Self.stack)
        async let second = store.provide(Self.stack)
        let (a, b) = try await (first, second)
        #expect(a == b)
        #expect(registry.fetches.withLock { $0.sorted() } == ["a-1.jar", "b-1.jar"])
    }

    @Test func aFileThatDoesntMatchIsRefused() async throws {
        let registry = Registry(["a-1.jar": Self.one, "b-1.jar": Data("not the pinned bytes".utf8)])
        let store = Self.store(registry)
        await #expect(throws: (any Error).self) { try await store.provide(Self.stack) }
        #expect(store.readyFolder(for: Self.stack) == nil)
        guard case .failed(let reason) = await store.state(of: Self.stack) else {
            Issue.record("not failed")
            return
        }
        #expect(reason.contains("b-1.jar"))
        // Three tries, then it gives up.
        #expect(registry.fetches.withLock { $0.filter { $0 == "b-1.jar" }.count } == 3)
    }

    @Test func aNewListKeepsTheFilesItShares() async throws {
        let registry = Registry(["a-1.jar": Self.one, "b-1.jar": Self.two, "c-1.jar": Data("third".utf8)])
        let store = Self.store(registry)
        _ = try await store.provide(Self.stack)
        let next = StackTests.stack(packages: [Self.package("a-1.jar", Self.one), Self.package("c-1.jar", Data("third".utf8))])
        let folder = try await store.provide(next)
        #expect(folder != store.folder(for: Self.stack))
        #expect(registry.fetches.withLock { $0.sorted() } == ["a-1.jar", "b-1.jar", "c-1.jar"])
    }
}
