/**
 * @param {number[][]} mat
 * @param {number} k
 * @return {number[]}
 */
function kWeakestRows(mat, k) {
    const counts = mat.map((row) => {
        let lo = 0, hi = row.length;
        while (lo < hi) {
            const width = hi - lo; // cells not settled yet
            const mid = lo + (width >> 1);
            const cell = row[mid];
            if (cell === 1) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    });
    const order = counts.map((_, i) => i);
    order.sort((a, b) => counts[a] - counts[b] || a - b);
    return order.slice(0, k);
}
