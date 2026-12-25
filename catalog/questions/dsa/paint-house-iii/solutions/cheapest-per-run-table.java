import java.util.Arrays;

class Solution {
    private static final long INF = Long.MAX_VALUE / 4;

    public int minCost(int[] houses, int[][] cost, int m, int n, int target) {
        // before[c][k]: the least total up to the house before, which has colour c, with exactly k neighborhoods.
        // Row 0 and column 0 are never reached, so they stay at INF.
        long[][] before = table(n, target);
        for (int c = 1; c <= n; c++) before[c][1] = price(houses, cost, 0, c);
        for (int i = 1; i < m; i++) {
            long[][] now = table(n, target);
            for (int k = 1; k <= target; k++) {
                // With one neighborhood fewer: the cheapest colour, and the cheapest of the other colours.
                int cheapest = 1;
                for (int d = 2; d <= n; d++) {
                    if (before[d][k - 1] < before[cheapest][k - 1]) cheapest = d;
                }
                int second = 0;
                for (int d = 1; d <= n; d++) {
                    if (d != cheapest && before[d][k - 1] < before[second][k - 1]) second = d;
                }
                for (int c = 1; c <= n; c++) {
                    long paid = price(houses, cost, i, c);
                    long join = before[c][k];  // same colour as the house before: the count stays
                    int other = c == cheapest ? second : cheapest;
                    long start = before[other][k - 1];  // another colour: this house adds one to the count
                    if (paid == INF || Math.min(join, start) == INF) continue;
                    now[c][k] = paid + Math.min(join, start);
                }
            }
            before = now;
        }
        long answer = INF;
        for (int c = 1; c <= n; c++) answer = Math.min(answer, before[c][target]);
        return answer == INF ? -1 : (int) answer;
    }

    private long price(int[] houses, int[][] cost, int i, int colour) {
        if (houses[i] == 0) return cost[i][colour - 1];
        return houses[i] == colour ? 0 : INF;
    }

    private long[][] table(int n, int target) {
        long[][] rows = new long[n + 1][target + 1];
        for (long[] row : rows) Arrays.fill(row, INF);
        return rows;
    }
}
