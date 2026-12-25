class Solution {
    public int countNegatives(int[][] grid) {
        int cols = grid[0].length;
        int total = 0;
        for (int[] row : grid) {
            int count = 0;  // negatives in this row
            for (int col = 0; col < cols; col++) {
                if (row[col] < 0) {
                    count++;
                }
            }
            total += count;
        }
        return total;
    }
}
