import java.util.ArrayList;
import java.util.List;

class ExamTracker {
    private final List<Integer> times = new ArrayList<>();
    // prefix.get(k) is the total of the first k scores.
    private final List<Integer> prefix = new ArrayList<>();

    public ExamTracker() {
        prefix.add(0);
    }

    public void record(int time, int score) {
        times.add(time);
        prefix.add(prefix.get(prefix.size() - 1) + score);
    }

    public int totalScore(int startTime, int endTime) {
        int lo = firstAtLeast(startTime);
        // Times are integers, so the first one after endTime is the first at endTime + 1 or later.
        int hi = firstAtLeast(endTime + 1);
        return prefix.get(hi) - prefix.get(lo);
    }

    private int firstAtLeast(int value) {
        // Records before left are too early. Records from right on are at value or later.
        int left = 0, right = times.size();
        while (left < right) {
            int mid = (left + right) / 2;
            if (times.get(mid) < value) left = mid + 1;
            else right = mid;
        }
        return left;
    }
}
