function maxScore(nums1, nums2, k) {
    const n = nums1.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        // Every position whose nums2 value is at least the limit may be chosen.
        const limit = nums2[i];
        const allowed = nums1.filter((_, j) => nums2[j] >= limit).sort((a, b) => b - a);
        const total = allowed.slice(0, k).reduce((sum, value) => sum + value, 0);
        const score = total * limit;
        // It only counts when there were k positions to choose.
        if (allowed.length >= k) {
            best = Math.max(best, score);
        }
    }
    return best;
}
