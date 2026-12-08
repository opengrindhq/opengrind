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
            entry.count++;
        } else {
            counts.set(key, { count: 1, zeros: row.filter(v => v === 0).length });
        }
    }
    let best = 0;
    for (const { count, zeros } of counts.values()) {
        if (zeros <= k && (k - zeros) % 2 === 0) {
            best = Math.max(best, count);
        }
    }
    return best;
}
