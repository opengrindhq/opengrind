class Solution {
    public int maxCoins(int[][] grid) {
        return bestTo(grid, grid[0].length - 1);
    }

    // The best total from column 0 up to and including this column.
    private int bestTo(int[][] grid, int column) {
        if (column < 0) {
            return 0;
        }
        int coin = Math.max(grid[0][column], grid[1][column]);
        int empty = bestTo(grid, column - 1);
        int before = bestTo(grid, column - 2);  // a coin here rules out the column before
        int taken = before + coin;
        int best = Math.max(empty, taken);
        return best;
    }
}
