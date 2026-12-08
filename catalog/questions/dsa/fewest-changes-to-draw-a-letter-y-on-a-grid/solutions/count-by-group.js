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
    for (let y = 0; y < 3; y++) {
        for (let o = 0; o < 3; o++) {
            if (y !== o) best = Math.min(best, (yTotal - yCounts[y]) + (otherTotal - otherCounts[o]));
        }
    }
    return best;
}
