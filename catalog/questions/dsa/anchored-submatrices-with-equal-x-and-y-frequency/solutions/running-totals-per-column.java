class Solution {
    public int numberOfSubmatrices(char[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[] diff = new int[cols];  // X minus Y over the rectangle from the corner down to the current row
        int[] xs = new int[cols];    // X count over the same rectangle
        int total = 0;
        for (int r = 0; r < rows; r++) {
            int rowDiff = 0, rowX = 0;
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 'X') {
                    rowDiff++;
                    rowX++;
                } else if (grid[r][c] == 'Y') {
                    rowDiff--;
                }
                // The rectangle one row up is already worked out. Add this row, from the left edge to column c.
                int aboveDiff = diff[c], aboveX = xs[c];
                diff[c] = aboveDiff + rowDiff;
                xs[c] = aboveX + rowX;
                if (diff[c] == 0 && xs[c] > 0) total++;
            }
        }
        return total;
    }
}
