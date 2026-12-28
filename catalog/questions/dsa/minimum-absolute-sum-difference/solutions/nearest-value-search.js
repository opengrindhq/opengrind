function minAbsoluteSumDiff(nums1, nums2) {
    const MOD = 1000000007;
    const ordered = [...nums1].sort((x, y) => x - y);
    const n = ordered.length;
    let total = 0;
    let bestSaving = 0;
    for (let i = 0; i < n; i++) {
        const value = nums1[i], target = nums2[i];
        const gap = Math.abs(value - target);
        total += gap;
        // Find the first value at or above the target. lo ends at n when there is none.
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ordered[mid] >= target) hi = mid;
            else lo = mid + 1;
        }
        // A side with no value counts as endlessly far away.
        const belowGap = lo > 0 ? target - ordered[lo - 1] : Infinity;
        const aboveGap = lo < n ? ordered[lo] - target : Infinity;
        const nearest = Math.min(belowGap, aboveGap);
        const saving = gap - nearest;
        bestSaving = Math.max(bestSaving, saving);
    }
    // Take the saving off first: the remainder alone can be smaller than the saving.
    return (total - bestSaving) % MOD;
}
