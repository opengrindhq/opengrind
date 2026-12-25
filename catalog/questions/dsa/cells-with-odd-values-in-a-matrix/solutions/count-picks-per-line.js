function oddCells(m, n, indices) {
    const rowPicks = new Array(m).fill(0);
    const colPicks = new Array(n).fill(0);
    for (const [r, c] of indices) {
        rowPicks[r]++;
        colPicks[c]++;
    }
    let oddRows = 0;
    for (const p of rowPicks) oddRows += p % 2;
    const evenRows = m - oddRows;
    let oddCols = 0;
    for (const p of colPicks) oddCols += p % 2;
    const evenCols = n - oddCols;
    // A cell's value is its row's picks plus its column's picks, so it is odd when exactly one of the two is odd.
    return oddRows * evenCols + evenRows * oddCols;
}
