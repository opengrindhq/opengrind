function minOperations(nums1, nums2) {
    let sum1 = nums1.reduce((a, b) => a + b, 0);
    let sum2 = nums2.reduce((a, b) => a + b, 0);
    if (sum1 > sum2) {
        [nums1, nums2] = [nums2, nums1];
        [sum1, sum2] = [sum2, sum1];
    }
    // nums1 now has the smaller sum and will grow; nums2 will shrink.
    let gap = sum2 - sum1;
    // gains[g] counts the values with room g: changing one closes up to g of the gap.
    const gains = [0, 0, 0, 0, 0, 0];
    for (const x of nums1) {
        const room = 6 - x;
        gains[room]++;
    }
    for (const x of nums2) {
        const room = x - 1;
        gains[room]++;
    }
    let ops = 0;
    for (let g = 5; g >= 1; g--) {
        while (gap > 0 && gains[g] > 0) {
            gap -= g;
            ops++;
            gains[g]--;
        }
    }
    return gap > 0 ? -1 : ops;
}
