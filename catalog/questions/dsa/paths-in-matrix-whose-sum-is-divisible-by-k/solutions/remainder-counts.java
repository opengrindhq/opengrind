class Solution {
    public int numberOfPaths(int[][] grid, int k) {
        final long MOD = 1_000_000_007L;
        int m = grid.length;
        int n = grid[0].length;
        long[][] above = new long[n][k];
        for (int i = 0; i < m; i++) {
            long[][] row = new long[n][k];
            long[] left = new long[k];
            for (int j = 0; j < n; j++) {
                int shift = grid[i][j] % k;
                long[] counts = new long[k];
                if (i == 0 && j == 0) {
                    counts[shift] = 1;
                } else {
                    if (i > 0) {
                        for (int r = 0; r < k; r++) {
                            int t = (r + shift) % k;
                            counts[t] = (counts[t] + above[j][r]) % MOD;
                        }
                    }
                    if (j > 0) {
                        for (int r = 0; r < k; r++) {
                            int t = (r + shift) % k;
                            counts[t] = (counts[t] + left[r]) % MOD;
                        }
                    }
                }
                row[j] = counts;
                left = counts;
            }
            above = row;
        }
        return (int) above[n - 1][0];
    }
}
