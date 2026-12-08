class Solution {
    public int minDays(int[][] grid) {
        if (countIslands(grid) != 1) {
            return 0;
        }
        int rows = grid.length, cols = grid[0].length;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1) {
                    int[][] flipped = new int[rows][];
                    for (int i = 0; i < rows; i++) {
                        flipped[i] = grid[i].clone();
                    }
                    flipped[r][c] = 0;
                    if (countIslands(flipped) != 1) {
                        return 1;
                    }
                }
            }
        }
        return 2;
    }

    private static int countIslands(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        boolean[][] seen = new boolean[rows][cols];
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int islands = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1 && !seen[r][c]) {
                    islands++;
                    seen[r][c] = true;
                    ArrayDeque<int[]> queue = new ArrayDeque<>();
                    queue.add(new int[] {r, c});
                    while (!queue.isEmpty()) {
                        int[] cell = queue.poll();
                        for (int[] step : steps) {
                            int ny = cell[0] + step[0], nx = cell[1] + step[1];
                            if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] == 1 && !seen[ny][nx]) {
                                seen[ny][nx] = true;
                                queue.add(new int[] {ny, nx});
                            }
                        }
                    }
                }
            }
        }
        return islands;
    }
}
