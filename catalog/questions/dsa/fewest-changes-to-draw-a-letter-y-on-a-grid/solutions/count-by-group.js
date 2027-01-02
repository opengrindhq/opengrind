function minimumOperationsToWriteY(grid) {
    const n = grid.length, mid = Math.floor(n / 2);
    const yCounts = [0, 0, 0], otherCounts = [0, 0, 0];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            const onY = (r <= mid && (c === r || c === n - 1 - r)) || (c === mid && r >= mid);
            if (onY) yCounts[grid[r][c]]++;
            else otherCounts[grid[r][c]]++;
        }
    }
    const yTotal = yCounts[0] + yCounts[1] + yCounts[2];
    const otherTotal = otherCounts[0] + otherCounts[1] + otherCounts[2];
    let best = Infinity;
    for (let yValue = 0; yValue < 3; yValue++) {
        for (let otherValue = 0; otherValue < 3; otherValue++) {
            if (yValue === otherValue) continue;
            const yChanges = yTotal - yCounts[yValue];
            const otherChanges = otherTotal - otherCounts[otherValue];
            const cost = yChanges + otherChanges;
            best = Math.min(best, cost);
        }
    }
    return best;
}
