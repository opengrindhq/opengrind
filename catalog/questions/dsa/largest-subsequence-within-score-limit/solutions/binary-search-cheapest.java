class Solution {
    public int longestWithinLimit(int[] values, int limit) {
        int lo = 0, hi = values.length;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (minScore(values, mid) <= limit) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo;
    }

    private long minScore(int[] values, int k) {
        long[] costs = new long[values.length];
        for (int i = 0; i < values.length; i++) {
            costs[i] = (long) k * (i + 1) + values[i];
        }
        Arrays.sort(costs);
        long total = 0;
        for (int i = 0; i < k; i++) {
            total += costs[i];
        }
        return total;
    }
}
