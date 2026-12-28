class Solution {
    public long sellingWood(int m, int n, int[][] prices) {
        // best[h][w]: the most money from a piece h tall and w wide. It starts as the price of selling it whole.
        long[][] best = new long[m + 1][n + 1];
        for (int[] p : prices) best[p[0]][p[1]] = p[2];
        for (int h = 1; h <= m; h++) {
            for (int w = 1; w <= n; w++) {
                long whole = best[h][w];
                long value = whole;
                // Cut across, after i units of height. Both pieces are shorter, so their values are ready.
                for (int i = 1; i <= h / 2; i++) {
                    long top = best[i][w], bottom = best[h - i][w];
                    long across = top + bottom;
                    value = Math.max(value, across);
                }
                // Cut down, after j units of width. Both pieces are narrower.
                for (int j = 1; j <= w / 2; j++) {
                    long left = best[h][j], right = best[h][w - j];
                    long down = left + right;
                    value = Math.max(value, down);
                }
                best[h][w] = value;
            }
        }
        return best[m][n];
    }
}
