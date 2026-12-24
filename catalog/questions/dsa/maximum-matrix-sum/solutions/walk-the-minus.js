/**
 * @param {number[][]} matrix
 * @return {number}
 */
function maxMatrixSum(matrix) {
    const n = matrix.length;
    const grid = matrix.map((row) => [...row]);
    // One path through every cell: along a row, down, and back along the next. Each cell touches the next one.
    const path = [];
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            path.push([i, i % 2 === 0 ? j : n - 1 - j]);
        }
    }

    // Walk the path and push every minus sign ahead of us. Two that meet cancel out.
    let [r, c] = path[0];
    for (let k = 1; k < path.length; k++) {
        const [nextR, nextC] = path[k];
        const here = grid[r][c];
        const ahead = grid[nextR][nextC];
        if (here < 0) {
            grid[r][c] = -here;
            grid[nextR][nextC] = -ahead;
        }
        r = nextR;
        c = nextC;
    }

    let total = 0;
    for (const row of grid) {
        for (const x of row) {
            total += x;
        }
    }
    if (grid[r][c] >= 0) {
        return total;
    }

    // One minus sign is left, on the last cell. Carry it back over every cell, and write down the total on each.
    const totals = Array.from({ length: n }, () => new Array(n).fill(null));
    totals[r][c] = total;
    let best = total;
    for (let k = path.length - 1; k > 0; k--) {
        const [fromR, fromC] = path[k];
        const [toR, toC] = path[k - 1];
        const here = grid[fromR][fromC];
        const ahead = grid[toR][toC];
        grid[fromR][fromC] = -here;
        grid[toR][toC] = -ahead;
        total -= 2 * (here + ahead);
        totals[toR][toC] = total;
        best = Math.max(best, total);
    }
    return best;
}
