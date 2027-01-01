function numberOfPairs(nums1, nums2, diff) {
    let count = 0;
    for (let i = 0; i < nums1.length; i++) {
        const earlier = nums1[i] - nums2[i];
        for (let j = i + 1; j < nums1.length; j++) {
            const later = nums1[j] - nums2[j];
            const result = earlier - later;
            if (result <= diff) count++;
        }
    }
    return count;
}
