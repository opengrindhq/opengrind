import FluidAudio
import Foundation
import Testing
@testable import OpenGrindAudio

/// FluidAudio's and our own downloader's errors, sorted into what a person can act on.
@Suite struct DownloadFailureKindTests {
    @Test func fluidAudiosErrors() {
        #expect(DownloadFailureKind.classify(DownloadError.downloadFailed(path: "a", underlying: URLError(.timedOut))) == .offline)
        #expect(DownloadFailureKind.classify(DownloadError.stalled(path: "a", window: 30)) == .offline)
        #expect(DownloadFailureKind.classify(DownloadError.rateLimited(statusCode: 429, message: "slow down")) == .server)
        #expect(DownloadFailureKind.classify(DownloadError.invalidResponse) == .server)
        let full = NSError(domain: NSCocoaErrorDomain, code: CocoaError.fileWriteOutOfSpace.rawValue)
        #expect(DownloadFailureKind.classify(DownloadError.downloadFailed(path: "a", underlying: full)) == .diskFull)
        #expect(DownloadFailureKind.classify(DownloadError.networkDisabled(operation: "x")) == .other)
    }

    @Test func whichModelsFetchWithoutLoading() {
        #expect(ModelManager.fetchesWithoutLoading(.batchASR))
        #expect(ModelManager.fetchesWithoutLoading(.streamingASR))
        #expect(!ModelManager.fetchesWithoutLoading(.pocketTTS))
        #expect(!ModelManager.fetchesWithoutLoading(.vad))
    }
}
