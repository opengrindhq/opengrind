class Solution {
    public int countPathsWithXorValue(int[][] grid, int k) {
        final long MOD = 1000000007L;
        int m = grid.length, n = grid[0].length;
        // above[j][x]: paths to the cell in the row above, column j, whose XOR is x.
        long[][] above = new long[n][16];
        for (int r = 0; r < m; r++) {
            long[][] current = new long[n][16];
            for (int j = 0; j < n; j++) {
                int g = grid[r][j];
                if (r == 0 && j == 0) {
                    current[j][g] = 1;
                    continue;
                }
                for (int x = 0; x < 16; x++) {
                    if (r > 0) current[j][x ^ g] = (current[j][x ^ g] + above[j][x]) % MOD;
                    if (j > 0) current[j][x ^ g] = (current[j][x ^ g] + current[j - 1][x]) % MOD;
                }
            }
            above = current;
        }
        return (int) above[n - 1][k];
    }
}
