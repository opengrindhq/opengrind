class Solution {
    public int largestNewIsland(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        boolean[][] free = new boolean[rows][cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                free[r][c] = grid[r][c] == 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] != 1) continue;
                for (int y = Math.max(0, r - 1); y < Math.min(rows, r + 2); y++)
                    for (int x = Math.max(0, c - 1); x < Math.min(cols, c + 2); x++)
                        free[y][x] = false;
            }
        }
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (!free[r][c]) continue;
                free[r][c] = false;
                ArrayDeque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[] {r, c});
                int size = 0;
                while (!stack.isEmpty()) {
                    int[] cell = stack.pop();
                    size++;
                    for (int[] step : steps) {
                        int ny = cell[0] + step[0], nx = cell[1] + step[1];
                        if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && free[ny][nx]) {
                            free[ny][nx] = false;
                            stack.push(new int[] {ny, nx});
                        }
                    }
                }
                best = Math.max(best, size);
            }
        }
        return best;
    }
}
