function longestSubarraySumAtMostK(nums, k) {
    let best = 0;
    let total = 0;
    const values = [0];  // kept totals, each higher than every total before it, so sorted
    const starts = [0];  // the start position for each kept total
    for (let end = 1; end <= nums.length; end++) {
        total += nums[end - 1];
        const target = total - k;  // the total at the start must be at least this
        let pos = 0, high = values.length;  // pos ends at the earliest kept start that is high enough
        while (pos < high) {
            const mid = (pos + high) >> 1;
            if (values[mid] < target) pos = mid + 1; else high = mid;
        }
        let length = 0;
        if (pos < values.length) {
            const start = starts[pos];
            length = end - start;
        }
        best = Math.max(best, length);
        if (total > values[values.length - 1]) {
            values.push(total);
            starts.push(end);
        }
    }
    return best;
}
