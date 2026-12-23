class Solution {
    public int maxAreaOfIsland(int[][] grid) {
        int m = grid.length, n = grid[0].length, best = 0;
        boolean[][] seen = new boolean[m][n];
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                boolean fresh = grid[r][c] == 1 && !seen[r][c]; // land that no walk has reached yet
                if (!fresh) continue;
                seen[r][c] = true;
                java.util.ArrayDeque<int[]> stack = new java.util.ArrayDeque<>();
                stack.push(new int[] {r, c});
                int area = 0;
                while (!stack.isEmpty()) {
                    int[] cell = stack.pop();
                    int y = cell[0], x = cell[1];
                    area++;
                    for (int[] step : steps) {
                        int ny = y + step[0], nx = x + step[1];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] == 1 && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            stack.push(new int[] {ny, nx});
                        }
                    }
                }
                best = Math.max(best, area);
            }
        }
        return best;
    }
}
