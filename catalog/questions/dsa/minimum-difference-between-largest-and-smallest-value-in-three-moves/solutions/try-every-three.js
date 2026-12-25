function minDifference(nums) {
    const n = nums.length;
    if (n <= 3) return 0; // every value can be changed
    let best = Infinity;
    for (let a = 0; a < n; a++) {
        for (let b = a + 1; b < n; b++) {
            for (let c = b + 1; c < n; c++) {
                let low = Infinity, high = -Infinity;
                for (let i = 0; i < n; i++) {
                    if (i === a || i === b || i === c) continue;
                    low = Math.min(low, nums[i]);
                    high = Math.max(high, nums[i]);
                }
                const gap = high - low;
                best = Math.min(best, gap);
            }
        }
    }
    return best;
}
