class Solution {
    public long matrixSumQueries(int n, int[][] queries) {
        int[][] grid = new int[n][n];
        for (int[] query : queries) {
            int kind = query[0], index = query[1], value = query[2];
            if (kind == 0) {
                for (int c = 0; c < n; c++) grid[index][c] = value;
            } else {
                for (int r = 0; r < n; r++) grid[r][index] = value;
            }
        }
        long total = 0;
        for (int[] row : grid)
            for (int cell : row) total += cell;
        return total;
    }
}
