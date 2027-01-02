class Solution {
    public int[][] fillSpecialGrid(int n) {
        int size = 1 << n;
        int[][] grid = new int[size][size];
        fillSquare(grid, 0, 0, size, 0);
        return grid;
    }

    private void fillSquare(int[][] grid, int r, int c, int span, int base) {
        if (span == 1) {
            grid[r][c] = base;
            return;
        }
        int half = span / 2;
        int block = half * half;
        // The first value of each quarter, laid out as the quarters are.
        int[][] starts = {{base + 3 * block, base}, {base + 2 * block, base + block}};
        fillSquare(grid, r, c + half, half, starts[0][1]);
        fillSquare(grid, r + half, c + half, half, starts[1][1]);
        fillSquare(grid, r + half, c, half, starts[1][0]);
        fillSquare(grid, r, c, half, starts[0][0]);
    }
}
