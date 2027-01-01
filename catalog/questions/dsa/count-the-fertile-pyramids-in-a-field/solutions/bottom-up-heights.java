class Solution {
    public int countPyramids(int[][] grid) {
        int rows = grid.length;
        int cols = grid[0].length;
        int total = 0;
        // Step -1 walks from the bottom row up, for pyramids. Step 1 walks from the top row down, for inverse pyramids.
        for (int step : new int[]{-1, 1}) {
            int first = step < 0 ? rows - 1 : 0;
            // `below` holds the heights of the row just finished. A zero added at each end stands for the barren
            // ground outside the plot.
            int[] below = new int[cols + 2];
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
        }
        return total;
    }
}
