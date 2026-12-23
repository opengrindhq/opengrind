function intersection(nums1, nums2) {
    const result = [];
    for (const x of nums1) {
        if (result.includes(x)) continue; // an earlier copy of x is already in the answer
        for (const y of nums2) {
            if (y === x) {
                result.push(x);
                break;
            }
        }
    }
    return result;
}
