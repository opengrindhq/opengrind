function maxSum(nums, m, k) {
    let best = 0;
    for (let start = 0; start < nums.length - k + 1; start++) {
        // Rebuild the window from scratch: its different values and its sum.
        const seen = new Set();
        let total = 0;
        for (let i = start; i < start + k; i++) {
            seen.add(nums[i]);
            total += nums[i];
        }
        if (seen.size >= m) best = Math.max(best, total);
    }
    return best;
}
