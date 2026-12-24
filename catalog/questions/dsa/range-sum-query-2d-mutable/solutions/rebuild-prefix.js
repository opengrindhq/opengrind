class NumMatrix {
    /**
     * @param {number[][]} matrix
     */
    constructor(matrix) {
        this.matrix = matrix.map((row) => row.slice());
        this.prefix = this.build();
    }

    build() {
        // prefix[i][j] is the sum of every cell above row i and left of column j.
        const m = this.matrix.length, n = this.matrix[0].length;
        const prefix = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
        for (let i = 0; i < m; i++) {
            for (let j = 0; j < n; j++) {
                prefix[i + 1][j + 1] = this.matrix[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j];
            }
        }
        return prefix;
    }

    /**
     * @param {number} row
     * @param {number} col
     * @param {number} val
     * @return {void}
     */
    update(row, col, val) {
        this.matrix[row][col] = val;
        this.prefix = this.build();
    }

    /**
     * @param {number} row1
     * @param {number} col1
     * @param {number} row2
     * @param {number} col2
     * @return {number}
     */
    sumRegion(row1, col1, row2, col2) {
        let answer = this.prefix[row2 + 1][col2 + 1];
        const above = this.prefix[row1][col2 + 1];
        answer -= above;
        const left = this.prefix[row2 + 1][col1];
        answer -= left;
        const corner = this.prefix[row1][col1]; // above and left both held it, so it was taken away twice
        answer += corner;
        return answer;
    }
}
