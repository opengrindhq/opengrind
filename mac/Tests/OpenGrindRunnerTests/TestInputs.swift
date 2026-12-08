import Foundation
import Synchronization

/// What a test needs that a fresh checkout doesn't have (the built catalog, the dev shards, a toolchain). Missing, the tests that need
/// it skip, and the first look prints one line saying what was skipped and the script that makes it, so a green run never hides a
/// quarter of the suite. Under `OPENGRIND_NO_SKIPS=1`, which `jobs/local/local.sh check` sets after making everything, nothing
/// skips: the tests run and fail on what is missing.
enum TestInputs {
    static let noSkips = ProcessInfo.processInfo.environment["OPENGRIND_NO_SKIPS"] == "1"
    private static let told = Mutex<Set<String>>([])

    /// Whether tests needing `what` run: when it is `present`, or always under `noSkips`.
    static func need(_ present: Bool, _ what: String, run script: String) -> Bool {
        if present || noSkips { return present || noSkips }
        if told.withLock({ $0.insert(what).inserted }) {
            FileHandle.standardError.write(Data("SKIPPED: the tests that need \(what), for want of it. Run \(script) to make it.\n".utf8))
        }
        return false
    }
}
