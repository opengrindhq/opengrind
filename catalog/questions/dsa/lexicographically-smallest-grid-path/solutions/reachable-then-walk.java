class Solution {
    public List<List<Integer>> lexSmallestPath(int[][] grid) {
        int n = grid.length, m = grid[0].length;
        // ok[r][c]: can a route from (r, c) still reach the finish?
        boolean[][] ok = new boolean[n][m];
        for (int r = n - 1; r >= 0; r--) {
            for (int c = m - 1; c >= 0; c--) {
                if (grid[r][c] == 1) continue;
                boolean right = c + 1 < m && ok[r][c + 1];
                boolean down = r + 1 < n && ok[r + 1][c];
                if (r == n - 1 && c == m - 1) ok[r][c] = true;  // the finish reaches itself
                else ok[r][c] = right || down;
            }
        }
        List<List<Integer>> path = new ArrayList<>();
        if (!ok[0][0]) {
            path.add(Arrays.asList(-1, -1));
            return path;
        }
        int row = 0, col = 0;
        path.add(Arrays.asList(0, 0));
        while (row != n - 1 || col != m - 1) {
            if (col + 1 < m && ok[row][col + 1]) col++;  // right is the smaller next cell
            else row++;
            path.add(Arrays.asList(row, col));
        }
        return path;
    }
}
