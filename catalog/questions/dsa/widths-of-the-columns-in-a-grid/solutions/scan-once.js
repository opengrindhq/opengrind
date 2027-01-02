function findColumnWidth(grid) {
    const widths = new Array(grid[0].length).fill(0);
    for (const row of grid) {
        for (let c = 0; c < row.length; c++) {
            const value = row[c];
            const count = String(value).length;
            widths[c] = Math.max(widths[c], count);
        }
    }
    return widths;
}
