function findLength(nums1, nums2) {
    const n = nums1.length, m = nums2.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            let k = 0;  // values matched side by side from i and j
            while (i + k < n && j + k < m && nums1[i + k] === nums2[j + k]) {
                k++;
            }
            best = Math.max(best, k);
        }
    }
    return best;
}
