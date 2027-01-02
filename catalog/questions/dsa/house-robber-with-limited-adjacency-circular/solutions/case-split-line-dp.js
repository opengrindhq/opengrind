// The best total on the straight row lo..hi-1, with at most `pairs` runs of two.
// dp[k][r]: k pairs used so far, and the run that ends here has r positions.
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
    const last = nums.length - 1;
    // Each case settles position 0 and its neighbours: what is taken, the row still free, the pairs left for it.
    const cases = [
        [0, 1, last + 1, 1],                    // 0 left out
        [nums[0], 2, last, 1],                  // 0 alone: 1 and last left out
        [nums[0] + nums[1], 3, last, 0],        // 0 and 1 are the pair: 2 and last left out
        [nums[0] + nums[last], 2, last - 1, 0], // last and 0 are the pair: 1 and last - 1 left out
    ];
    let best = 0;
    for (const [taken, lo, hi, pairs] of cases) {
        const rowBest = bestLine(nums, lo, hi, pairs);
        const total = taken + rowBest;
        best = Math.max(best, total);
    }
    return best;
}
