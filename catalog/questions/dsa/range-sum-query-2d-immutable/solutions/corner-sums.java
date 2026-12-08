class NumMatrix {
    private final int[][] sums;

    public NumMatrix(int[][] matrix, int matrixRowSize, int matrixColSize) {
        sums = new int[matrixRowSize + 1][matrixColSize + 1];
        for (int r = 0; r < matrixRowSize; r++) {
            for (int c = 0; c < matrixColSize; c++) {
                sums[r + 1][c + 1] = matrix[r][c] + sums[r][c + 1] + sums[r + 1][c] - sums[r][c];
            }
        }
    }

    public int sumRegion(int row1, int col1, int row2, int col2) {
        return sums[row2 + 1][col2 + 1] - sums[row1][col2 + 1] - sums[row2 + 1][col1] + sums[row1][col1];
    }
}
