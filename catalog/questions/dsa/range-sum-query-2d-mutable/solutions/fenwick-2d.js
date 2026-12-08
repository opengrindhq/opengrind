class NumMatrix {
    /**
     * @param {number[][]} matrix
     */
    constructor(matrix) {
        this.m = matrix.length;
        this.n = matrix[0].length;
        this.values = matrix.map((row) => row.slice());
        // Starting totals over the whole prefix, so each tree cell is set in constant time.
        const pre = Array.from({ length: this.m + 1 }, () => new Array(this.n + 1).fill(0));
        for (let i = 1; i <= this.m; i++) {
            for (let j = 1; j <= this.n; j++) {
                pre[i][j] = matrix[i - 1][j - 1] + pre[i - 1][j] + pre[i][j - 1] - pre[i - 1][j - 1];
            }
        }
        this.tree = Array.from({ length: this.m + 1 }, () => new Array(this.n + 1).fill(0));
        for (let i = 1; i <= this.m; i++) {
            for (let j = 1; j <= this.n; j++) {
                const li = i - (i & -i);
                const lj = j - (j & -j);
                this.tree[i][j] = pre[i][j] - pre[li][j] - pre[i][lj] + pre[li][lj];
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
        for (let i = row + 1; i <= this.m; i += i & -i) {
            for (let j = col + 1; j <= this.n; j += j & -j) {
                this.tree[i][j] += delta;
            }
        }
    }

    /**
     * @param {number} row1
     * @param {number} col1
     * @param {number} row2
     * @param {number} col2
     * @return {number}
     */
    sumRegion(row1, col1, row2, col2) {
        return this.prefix(row2 + 1, col2 + 1) - this.prefix(row1, col2 + 1) - this.prefix(row2 + 1, col1) + this.prefix(row1, col1);
    }

    prefix(row, col) {
        let total = 0;
        for (let i = row; i > 0; i -= i & -i) {
            for (let j = col; j > 0; j -= j & -j) {
                total += this.tree[i][j];
            }
        }
        return total;
    }
}
