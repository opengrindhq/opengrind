class Solution {
    public int maxCoins(int[][] grid) {
        // empty: the best total when the latest column has no coin; taken: when it has one.
        int empty = 0, taken = 0;
        for (int j = 0; j < grid[0].length; j++) {
            int coin = Math.max(grid[0][j], grid[1][j]);
            int nextEmpty = Math.max(empty, taken);
            taken = empty + coin;
            empty = nextEmpty;
        }
        return Math.max(empty, taken);
    }
}
