import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

/**
 * Lists of intervals of time. An interval is an int[] {start, end} of minutes. It holds start and every minute up
 * to end, but not end itself, so {600, 660} is 10:00 to 11:00 and 11:00 is outside it. Lists are kept in time order.
 */
final class Intervals {
    private Intervals() {}

    /** The same minutes as the given intervals, in time order, with overlapping and touching intervals joined. */
    static List<int[]> merge(List<int[]> intervals) {
        List<int[]> sorted = new ArrayList<>(intervals);
        sorted.sort(Comparator.<int[]>comparingInt(x -> x[0]).thenComparingInt(x -> x[1]));
        List<int[]> out = new ArrayList<>();
        for (int[] interval : sorted) {
            int[] last = out.isEmpty() ? null : out.get(out.size() - 1);
            if (last != null && interval[0] <= last[1]) {
                last[1] = interval[1];
            } else {
                out.add(new int[] {interval[0], interval[1]});
            }
        }
        return out;
    }

    /**
     * The parts of the windows that no busy interval covers.
     * Both lists are in time order, and busy is merged: no two of its intervals overlap or touch.
     */
    static List<int[]> subtract(List<int[]> windows, List<int[]> busy) {
        List<int[]> out = new ArrayList<>();
        int first = 0;
        for (int[] w : windows) {
            while (first < busy.size() && busy.get(first)[1] <= w[0]) first++;
            int cursor = w[0];
            for (int i = first; i < busy.size() && busy.get(i)[0] < w[1]; i++) {
                int[] b = busy.get(i);
                if (b[0] > cursor) out.add(new int[] {cursor, b[0]});
                cursor = Math.max(cursor, b[1]);
            }
            if (cursor < w[1]) out.add(new int[] {cursor, w[1]});
        }
        return out;
    }

    /** The minutes that are in both lists. Neither list overlaps itself. */
    static List<int[]> intersect(List<int[]> a, List<int[]> b) {
        List<int[]> out = new ArrayList<>();
        int i = 0, j = 0;
        while (i < a.size() && j < b.size()) {
            int start = Math.max(a.get(i)[0], b.get(j)[0]);
            int end = Math.min(a.get(i)[1], b.get(j)[1]);
            if (start < end) {
                out.add(new int[] {start, end});
                i++;
                j++;
            } else if (a.get(i)[1] <= b.get(j)[1]) {
                i++;
            } else {
                j++;
            }
        }
        return out;
    }
}
