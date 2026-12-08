class Solution {
    public List<List<Integer>> lexSmallestPath(int[][] grid) {
        int n = grid.length, m = grid[0].length;
        boolean[][] ok = new boolean[n][m];
        for (int r = n - 1; r >= 0; r--) {
            for (int c = m - 1; c >= 0; c--) {
                if (grid[r][c] == 1) continue;
                if (r == n - 1 && c == m - 1) ok[r][c] = true;
                else ok[r][c] = (c + 1 < m && ok[r][c + 1]) || (r + 1 < n && ok[r + 1][c]);
            }
        }
        List<List<Integer>> path = new ArrayList<>();
        if (!ok[0][0]) {
            path.add(Arrays.asList(-1, -1));
            return path;
        }
        int r = 0, c = 0;
        path.add(Arrays.asList(0, 0));
        while (r != n - 1 || c != m - 1) {
            if (c + 1 < m && ok[r][c + 1]) c++;
            else r++;
            path.add(Arrays.asList(r, c));
        }
        return path;
    }
}
