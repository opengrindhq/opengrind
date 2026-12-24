class NumMatrix {
    constructor(matrix, matrixRowSize, matrixColSize) {
        this.matrix = matrix;
    }

    sumRegion(row1, col1, row2, col2) {
        let answer = 0;
        for (let r = row1; r <= row2; r++) {
            for (let c = col1; c <= col2; c++) {
                answer += this.matrix[r][c];
            }
        }
        return answer;
    }
}
