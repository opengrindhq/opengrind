function maxAverage(nums, k) {
    const n = nums.length;
    // Shift every entry down by the guess. A run of at least k entries whose average reaches the guess
    // has a sum of at least zero after the shift.
    const reaches = (guess) => {
        const prefix = new Array(n + 1).fill(0);
        for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i] - guess;
        let lowest = Infinity;
        for (let i = k; i <= n; i++) {
            lowest = Math.min(lowest, prefix[i - k]);
            const total = prefix[i] - lowest;
            if (total >= 0) return true;
        }
        return false;
    };
    let lo = Math.min(...nums), hi = Math.max(...nums);
    for (let iter = 0; iter < 60; iter++) {
        const mid = (lo + hi) / 2;
        if (reaches(mid)) {
            lo = mid;
        } else {
            hi = mid;
        }
    }
    return lo;
}
