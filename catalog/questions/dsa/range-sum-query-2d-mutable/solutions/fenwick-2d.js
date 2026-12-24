class NumMatrix {
    /**
     * @param {number[][]} matrix
     */
    constructor(matrix) {
        this.m = matrix.length;
        this.n = matrix[0].length;
        this.values = matrix.map((row) => row.slice());
        // Totals from the top left corner, used once, so each block's sum is set in constant time.
        const prefix = Array.from({ length: this.m + 1 }, () => new Array(this.n + 1).fill(0));
        for (let i = 1; i <= this.m; i++) {
            for (let j = 1; j <= this.n; j++) {
                prefix[i][j] = matrix[i - 1][j - 1] + prefix[i - 1][j] + prefix[i][j - 1] - prefix[i - 1][j - 1];
            }
        }
        // Block (i, j) ends at row i and column j, counted from 1. It is height rows tall and starts just after column left.
        this.tree = Array.from({ length: this.m + 1 }, () => new Array(this.n + 1).fill(0));
        for (let i = 1; i <= this.m; i++) {
            const height = i & -i;
            for (let j = 1; j <= this.n; j++) {
                const left = j - (j & -j);
                this.tree[i][j] = prefix[i][j] - prefix[i - height][j] - prefix[i][left] + prefix[i - height][left];
            }
        }
    }

    /**
     * @param {number} row
     * @param {number} col
     * @param {number} val
     * @return {void}
     */
    update(row, col, val) {
        const delta = val - this.values[row][col];
        this.values[row][col] = val;
        let i = row + 1;
        while (i <= this.m) {
            const height = i & -i;
            let j = col + 1;
            while (j <= this.n) {
                this.tree[i][j] += delta;
                const width = j & -j;
                j += width;
            }
            i += height;
        }
    }

    // Sum of the first `rows` rows, in the first `cols` columns.
    prefixSum(rows, cols) {
        let total = 0, i = rows;
        while (i > 0) {
            const height = i & -i;
            let j = cols;
            while (j > 0) {
                total += this.tree[i][j];
                const width = j & -j;
                j -= width;
            }
            i -= height;
        }
        return total;
    }

    /**
     * @param {number} row1
     * @param {number} col1
     * @param {number} row2
     * @param {number} col2
     * @return {number}
     */
    sumRegion(row1, col1, row2, col2) {
        const whole = this.prefixSum(row2 + 1, col2 + 1);
        const above = this.prefixSum(row1, col2 + 1);
        const left = this.prefixSum(row2 + 1, col1);
        const corner = this.prefixSum(row1, col1);
        return whole - above - left + corner;
    }
}
