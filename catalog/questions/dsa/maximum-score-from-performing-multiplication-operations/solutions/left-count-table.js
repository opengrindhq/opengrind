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
            const frontValue = nums[i];
            const back = n - 1 - (t - i); // t - i values are gone from the back.
            const backValue = nums[back];
            const afterFront = best[i] + mult * frontValue;
            nxt[i + 1] = Math.max(nxt[i + 1], afterFront);
            const afterBack = best[i] + mult * backValue;
            // The front way into nxt[i], if there is one, was written by the pass before.
            const kept = Math.max(nxt[i], afterBack);
            nxt[i] = kept;
        }
        best = nxt;
    }
    const top = Math.max(...best);
    return top;
}
