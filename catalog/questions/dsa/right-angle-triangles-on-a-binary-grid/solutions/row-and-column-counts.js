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
            if (grid[r][c] === 1) {
                // Leave out the corner itself, then pair every row partner with every column partner.
                const rowPartners = rowCount[r] - 1;
                const colPartners = colCount[c] - 1;
                const made = rowPartners * colPartners;
                total += made;
            }
        }
    }
    return total;
}
