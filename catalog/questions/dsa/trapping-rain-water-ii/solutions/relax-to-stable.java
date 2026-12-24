class Solution {
    public int trapRainWater(int[][] heightMap) {
        int rows = heightMap.length, cols = heightMap[0].length;
        final int FAR = 1_000_000_000;  // above any height
        // Border cells sit at their own height. Interior cells start at FAR, above any possible level.
        int[][] level = new int[rows][cols];
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                boolean border = r == 0 || r == rows - 1 || c == 0 || c == cols - 1;
                level[r][c] = border ? heightMap[r][c] : FAR;
            }
        }

        boolean changed = true;
        while (changed) {
            changed = false;
            for (int r = 1; r < rows - 1; r++) {
                for (int c = 1; c < cols - 1; c++) {
                    int lowestWall = Math.min(
                        Math.min(level[r - 1][c], level[r + 1][c]), Math.min(level[r][c - 1], level[r][c + 1]));
                    int newLevel = Math.max(heightMap[r][c], lowestWall);
                    if (newLevel < level[r][c]) {
                        level[r][c] = newLevel;
                        changed = true;
                    }
                }
            }
        }

        int total = 0;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) total += level[r][c] - heightMap[r][c];
        }
        return total;
    }
}
