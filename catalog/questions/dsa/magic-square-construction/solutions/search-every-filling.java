class Solution {
    private int n, total;
    private int[][] grid;
    private boolean[] used;
    private long rowsTried;

    private boolean fits(int r, int c) {
        int row = 0, column = 0, falling = 0, rising = 0;
        for (int i = 0; i < n; i++) {
            row += grid[r][i];
            column += grid[i][c];
            falling += grid[i][i];
            rising += grid[i][n - 1 - i];
        }
        if (c == n - 1 && row != total) return false;
        if (r == n - 1) {
            if (column != total) return false;
            if (c == 0 && rising != total) return false;
            if (c == n - 1 && falling != total) return false;
        }
        return true;
    }

    private boolean place(int cell) {
        if (cell == n * n) return true;
        int r = cell / n, c = cell % n;
        for (int value = 1; value <= n * n; value++) {
            if (used[value]) continue;
            grid[r][c] = value;
            used[value] = true;
            if (fits(r, c)) {
                boolean solved = place(cell + 1);
                if (cell == n - 1) rowsTried++;
                if (solved) return true;
            }
            used[value] = false;
            grid[r][c] = 0;
        }
        return false;
    }

    public int[][] magicSquare(int n) {
        this.n = n;
        total = n * (n * n + 1) / 2;
        grid = new int[n][n];
        used = new boolean[n * n + 1];
        rowsTried = 0;
        return place(0) ? grid : new int[0][0];
    }
}
