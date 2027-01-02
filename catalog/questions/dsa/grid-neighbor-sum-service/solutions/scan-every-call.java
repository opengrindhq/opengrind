class NeighborSum {
    private final int[][] grid;
    private final int n;

    public NeighborSum(int[][] grid) {
        this.grid = grid;
        this.n = grid.length;
    }

    public int adjacentSum(int value) {
        return sumAround(value, new int[][] {{-1, 0}, {1, 0}, {0, -1}, {0, 1}});
    }

    public int diagonalSum(int value) {
        return sumAround(value, new int[][] {{-1, -1}, {-1, 1}, {1, -1}, {1, 1}});
    }

    private int sumAround(int value, int[][] steps) {
        int[] cell = findCell(value);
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

    private int[] findCell(int value) {
        for (int row = 0; row < n; row++)
            for (int col = 0; col < n; col++)
                if (grid[row][col] == value) return new int[] {row, col};
        return new int[] {-1, -1};  // never reached: the value is always in the grid
    }
}
