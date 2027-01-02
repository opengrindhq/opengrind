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
        int[][] landings = {{r + power, c}, {r - power, c}, {r, c + power}, {r, c - power}};
        for (int[] landing : landings) {
            int nr = landing[0], nc = landing[1];
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && !onPath[nr][nc]) {
                total += ways(grid, onPath, nr, nc, mid);
            }
        }
        onPath[r][c] = false;
        return total;
    }
}
