function countRightTriangles(grid) {
    const m = grid.length, n = grid[0].length;
    const rowCount = new Array(m).fill(0);
    const colCount = new Array(n).fill(0);
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            rowCount[r] += grid[r][c];
            colCount[c] += grid[r][c];
        }
    }
    let total = 0;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            // A one is a corner: its row partners and column partners pair up freely.
            if (grid[r][c] === 1) total += (rowCount[r] - 1) * (colCount[c] - 1);
        }
    }
    return total;
}
