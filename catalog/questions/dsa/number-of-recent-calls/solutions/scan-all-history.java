import java.util.ArrayList;
import java.util.List;

class RecentCounter {
    private final List<Integer> times = new ArrayList<>();  // every request ever made

    public RecentCounter() {}

    public int ping(int t) {
        int start = t - 3000;  // the oldest time that still counts
        times.add(t);
        int count = 0;
        for (int x : times) {
            if (x >= start) count++;
        }
        return count;
    }
}
