class Solution {
    public int countPaths(int[][] grid, int k) {
        final int MOD = 1_000_000_007;
        int n = grid.length, m = grid[0].length;
        int[] nobody = new int[k + 1];
        int[][] aboveRow = new int[m][k + 1];
        for (int i = 0; i < n; i++) {
            // row[j][total] is how many paths reach cell (i, j) with exactly that many coins.
            int[][] row = new int[m][k + 1];
            for (int j = 0; j < m; j++) {
                int coins = grid[i][j];
                int[] boxes = row[j];
                if (i == 0 && j == 0) {
                    if (coins <= k) boxes[coins] = 1;
                    continue;
                }
                int[] above = aboveRow[j];  // all zeros in the first row
                int[] left = j > 0 ? row[j - 1] : nobody;
                // Totals above k have no box: coins are never negative, so they can't come back down.
                for (int total = coins; total <= k; total++) {
                    int before = total - coins;
                    boxes[total] = (int) (((long) above[before] + left[before]) % MOD);
                }
            }
            aboveRow = row;
        }
        return aboveRow[m - 1][k];
    }
}
