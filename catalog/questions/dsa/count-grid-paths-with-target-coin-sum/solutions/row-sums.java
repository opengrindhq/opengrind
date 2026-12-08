class Solution {
    public int countPaths(int[][] grid, int k) {
        final long MOD = 1000000007L;
        int n = grid.length, m = grid[0].length;
        long[][] prev = new long[m][k + 1];
        for (int i = 0; i < n; i++) {
            long[][] cur = new long[m][k + 1];
            for (int j = 0; j < m; j++) {
                int c = grid[i][j];
                if (c > k) continue;
                if (i == 0 && j == 0) {
                    cur[j][c] = 1;
                    continue;
                }
                if (i > 0) addShifted(cur[j], prev[j], c, k, MOD);
                if (j > 0) addShifted(cur[j], cur[j - 1], c, k, MOD);
            }
            prev = cur;
        }
        return (int) prev[m - 1][k];
    }

    private void addShifted(long[] target, long[] src, int c, int k, long mod) {
        for (int s = 0; s + c <= k; s++) {
            target[s + c] = (target[s + c] + src[s]) % mod;
        }
    }
}
