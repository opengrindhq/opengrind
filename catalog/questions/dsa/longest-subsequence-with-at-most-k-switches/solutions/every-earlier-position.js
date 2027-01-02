function longestSubsequence(nums, k) {
    const n = nums.length;
    // dp[i][j]: the longest subsequence that ends at position i and uses at most j switches.
    const dp = Array.from({ length: n }, () => new Array(k + 1).fill(1));
    let answer = 0;
    for (let i = 0; i < n; i++) {
        for (let p = 0; p < i; p++) {
            for (let j = 0; j <= k; j++) {
                let length;
                if (nums[p] === nums[i]) {
                    length = dp[p][j] + 1;
                } else if (j > 0) {
                    length = dp[p][j - 1] + 1;
                } else {
                    continue;
                }
                dp[i][j] = Math.max(dp[i][j], length);
            }
        }
        answer = Math.max(answer, dp[i][k]);
    }
    return answer;
}
