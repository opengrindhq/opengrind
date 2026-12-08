function bestLine(nums, lo, hi, pairs) {
    const NEG = -Infinity;
    let dp = [];
    for (let k = 0; k <= pairs; k++) dp.push([NEG, NEG, NEG]);
    dp[0][0] = 0;
    for (let i = lo; i < hi; i++) {
        const x = nums[i];
        const nxt = [];
        for (let k = 0; k <= pairs; k++) nxt.push([NEG, NEG, NEG]);
        for (let k = 0; k <= pairs; k++) {
            for (let r = 0; r < 3; r++) {
                const v = dp[k][r];
                if (v === NEG) continue;
                nxt[k][0] = Math.max(nxt[k][0], v);
                if (r === 0) nxt[k][1] = Math.max(nxt[k][1], v + x);
                else if (r === 1 && k < pairs) nxt[k + 1][2] = Math.max(nxt[k + 1][2], v + x);
            }
        }
        dp = nxt;
    }
    let best = 0;
    for (const row of dp) for (const v of row) best = Math.max(best, v);
    return best;
}

function maxCircularSum(nums) {
    const n = nums.length;
    let best = bestLine(nums, 1, n, 1);
    best = Math.max(best, nums[0] + bestLine(nums, 2, n - 1, 1));
    best = Math.max(best, nums[0] + nums[1] + bestLine(nums, 3, n - 1, 0));
    best = Math.max(best, nums[0] + nums[n - 1] + bestLine(nums, 2, n - 2, 0));
    return best;
}
