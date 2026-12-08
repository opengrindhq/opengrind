import Foundation

/// Hidden tests on disk: each question's tests are one xz file, `t/<hash>`, downloaded the first time Practice opens
/// the question and kept compressed. Past 500 MB the least recently used go, never the one in use. "Download all" turns the limit off.
public final class TestsCache: @unchecked Sendable {
    public static let defaultLimit: Int64 = 500 * 1_048_576

    public enum TestsError: Error, LocalizedError, Sendable, Equatable {
        case offline
        case notThere(String)
        case damaged(String)
        public var errorDescription: String? {
            switch self {
            case .offline: "Submit needs this question's tests, and they haven't been downloaded. Connect to the internet once; after that they stay on this Mac."
            case .notThere: "This question's tests weren't on the server."
            case .damaged: "This question's tests arrived damaged. Try again."
            }
        }
    }

    public struct Entry: Sendable, Equatable {
        public var hash: String
        public var bytes: Int64
        public var lastUsed: Date
    }

    public let folder: URL
    private let policyFile: URL
    private let fetcher: any Fetching
    private let limit: Int64
    private let now: @Sendable () -> Date
    private let lock = NSLock()
    private var inFlight: [String: Task<Data, Error>] = [:]
    /// Hashes in use right now: the open question's, and every caller's `protecting` until its call is over. Eviction skips them.
    private var inUse: [String: Int] = [:]
    private var openQuestion: Set<String> = []

    /// `folder` is `tests/` under the app's data folder.
    public init(folder: URL, fetcher: any Fetching, limit: Int64 = TestsCache.defaultLimit, now: @escaping @Sendable () -> Date = { Date() }) {
        self.folder = folder
        policyFile = folder.deletingLastPathComponent().appending(path: "tests-policy.json")
        self.fetcher = fetcher
        self.limit = limit
        self.now = now
    }

    // MARK: Policy

    private struct Policy: Codable { var unlimited: Bool }

    /// "Download all" was used: the limit is off, and Settings says so.
    public var isUnlimited: Bool {
        get { (try? JSONDecoder().decode(Policy.self, from: Data(contentsOf: policyFile)))?.unlimited ?? false }
        set { try? JSONEncoder().encode(Policy(unlimited: newValue)).write(to: policyFile, options: .atomic) }
    }

    // MARK: Reading

    public func has(_ hash: String) -> Bool {
        FileManager.default.fileExists(atPath: folder.appending(path: hash).path)
    }

    /// The tests as JSON, decompressed, and marked as just used. Nil when this Mac doesn't have them. Reads and unpacks: call it off the main thread.
    public func read(_ hash: String) -> Data? {
        let url = folder.appending(path: hash)
        guard let compressed = try? Data(contentsOf: url) else { return nil }
        guard fileHash(compressed) == hash, let data = try? Xz.decompress(compressed) else {
            try? FileManager.default.removeItem(at: url)  // a damaged copy is no copy
            return nil
        }
        try? FileManager.default.setAttributes([.modificationDate: now()], ofItemAtPath: url.path)
        return data
    }

    /// The tests for a question: from disk if they're there, else downloaded once, checked against the hash in `core`, and kept.
    /// Two callers asking at once share one download. `protecting` are hashes in use (the open question's), which are never evicted.
    public func tests(hash: String, shardBase: String, protecting: Set<String> = []) async throws -> Data {
        // A hash goes into a file name and a URL: 32 lowercase hex characters, or it is refused.
        guard hash.utf8.count == 32, hash.utf8.allSatisfy({ ($0 >= 48 && $0 <= 57) || ($0 >= 97 && $0 <= 102) }) else { throw TestsError.notThere(hash) }
        let held = protecting.union([hash])
        lock.withLock { for h in held { inUse[h, default: 0] += 1 } }
        defer { lock.withLock { for h in held { inUse[h, default: 1] -= 1; if inUse[h] == 0 { inUse[h] = nil } } } }
        if let have = read(hash) { return have }
        let task: Task<Data, Error> = lock.withLock {
            if let running = inFlight[hash] { return running }
            let task = Task { try await self.download(hash: hash, shardBase: shardBase) }
            inFlight[hash] = task
            return task
        }
        defer { lock.withLock { inFlight[hash] = nil } }
        return try await task.value
    }

