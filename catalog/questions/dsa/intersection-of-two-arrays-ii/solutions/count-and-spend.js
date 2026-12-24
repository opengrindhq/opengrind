function intersect(nums1, nums2) {
    const tally = new Map(); // value -> copies left
    for (const value of nums1) tally.set(value, (tally.get(value) || 0) + 1);
    const result = [];
    for (const value of nums2) {
        const left = tally.get(value) || 0;
        if (left > 0) {
            tally.set(value, left - 1); // this copy is matched
            result.push(value);
        }
    }
    return result;
}
