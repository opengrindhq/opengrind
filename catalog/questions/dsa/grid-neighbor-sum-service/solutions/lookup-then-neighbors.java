class NeighborSum {
    private final int[][] grid;
    private final int n;
    private final int[][] where;  // where[value] is its row and column

    public NeighborSum(int[][] grid) {
        this.grid = grid;
        this.n = grid.length;
        this.where = new int[n * n][];
        for (int row = 0; row < n; row++)
            for (int col = 0; col < n; col++) where[grid[row][col]] = new int[] {row, col};
    }

    public int adjacentSum(int value) {
        return sumAround(value, new int[][] {{-1, 0}, {1, 0}, {0, -1}, {0, 1}});
    }

    public int diagonalSum(int value) {
        return sumAround(value, new int[][] {{-1, -1}, {-1, 1}, {1, -1}, {1, 1}});
    }

    private int sumAround(int value, int[][] steps) {
        int[] cell = where[value];
        int row = cell[0], col = cell[1];
        int total = 0;
        for (int[] step : steps) {
            int r = row + step[0], c = col + step[1];
            boolean inside = 0 <= r && r < n && 0 <= c && c < n;
            int add = inside ? grid[r][c] : 0;
            total += add;
        }
        return total;
    }
}
