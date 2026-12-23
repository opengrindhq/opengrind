function intersection(nums1, nums2) {
    const first = new Set(nums1); // every value of nums1, once
    const common = new Set(); // a set, so a repeat in nums2 adds nothing
    for (const y of nums2) {
        const shared = first.has(y);
        if (shared) common.add(y);
    }
    return [...common];
}
