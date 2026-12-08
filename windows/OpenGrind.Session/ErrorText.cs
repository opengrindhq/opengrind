using System.Text.Json;

namespace OpenGrind.Session;

/// Error messages people can read.
///
/// The errors that cross into the session (`ChatModelError`, `StructuredReplyError`, the
/// scripted model's, the session's own) carry actionable text in `Message`, so this is
/// only what `Message` gets wrong: a `JsonException` (a damaged dossier or session
/// file) says where in a way people don't read, and a cancellation says nothing useful.
internal static class ErrorText
{
    public static string Describe(Exception error)
    {
        if (error is OperationCanceledException) return "Cancelled.";
        if (error is JsonException decoding) return Describe(decoding);
        return error.Message;
    }

    /// "path: what went wrong", e.g. `editor.fontSize: The JSON value could not be converted to System.Int32.`
    public static string Describe(JsonException error)
    {
        var message = error.Message;
        var cut = message.IndexOf(" Path: ", StringComparison.Ordinal);
        if (cut >= 0) message = message[..cut];
        var path = (error.Path ?? "").TrimStart('$').TrimStart('.');
        return path.Length == 0 ? message : $"{path}: {message}";
    }
}

/// Swift's `extension Date` in ErrorText.swift.
public static class ErrorTextExtensions
{
    extension(DateTimeOffset)
    {
        /// This moment without its fractional second. Session files store ISO 8601 dates, which
        /// keep whole seconds only; rounding first makes what is in memory equal what is saved.
        internal static DateTimeOffset NowInWholeSeconds => DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
    }
}
