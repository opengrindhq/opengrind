function findLength(nums1, nums2) {
    const n = nums1.length, m = nums2.length;
    let best = 0;
    // prev[j]: the length of the shared run ending at value i - 1 of nums1 and value j of nums2, counted from 1.
    let prev = new Array(m + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        const a = nums1[i - 1];
        const cur = new Array(m + 1).fill(0);
        for (let j = 1; j <= m; j++) {
            const b = nums2[j - 1];
            const before = prev[j - 1];  // the run ending one position earlier in both arrays
            if (a === b) {
                cur[j] = before + 1;
                best = Math.max(best, cur[j]);
            } else {
                cur[j] = 0;  // no shared run ends at two different values
            }
        }
        prev = cur;
    }
    return best;
}
