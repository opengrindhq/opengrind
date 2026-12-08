import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/** One person's calendar: their working hours and the times they're busy. */
final class Person {
    final String name;
    Hours hours = new Hours();
    // The busy times, merged and in time order: the k-th runs from starts[k] up to ends[k]. Merged, so both arrays
    // are sorted and a binary search finds the busy times near any minute. Only the first size entries are used.
    private int[] starts = new int[4];
    private int[] ends = new int[4];
    private int size = 0;

    Person(String name) {
        this.name = name;
    }

    /** Replaces the working hours, for every day. */
    void setHours(String start, String end) {
        hours = new Hours(start, end);
    }

    /** Marks [start, end) busy. A busy time that ends at or before it starts is ignored. */
    void addBusy(int start, int end) {
        if (start >= end) return;
        int i = lowerBound(ends, start);   // the first busy time that ends at or after this one starts
        int j = upperBound(starts, end);   // one past the last that starts at or before this one ends
        if (i < j) {
            start = Math.min(start, starts[i]);
            end = Math.max(end, ends[j - 1]);
        }
        int newSize = size - (j - i) + 1;
        if (newSize > starts.length) {
            starts = Arrays.copyOf(starts, newSize * 2);
            ends = Arrays.copyOf(ends, newSize * 2);
        }
        System.arraycopy(starts, j, starts, i + 1, size - j);
        System.arraycopy(ends, j, ends, i + 1, size - j);
        starts[i] = start;
        ends[i] = end;
        size = newSize;
    }

    /** The busy times that overlap [lo, hi), in time order. */
    List<int[]> busyBetween(int lo, int hi) {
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
