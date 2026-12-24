class NumMatrix {
    constructor(matrix, matrixRowSize, matrixColSize) {
        // sums[r][c] is the total of every cell above row r and left of column c; the zero border needs no special case.
        this.sums = Array.from({ length: matrixRowSize + 1 }, () => new Array(matrixColSize + 1).fill(0));
        for (let r = 0; r < matrixRowSize; r++) {
            for (let c = 0; c < matrixColSize; c++) {
                const above = this.sums[r][c + 1];
                const left = this.sums[r + 1][c];
                const corner = this.sums[r][c];
                const total = matrix[r][c] + above + left - corner;
                this.sums[r + 1][c + 1] = total;
            }
        }
    }

    sumRegion(row1, col1, row2, col2) {
        const bottom = row2 + 1, right = col2 + 1;
        let answer = this.sums[bottom][right];
        const above = this.sums[row1][right];
        answer -= above;
        const left = this.sums[bottom][col1];
        answer -= left;
        const corner = this.sums[row1][col1]; // above and left both held it, so it was taken away twice
        answer += corner;
        return answer;
    }
}
