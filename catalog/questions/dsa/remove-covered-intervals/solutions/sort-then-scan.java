class Solution {
    public int removeCoveredIntervals(int[][] intervals) {
        int[][] order = intervals.clone();
        Arrays.sort(order, (x, y) -> x[0] != y[0] ? Integer.compare(x[0], y[0]) : Integer.compare(y[1], x[1]));
        int kept = 0, furthest = -1;
        for (int[] interval : order) {
            int end = interval[1];
            if (end > furthest) {
                kept++;
                furthest = end;
            }
        }
        return kept;
    }
}
