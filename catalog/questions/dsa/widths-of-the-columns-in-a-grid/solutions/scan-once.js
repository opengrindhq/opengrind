function findColumnWidth(grid) {
    const widths = new Array(grid[0].length).fill(0);
    for (const row of grid) {
        for (let c = 0; c < row.length; c++) {
            widths[c] = Math.max(widths[c], String(row[c]).length);
        }
    }
    return widths;
}
