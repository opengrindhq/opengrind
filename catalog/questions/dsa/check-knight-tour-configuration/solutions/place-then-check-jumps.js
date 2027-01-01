function checkValidGrid(grid) {
    const n = grid.length;
    const square = new Array(n * n);  // square[step] is [row, col] where that step happened
    for (let row = 0; row < n; row++) {
        for (let col = 0; col < n; col++) {
            square[grid[row][col]] = [row, col];
        }
    }
    const start = square[0];
    if (start[0] !== 0 || start[1] !== 0) return false;
    for (let step = 0; step < n * n - 1; step++) {
        const nextStep = step + 1;
        const rowGap = Math.abs(square[step][0] - square[nextStep][0]);
        const colGap = Math.abs(square[step][1] - square[nextStep][1]);
        if (Math.min(rowGap, colGap) !== 1 || Math.max(rowGap, colGap) !== 2) return false;
    }
    return true;
}
