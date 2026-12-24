import java.util.ArrayList;
import java.util.List;

class RecentCounter {
    private final List<Integer> times = new ArrayList<>();  // strictly increasing, so it stays sorted

    public RecentCounter() {}

    public int ping(int t) {
        int start = t - 3000;  // the oldest time that still counts
        times.add(t);
        int old = firstAtLeast(start);  // how many times are before start
        int count = times.size() - old;
        return count;
    }

    /** The position of the first time that is at least start. The newest time always is. */
    private int firstAtLeast(int start) {
        int low = 0, high = times.size() - 1;
        while (low < high) {
            int mid = (low + high) / 2;
            if (times.get(mid) < start) low = mid + 1;
            else high = mid;
        }
        return low;
    }
}
