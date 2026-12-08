function checkValidGrid(grid) {
    const n = grid.length;
    const square = new Array(n * n);  // square[step] is [row, col] where that step happened
    for (let row = 0; row < n; row++) {
        for (let col = 0; col < n; col++) {
            square[grid[row][col]] = [row, col];
        }
    }
    if (square[0][0] !== 0 || square[0][1] !== 0) return false;
    for (let step = 0; step + 1 < n * n; step++) {
        const dr = Math.abs(square[step][0] - square[step + 1][0]);
        const dc = Math.abs(square[step][1] - square[step + 1][1]);
        if (Math.min(dr, dc) !== 1 || Math.max(dr, dc) !== 2) return false;
    }
    return true;
}
