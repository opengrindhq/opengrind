import java.time.DateTimeException;
import java.time.LocalDate;

/** A time or a day that can't be read. */
class DateException extends Exception {
    DateException(String text) {
        super("can't read " + text);
    }
}

/**
 * Event times and days as the shop's pages send them: 2027-3-9 19:30 for a time, 2027-3-9 for a day.
 * Both are turned into minutes counted from 1 January 1970, so they can be compared with each other.
 */
final class Dates {
    static final long MINUTES_PER_DAY = 24 * 60;

    private Dates() {}

    /** The first minute of the day that text such as 2027-3-31 names. */
    static long parseDay(String text) throws DateException {
        String[] parts = text.strip().split("-", -1);
        if (parts.length != 3) throw new DateException(text);
        int year = number(parts[0], text), month = number(parts[1], text), day = number(parts[2], text);
        if (year < 1 || year > 9999) throw new DateException(text);
        try {
            return LocalDate.of(year, month, day).toEpochDay() * MINUTES_PER_DAY;
        } catch (DateTimeException e) {
            throw new DateException(text);
        }
    }

    /** The minute that text such as 2027-3-9 19:30 names, on the same count as parseDay. */
    static long parseTime(String text) throws DateException {
        String[] pieces = text.strip().split("\\s+");
        if (pieces.length != 2) throw new DateException(text);
        String clock = pieces[1];
        int colon = clock.indexOf(':');
        if (colon < 1 || colon > 2 || clock.length() - colon - 1 != 2) throw new DateException(text);
        int hours = number(clock.substring(0, colon), text), minutes = number(clock.substring(colon + 1), text);
        if (hours > 23 || minutes > 59) throw new DateException(text);
        return parseDay(pieces[0]) + hours * 60L + minutes;
    }

    private static int number(String digits, String text) throws DateException {
        if (digits.isEmpty() || digits.length() > 9) throw new DateException(text);
        for (char c : digits.toCharArray()) {
            if (c < '0' || c > '9') throw new DateException(text);
        }
        return Integer.parseInt(digits);
    }
}
