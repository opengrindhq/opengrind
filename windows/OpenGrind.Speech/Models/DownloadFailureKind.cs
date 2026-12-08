using System.Net;
using System.Net.Sockets;

namespace OpenGrind.Speech;

/// Why a model download stopped, in the few kinds a person can act on (the Mac's `DownloadFailureKind`, over .NET's and Windows' errors).
public enum DownloadFailureKind
{
    /// No connection, or it dropped or stalled.
    Offline,
    /// The disk is full.
    DiskFull,
    /// The files couldn't be written: permissions, a read-only volume, a folder in the way.
    CannotSave,
    /// The server answered with an error or something that wasn't the file (or the file's SHA-256 was wrong).
    Server,
    Other,
}

/// A download that failed in a way the person can act on.
public sealed class DownloadException(DownloadFailureKind kind, string message, Exception? inner = null) : Exception(message, inner)
{
    public DownloadFailureKind Kind { get; } = kind;
}

public static class DownloadFailure
{
    private const int ErrorDiskFull = 112, ErrorHandleDiskFull = 39;

    /// The kind for `error`, looking through wrapped errors. A full disk wins over everything (it is often reported as "couldn't be saved"),
    /// then a lost connection.
    public static DownloadFailureKind Classify(Exception error)
    {
        var found = new HashSet<DownloadFailureKind>();
        Collect(error, found, 0);
        foreach (var kind in new[] { DownloadFailureKind.DiskFull, DownloadFailureKind.Offline, DownloadFailureKind.CannotSave, DownloadFailureKind.Server })
            if (found.Contains(kind)) return kind;
        return DownloadFailureKind.Other;
    }

    private static void Collect(Exception? error, HashSet<DownloadFailureKind> found, int depth)
    {
        if (error is null || depth >= 8) return;
        switch (error)
        {
            case DownloadException download:
                found.Add(download.Kind);
                break;
            case HttpRequestException http when http.StatusCode is { } status:
                found.Add(status is HttpStatusCode.RequestTimeout or HttpStatusCode.GatewayTimeout ? DownloadFailureKind.Offline : DownloadFailureKind.Server);
                break;
            case HttpRequestException:
            case SocketException:
            case TaskCanceledException { InnerException: TimeoutException }:
            case TimeoutException:
                found.Add(DownloadFailureKind.Offline);
                break;
            case UnauthorizedAccessException:
            case DirectoryNotFoundException:
                found.Add(DownloadFailureKind.CannotSave);
                break;
            case IOException io:
                var code = io.HResult & 0xFFFF;
                if (code is ErrorDiskFull or ErrorHandleDiskFull || io.HResult == 28) found.Add(DownloadFailureKind.DiskFull);
                else if (io.InnerException is null) found.Add(DownloadFailureKind.CannotSave);
                break;
        }
        Collect(error.InnerException, found, depth + 1);
    }
}
