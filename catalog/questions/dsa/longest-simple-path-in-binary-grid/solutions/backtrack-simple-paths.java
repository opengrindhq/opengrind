class Solution {
    public int longestSimplePath(int[][] grid, int sx, int sy, int dx, int dy) {
        if (grid[sx][sy] == 0 || grid[dx][dy] == 0) return -1;
        boolean[][] visited = new boolean[grid.length][grid[0].length];
        int[] best = {-1};
        walk(grid, visited, sx, sy, dx, dy, 0, best);
        return best[0];
    }

    private void walk(int[][] grid, boolean[][] visited, int x, int y, int dx, int dy, int steps, int[] best) {
        if (x == dx && y == dy) {
            best[0] = Math.max(best[0], steps);
            return;
        }
        visited[x][y] = true;
        int[] ddx = {-1, 1, 0, 0}, ddy = {0, 0, -1, 1};
        for (int k = 0; k < 4; k++) {
            int nx = x + ddx[k], ny = y + ddy[k];
            if (nx >= 0 && nx < grid.length && ny >= 0 && ny < grid[0].length
                    && grid[nx][ny] == 1 && !visited[nx][ny]) {
                walk(grid, visited, nx, ny, dx, dy, steps + 1, best);
            }
        }
        visited[x][y] = false;
    }
}
