class Solution {
    public int cherryPickup(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        final int unreachable = -1;  // cherry totals are never negative
        // best[a][b]: most cherries with the robots in columns a and b on the current row
        int[][] best = new int[cols][cols];
        for (int[] line : best) Arrays.fill(line, unreachable);
        int start = grid[0][0] + grid[0][cols - 1];
        best[0][cols - 1] = start;
        for (int row = 1; row < rows; row++) {
            int[][] filled = new int[cols][cols];
            for (int[] line : filled) Arrays.fill(line, unreachable);
            for (int a = 0; a < cols; a++) {
                int aFrom = Math.max(0, a - 1), aTo = Math.min(cols - 1, a + 1);
                for (int b = 0; b < cols; b++) {
                    int bFrom = Math.max(0, b - 1), bTo = Math.min(cols - 1, b + 1);
                    int prev = unreachable;
                    for (int x = aFrom; x <= aTo; x++)
                        for (int y = bFrom; y <= bTo; y++)
                            prev = Math.max(prev, best[x][y]);
                    if (prev == unreachable) continue;
                    int gain = (a == b) ? grid[row][a] : grid[row][a] + grid[row][b];
                    int total = prev + gain;
                    filled[a][b] = total;
                }
            }
            best = filled;
        }
        int result = 0;
        for (int[] line : best)
            for (int value : line) result = Math.max(result, value);
        return result;
    }
}
