class Solution {
    public int minimumOperations(int[][] grid) {
        int total = 0;
        for (int col = 0; col < grid[0].length; col++) {
            int below = -1;  // the value the next cell has to beat
            for (int[] row : grid) {
                int value = Math.max(row[col], below + 1);
                total += value - row[col];
                below = value;
            }
        }
        return total;
    }
}
