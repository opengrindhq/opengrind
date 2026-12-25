/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxDotProduct(nums1, nums2) {
    const n = nums1.length, m = nums2.length;
    // chain[i][j]: the best score whose last pair is (i, j)
    const chain = Array.from({length: n}, () => new Array(m).fill(0));
    let best = -Infinity;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            const product = nums1[i] * nums2[j];
            let before = 0; // adding nothing is always allowed
            for (let p = 0; p < i; p++) {
                for (let q = 0; q < j; q++) {
                    before = Math.max(before, chain[p][q]);
                }
            }
            chain[i][j] = product + before;
            best = Math.max(best, chain[i][j]);
        }
    }
    return best;
}
