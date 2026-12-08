class Solution {
    public int countPyramids(int[][] grid) {
        int[][] upsideDown = new int[grid.length][];
        for (int r = 0; r < grid.length; r++) {
            upsideDown[r] = grid[grid.length - 1 - r];
        }
        return countApexes(upsideDown) + countApexes(grid);
    }

    // rows run from the base outward. Padding with a zero at each end lets edge cells see barren ground.
    private int countApexes(int[][] rows) {
        int width = rows[0].length;
        int[] below = new int[width + 2];
        int total = 0;
        for (int[] row : rows) {
            int[] height = new int[width + 2];
            for (int c = 0; c < width; c++) {
                if (row[c] == 1) {
                    height[c + 1] = 1 + Math.min(below[c], Math.min(below[c + 1], below[c + 2]));
                    total += height[c + 1] - 1;
                }
            }
            below = height;
        }
        return total;
    }
}
