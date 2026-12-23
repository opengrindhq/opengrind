function maxScore(nums) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    const size = nums.length;
    const full = (1 << size) - 1;
    // dp[mask] is the best score once the numbers in mask are removed, or -1 if no game reaches that mask.
    const dp = new Array(1 << size).fill(-1);
    dp[0] = 0;
    for (let mask = 0; mask < full; mask++) {
        if (dp[mask] < 0) continue;
        let removed = 0;
        for (let b = mask; b; b &= b - 1) removed++;
        const turn = Math.floor(removed / 2) + 1;
        for (let i = 0; i < size; i++) {
            if ((mask >> i) & 1) continue;
            for (let j = i + 1; j < size; j++) {
                if ((mask >> j) & 1) continue;
                const next = mask | (1 << i) | (1 << j);
                const common = gcd(nums[i], nums[j]);
                const gain = turn * common;
                const score = dp[mask] + gain;
                const kept = Math.max(dp[next], score);
                dp[next] = kept;
            }
        }
    }
    return dp[full];
}
