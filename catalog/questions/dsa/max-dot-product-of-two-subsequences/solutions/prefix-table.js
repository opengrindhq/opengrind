/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxDotProduct(nums1, nums2) {
    const n = nums1.length, m = nums2.length;
    const none = -Infinity; // an empty beginning holds no pair, so it has no score
    // dp[i][j]: the best score using the first i values of nums1 and the first j of nums2.
    const dp = Array.from({length: n + 1}, () => new Array(m + 1).fill(none));
    for (let i = 1; i <= n; i++) {
        const x = nums1[i - 1];
        for (let j = 1; j <= m; j++) {
            const y = nums2[j - 1];
            const diag = dp[i - 1][j - 1], up = dp[i - 1][j], left = dp[i][j - 1];
            // Pair x with y. Add the best score before both, or nothing if that score is negative.
            const product = x * y;
            const before = Math.max(0, diag);
            const pair = product + before;
            // Or leave out x (up), or leave out y (left).
            dp[i][j] = Math.max(up, left, pair);
        }
    }
    return dp[n][m];
}
