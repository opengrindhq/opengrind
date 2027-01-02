class Solution {
    public int countPathsWithXorValue(int[][] grid, int k) {
        final long MOD = 1_000_000_007L;
        final int VALUES = 16; // every number is below 16, so every XOR is too
        int m = grid.length;
        int n = grid[0].length;
        // For each column, the counts of the cell in the row above. A missing neighbour sends zeros.
        long[][] above = new long[n][VALUES];
        for (int i = 0; i < m; i++) {
            long[][] row = new long[n][];
            long[] left = new long[VALUES];
            for (int j = 0; j < n; j++) {
                int number = grid[i][j];
                long[] counts = new long[VALUES];
                if (i == 0 && j == 0) {
                    counts[number] = 1; // one path so far: the first cell alone
                } else {
                    for (int x = 0; x < VALUES; x++) {
                        // A path worth x here was worth `before` until this cell's number was XORed in.
                        int before = x ^ number;
                        long fromAbove = above[j][before];
                        long fromLeft = left[before];
                        counts[x] = (fromAbove + fromLeft) % MOD;
                    }
                }
                row[j] = counts;
                left = counts;
            }
            above = row;
        }
        return (int) above[n - 1][k];
    }
}
