class NumMatrix {
    private final int[][] matrix;

    public NumMatrix(int[][] matrix) {
        this.matrix = new int[matrix.length][];
        for (int i = 0; i < matrix.length; i++) this.matrix[i] = matrix[i].clone();
    }

    public void update(int row, int col, int val) {
        matrix[row][col] = val;
    }

    public int sumRegion(int row1, int col1, int row2, int col2) {
        int total = 0;
        for (int i = row1; i <= row2; i++)
            for (int j = col1; j <= col2; j++)
                total += matrix[i][j];
        return total;
    }
}
