import java.util.ArrayList;
import java.util.List;

/** One person's calendar: their working hours and the times they're busy. */
final class Person {
    final String name;
    Hours hours = new Hours();
    private final List<int[]> busy = new ArrayList<>(); // {start, end} pairs, in the order they were added

    Person(String name) {
        this.name = name;
    }

    /** Replaces the working hours, for every day. */
    void setHours(String start, String end) {
        hours = new Hours(start, end);
    }

    /** Marks [start, end) busy. A busy time that ends at or before it starts is ignored. */
    void addBusy(int start, int end) {
        if (start < end) busy.add(new int[] {start, end});
    }

    /** The times in [lo, hi) when this person is working and not busy, in time order. */
    List<int[]> free(int lo, int hi) {
        List<int[]> merged = Intervals.merge(busy);
        return Intervals.subtract(hours.windows(lo, hi), merged);
    }
}
