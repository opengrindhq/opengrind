function minAbsoluteSumDiff(nums1, nums2) {
    const MOD = 1000000007;
    let total = 0;
    let bestSaving = 0;
    for (let i = 0; i < nums1.length; i++) {
        const value = nums1[i], target = nums2[i];
        const gap = Math.abs(value - target);
        total += gap;
        // The value already here is one of the copies, so nearest never ends above gap.
        let nearest = Infinity;
        for (const copy of nums1) {
            const newGap = Math.abs(copy - target);
            nearest = Math.min(nearest, newGap);
        }
        const saving = gap - nearest;
        bestSaving = Math.max(bestSaving, saving);
    }
    return (total - bestSaving) % MOD;
}
