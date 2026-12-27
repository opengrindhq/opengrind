/**
 * @param {number[][]} grid
 * @return {number[][]}
 */
function sortMatrix(grid) {
    const n = grid.length;
    const result = grid.map(line => line.slice());
    // Diagonal d holds the cells where column minus row is d.
    for (let d = -(n - 1); d < n; d++) {
        // It starts in the first column when d is negative, and in the first row otherwise.
        const row = Math.max(0, -d), col = Math.max(0, d);
        const cells = [], values = [];
        for (let r = row, c = col; r < n && c < n; r++, c++) {
            cells.push([r, c]);
            values.push(grid[r][c]);
        }
        // On or below the main diagonal (d <= 0) the largest comes first; above it the smallest does.
        const ordered = values.slice().sort((a, b) => (d <= 0 ? b - a : a - b));
        cells.forEach(([y, x], k) => { result[y][x] = ordered[k]; });
    }
    return result;
}