    /// The question that is open: its tests are never evicted, whoever asks for what else. Set when a room opens, cleared when it closes.
    public func setOpenQuestion(_ hashes: Set<String>) { lock.withLock { openQuestion = hashes } }

    private func download(hash: String, shardBase: String) async throws -> Data {
        guard let url = URL(string: "\(shardBase)/t/\(hash)") else { throw TestsError.notThere(hash) }
        let result: FetchResult
        do { result = try await fetcher.get(url, ifNoneMatch: nil) } catch { throw TestsError.offline }
        guard result.status == 200 else { throw result.status == 404 ? TestsError.notThere(hash) : TestsError.offline }
        guard fileHash(result.body) == hash, let data = try? Xz.decompress(result.body) else { throw TestsError.damaged(hash) }
        try FileManager.default.createDirectory(at: folder, withIntermediateDirectories: true)
        try result.body.write(to: folder.appending(path: hash), options: .atomic)
        try? FileManager.default.setAttributes([.modificationDate: now()], ofItemAtPath: folder.appending(path: hash).path)
        evict()
        return data
    }

    // MARK: Space

    public func entries() -> [Entry] {
        let keys: [URLResourceKey] = [.fileSizeKey, .contentModificationDateKey]
        let urls = (try? FileManager.default.contentsOfDirectory(at: folder, includingPropertiesForKeys: keys)) ?? []
        return urls.compactMap { url in
            guard let values = try? url.resourceValues(forKeys: Set(keys)), let size = values.fileSize else { return nil }
            return Entry(hash: url.lastPathComponent, bytes: Int64(size), lastUsed: values.contentModificationDate ?? .distantPast)
        }
    }

    public var usedBytes: Int64 { entries().reduce(0) { $0 + $1.bytes } }

    /// Removes the least recently used until the folder fits the limit. Does nothing with the limit off.
    @discardableResult
    public func evict(protecting extra: Set<String> = []) -> Int {
        guard !isUnlimited else { return 0 }
        let protecting = lock.withLock { Set(inUse.keys).union(openQuestion) }.union(extra)
        var total = usedBytes
        var removed = 0
        for entry in entries().sorted(by: { $0.lastUsed < $1.lastUsed }) where total > limit && !protecting.contains(entry.hash) {
            try? FileManager.default.removeItem(at: folder.appending(path: entry.hash))
            total -= entry.bytes
            removed += 1
        }
        return removed
    }

    /// Settings → Clear tests. Progress is not here and is not touched. The limit comes back on.
    public func clear() {
        try? FileManager.default.removeItem(at: folder)
        isUnlimited = false
    }

    /// What Download all did: how many files came, and which did not (missing on the server, or damaged on the way).
    public struct DownloadReport: Sendable, Equatable {
        public var fetched = 0
        public var failed: [String] = []
    }

    /// Settings → Download all tests (about 1.1 GB): turns the limit off, then fetches what's missing, a few at a time. `progress`
    /// gets (done, total). A file that can't be had is reported and the rest go on; losing the connection, or cancelling, stops the run
    /// and puts the limit back (it is off only while the files it allows are there to keep).
    public func downloadAll(_ wanted: [(hash: String, bytes: Int)], shardBase: String, parallel: Int = 6, progress: @Sendable (Int, Int) -> Void = { _, _ in }) async throws -> DownloadReport {
        let before = isUnlimited
        isUnlimited = true
        let missing = wanted.filter { !has($0.hash) }
        var queue = missing.makeIterator()
        var done = 0
        var report = DownloadReport()
        func fetch(_ hash: String) async throws -> String? {
            do { _ = try await tests(hash: hash, shardBase: shardBase); return nil } catch TestsError.notThere { return hash } catch TestsError.damaged { return hash }
        }
        do {
            try await withThrowingTaskGroup(of: String?.self) { group in
                for _ in 0..<parallel {
                    guard let next = queue.next() else { break }
                    group.addTask { try await fetch(next.hash) }
                }
                while let result = try await group.next() {
                    done += 1
                    if let bad = result { report.failed.append(bad) } else { report.fetched += 1 }
                    progress(done, missing.count)
                    try Task.checkCancellation()
                    if let next = queue.next() { group.addTask { try await fetch(next.hash) } }
                }
            }
        } catch {
            isUnlimited = before
            throw error
        }
        return report
    }
}
