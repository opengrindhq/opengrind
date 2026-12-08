class Solution {
    public int minCutCost(int n, int m, int k) {
        long[][][] memo = new long[n + 1][m + 1][n * m + 1];
        for (int h = 0; h <= n; h++) {
            for (int w = 0; w <= m; w++) {
                Arrays.fill(memo[h][w], -1);
            }
        }
        return (int) cut(n, m, k, memo);
    }

    private long cut(int h, int w, int kk, long[][][] memo) {
        if (kk == 0 || kk == h * w) return 0;
        if (memo[h][w][kk] >= 0) return memo[h][w][kk];
        long best = Long.MAX_VALUE;
        for (int i = 1; i < h; i++) {
            long cost = (long) w * w;
            for (int a = 0; a <= i * w; a++) {
                int b = kk - a;
                if (b < 0 || b > (h - i) * w) continue;
                best = Math.min(best, cost + cut(i, w, a, memo) + cut(h - i, w, b, memo));
            }
        }
        for (int j = 1; j < w; j++) {
            long cost = (long) h * h;
            for (int a = 0; a <= h * j; a++) {
                int b = kk - a;
                if (b < 0 || b > h * (w - j)) continue;
                best = Math.min(best, cost + cut(h, j, a, memo) + cut(h, w - j, b, memo));
            }
        }
        memo[h][w][kk] = best;
        return best;
    }
}
