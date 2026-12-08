class Solution {
    public int countSubmatrices(int[][] grid, int k) {
        int width = grid[0].length;
        // columnSums[c] holds the total of the rectangle from the top-left cell down to the current row, out to column c.
        int[] columnSums = new int[width];
        int count = 0;
        for (int[] row : grid) {
            int running = 0;
            for (int c = 0; c < width; c++) {
                running += row[c];
                columnSums[c] += running;
                if (columnSums[c] <= k) {
                    count++;
                }
            }
        }
        return count;
    }
}
