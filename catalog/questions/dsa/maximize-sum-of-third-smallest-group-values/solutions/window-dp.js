function maxThirdSum(nums) {
    const n = nums.length;
    // dp[i] is the highest total for the first i values; -1 means no split yet
    const dp = new Array(n + 1).fill(-1);
    dp[0] = 0;
    for (let start = 0; start < n; start++) {
        if (dp[start] < 0) continue;
        // three smallest in the piece
        let first = Infinity, second = Infinity, third = Infinity;
        for (let end = start + 1; end <= n; end++) {
            const value = nums[end - 1];
            if (value < first) { third = second; second = first; first = value; }
            else if (value < second) { third = second; second = value; }
            else if (value < third) { third = value; }
            if (end - start >= 3) {
                const offer = dp[start] + third;
                dp[end] = Math.max(dp[end], offer);
            }
        }
    }
    return dp[n];
}
