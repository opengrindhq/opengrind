function maxAverage(nums, k) {
    // Try every run of at least k entries, using running totals for each sum.
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
    let best = -Infinity;
    for (let start = 0; start < n; start++) {
        for (let end = start + k; end <= n; end++) {
            const total = prefix[end] - prefix[start];
            const length = end - start;
            const average = total / length;
            if (average > best) best = average;
        }
    }
    return best;
}
