/**
 * Clock times as the logs write them, such as 09:30:01.250, and durations for people to read.
 *
 * <p>Times are kept as whole milliseconds since midnight. Every service writes its logs in the same
 * time zone, and a request never runs across midnight, so there is no date to carry.
 */
final class TimeFormat {
    static final int MS_PER_SECOND = 1000;
    static final int MS_PER_MINUTE = 60 * MS_PER_SECOND;
    static final int MS_PER_HOUR = 60 * MS_PER_MINUTE;

    private TimeFormat() {}

    /** "09:30:01.250" as milliseconds since midnight. The part after the point may be left out. */
    static int parseTime(String text) {
        int point = text.indexOf('.');
        String clock = point < 0 ? text : text.substring(0, point);
        String fraction = point < 0 ? "" : text.substring(point + 1);
        String[] parts = clock.split(":");
        if (parts.length != 3) {
            throw new IllegalArgumentException("not a time: " + text);
        }
        int hours = Integer.parseInt(parts[0]);
        int minutes = Integer.parseInt(parts[1]);
        int seconds = Integer.parseInt(parts[2]);
        if (hours < 0 || hours >= 24 || minutes < 0 || minutes >= 60 || seconds < 0 || seconds >= 60) {
            throw new IllegalArgumentException("not a time: " + text);
        }
        int millis = fraction.isEmpty() ? 0 : Integer.parseInt((fraction + "00").substring(0, 3));
        return hours * MS_PER_HOUR + minutes * MS_PER_MINUTE + seconds * MS_PER_SECOND + millis;
    }

    /** Milliseconds since midnight as 09:30:01.250. */
    static String format(int ms) {
        return String.format("%02d:%02d:%02d.%03d", ms / MS_PER_HOUR, ms % MS_PER_HOUR / MS_PER_MINUTE,
                ms % MS_PER_MINUTE / MS_PER_SECOND, ms % MS_PER_SECOND);
    }

    /** 65 as "65ms", 1250 as "1.250s". */
    static String formatDuration(int ms) {
        if (ms < MS_PER_SECOND) {
            return ms + "ms";
        }
        return String.format("%d.%03ds", ms / MS_PER_SECOND, ms % MS_PER_SECOND);
    }
}
