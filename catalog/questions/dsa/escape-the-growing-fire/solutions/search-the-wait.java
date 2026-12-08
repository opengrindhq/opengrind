class Solution {
    private static final int FOREVER = 1000000000;
    private static final int UNREACHED = 2000000000;
    private static final int[] DR = {1, -1, 0, 0};
    private static final int[] DC = {0, 0, 1, -1};

    public int maximumMinutes(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;

        // fire[r][c]: the minute the fire reaches the cell if it starts now.
        int[][] fire = new int[rows][cols];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                fire[r][c] = UNREACHED;
                if (grid[r][c] == 1) {
                    fire[r][c] = 0;
                    queue.add(new int[] {r, c});
                }
            }
        }
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            for (int k = 0; k < 4; k++) {
                int nr = cell[0] + DR[k], nc = cell[1] + DC[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] != 2 && fire[nr][nc] == UNREACHED) {
                    fire[nr][nc] = fire[cell[0]][cell[1]] + 1;
                    queue.add(new int[] {nr, nc});
                }
            }
        }

        if (!canWait(grid, fire, 0)) return -1;
        if (canWait(grid, fire, FOREVER)) return FOREVER;
        int low = 0, high = rows * cols;
        while (high - low > 1) {
            int middle = (low + high) / 2;
            if (canWait(grid, fire, middle)) {
                low = middle;
            } else {
                high = middle;
            }
        }
        return low;
    }

    // Walk from the start after waiting `wait` minutes; a cell is entered only before the fire reaches it,
    // and the safehouse may be reached in the same minute the fire arrives.
    private boolean canWait(int[][] grid, int[][] fire, long wait) {
        int rows = grid.length, cols = grid[0].length;
        if (wait >= fire[0][0]) return false;
        int[][] steps = new int[rows][cols];
        for (int[] row : steps) java.util.Arrays.fill(row, -1);
        steps[0][0] = 0;
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[] {0, 0});
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int r = cell[0], c = cell[1];
            for (int k = 0; k < 4; k++) {
                int nr = r + DR[k], nc = c + DC[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 2 || steps[nr][nc] != -1) continue;
                long arrive = wait + steps[r][c] + 1;
                if (nr == rows - 1 && nc == cols - 1) {
                    if (arrive <= fire[nr][nc]) return true;
                } else if (arrive < fire[nr][nc]) {
                    steps[nr][nc] = steps[r][c] + 1;
                    queue.add(new int[] {nr, nc});
                }
            }
        }
        return false;
    }
}
