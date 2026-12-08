class NumMatrix {
    constructor(matrix, matrixRowSize, matrixColSize) {
        this.sums = Array.from({ length: matrixRowSize + 1 }, () => new Array(matrixColSize + 1).fill(0));
        for (let r = 0; r < matrixRowSize; r++) {
            for (let c = 0; c < matrixColSize; c++) {
                this.sums[r + 1][c + 1] = matrix[r][c] + this.sums[r][c + 1] + this.sums[r + 1][c] - this.sums[r][c];
            }
        }
    }

    sumRegion(row1, col1, row2, col2) {
        const s = this.sums;
        return s[row2 + 1][col2 + 1] - s[row1][col2 + 1] - s[row2 + 1][col1] + s[row1][col1];
    }
}
