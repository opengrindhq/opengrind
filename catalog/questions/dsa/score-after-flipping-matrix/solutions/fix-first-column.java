class Solution {
    public int matrixScore(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[] flip = new int[m];
        for (int i = 0; i < m; i++) flip[i] = grid[i][0] == 0 ? 1 : 0;
        int total = 0;
        for (int j = 0; j < n; j++) {
            int ones = 0;
            for (int i = 0; i < m; i++) ones += grid[i][j] ^ flip[i];
            ones = Math.max(ones, m - ones);
            total += ones << (n - 1 - j);
        }
        return total;
    }
}
