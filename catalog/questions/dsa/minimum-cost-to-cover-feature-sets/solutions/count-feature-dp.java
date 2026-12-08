class Solution {
    public int[] minCosts(int[] cost, int[] features) {
        int n = cost.length;
        final int INF = 1000000000;
        int[][] dp = new int[n + 1][4];
        for (int[] row : dp) {
            Arrays.fill(row, INF);
        }
        dp[0][0] = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i; j >= 0; j--) {
                for (int m = 0; m < 4; m++) {
                    if (dp[j][m] < INF) {
                        int nm = m | features[i];
                        dp[j + 1][nm] = Math.min(dp[j + 1][nm], dp[j][m] + cost[i]);
                    }
                }
            }
        }
        int[] res = new int[n];
        for (int k = 1; k <= n; k++) {
            res[k - 1] = dp[k][3] >= INF ? -1 : dp[k][3];
        }
        return res;
    }
}
