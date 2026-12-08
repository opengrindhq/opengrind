class Solution {
    public int mergeStones(int[] stones, int k) {
        int n = stones.length;
        if ((n - 1) % (k - 1) != 0) return -1;
        int[] prefix = new int[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stones[i];
        // best[i][j]: the least cost to merge piles i to j, when that stretch is long enough to end as one pile.
        int[][] best = new int[n][n];
        for (int len = 2; len <= n; len++) {
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                int cost = Integer.MAX_VALUE;
                for (int m = i; m < j; m += k - 1) cost = Math.min(cost, best[i][m] + best[m + 1][j]);
                if ((len - 1) % (k - 1) == 0) cost += prefix[j + 1] - prefix[i];
                best[i][j] = cost;
            }
        }
        return best[0][n - 1];
    }
}
