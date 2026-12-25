function maxIncreaseKeepingSkyline(grid) {
    const n = grid.length;
    let total = 0;
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            // Look up the tallest in this building's row and column again for every building.
            let rowTallest = 0, colTallest = 0;
            for (let i = 0; i < n; i++) {
                rowTallest = Math.max(rowTallest, grid[r][i]);
                colTallest = Math.max(colTallest, grid[i][c]);
            }
            const cap = Math.min(rowTallest, colTallest);
            const gain = cap - grid[r][c];
            total += gain;
        }
    }
    return total;
}
