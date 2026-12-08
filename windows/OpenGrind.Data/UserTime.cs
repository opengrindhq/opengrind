using System.Globalization;

namespace OpenGrind.Data;

/// The one time format in user.db and the outbox: UTC, `YYYY-MM-DDTHH:MM:SSZ`, so values sort as text and move between machines.
public static class UserTime
{
    public static string String(DateTimeOffset date) =>
        date.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    public static DateTimeOffset? Date(string text) =>
        DateTimeOffset.TryParseExact(text, "yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var date) ? date : null;

    /// `YYYYMMDD-HHMMSS`, for file names.
    public static string Stamp(DateTimeOffset date)
    {
        var digits = new string(String(date).Where(char.IsAsciiDigit).ToArray());  // 20261108100000
        return digits[..8] + "-" + digits[^6..];
    }

    /// `date(stamp:)`: a C# overload on one string can't be told from `Date(text)`.
    public static DateTimeOffset? DateFromStamp(string stamp)
    {
        var parts = stamp.Split('-', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || parts[0].Length != 8 || parts[1].Length != 6) return null;
        string d = parts[0], t = parts[1];
        return Date($"{d[..4]}-{d[4..6]}-{d[^2..]}T{t[..2]}:{t[2..4]}:{t[^2..]}Z");
    }
}
