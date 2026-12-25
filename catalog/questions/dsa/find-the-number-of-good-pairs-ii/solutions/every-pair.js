function numberOfPairs(nums1, nums2, k) {
    let total = 0;
    for (const a of nums1) {
        for (const b of nums2) {
            // t is the target: the number that has to divide a.
            const t = b * k;
            if (a % t === 0) total++;
        }
    }
    return total;
}
