function maxIncreaseKeepingSkyline(grid) {
    const n = grid.length;
    const rowMax = new Array(n).fill(0);
    const colMax = new Array(n).fill(0);
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            rowMax[r] = Math.max(rowMax[r], grid[r][c]);
            colMax[c] = Math.max(colMax[c], grid[r][c]);
        }
    }
    let total = 0;
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            // A building may grow to the lower of its row's and its column's tallest.
            const cap = Math.min(rowMax[r], colMax[c]);
            const gain = cap - grid[r][c];
            total += gain;
        }
    }
    return total;
}
