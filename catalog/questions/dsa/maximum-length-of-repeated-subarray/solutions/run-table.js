function findLength(nums1, nums2) {
    const m = nums2.length;
    let best = 0;
    let prev = new Array(m + 1).fill(0);
    for (const a of nums1) {
        const cur = new Array(m + 1).fill(0);
        for (let j = 1; j <= m; j++) {
            if (a === nums2[j - 1]) {
                cur[j] = prev[j - 1] + 1;
                if (cur[j] > best) best = cur[j];
            }
        }
        prev = cur;
    }
    return best;
}
