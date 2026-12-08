function maximumScore(nums, multipliers) {
    const NEG = -Infinity;
    const n = nums.length;
    const m = multipliers.length;
    // best[i] is the top score so far when i of the turns took from the front.
    let best = [0];
    for (let t = 0; t < m; t++) {
        const nxt = new Array(t + 2).fill(NEG);
        const mult = multipliers[t];
        for (let i = 0; i <= t; i++) {
            nxt[i + 1] = Math.max(nxt[i + 1], best[i] + mult * nums[i]);
            nxt[i] = Math.max(nxt[i], best[i] + mult * nums[n - 1 - (t - i)]);
        }
        best = nxt;
    }
    return Math.max(...best);
}
