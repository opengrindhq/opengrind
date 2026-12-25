function specialArray(nums) {
    const n = nums.length;
    const buckets = new Array(n + 1).fill(0);
    for (const v of nums) {
        const bucket = Math.min(v, n);  // x never goes above n, so a larger value can share the last bucket
        buckets[bucket]++;
    }
    let reached = 0;  // values at least x
    for (let x = n; x >= 0; x--) {
        reached += buckets[x];
        if (reached === x) return x;
    }
    return -1;
}
