function smallestRangeI(nums, k) {
    const lo = nums.reduce((a, b) => Math.min(a, b), Infinity);
    const hi = nums.reduce((a, b) => Math.max(a, b), -Infinity);
    // Each end moves inward by k. The spread can't go below zero.
    return Math.max(0, hi - lo - 2 * k);
}
