import java.util.*;

class Solution {
    public int[] maxMinIntervalScore(int[] values) {
        int n = values.length;
        // The score only changes when an end passes a value, so the values are enough to try as ends.
        TreeSet<Integer> distinct = new TreeSet<>();
        for (int value : values) distinct.add(value);
        List<Integer> ends = new ArrayList<>(distinct);
        // One more end past the largest value, so an interval can also hold nothing.
        ends.add(ends.get(ends.size() - 1) + 1);
        int best = -n, worst = n;
        for (int i = 0; i < ends.size(); i++) {
            for (int j = i; j < ends.size(); j++) {
                int x = ends.get(i), y = ends.get(j);
                int inside = 0;
                for (int value : values) {
                    if (x <= value && value <= y) inside++;
                }
                int outside = n - inside;
                int score = inside - outside;
                best = Math.max(best, score);
                worst = Math.min(worst, score);
            }
        }
        return new int[]{best, worst};
    }
}
