function maxPartitionValue(nums, k) {
    const n = nums.length;
    const NEG = -Infinity; // marks a prefix that can't be split into this many parts
    let prev = new Array(n + 1).fill(NEG);
    prev[0] = 0;
    for (let parts = 1; parts <= k; parts++) {
        // cur[end] is the best total for the first end numbers in this many parts; prev is for one part fewer.
        const cur = new Array(n + 1).fill(NEG);
        for (let end = parts; end <= n; end++) {
            let lo = nums[end - 1], hi = nums[end - 1], total = 0;
            for (let start = end - 1; start >= parts - 1; start--) {
                // The last part now runs from start to end - 1.
                const x = nums[start];
                total += x;
                lo = Math.min(lo, x);
                hi = Math.max(hi, x);
                const before = prev[start];
                if (before !== NEG) {
                    const value = total - lo + hi;
                    const together = before + value;
                    cur[end] = Math.max(cur[end], together);
                }
            }
        }
        prev = cur;
    }
    return prev[n];
}
