function numberOfSubsequences(nums) {
    const n = nums.length;
    const leftTally = new Map();
    let total = 0;
    for (let r = 0; r < n; r++) {
        // Quotients nums[s] / nums[r] for every s at least two places after r.
        const right = new Map();
        for (let s = r + 2; s < n; s++) {
            const key = nums[s] / nums[r];
            right.set(key, (right.get(key) || 0) + 1);
        }
        for (const [key, count] of right) {
            total += (leftTally.get(key) || 0) * count;
        }
        // The next r needs the left picks for q = r - 1 (p at most q - 2) in the tally.
        const q = r - 1;
        for (let p = 0; p < q - 1; p++) {
            const key = nums[p] / nums[q];
            leftTally.set(key, (leftTally.get(key) || 0) + 1);
        }
    }
    return total;
}
