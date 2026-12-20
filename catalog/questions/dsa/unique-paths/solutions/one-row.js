/**
 * @param {number} m
 * @param {number} n
 * @return {number}
 */
function uniquePaths(m, n) {
    // row holds one row of the table: the top row first, one route into each cell.
    const row = new Array(n).fill(1);
    for (let r = 1; r < m; r++) {
        for (let c = 1; c < n; c++) {
            const above = row[c];  // not yet written this pass: still the row above's count
            const left = row[c - 1];  // already written this pass: this row's count
            row[c] = above + left;
        }
    }
    return row[n - 1];
}
