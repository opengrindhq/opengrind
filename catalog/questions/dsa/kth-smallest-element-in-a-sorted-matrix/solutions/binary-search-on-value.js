/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function kthSmallest(matrix, k) {
    const n = matrix.length;
    const countAtMost = (x) => {
        let total = 0;
        let c = n - 1;  // never moves back right: the rows below hold no smaller cells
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
        const count = countAtMost(mid);
        if (count >= k) {
            hi = mid;  // mid may be the answer
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}
