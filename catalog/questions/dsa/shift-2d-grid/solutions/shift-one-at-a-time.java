class Solution {
    public List<List<Integer>> shiftGrid(int[][] grid, int k) {
        int m = grid.length, n = grid[0].length;
        for (int shift = 1; shift <= k; shift++) {
            int last = grid[m - 1][n - 1];
            int[][] moved = new int[m][n];
            for (int i = 0; i < m; i++) {
                for (int j = 0; j < n; j++) {
                    if (j > 0) moved[i][j] = grid[i][j - 1];
                    else if (i > 0) moved[i][j] = grid[i - 1][n - 1];
                    else moved[i][j] = last;
                }
            }
            grid = moved;
        }
        List<List<Integer>> out = new ArrayList<>();
        for (int[] cells : grid) {
            List<Integer> row = new ArrayList<>();
            for (int value : cells) row.add(value);
            out.add(row);
        }
        return out;
    }
}
