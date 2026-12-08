class Solution {
    public boolean containsCycle(char[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        boolean[][] seen = new boolean[rows][cols];
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (seen[r][c]) continue;
                seen[r][c] = true;
                ArrayDeque<int[]> queue = new ArrayDeque<>();
                queue.add(new int[]{r, c, -1, -1});  // cell, then the cell it was reached from
                while (!queue.isEmpty()) {
                    int[] cur = queue.poll();
                    int x = cur[0], y = cur[1];
                    for (int[] s : steps) {
                        int nx = x + s[0], ny = y + s[1];
                        if (nx < 0 || nx >= rows || ny < 0 || ny >= cols || grid[nx][ny] != grid[x][y]) continue;
                        if (nx == cur[2] && ny == cur[3]) continue;
                        if (seen[nx][ny]) return true;
                        seen[nx][ny] = true;
                        queue.add(new int[]{nx, ny, x, y});
                    }
                }
            }
        }
        return false;
    }
}
