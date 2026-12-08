function numberOfPairs(nums1, nums2, k) {
    let count = 0;
    for (const a of nums1) {
        for (const b of nums2) {
            if (a % (b * k) === 0) count++;
        }
    }
    return count;
}
