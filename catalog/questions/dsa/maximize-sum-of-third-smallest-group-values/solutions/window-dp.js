function maxThirdSum(nums) {
    const n = nums.length;
    const dp = new Array(n + 1).fill(-1);
    dp[0] = 0;
    for (let start = 0; start < n; start++) {
        if (dp[start] < 0) continue;
        let a = Infinity, b = Infinity, c = Infinity;
        for (let end = start + 1; end <= n; end++) {
            const v = nums[end - 1];
            if (v < a) { c = b; b = a; a = v; }
            else if (v < b) { c = b; b = v; }
            else if (v < c) { c = v; }
            if (end - start >= 3) dp[end] = Math.max(dp[end], dp[start] + c);
        }
    }
    return dp[n];
}
