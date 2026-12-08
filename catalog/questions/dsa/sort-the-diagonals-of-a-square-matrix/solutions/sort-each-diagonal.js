/**
 * @param {number[][]} grid
 * @return {number[][]}
 */
function sortMatrix(grid) {
    const n = grid.length;
    const result = grid.map(row => row.slice());
    // Diagonal d holds the cells where column minus row is d.
    for (let d = -(n - 1); d < n; d++) {
        const r0 = Math.max(0, -d), c0 = Math.max(0, d);
        const cells = [];
        for (let r = r0, c = c0; r < n && c < n; r++, c++) cells.push([r, c]);
        const values = cells.map(([r, c]) => grid[r][c]).sort((a, b) => a - b);
        // On or below the main diagonal the values do not increase; above it they do not decrease.
        if (d <= 0) values.reverse();
        cells.forEach(([r, c], k) => { result[r][c] = values[k]; });
    }
    return result;
}
