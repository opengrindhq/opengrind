/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function maxFullRows(matrix, k) {
    const counts = new Map();
    for (const row of matrix) {
        const key = row.join(',');
        const entry = counts.get(key);
        if (entry) {
            entry.copies++;
        } else {
            counts.set(key, { copies: 1, zeros: row.filter(cell => cell === 0).length });
        }
    }
    let best = 0;
    for (const { copies, zeros } of counts.values()) {
        const leftover = k - zeros;
        const odd = leftover % 2;
        // Spare toggles cancel only in pairs, two on the same column.
        if (leftover >= 0 && odd === 0) {
            best = Math.max(best, copies);
        }
    }
    return best;
}
