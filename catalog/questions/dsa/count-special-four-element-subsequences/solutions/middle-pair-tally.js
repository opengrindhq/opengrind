function numberOfSubsequences(nums) {
    const n = nums.length;
    const leftTally = new Map();
    let total = 0;
    for (let r = 0; r < n; r++) {
        // Quotients nums[s] / nums[r] for every s at least two places after r.
        const rightTally = new Map();
        for (let s = r + 2; s < n; s++) {
            const quotient = nums[s] / nums[r];
            rightTally.set(quotient, (rightTally.get(quotient) || 0) + 1);
        }
        let found = 0;
        for (const [quotient, timesRight] of rightTally) {
            const timesLeft = leftTally.get(quotient) || 0;
            found += timesLeft * timesRight;
        }
        total += found;
        // The next r needs the left picks for q = r - 1 (p at most q - 2) in the tally.
        const q = r - 1;
        for (let p = 0; p < q - 1; p++) {
            const joining = nums[p] / nums[q];
            leftTally.set(joining, (leftTally.get(joining) || 0) + 1);
        }
    }
    return total;
}
