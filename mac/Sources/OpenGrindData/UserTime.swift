import Foundation

/// The one time format in user.db and the outbox: UTC, `YYYY-MM-DDTHH:MM:SSZ`, so values sort as text and move between machines.
public enum UserTime {
    public static func string(_ date: Date) -> String {
        date.formatted(Date.ISO8601FormatStyle(timeZone: TimeZone(identifier: "UTC")!))
    }

    public static func date(_ text: String) -> Date? {
        try? Date(text, strategy: Date.ISO8601FormatStyle(timeZone: TimeZone(identifier: "UTC")!))
    }

    /// `YYYYMMDD-HHMMSS`, for file names.
    public static func stamp(_ date: Date) -> String {
        let text = string(date)  // 2026-11-08T10:00:00Z
        let digits = text.filter(\.isNumber)  // 20261108100000
        return String(digits.prefix(8)) + "-" + String(digits.suffix(6))
    }

    public static func date(stamp: String) -> Date? {
        let parts = stamp.split(separator: "-")
        guard parts.count == 2, parts[0].count == 8, parts[1].count == 6 else { return nil }
        let d = String(parts[0]), t = String(parts[1])
        return date("\(d.prefix(4))-\(d.dropFirst(4).prefix(2))-\(d.suffix(2))T\(t.prefix(2)):\(t.dropFirst(2).prefix(2)):\(t.suffix(2))Z")
    }
}
