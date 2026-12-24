function longestArithSeqLength(nums) {
    const n = nums.length;
    let best = 2;  // any two numbers form a run
    // runs[i] maps each step to the longest run that ends at position i with that step.
    const runs = [];
    for (let j = 0; j < n; j++) {
        const here = new Map();
        runs.push(here);
        for (let i = 0; i < j; i++) {
            const step = nums[j] - nums[i];
            const before = runs[i].get(step) ?? 1;  // no run at i: nums[i] alone counts 1
            const length = before + 1;
            const kept = here.get(step) ?? 0;  // an equal number earlier may have given this step
            here.set(step, Math.max(kept, length));
            best = Math.max(best, here.get(step));
        }
    }
    return best;
}
