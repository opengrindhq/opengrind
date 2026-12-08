class NeighborSum {
    /**
     * @param {number[][]} grid
     */
    constructor(grid) {
        this.grid = grid;
        this.n = grid.length;
        // Where each value sits: rowOf[value] and colOf[value].
        this.rowOf = new Array(this.n * this.n);
        this.colOf = new Array(this.n * this.n);
        for (let r = 0; r < this.n; r++) {
            for (let c = 0; c < this.n; c++) {
                this.rowOf[grid[r][c]] = r;
                this.colOf[grid[r][c]] = c;
            }
        }
    }

    /**
     * @param {number} value
     * @return {number}
     */
    adjacentSum(value) {
        return this.sumAround(value, [[-1, 0], [1, 0], [0, -1], [0, 1]]);
    }

    /**
     * @param {number} value
     * @return {number}
     */
    diagonalSum(value) {
        return this.sumAround(value, [[-1, -1], [-1, 1], [1, -1], [1, 1]]);
    }

    sumAround(value, steps) {
        let total = 0;
        for (const [dr, dc] of steps) {
            const r = this.rowOf[value] + dr, c = this.colOf[value] + dc;
            if (r >= 0 && r < this.n && c >= 0 && c < this.n) total += this.grid[r][c];
        }
        return total;
    }
}
