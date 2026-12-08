class NeighborSum {
    private final int[][] grid;
    private final int n;
    private final int[] rowOf, colOf;  // where each value sits, indexed by the value

    public NeighborSum(int[][] grid) {
        this.grid = grid;
        this.n = grid.length;
        this.rowOf = new int[n * n];
        this.colOf = new int[n * n];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++) {
                rowOf[grid[r][c]] = r;
                colOf[grid[r][c]] = c;
            }
    }

    public int adjacentSum(int value) {
        return sumAround(value, new int[][] {{-1, 0}, {1, 0}, {0, -1}, {0, 1}});
    }

    public int diagonalSum(int value) {
        return sumAround(value, new int[][] {{-1, -1}, {-1, 1}, {1, -1}, {1, 1}});
    }

    private int sumAround(int value, int[][] steps) {
        int total = 0;
        for (int[] s : steps) {
            int r = rowOf[value] + s[0], c = colOf[value] + s[1];
            if (r >= 0 && r < n && c >= 0 && c < n) total += grid[r][c];
        }
        return total;
    }
}
