class NeighborSum {
    /**
     * @param {number[][]} grid
     */
    constructor(grid) {
        this.grid = grid;
        this.n = grid.length;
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
        const [row, col] = this.findCell(value);
        let total = 0;
        for (const [dr, dc] of steps) {
            const r = row + dr, c = col + dc;
            const inside = 0 <= r && r < this.n && 0 <= c && c < this.n;
            const add = inside ? this.grid[r][c] : 0;
            total += add;
        }
        return total;
    }

    findCell(value) {
        for (let row = 0; row < this.n; row++) {
            for (let col = 0; col < this.n; col++) {
                if (this.grid[row][col] === value) return [row, col];
            }
        }
        return [-1, -1]; // never reached: the value is always in the grid
    }
}
