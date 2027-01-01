class Solution {
    private static final int FOREVER = 1000000000;
    private static final int NEVER = 2000000000;
    private static final int[] DR = {1, -1, 0, 0};
    private static final int[] DC = {0, 0, 1, -1};

    public int maximumMinutes(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;

        // fire[r][c]: the minute the fire reaches the cell if it starts now; NEVER if it never does.
        int[][] fire = new int[rows][cols];
        List<int[]> burning = new ArrayList<>();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                fire[r][c] = grid[r][c] == 1 ? 0 : NEVER;
                if (grid[r][c] == 1) burning.add(new int[] {r, c});
            }
        }
        int minute = 0;
        while (!burning.isEmpty()) {
            minute++;
            List<int[]> caught = new ArrayList<>();
            for (int[] cell : burning) {
                for (int k = 0; k < 4; k++) {
                    int nr = cell[0] + DR[k], nc = cell[1] + DC[k];
                    if (open(grid, nr, nc) && fire[nr][nc] == NEVER) {
                        fire[nr][nc] = minute;
                        caught.add(new int[] {nr, nc});
                    }
                }
            }
            burning = caught;
        }

        int[][] arrive = walk(grid, fire, 0);
        if (arrive[rows - 1][cols - 1] == -1) return -1;
        if (walk(grid, fire, FOREVER)[rows - 1][cols - 1] != -1) return FOREVER;
        // Waiting rows * cols minutes outlasts every fire time, so it fails just as waiting forever does.
        int low = 0, high = rows * cols;
        while (high - low > 1) {
            int middle = (low + high) / 2;
            arrive = walk(grid, fire, middle);
            if (arrive[rows - 1][cols - 1] != -1) {
                low = middle; // every shorter wait works too
            } else {
                high = middle; // every longer wait fails too
            }
        }
        return low;
    }

    // True for a cell inside the grid that is not a wall.
    private boolean open(int[][] grid, int r, int c) {
        return r >= 0 && r < grid.length && c >= 0 && c < grid[0].length && grid[r][c] != 2;
    }

    // Wait, then walk. Returns the minute you arrive at each cell, or -1 where you can't get in time.
    private int[][] walk(int[][] grid, int[][] fire, int wait) {
        int rows = grid.length, cols = grid[0].length;
        int[][] arrive = new int[rows][cols];
        for (int[] row : arrive) Arrays.fill(row, -1);
        if (wait >= fire[0][0]) return arrive; // the fire reached the start while you waited
        arrive[0][0] = wait;
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[] {0, 0});
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int r = cell[0], c = cell[1];
            for (int k = 0; k < 4; k++) {
                int nr = r + DR[k], nc = c + DC[k];
                if (!open(grid, nr, nc) || arrive[nr][nc] != -1) continue;
                int minute = arrive[r][c] + 1;
                if (nr == rows - 1 && nc == cols - 1) {
                    if (minute <= fire[nr][nc]) { // the same minute is fine at the safehouse only
                        arrive[nr][nc] = minute;
                        return arrive;
                    }
                } else if (minute < fire[nr][nc]) {
                    arrive[nr][nc] = minute;
                    queue.add(new int[] {nr, nc});
                }
            }
        }
        return arrive;
    }
}
