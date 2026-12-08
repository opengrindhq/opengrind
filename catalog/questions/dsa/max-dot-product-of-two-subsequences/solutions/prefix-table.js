/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxDotProduct(nums1, nums2) {
    const n = nums1.length, m = nums2.length;
    const dp = Array.from({length: n + 1}, () => new Array(m + 1).fill(-Infinity));
    for (let i = 1; i <= n; i++) {
        for (let j = 1; j <= m; j++) {
            const pair = nums1[i - 1] * nums2[j - 1] + Math.max(0, dp[i - 1][j - 1]);
            dp[i][j] = Math.max(dp[i - 1][j], dp[i][j - 1], pair);
        }
    }
    return dp[n][m];
}
