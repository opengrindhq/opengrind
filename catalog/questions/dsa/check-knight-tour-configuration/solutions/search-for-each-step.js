function find(grid, wanted) {
    // Look row by row until the wanted step number turns up.
    for (let r = 0; r < grid.length; r++) {
        const c = grid[r].indexOf(wanted);
        if (c !== -1) return [r, c];
    }
    return [-1, -1];
}

function checkValidGrid(grid) {
    const n = grid.length;
    if (grid[0][0] !== 0) return false;
    let row = 0, col = 0;  // where the knight stands now
    for (let step = 0; step < n * n - 1; step++) {
        const nextStep = step + 1;
        const [nextRow, nextCol] = find(grid, nextStep);
        const rowGap = Math.abs(row - nextRow);
        const colGap = Math.abs(col - nextCol);
        if (Math.min(rowGap, colGap) !== 1 || Math.max(rowGap, colGap) !== 2) return false;
        row = nextRow;
        col = nextCol;
    }
    return true;
}
