class Solution {
    public int countPyramids(int[][] grid) {
        // Pyramids from the bottom row up, then inverse pyramids from the top row down.
        return countApexes(grid, grid.length - 1, -1) + countApexes(grid, 0, 1);
    }

    // Walk the rows from `first`, where the widest rows lie, toward the apexes. `below` and `height` have a
    // zero added at each end, so a cell on the edge sees barren ground outside the plot.
    private int countApexes(int[][] grid, int first, int step) {
        int rows = grid.length;
        int cols = grid[0].length;
        int[] below = new int[cols + 2];
        int total = 0;
        for (int i = 0; i < rows; i++) {
            int r = first + i * step;
            int[] height = new int[cols + 2];
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1) {
                    int smallest = Math.min(below[c], Math.min(below[c + 1], below[c + 2]));
                    height[c + 1] = smallest + 1;
                    total += smallest;
                }
            }
            below = height;
        }
        return total;
    }
}
