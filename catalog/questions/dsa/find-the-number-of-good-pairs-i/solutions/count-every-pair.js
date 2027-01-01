function numberOfPairs(nums1, nums2, k) {
    let count = 0;
    for (const a of nums1) {
        for (const b of nums2) {
            const divisor = b * k;
            const remainder = a % divisor;
            if (remainder === 0) count++;
        }
    }
    return count;
}
