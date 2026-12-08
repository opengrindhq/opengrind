/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxUncrossedLines(nums1, nums2) {
    const m = nums2.length;
    // best[j] is the answer for the top numbers read so far and the first j bottom numbers.
    const best = new Array(m + 1).fill(0);
    for (const x of nums1) {
        let diag = 0;  // the previous answer for one fewer bottom number, from the row above
        for (let j = 1; j <= m; j++) {
            const above = best[j];
            if (x === nums2[j - 1]) {
                best[j] = diag + 1;
            } else {
                best[j] = Math.max(above, best[j - 1]);
            }
            diag = above;
        }
    }
    return best[m];
}
