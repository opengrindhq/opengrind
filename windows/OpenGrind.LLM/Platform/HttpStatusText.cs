namespace OpenGrind.LLM;

/// Foundation's `HTTPURLResponse.localizedString(forStatusCode:)`: the short lower-case phrase the clients show when an error answer
/// has no body. .NET has no table of these, so the common ones are listed and the rest named by their class, as Foundation does.
internal static class HttpStatusText
{
    public static string Localized(int status) => status switch
    {
        200 => "no error",
        201 => "created",
        202 => "accepted",
        204 => "no content",
        301 => "moved permanently",
        302 => "found",
        304 => "not modified",
        400 => "bad request",
        401 => "unauthorized",
        402 => "payment required",
        403 => "forbidden",
        404 => "not found",
        405 => "method not allowed",
        406 => "not acceptable",
        407 => "proxy authentication required",
        408 => "request timed out",
        409 => "conflict",
        410 => "gone",
        411 => "length required",
        412 => "precondition failed",
        413 => "request too large",
        414 => "requested url is too long",
        415 => "unsupported media type",
        416 => "requested range not satisfiable",
        417 => "expectation failed",
        500 => "internal server error",
        501 => "not implemented",
        502 => "bad gateway",
        503 => "service unavailable",
        504 => "gateway timed out",
        505 => "http version not supported",
        >= 100 and < 200 => "informational",
        >= 200 and < 300 => "success",
        >= 300 and < 400 => "redirected",
        >= 400 and < 500 => "client error",
        >= 500 and < 600 => "server error",
        _ => "unknown",
    };
}
