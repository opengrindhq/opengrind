class Solution {
    public long gridGame(int[][] grid) {
        int n = grid[0].length;
        long topRight = 0;
        for (int v : grid[0]) topRight += v;
        long bottomLeft = 0;
        long best = Long.MAX_VALUE;
        for (int j = 0; j < n; j++) {
            topRight -= grid[0][j];
            best = Math.min(best, Math.max(topRight, bottomLeft));
            bottomLeft += grid[1][j];
        }
        return best;
    }
}
