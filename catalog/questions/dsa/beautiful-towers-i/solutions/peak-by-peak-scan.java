class Solution {
    public long maximumSumOfHeights(int[] heights) {
        int n = heights.length;
        long best = 0;
        for (int peak = 0; peak < n; peak++) {
            long total = heights[peak];
            long low = heights[peak];
            // Walk left: each tower keeps no more than the lowest tower passed so far.
            for (int j = peak - 1; j >= 0; j--) {
                low = Math.min(low, heights[j]);
                total += low;
            }
            low = heights[peak];
            for (int j = peak + 1; j < n; j++) {
                low = Math.min(low, heights[j]);
                total += low;
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
