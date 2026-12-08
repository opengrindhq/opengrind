class Solution {
    public int minSearchCost(int[] keys, int[] freq) {
        int n = keys.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + freq[i];
        // cost[i][j] is the best cost for keys i .. j-1; an empty range costs 0.
        long[][] cost = new long[n + 1][n + 1];
        for (int len = 1; len <= n; len++) {
            for (int i = 0; i + len <= n; i++) {
                int j = i + len;
                long best = Long.MAX_VALUE;
                for (int r = i; r < j; r++) best = Math.min(best, cost[i][r] + cost[r + 1][j]);
                cost[i][j] = best + prefix[j] - prefix[i];
            }
        }
        return (int) cost[0][n];
    }
}
