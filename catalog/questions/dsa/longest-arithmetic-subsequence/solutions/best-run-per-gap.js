function longestArithSeqLength(nums) {
    const n = nums.length;
    let best = 2;  // any two numbers form a run
    // runs[i] maps each step to the longest run that ends at position i with that step.
    const runs = [];
    for (let j = 0; j < n; j++) {
        const here = new Map();
        for (let i = 0; i < j; i++) {
            const step = nums[j] - nums[i];
            const length = (runs[i].get(step) ?? 1) + 1;
            if (length > (here.get(step) ?? 0)) here.set(step, length);
        }
        runs.push(here);
        for (const v of here.values()) best = Math.max(best, v);
    }
    return best;
}
