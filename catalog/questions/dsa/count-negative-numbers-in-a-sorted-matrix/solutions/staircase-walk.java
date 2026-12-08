class Solution {
    public int countNegatives(int[][] grid) {
        int cols = grid[0].length;
        int col = cols - 1;
        int total = 0;
        for (int[] row : grid) {
            while (col >= 0 && row[col] < 0) {
                col--;
            }
            total += cols - 1 - col;
        }
        return total;
    }
}
