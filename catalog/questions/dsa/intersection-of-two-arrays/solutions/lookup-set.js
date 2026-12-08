function intersection(nums1, nums2) {
    const inFirst = new Set(nums1);
    const common = new Set();
    for (const x of nums2) {
        if (inFirst.has(x)) common.add(x);
    }
    return [...common];
}
