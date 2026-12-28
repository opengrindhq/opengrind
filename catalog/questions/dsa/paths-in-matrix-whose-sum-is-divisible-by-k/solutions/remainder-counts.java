class Solution {
    public int numberOfPaths(int[][] grid, int k) {
        final long MOD = 1_000_000_007L;
        int m = grid.length;
        int n = grid[0].length;
        // For each column, the counts of the cell in the row above. A missing neighbour sends zeros.
        long[][] above = new long[n][k];
        for (int i = 0; i < m; i++) {
            long[][] row = new long[n][];
            long[] left = new long[k];
            for (int j = 0; j < n; j++) {
                int shift = grid[i][j] % k;
                long[] counts = new long[k];
                if (i == 0 && j == 0) {
                    counts[shift] = 1; // one route so far: the first cell alone
                } else {
                    for (int r = 0; r < k; r++) {
                        // A route that leaves r here left `before` until this cell's value was added.
                        int before = (r - shift + k) % k;
                        long fromAbove = above[j][before];
                        long fromLeft = left[before];
                        counts[r] = (fromAbove + fromLeft) % MOD;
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
