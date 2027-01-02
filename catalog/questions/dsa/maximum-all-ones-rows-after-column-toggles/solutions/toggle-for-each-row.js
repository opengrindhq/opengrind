/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function maxFullRows(matrix, k) {
    let best = 0;
    for (const row of matrix) {
        // To fill this row, toggle each column where it holds a 0.
        const columns = [];
        for (let c = 0; c < row.length; c++) {
            if (row[c] === 0) columns.push(c);
        }
        const after = matrix.map(other => [...other]);
        for (const other of after) {
            for (const c of columns) other[c] = 1 - other[c];
        }
        const full = after.filter(other => !other.includes(0)).length;
        const leftover = k - columns.length;
        const odd = leftover % 2;
        // Spare toggles cancel only in pairs, two on the same column.
        if (leftover >= 0 && odd === 0) {
            best = Math.max(best, full);
        }
    }
    return best;
}
