function maxPartitionValue(nums, k) {
    const n = nums.length;
    const NEG = -Infinity;
    let prev = new Array(n + 1).fill(NEG);
    prev[0] = 0;
    for (let i = 1; i <= k; i++) {
        const cur = new Array(n + 1).fill(NEG);
        for (let j = i; j <= n; j++) {
            let lo = nums[j - 1], hi = nums[j - 1], total = 0, best = NEG;
            for (let p = j - 1; p >= i - 1; p--) {
                const x = nums[p];
                total += x;
                lo = Math.min(lo, x);
                hi = Math.max(hi, x);
                if (prev[p] !== NEG) best = Math.max(best, prev[p] + total - lo + hi);
            }
            cur[j] = best;
        }
        prev = cur;
    }
    return prev[n];
}
