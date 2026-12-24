/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxUncrossedLines(nums1, nums2) {
    const n = nums1.length, m = nums2.length;
    // best[j] is the answer for the top numbers read so far and the first j bottom numbers.
    const best = new Array(m + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        const x = nums1[i - 1];
        let nextDiag = 0;  // an empty bottom row allows no lines
        for (let j = 1; j <= m; j++) {
            const y = nums2[j - 1];
            // up and diag are from the row above, left is from this row.
            const diag = nextDiag, up = best[j], left = best[j - 1];
            nextDiag = up;  // best[j] is about to be overwritten
            if (x === y) {
                // Join the last two numbers.
                best[j] = diag + 1;
            } else {
                // Lines from both x and y would cross: leave out x (up) or y (left).
                best[j] = Math.max(up, left);
            }
        }
    }
    return best[m];
}
