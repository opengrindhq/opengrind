function canReach(grid, x, y) {
    const n = grid.length;
    const reach = Array.from({length: n}, () => new Array(n).fill(false));
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] === 0) continue;
            if (r === 0 && c === 0) reach[r][c] = true;
            else if ((r > 0 && reach[r - 1][c]) || (c > 0 && reach[r][c - 1])) reach[r][c] = true;
        }
    }
    return reach[x][y];
}
