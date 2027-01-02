/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximumLength(nums, k) {
    let best = 1;
    for (let target = 0; target < k; target++) {
        // dp[i]: the longest valid subsequence with this target that ends at position i.
        const dp = new Array(nums.length).fill(1);
        for (let i = 0; i < nums.length; i++) {
            let length = 1; // the value alone
            for (let j = 0; j < i; j++) {
                if ((nums[j] + nums[i]) % k === target && dp[j] + 1 > length) {
                    length = dp[j] + 1;
                }
            }
            dp[i] = length;
        }
        best = Math.max(best, ...dp);
    }
    return best;
}
