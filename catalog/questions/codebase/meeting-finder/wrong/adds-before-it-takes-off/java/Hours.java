import java.util.ArrayList;
import java.util.List;

/**
 * When someone works each day, weekends included. If the end is earlier than the start, the hours run past
 * midnight: 22:00 to 06:00 is a night shift that starts each evening and ends the next morning.
 */
final class Hours {
    static final String DEFAULT_START = "09:00";
    static final String DEFAULT_END = "17:00";

    final int start;
    final int end;

    Hours() {
        this(DEFAULT_START, DEFAULT_END);
    }

    Hours(String start, String end) {
        this.start = Clock.parseHour(start);
        this.end = Clock.parseHour(end);
        if (this.start == this.end) throw new IllegalArgumentException("working hours must start and end at different times");
    }

    /** How many minutes one day's hours last. */
    int length() {
        return Math.floorMod(end - start, Clock.MINUTES_PER_DAY);
    }

    /** The working windows that overlap [lo, hi), in time order, cut to fit inside it. */
    List<int[]> windows(int lo, int hi) {
        List<int[]> out = new ArrayList<>();
        int firstDay = Math.floorDiv(lo, Clock.MINUTES_PER_DAY) - 1;
        int lastDay = Math.floorDiv(hi - 1, Clock.MINUTES_PER_DAY);
        for (int day = firstDay; day <= lastDay; day++) {
            int s = day * Clock.MINUTES_PER_DAY + start;
            int e = s + length();
            s = Math.max(s, lo);
            e = Math.min(e, hi);
            if (s < e) out.add(new int[] {s, e});
        }
        return out;
    }

    /** The working window that holds minute t, or else the next one to start, as {start, end}. */
    int[] windowAt(int t) {
        int day = Math.floorDiv(t, Clock.MINUTES_PER_DAY);
        for (int d = day - 1; ; d++) {
            int s = d * Clock.MINUTES_PER_DAY + start;
            int e = s + length();
            if (e > t) return new int[] {s, e};
        }
    }
}
