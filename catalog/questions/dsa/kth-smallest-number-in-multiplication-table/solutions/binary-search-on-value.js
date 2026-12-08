/**
 * @param {number} m
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function findKthNumber(m, n, k) {
    let lo = 1, hi = m * n;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        // Row i holds i, 2i, 3i, ...: min(n, floor(mid / i)) of its cells are at most mid.
        let atMost = 0;
        for (let i = 1; i <= m; i++) {
            atMost += Math.min(n, Math.floor(mid / i));
        }
        if (atMost >= k) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
