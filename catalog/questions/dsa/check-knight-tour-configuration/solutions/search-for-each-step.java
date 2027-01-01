class Solution {
    private int[] find(int[][] grid, int wanted) {
        // Look row by row until the wanted step number turns up.
        int n = grid.length;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == wanted) return new int[] {r, c};
            }
        }
        return new int[] {-1, -1};
    }

    public boolean checkValidGrid(int[][] grid) {
        int n = grid.length;
        if (grid[0][0] != 0) return false;
        int row = 0, col = 0;  // where the knight stands now
        for (int step = 0; step < n * n - 1; step++) {
            int nextStep = step + 1;
            int[] next = find(grid, nextStep);
            int nextRow = next[0], nextCol = next[1];
            int rowGap = Math.abs(row - nextRow);
            int colGap = Math.abs(col - nextCol);
            if (Math.min(rowGap, colGap) != 1 || Math.max(rowGap, colGap) != 2) return false;
            row = nextRow;
            col = nextCol;
        }
        return true;
    }
}
