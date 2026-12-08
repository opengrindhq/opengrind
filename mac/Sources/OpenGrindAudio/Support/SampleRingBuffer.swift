import Foundation
import Synchronization

/// A lock-free single-producer, single-consumer ring of `Float` samples.
///
/// The microphone callback is the producer and must never block or allocate, so the storage is
/// allocated once up front and the two indices are atomics. Indices count samples ever written or
/// read (they never wrap), which keeps the full/empty distinction trivial; `Int` would take
/// millions of years to overflow at audio rates.
///
/// `@unchecked Sendable` is deliberate: the type is safe only under its SPSC discipline (exactly one
/// thread calls `write`, exactly one calls `read`), which the compiler can't express.
final class SampleRingBuffer: @unchecked Sendable {
    let capacity: Int
    private let mask: Int
    private let storage: UnsafeMutablePointer<Float>
    private let writeIndex = Atomic<Int>(0)
    private let readIndex = Atomic<Int>(0)
    private let droppedCount = Atomic<Int>(0)

    /// - Parameter minimumCapacity: rounded up to a power of two.
    init(minimumCapacity: Int) {
        var size = 1
        while size < max(2, minimumCapacity) { size <<= 1 }
        capacity = size
        mask = size - 1
        storage = .allocate(capacity: size)
        storage.initialize(repeating: 0, count: size)
    }

    deinit {
        storage.deallocate()
    }

    /// Samples waiting to be read.
    var availableToRead: Int {
        writeIndex.load(ordering: .acquiring) - readIndex.load(ordering: .acquiring)
    }

    /// Samples the producer had to drop because the consumer fell behind.
    var dropped: Int { droppedCount.load(ordering: .relaxed) }

    /// Producer side. Copies as much of `source` as fits and drops the rest (dropping new audio is
    /// better than blocking the audio thread). Returns the number of samples written.
    @discardableResult
    func write(_ source: UnsafePointer<Float>, count: Int) -> Int {
        let w = writeIndex.load(ordering: .relaxed)
        let r = readIndex.load(ordering: .acquiring)
        let free = capacity - (w - r)
        let n = min(count, free)
        if n < count { droppedCount.add(count - n, ordering: .relaxed) }
        guard n > 0 else { return 0 }
        let start = w & mask
        let first = min(n, capacity - start)
        (storage + start).update(from: source, count: first)
        if n > first { storage.update(from: source + first, count: n - first) }
        writeIndex.store(w + n, ordering: .releasing)
        return n
    }

    /// Consumer side. Copies up to `maxCount` samples into `destination`; returns how many.
    @discardableResult
    func read(into destination: UnsafeMutablePointer<Float>, maxCount: Int) -> Int {
        let r = readIndex.load(ordering: .relaxed)
        let w = writeIndex.load(ordering: .acquiring)
        let n = min(maxCount, w - r)
        guard n > 0 else { return 0 }
        let start = r & mask
        let first = min(n, capacity - start)
        destination.update(from: storage + start, count: first)
        if n > first { (destination + first).update(from: storage, count: n - first) }
        readIndex.store(r + n, ordering: .releasing)
        return n
    }

    /// Convenience for tests and non-realtime callers.
    @discardableResult
    func write(_ samples: [Float]) -> Int {
        samples.withUnsafeBufferPointer { write($0.baseAddress!, count: $0.count) }
    }

    /// Convenience for tests and non-realtime callers.
    func readAll() -> [Float] {
        let n = availableToRead
        guard n > 0 else { return [] }
        return [Float](unsafeUninitializedCapacity: n) { buffer, initialized in
            initialized = read(into: buffer.baseAddress!, maxCount: n)
        }
    }
}
