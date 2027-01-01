class Solution {
    public int candlesHeight(int n, int k, int[][] queries) {
        int[] heights = new int[n + 1];
        for (int[] q : queries) {
            for (int i = q[0]; i <= q[1]; i++) heights[i]++;
        }
        int best = 0;
        for (int[] q : queries) {
            int[] after = heights.clone();
            for (int i = q[0]; i <= q[1]; i++) after[i]--;
            int count = 0;
            for (int i = 1; i <= n; i++) {
                if (after[i] == k) count++;
            }
            best = Math.max(best, count);
        }
        return best;
    }
}
