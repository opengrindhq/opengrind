class Solution {
    public int countCenterPaths(int[][] grid) {
        int n = grid.length, mid = n / 2;
        boolean[][] onPath = new boolean[n][n];
        int[][] corners = {{0, 0}, {0, n - 1}, {n - 1, 0}, {n - 1, n - 1}};
        int total = 0;
        for (int[] corner : corners) {
            total += ways(grid, onPath, corner[0], corner[1], mid);
        }
        return total;
    }

    private int ways(int[][] grid, boolean[][] onPath, int r, int c, int mid) {
        int n = grid.length;
        if (r == mid && c == mid) return 1;
        onPath[r][c] = true;
        int total = 0, power = grid[r][c];
        int[][] dirs = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (int[] d : dirs) {
            int nr = r + d[0] * power, nc = c + d[1] * power;
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && !onPath[nr][nc]) {
                total += ways(grid, onPath, nr, nc, mid);
            }
        }
        onPath[r][c] = false;
        return total;
    }
}
