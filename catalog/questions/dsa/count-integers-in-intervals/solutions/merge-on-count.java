import java.util.ArrayList;
import java.util.List;

class CountIntervals {
    private final List<int[]> intervals = new ArrayList<>();

    public CountIntervals() {}

    public void add(int left, int right) {
        intervals.add(new int[] {left, right});
    }

    public int count() {
        if (intervals.isEmpty()) return 0;
        List<int[]> ordered = new ArrayList<>(intervals);
        ordered.sort((a, b) -> Integer.compare(a[0], b[0]));
        int covered = 0; // how many integers the finished runs hold
        // The run being grown.
        int runLeft = ordered.get(0)[0], runRight = ordered.get(0)[1];
        for (int[] interval : ordered) {
            int left = interval[0], right = interval[1];
            if (left > runRight) {
                covered += runRight - runLeft + 1;
                runLeft = left;
                runRight = right;
            } else {
                runRight = Math.max(runRight, right);
            }
        }
        return covered + runRight - runLeft + 1;
    }
}
