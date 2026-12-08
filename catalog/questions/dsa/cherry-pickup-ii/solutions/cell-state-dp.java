class Solution {
    public int cherryPickup(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        final int unreachable = -1;  // cherry totals are never negative
        // best[a][b]: most cherries with the robots in columns a and b on the current row
        int[][] best = new int[cols][cols];
        for (int[] line : best) Arrays.fill(line, unreachable);
        best[0][cols - 1] = grid[0][0] + grid[0][cols - 1];
        for (int row = 1; row < rows; row++) {
            int[][] next = new int[cols][cols];
            for (int[] line : next) Arrays.fill(line, unreachable);
            for (int a = 0; a < cols; a++)
                for (int b = 0; b < cols; b++) {
                    int prev = unreachable;
                    for (int x = Math.max(0, a - 1); x <= Math.min(cols - 1, a + 1); x++)
                        for (int y = Math.max(0, b - 1); y <= Math.min(cols - 1, b + 1); y++)
                            prev = Math.max(prev, best[x][y]);
                    if (prev == unreachable) continue;
                    int gain = (a == b) ? grid[row][a] : grid[row][a] + grid[row][b];
                    next[a][b] = prev + gain;
                }
            best = next;
        }
        int result = 0;
        for (int[] line : best)
            for (int value : line) result = Math.max(result, value);
        return result;
    }
}
