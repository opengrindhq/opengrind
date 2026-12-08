import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/** One person's calendar: their working hours and the times they're busy. */
final class Person {
    final String name;
    Hours hours = new Hours();
    private final List<int[]> busy = new ArrayList<>(); // {start, end} pairs, in the order they were added
    // Merged on first use: starts and ends of the busy times, in time order. Only the first size entries are used.
    private int[] starts;
    private int[] ends;
    private int size;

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

    private void merge() {
        if (starts != null) return;
        List<int[]> merged = Intervals.merge(busy);
        size = merged.size();
        starts = new int[size];
        ends = new int[size];
        for (int k = 0; k < size; k++) {
            starts[k] = merged.get(k)[0];
            ends[k] = merged.get(k)[1];
        }
    }

    /** The busy times that overlap [lo, hi), in time order. */
    List<int[]> busyBetween(int lo, int hi) {
        merge();
        List<int[]> out = new ArrayList<>();
        for (int k = upperBound(ends, lo), last = lowerBound(starts, hi); k < last; k++) out.add(new int[] {starts[k], ends[k]});
        return out;
    }

    /** The times in [lo, hi) when this person is working and not busy, in time order. */
    List<int[]> free(int lo, int hi) {
        return Intervals.subtract(hours.windows(lo, hi), busyBetween(lo, hi));
    }

    /** The first minute at or after t when this person is working and not busy. */
    int nextFree(int t) {
        merge();
        while (true) {
            t = Math.max(t, hours.windowAt(t)[0]);
            int k = upperBound(starts, t) - 1;
            if (k >= 0 && ends[k] > t) {
                t = ends[k];
            } else {
                return t;
            }
        }
    }

    /** For a minute t when this person is free: the first minute after it when they aren't. */
    int freeUntil(int t) {
        merge();
        int end = hours.windowAt(t)[1];
        int k = upperBound(starts, t);
        return k < size ? Math.min(end, starts[k]) : end;
    }

    /** The first index whose value is at least x. */
    private int lowerBound(int[] values, int x) {
        int lo = 0, hi = size;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] < x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    /** The first index whose value is more than x. */
    private int upperBound(int[] values, int x) {
        int lo = 0, hi = size;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] <= x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
