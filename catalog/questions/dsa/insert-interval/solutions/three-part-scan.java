import java.util.*;

class Solution {
    public List<List<Integer>> insert(int[][] intervals, int[] newInterval) {
        List<List<Integer>> result = new ArrayList<>();
        int start = newInterval[0], end = newInterval[1];
        int i = 0, n = intervals.length;
        // Intervals that end before the new one starts stay as they are.
        while (i < n && intervals[i][1] < start) {
            result.add(Arrays.asList(intervals[i][0], intervals[i][1]));
            i++;
        }
        // Every interval that overlaps or touches the new one is merged into it.
        while (i < n && intervals[i][0] <= end) {
            int[] current = intervals[i];
            start = Math.min(start, current[0]);
            end = Math.max(end, current[1]);
            i++;
        }
        result.add(Arrays.asList(start, end));
        // The rest start after the merged interval ends, so they are copied unchanged.
        while (i < n) {
            result.add(Arrays.asList(intervals[i][0], intervals[i][1]));
            i++;
        }
        return result;
    }
}
