class Solution {
    public int maxTrailingZeros(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        // Each cell packs its count of 2s above its count of 5s, so one addition adds both counts.
        long shift = 1L << 20;
        long[][] pack = new long[m][n];
        long[][] up = new long[m][n], left = new long[m][n];
        long[][] down = new long[m][n], right = new long[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                long twos = 0, fives = 0;
                int v = grid[r][c];
                while (v % 2 == 0) { v /= 2; twos++; }
                v = grid[r][c];
                while (v % 5 == 0) { v /= 5; fives++; }
                pack[r][c] = twos * shift + fives;
            }
        }
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                up[r][c] = pack[r][c] + (r > 0 ? up[r - 1][c] : 0);
                left[r][c] = pack[r][c] + (c > 0 ? left[r][c - 1] : 0);
            }
        }
        for (int r = m - 1; r >= 0; r--) {
            for (int c = n - 1; c >= 0; c--) {
                down[r][c] = pack[r][c] + (r + 1 < m ? down[r + 1][c] : 0);
                right[r][c] = pack[r][c] + (c + 1 < n ? right[r][c + 1] : 0);
            }
        }
        long best = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                long[] verticals = {up[r][c], down[r][c]};
                long[] horizontals = {left[r][c], right[r][c]};
                for (long vertical : verticals) {
                    for (long horizontal : horizontals) {
                        // Both runs include the corner cell, so take it out once.
                        long total = vertical + horizontal - pack[r][c];
                        best = Math.max(best, Math.min(total / shift, total % shift));
                    }
                }
            }
        }
        return (int) best;
    }
}
