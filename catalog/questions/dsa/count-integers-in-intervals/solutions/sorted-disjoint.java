import java.util.ArrayList;

class CountIntervals {
    // Piece i runs from starts[i] to ends[i]. Pieces are sorted, and no two share an integer.
    private final ArrayList<Integer> starts = new ArrayList<>();
    private final ArrayList<Integer> ends = new ArrayList<>();
    private int total = 0; // how many integers the pieces hold

    public CountIntervals() {}

    public void add(int left, int right) {
        int first = firstAtLeast(ends, left); // first piece that ends at left or later
        int stop = firstAbove(starts, right); // first piece that starts after right
        int gained;
        if (first == stop) {
            gained = right - left + 1;
            starts.add(first, left);
            ends.add(first, right);
        } else {
            int last = stop - 1;
            int lo = Math.min(left, starts.get(first));
            int hi = Math.max(right, ends.get(last));
            int removed = 0;
            for (int i = first; i < stop; i++) removed += ends.get(i) - starts.get(i) + 1;
            int joined = hi - lo + 1;
            gained = joined - removed;
            starts.set(first, lo);
            ends.set(first, hi);
            starts.subList(first + 1, stop).clear();
            ends.subList(first + 1, stop).clear();
        }
        total += gained;
    }

    public int count() {
        return total;
    }

    // Smallest index whose value is at least x.
    private static int firstAtLeast(ArrayList<Integer> list, int x) {
        int lo = 0, hi = list.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (list.get(mid) < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // Smallest index whose value is greater than x.
    private static int firstAbove(ArrayList<Integer> list, int x) {
        int lo = 0, hi = list.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (list.get(mid) <= x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
