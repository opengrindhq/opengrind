class NumMatrix {
    /**
     * @param {number[][]} matrix
     */
    constructor(matrix) {
        this.matrix = matrix.map((row) => row.slice());
    }

    /**
     * @param {number} row
     * @param {number} col
     * @param {number} val
     * @return {void}
     */
    update(row, col, val) {
        this.matrix[row][col] = val;
    }

    /**
     * @param {number} row1
     * @param {number} col1
     * @param {number} row2
     * @param {number} col2
     * @return {number}
     */
    sumRegion(row1, col1, row2, col2) {
        let total = 0;
        for (let i = row1; i <= row2; i++) {
            for (let j = col1; j <= col2; j++) {
                total += this.matrix[i][j];
            }
        }
        return total;
    }
}
