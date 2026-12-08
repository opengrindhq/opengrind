class Solution {
    public long maxWeight(int[][] intervals) {
        int n = intervals.length;
        int[][] items = intervals.clone();
        Arrays.sort(items, (a, b) -> Integer.compare(a[1], b[1]));
        int[] ends = new int[n];
        for (int i = 0; i < n; i++) ends[i] = items[i][1];
        // previous[i] counts the intervals that end before interval i starts.
        int[] previous = new int[n];
        for (int i = 0; i < n; i++) previous[i] = lowerBound(ends, items[i][0]);
        // best[j] is the most weight from at most `picks` entries among the first j sorted intervals.
        long[] best = new long[n + 1];
        for (int round = 0; round < 4; round++) {
            long[] cur = new long[n + 1];
            for (int i = 0; i < n; i++) {
                cur[i + 1] = Math.max(cur[i], items[i][2] + best[previous[i]]);
            }
            best = cur;
        }
        return best[n];
    }

    private static int lowerBound(int[] sorted, int key) {
        int lo = 0, hi = sorted.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (sorted[mid] < key) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
