class SubrectangleQueries {
    private final int[][] grid;

    public SubrectangleQueries(int[][] rectangle) {
        grid = new int[rectangle.length][];
        for (int r = 0; r < rectangle.length; r++) grid[r] = rectangle[r].clone();
    }

    public void updateSubrectangle(int row1, int col1, int row2, int col2, int newValue) {
        for (int r = row1; r <= row2; r++) {
            for (int c = col1; c <= col2; c++) grid[r][c] = newValue;
        }
    }

    public int getValue(int row, int col) {
        return grid[row][col];
    }
}
