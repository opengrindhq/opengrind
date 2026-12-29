function minPathCost(grid) {
    const n = grid.length, m = grid[0].length;
    const unreached = Infinity; // no path gets to this cell
    // best[r] is the cheapest cost of a path from the start to row r of the current column.
    let best = new Array(n).fill(unreached);
    best[n - 1] = grid[n - 1][0];
    for (let c = 1; c < m; c++) {
        const before = best; // the costs of the column before
        best = new Array(n).fill(unreached);
        for (let r = 0; r < n; r++) {
            const up = r - 1, down = r + 1;
            let cheapest = before[r]; // the cheapest way to a cell that can move into this one
            if (up >= 0) cheapest = Math.min(cheapest, before[up]);
            if (down < n) cheapest = Math.min(cheapest, before[down]);
            best[r] = cheapest + grid[r][c];
        }
    }
    return best[n - 1];
}
