function longestSubarraySumAtMostK(nums, k) {
    let best = 0;
    let total = 0;
    const values = [0];
    const starts = [0];
    for (let end = 1; end <= nums.length; end++) {
        total += nums[end - 1];
        const target = total - k;
        let lo = 0, hi = values.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] < target) lo = mid + 1; else hi = mid;
        }
        if (lo < values.length) best = Math.max(best, end - starts[lo]);
        if (total > values[values.length - 1]) {
            values.push(total);
            starts.push(end);
        }
    }
    return best;
}
