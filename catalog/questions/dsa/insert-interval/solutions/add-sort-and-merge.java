import java.util.*;

class Solution {
    public List<List<Integer>> insert(int[][] intervals, int[] newInterval) {
        // Add the new interval, sort everything by start, then merge neighbours that share a point.
        int[][] ordered = Arrays.copyOf(intervals, intervals.length + 1);
        ordered[intervals.length] = newInterval;
        Arrays.sort(ordered, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        List<List<Integer>> merged = new ArrayList<>();
        for (int[] interval : ordered) {
            int start = interval[0], end = interval[1];
            if (!merged.isEmpty() && start <= merged.get(merged.size() - 1).get(1)) {
                List<Integer> last = merged.get(merged.size() - 1);
                last.set(1, Math.max(last.get(1), end));
            } else {
                merged.add(new ArrayList<>(Arrays.asList(start, end)));
            }
        }
        return merged;
    }
}
