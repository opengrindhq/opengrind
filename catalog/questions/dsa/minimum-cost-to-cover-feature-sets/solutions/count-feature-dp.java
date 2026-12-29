class Solution {
    public int[] minCosts(int[] cost, int[] features) {
        int n = cost.length;
        final int INF = 1000000000;
        // dp[j][m] is the cheapest total of j models whose masks combine to m.
        int[][] dp = new int[n + 1][4];
        for (int[] row : dp) {
            Arrays.fill(row, INF);
        }
        dp[0][0] = 0;
        for (int i = 0; i < n; i++) {
            int c = cost[i], f = features[i];
            // Going downward on j means model i is never counted twice.
            for (int j = i; j >= 0; j--) {
                for (int m = 0; m < 4; m++) {
                    int base = dp[j][m];
                    if (base < INF) {
                        int nm = m | f;
                        int old = dp[j + 1][nm];
                        int total = base + c;
                        int kept = Math.min(old, total);
                        dp[j + 1][nm] = kept;
                    }
                }
            }
        }
        int[] result = new int[n];
        for (int k = 1; k <= n; k++) {
            result[k - 1] = dp[k][3] < INF ? dp[k][3] : -1;
        }
        return result;
    }
}
