import Foundation
import Synchronization

/// Receives the session log as it happens. `record` is called from the engine actor and
/// must not block: implementations buffer or hand off to their own queue.
public protocol SessionEventSink: Sendable {
    func record(_ event: SessionEvent)
}

/// Keeps every event in memory. Used by tests, the CLI and the report builder.
public final class RecordingEventSink: SessionEventSink {
    private let storage = Mutex<[SessionEvent]>([])

    public init() {}

    public func record(_ event: SessionEvent) {
        storage.withLock { $0.append(event) }
    }

    public var events: [SessionEvent] { storage.withLock { $0 } }
}

/// Appends events to a JSON Lines file (`events.jsonl`), one object per line.
public final class JSONLinesEventSink: SessionEventSink {
    private let handle: Mutex<FileHandle>

    /// Creates the file if needed and appends to it.
    public init(url: URL) throws {
        if !FileManager.default.fileExists(atPath: url.path) {
            FileManager.default.createFile(atPath: url.path, contents: nil)
        }
        let handle = try FileHandle(forWritingTo: url)
        try handle.seekToEnd()
        self.handle = Mutex(handle)
    }

    public func record(_ event: SessionEvent) {
        guard let line = try? event.jsonLine() else { return }
        handle.withLock { h in
            // A full disk shouldn't take the interview down; the log is best effort.
            try? h.write(contentsOf: Data((line + "\n").utf8))
        }
    }

    public func close() {
        handle.withLock { try? $0.close() }
    }
}
