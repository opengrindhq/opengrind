import java.util.ArrayList;

class CountIntervals {
    // Stored intervals, sorted and disjoint: starts.get(i) .. ends.get(i).
    private final ArrayList<Integer> starts = new ArrayList<>();
    private final ArrayList<Integer> ends = new ArrayList<>();
    private long total = 0;

    public CountIntervals() {}

    public void add(int left, int right) {
        int first = firstAtLeast(ends, left);
        int last = firstAbove(starts, right);
        if (first == last) {
            starts.add(first, left);
            ends.add(first, right);
            total += (long) right - left + 1;
            return;
        }
        int lo = Math.min(left, starts.get(first));
        int hi = Math.max(right, ends.get(last - 1));
        long removed = 0;
        for (int i = first; i < last; i++) removed += (long) ends.get(i) - starts.get(i) + 1;
        starts.set(first, lo);
        ends.set(first, hi);
        starts.subList(first + 1, last).clear();
        ends.subList(first + 1, last).clear();
        total += (long) hi - lo + 1 - removed;
    }

    public int count() {
        return (int) total;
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
