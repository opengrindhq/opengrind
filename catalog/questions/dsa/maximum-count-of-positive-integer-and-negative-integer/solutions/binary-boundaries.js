function maximumCount(nums) {
    // Index of the first value where test is true, in a sorted array (or the length if none).
    const firstIndex = (test) => {
        let lo = 0, hi = nums.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (test(nums[mid])) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    };
    const negatives = firstIndex(v => v >= 0);
    const positives = nums.length - firstIndex(v => v > 0);
    return Math.max(negatives, positives);
}
