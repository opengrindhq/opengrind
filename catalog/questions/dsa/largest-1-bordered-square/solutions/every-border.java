class Solution {
    public int largest1BorderedSquare(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int best = 0;  // side length of the largest bordered square found so far
        for (int top = 0; top < rows; top++) {
            for (int left = 0; left < cols; left++) {
                int room = Math.min(rows - top, cols - left);
                for (int size = best + 1; size <= room; size++) {
                    int bottom = top + size - 1, right = left + size - 1;
                    boolean bordered = true;
                    for (int c = left; c <= right; c++) {
                        if (grid[top][c] == 0 || grid[bottom][c] == 0) bordered = false;
                    }
                    for (int r = top; r <= bottom; r++) {
                        if (grid[r][left] == 0 || grid[r][right] == 0) bordered = false;
                    }
                    if (bordered) best = size;
                }
            }
        }
        return best * best;
    }
}
