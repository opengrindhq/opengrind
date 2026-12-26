class Solution {
    // A cell is free when it is water and none of its eight neighbours is land.
    private boolean isFree(int[][] grid, int r, int c) {
        int rows = grid.length, cols = grid[0].length;
        if (grid[r][c] == 1) return false;
        for (int dr = -1; dr <= 1; dr++) {
            for (int dc = -1; dc <= 1; dc++) {
                int y = r + dr, x = c + dc;
                if (y >= 0 && y < rows && x >= 0 && x < cols && grid[y][x] == 1) return false;
            }
        }
        return true;
    }

    public int largestNewIsland(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int best = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (!isFree(grid, r, c)) continue;
                // A fresh walk from every free cell, with no memory shared between walks.
                Set<Integer> seen = new HashSet<>();   // each cell as row * cols + column
                seen.add(r * cols + c);
                ArrayDeque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[] {r, c});
                while (!stack.isEmpty()) {
                    int[] cell = stack.pop();
                    for (int[] step : steps) {
                        int ny = cell[0] + step[0], nx = cell[1] + step[1];
                        if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && !seen.contains(ny * cols + nx) && isFree(grid, ny, nx)) {
                            seen.add(ny * cols + nx);
                            stack.push(new int[] {ny, nx});
                        }
                    }
                }
                best = Math.max(best, seen.size());
            }
        }
        return best;
    }
}
