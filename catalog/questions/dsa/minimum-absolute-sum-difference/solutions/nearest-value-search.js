function minAbsoluteSumDiff(nums1, nums2) {
    const MOD = 1000000007;
    const ordered = [...nums1].sort((x, y) => x - y);
    const n = ordered.length;
    let total = 0, bestDrop = 0;
    for (let i = 0; i < nums1.length; i++) {
        const gap = Math.abs(nums1[i] - nums2[i]);
        total += gap;
        const target = nums2[i];
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ordered[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        let nearest = gap;
        if (lo < n) nearest = Math.min(nearest, Math.abs(ordered[lo] - target));
        if (lo > 0) nearest = Math.min(nearest, Math.abs(ordered[lo - 1] - target));
        bestDrop = Math.max(bestDrop, gap - nearest);
    }
    return (total - bestDrop) % MOD;
}
