class Solution {
    public long sellingWood(int m, int n, int[][] prices) {
        long[][] best = new long[m + 1][n + 1];
        for (int[] p : prices) best[p[0]][p[1]] = p[2];
        for (int h = 1; h <= m; h++) {
            for (int w = 1; w <= n; w++) {
                long value = best[h][w];
                // Cuts across the height, then across the width, using pieces that are already filled in.
                for (int i = 1; i <= h / 2; i++) value = Math.max(value, best[i][w] + best[h - i][w]);
                for (int j = 1; j <= w / 2; j++) value = Math.max(value, best[h][j] + best[h][w - j]);
                best[h][w] = value;
            }
        }
        return best[m][n];
    }
}
