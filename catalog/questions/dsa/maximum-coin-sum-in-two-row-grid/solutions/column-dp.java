class Solution {
    public int maxCoins(int[][] grid) {
        int free = 0, busy = 0;
        for (int j = 0; j < grid[0].length; j++) {
            int best = Math.max(grid[0][j], grid[1][j]);
            int nextFree = Math.max(free, busy);
            busy = free + best;
            free = nextFree;
        }
        return Math.max(free, busy);
    }
}
