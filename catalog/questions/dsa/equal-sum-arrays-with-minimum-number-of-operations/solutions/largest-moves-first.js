function minOperations(nums1, nums2) {
    let sum1 = nums1.reduce((a, b) => a + b, 0);
    let sum2 = nums2.reduce((a, b) => a + b, 0);
    if (sum1 > sum2) {
        [nums1, nums2] = [nums2, nums1];
        [sum1, sum2] = [sum2, sum1];
    }
    // nums1 now has the smaller sum and will grow; nums2 will shrink.
    let gap = sum2 - sum1;
    // gains[g] counts the single changes that can close g of the gap (g from 1 to 5).
    const gains = [0, 0, 0, 0, 0, 0];
    for (const x of nums1) gains[6 - x]++;
    for (const x of nums2) gains[x - 1]++;
    let ops = 0;
    for (let g = 5; g >= 1; g--) {
        while (gap > 0 && gains[g] > 0) {
            gap -= g;
            gains[g]--;
            ops++;
        }
    }
    return gap > 0 ? -1 : ops;
}
