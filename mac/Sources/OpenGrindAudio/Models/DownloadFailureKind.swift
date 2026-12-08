import FluidAudio
import Foundation

/// Why a model download stopped, in the few kinds a person can act on. Found here, beside
/// FluidAudio and our own downloader, whose error types the app can't see.
public enum DownloadFailureKind: String, Sendable, Hashable, CaseIterable {
    /// No connection, or it dropped or stalled.
    case offline
    /// The disk is full.
    case diskFull
    /// The files couldn't be written: permissions, a read-only volume, a folder in the way.
    case cannotSave
    /// The server answered with an error or something that wasn't the file.
    case server
    case other

    /// The kind for `error`, looking through wrapped and underlying errors. A full disk wins
    /// over everything (it is often reported as "couldn't be saved"), then a lost connection.
    public static func classify(_ error: any Error) -> DownloadFailureKind {
        var found: Set<DownloadFailureKind> = []
        collect(error, into: &found, depth: 0)
        for kind in [DownloadFailureKind.diskFull, .offline, .cannotSave, .server] where found.contains(kind) {
            return kind
        }
        return .other
    }

    private static func collect(_ error: any Error, into found: inout Set<DownloadFailureKind>, depth: Int) {
        guard depth < 8 else { return }
        if let download = error as? DownloadError {
            switch download {
            case .downloadFailed(_, let underlying):
                collect(underlying, into: &found, depth: depth + 1)
            case .stalled:
                found.insert(.offline)
            case .invalidResponse, .rateLimited, .htmlErrorResponse, .modelNotFound, .invalidArtifact:
                found.insert(.server)
            case .networkDisabled, .modelMissing:
                break
            }
            return
        }
        if let url = error as? URLError {
            if let kind = kind(urlCode: url.code) { found.insert(kind) }
        }
        let ns = error as NSError
        switch ns.domain {
        case NSURLErrorDomain:
            if let kind = kind(urlCode: URLError.Code(rawValue: ns.code)) { found.insert(kind) }
        case NSCocoaErrorDomain:
            switch CocoaError.Code(rawValue: ns.code) {
            case .fileWriteOutOfSpace: found.insert(.diskFull)
            case .fileWriteNoPermission, .fileWriteVolumeReadOnly, .fileWriteUnknown, .fileWriteInvalidFileName,
                 .fileWriteFileExists:
                found.insert(.cannotSave)
            default: break
            }
        case NSPOSIXErrorDomain:
            switch Int32(ns.code) {
            case ENOSPC, EDQUOT: found.insert(.diskFull)
            case EACCES, EPERM, EROFS, EEXIST, ENOTDIR, EISDIR: found.insert(.cannotSave)
            case ENETDOWN, ENETUNREACH, ECONNRESET, ECONNABORTED, ETIMEDOUT, EHOSTUNREACH, ENOTCONN: found.insert(.offline)
            default: break
            }
        default:
            break
        }
        if let underlying = ns.userInfo[NSUnderlyingErrorKey] as? NSError {
            collect(underlying, into: &found, depth: depth + 1)
        }
        // A downloader that only says "HTTP 503" in words.
        let text = ns.localizedDescription
        if text.range(of: #"HTTP [45]\d\d"#, options: .regularExpression) != nil { found.insert(.server) }
    }

    private static func kind(urlCode code: URLError.Code) -> DownloadFailureKind? {
        switch code {
        case .notConnectedToInternet, .networkConnectionLost, .timedOut, .cannotFindHost, .cannotConnectToHost,
             .dnsLookupFailed, .internationalRoamingOff, .dataNotAllowed, .callIsActive, .secureConnectionFailed:
            .offline
        case .cannotCreateFile, .cannotOpenFile, .cannotWriteToFile, .cannotMoveFile, .cannotRemoveFile, .noPermissionsToReadFile:
            .cannotSave
        case .badServerResponse, .zeroByteResource, .cannotDecodeRawData, .cannotDecodeContentData, .cannotParseResponse,
             .resourceUnavailable, .fileDoesNotExist, .badURL, .unsupportedURL, .redirectToNonExistentLocation,
             .httpTooManyRedirects:
            .server
        default:
            nil
        }
    }
}
