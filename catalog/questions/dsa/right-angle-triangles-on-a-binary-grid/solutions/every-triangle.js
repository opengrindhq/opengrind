function countRightTriangles(grid) {
    const m = grid.length, n = grid[0].length;
    let total = 0;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] === 0) continue;
            const rowPartners = [], colPartners = [];
            for (let i = 0; i < n; i++) if (i !== c && grid[r][i] === 1) rowPartners.push(i);
            for (let i = 0; i < m; i++) if (i !== r && grid[i][c] === 1) colPartners.push(i);
            let found = 0; // triangles with their right angle at this cell
            for (const side of rowPartners) {
                for (const end of colPartners) found++;
            }
            total += found;
        }
    }
    return total;
}
