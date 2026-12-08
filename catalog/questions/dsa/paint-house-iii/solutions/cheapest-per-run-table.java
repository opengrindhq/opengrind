import java.util.Arrays;

class Solution {
    public int minCost(int[] houses, int[][] cost, int m, int n, int target) {
        final long INF = Long.MAX_VALUE / 4;
        // dp[c][k]: cheapest painting of the houses so far, the last one in colour c, with exactly k runs.
        long[][] dp = table(n, target, INF);
        for (int c = 1; c <= n; c++) {
            dp[c][1] = price(houses, cost, 0, c, INF);
        }
        for (int i = 1; i < m; i++) {
            long[][] next = table(n, target, INF);
            for (int k = 1; k <= target; k++) {
                int cheapest = 1;
                long rival = INF;  // cheapest colour other than `cheapest`, ending k - 1 runs
                if (k > 1) {
                    for (int d = 1; d <= n; d++) {
                        if (dp[d][k - 1] < dp[cheapest][k - 1]) cheapest = d;
                    }
                    for (int d = 1; d <= n; d++) {
                        if (d != cheapest) rival = Math.min(rival, dp[d][k - 1]);
                    }
                }
                for (int c = 1; c <= n; c++) {
                    long p = price(houses, cost, i, c, INF);
                    if (p >= INF) continue;
                    long best = dp[c][k];
                    if (k > 1) best = Math.min(best, c == cheapest ? rival : dp[cheapest][k - 1]);
                    if (best < INF) next[c][k] = p + best;
                }
            }
            dp = next;
        }
        long answer = INF;
        for (int c = 1; c <= n; c++) answer = Math.min(answer, dp[c][target]);
        return answer >= INF ? -1 : (int) answer;
    }

    private long price(int[] houses, int[][] cost, int i, int colour, long INF) {
        if (houses[i] == 0) return cost[i][colour - 1];
        return houses[i] == colour ? 0 : INF;
    }

    private long[][] table(int n, int target, long fill) {
        long[][] t = new long[n + 1][target + 1];
        for (long[] row : t) Arrays.fill(row, fill);
        return t;
    }
}
