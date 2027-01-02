function maxPartitionValue(nums, k) {
    const n = nums.length;
    let best = -Infinity;
    // Each cut is the position where a new part starts.
    const cuts = [];
    for (let c = 1; c < k; c++) cuts.push(c);
    while (true) {
        let together = 0;
        for (let p = 0; p < k; p++) {
            const a = p === 0 ? 0 : cuts[p - 1];
            const b = p === k - 1 ? n : cuts[p];
            let lo = nums[a], hi = nums[a], total = 0;
            for (let i = a; i < b; i++) {
                total += nums[i];
                lo = Math.min(lo, nums[i]);
                hi = Math.max(hi, nums[i]);
            }
            together += total - lo + hi;
        }
        best = Math.max(best, together);
        // Move the last cut that still has room, and pack the cuts after it right behind it.
        let c = k - 2;
        while (c >= 0 && cuts[c] === n - k + 1 + c) c--;
        if (c < 0) return best;
        cuts[c]++;
        for (let d = c + 1; d < k - 1; d++) cuts[d] = cuts[d - 1] + 1;
    }
}
