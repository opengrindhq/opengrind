class Vector2D {
    private final int[][] rows;
    private int row = 0;
    private int col = 0;

    public Vector2D(int[][] vec) {
        this.rows = vec;
    }

    // Move past rows with no values left, empty rows included.
    private void skipFinished() {
        while (row < rows.length && col == rows[row].length) {
            row++;
            col = 0;
        }
    }

    public int next() {
        skipFinished();
        int[] current = rows[row];
        int value = current[col];
        col++;
        return value;
    }

    public boolean hasNext() {
        skipFinished();
        return row < rows.length;
    }
}
