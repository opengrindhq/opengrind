import java.time.LocalDate;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * Times as the scheduler keeps them: whole minutes counted from 2000-01-01 00:00.
 * Everything is in the company's one time zone, which has no clock changes, so a day is always 1440 minutes.
 */
final class Clock {
    static final int MINUTES_PER_DAY = 24 * 60;

    private static final long EPOCH_DAY = LocalDate.of(2000, 1, 1).toEpochDay();
    private static final Pattern TIME = Pattern.compile("(\\d{4})-(\\d{2})-(\\d{2}) (\\d{2}):(\\d{2})");
    private static final Pattern HOUR = Pattern.compile("(\\d{2}):(\\d{2})");

    private Clock() {}

    /** "2026-03-02 09:30" as minutes since the epoch. */
    static int parseTime(String text) {
        Matcher m = TIME.matcher(text.strip());
        if (!m.matches()) throw new IllegalArgumentException("not a time: " + text);
        int hour = Integer.parseInt(m.group(4)), minute = Integer.parseInt(m.group(5));
        if (hour > 23 || minute > 59) throw new IllegalArgumentException("not a time: " + text);
        LocalDate day = LocalDate.of(Integer.parseInt(m.group(1)), Integer.parseInt(m.group(2)), Integer.parseInt(m.group(3)));
        return (int) (day.toEpochDay() - EPOCH_DAY) * MINUTES_PER_DAY + hour * 60 + minute;
    }

    /** Minutes since the epoch as "2026-03-02 09:30". */
    static String formatTime(int minutes) {
        int days = Math.floorDiv(minutes, MINUTES_PER_DAY), rest = Math.floorMod(minutes, MINUTES_PER_DAY);
        LocalDate day = LocalDate.ofEpochDay(EPOCH_DAY + days);
        return String.format("%04d-%02d-%02d %02d:%02d", day.getYear(), day.getMonthValue(), day.getDayOfMonth(), rest / 60, rest % 60);
    }

    /** "17:30" as minutes after midnight. */
    static int parseHour(String text) {
        Matcher m = HOUR.matcher(text.strip());
        if (!m.matches()) throw new IllegalArgumentException("not a time of day: " + text);
        int hour = Integer.parseInt(m.group(1)), minute = Integer.parseInt(m.group(2));
        if (hour > 23 || minute > 59) throw new IllegalArgumentException("not a time of day: " + text);
        return hour * 60 + minute;
    }

    /** A stretch of time as the API shows it: "2026-03-02 09:00 to 2026-03-02 10:30". */
    static String formatSlot(int start, int end) {
        return formatTime(start) + " to " + formatTime(end);
    }
}
