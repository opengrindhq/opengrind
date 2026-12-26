/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxSumOfLengthK(nums, k) {
    const n = nums.length;
    // dp[i][l] is the best sum of a non-decreasing run of length l that ends at index i.
    const dp = Array.from({ length: n }, () => new Array(k + 1).fill(-Infinity));
    let best = -Infinity;
    for (let i = 0; i < n; i++) {
        dp[i][1] = nums[i];
        for (let j = 0; j < i; j++) {
            if (nums[j] <= nums[i]) {
                for (let l = 2; l <= k; l++) {
                    const cand = dp[j][l - 1] + nums[i];
                    if (cand > dp[i][l]) dp[i][l] = cand;
                }
            }
        }
        best = Math.max(best, dp[i][k]);
    }
    return best === -Infinity ? -1 : best;
}
