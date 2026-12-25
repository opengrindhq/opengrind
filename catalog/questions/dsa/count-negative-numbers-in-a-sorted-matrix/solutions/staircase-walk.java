class Solution {
    public int countNegatives(int[][] grid) {
        int cols = grid[0].length;
        int col = cols - 1;
        int total = 0;
        for (int[] row : grid) {
            while (col >= 0 && row[col] < 0) {
                col--;
            }
            int count = cols - 1 - col;  // every cell right of col is negative
            total += count;
        }
        return total;
    }
}
