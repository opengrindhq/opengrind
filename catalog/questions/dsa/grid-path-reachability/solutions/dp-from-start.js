function canReach(grid, x, y) {
    const n = grid.length;
    const reach = Array.from({length: n}, () => new Array(n).fill(false));
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] === 0) continue; // an obstacle: the robot can never stand here
            if (r === 0 && c === 0) {
                reach[r][c] = true; // the start: the robot is already here
                continue;
            }
            const above = r > 0 && reach[r - 1][c]; // can it arrive with a move down?
            const left = c > 0 && reach[r][c - 1]; // can it arrive with a move right?
            reach[r][c] = above || left;
        }
    }
    return reach[x][y];
}
