class Solution {
    public int countPyramids(int[][] grid) {
        int count = 0;
        for (int r = 0; r < grid.length; r++) {
            for (int c = 0; c < grid[0].length; c++) {
                int added = 0;
                if (grid[r][c] == 1) {
                    int pyramid = grow(grid, r, c, 1);
                    int inverse = grow(grid, r, c, -1);
                    added = (pyramid - 1) + (inverse - 1);
                }
                count += added;
            }
        }
        return count;
    }

    // How many rows fit, starting at a fertile apex and moving by `step`, each row one cell wider on both sides.
    private int grow(int[][] grid, int r, int c, int step) {
        int rows = grid.length;
        int cols = grid[0].length;
        int height = 1;
        while (true) {
            int row = r + height * step;
            int left = c - height;
            int right = c + height;
            if (row < 0 || row >= rows || left < 0 || right >= cols) return height;
            for (int col = left; col <= right; col++) {
                if (grid[row][col] != 1) return height;
            }
            height++;
        }
    }
}
