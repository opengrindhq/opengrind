function mergeArrays(nums1, nums2) {
    const result = [];
    for (const [id1, val1] of nums1) {
        let total = val1;
        for (const [id2, val2] of nums2) {
            if (id2 === id1) total += val2;
        }
        result.push([id1, total]);
    }
    for (const [id2, val2] of nums2) {
        if (nums1.every(([id1]) => id1 !== id2)) result.push([id2, val2]);
    }
    return result.sort((a, b) => a[0] - b[0]);
}
