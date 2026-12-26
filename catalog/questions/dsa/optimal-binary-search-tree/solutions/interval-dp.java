class Solution {
    public int minSearchCost(int[] keys, int[] freq) {
        int n = keys.length;
        int[] prefix = new int[n + 1];
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + freq[k];
        // cost[i][j] is the cheapest tree for the keys at i .. j-1. A run with no keys costs 0.
        int[][] cost = new int[n + 1][n + 1];
        for (int length = 1; length <= n; length++) {
            for (int i = 0; i + length <= n; i++) {
                int j = i + length;
                int weight = prefix[j] - prefix[i];
                int cheapest = Integer.MAX_VALUE;
                for (int r = i; r < j; r++) {
                    // The key at r goes on top. Both sides are shorter runs, already solved.
                    int left = cost[i][r];
                    int right = cost[r + 1][j];
                    int total = weight + left + right;
                    cheapest = Math.min(cheapest, total);
                }
                cost[i][j] = cheapest;
            }
        }
        return cost[0][n];
    }
}
