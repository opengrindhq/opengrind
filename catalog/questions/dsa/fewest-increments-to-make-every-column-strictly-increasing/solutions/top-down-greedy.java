class Solution {
    public int minimumOperations(int[][] grid) {
        int total = 0;
        for (int col = 0; col < grid[0].length; col++) {
            int above = -1;  // what the cell above ended at; -1 lets the top cell stay
            for (int row = 0; row < grid.length; row++) {
                int value = grid[row][col];
                int ended = Math.max(value, above + 1);
                int added = ended - value;
                total += added;
                above = ended;
            }
        }
        return total;
    }
}
