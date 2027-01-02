function minimumOperationsToWriteY(grid) {
    const n = grid.length, mid = Math.floor(n / 2);
    const onY = grid.map(row => row.map(() => false));
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            onY[r][c] = (r <= mid && (c === r || c === n - 1 - r)) || (c === mid && r >= mid);
        }
    }
    let best = Infinity;
    for (let yValue = 0; yValue < 3; yValue++) {
        for (let otherValue = 0; otherValue < 3; otherValue++) {
            if (yValue === otherValue) continue;
            const toChange = [];
            for (let r = 0; r < n; r++) {
                for (let c = 0; c < n; c++) {
                    const wanted = onY[r][c] ? yValue : otherValue;
                    if (grid[r][c] !== wanted) toChange.push([r, c]);
                }
            }
            const cost = toChange.length;
            best = Math.min(best, cost);
        }
    }
    return best;
}
