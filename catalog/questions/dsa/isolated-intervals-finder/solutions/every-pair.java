class Solution {
    public int[][] findIsolated(int[][] intervals) {
        int n = intervals.length;
        List<int[]> result = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            int start = intervals[i][0], end = intervals[i][1];
            boolean clear = true;
            for (int j = 0; j < n; j++) {
                int otherStart = intervals[j][0], otherEnd = intervals[j][1];
                if (i != j && start <= otherEnd && otherStart <= end) {
                    clear = false;
                    break;
                }
            }
            if (clear) result.add(new int[]{start, end});
        }
        result.sort((a, b) -> Integer.compare(a[0], b[0]));
        return result.toArray(new int[0][]);
    }
}
