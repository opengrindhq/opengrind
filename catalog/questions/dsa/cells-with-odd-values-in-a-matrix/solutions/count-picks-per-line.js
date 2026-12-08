function oddCells(m, n, indices) {
    const rowPicks = new Array(m).fill(0);
    const colPicks = new Array(n).fill(0);
    for (const [r, c] of indices) {
        rowPicks[r]++;
        colPicks[c]++;
    }
    const oddRows = rowPicks.filter((p) => p % 2 === 1).length;
    const oddCols = colPicks.filter((p) => p % 2 === 1).length;
    // A cell's value is its row count plus its column count, so it is odd when exactly one of them is odd.
    return oddRows * (n - oddCols) + (m - oddRows) * oddCols;
}
