/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function kthSmallest(matrix, k) {
    const n = matrix.length;
    const countAtMost = (x) => {
        let total = 0;
        let c = n - 1;
        for (const row of matrix) {
            while (c >= 0 && row[c] > x) {
                c--;
            }
            total += c + 1;
        }
        return total;
    };
    let lo = matrix[0][0];
    let hi = matrix[n - 1][n - 1];
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo) / 2);
        if (countAtMost(mid) >= k) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
