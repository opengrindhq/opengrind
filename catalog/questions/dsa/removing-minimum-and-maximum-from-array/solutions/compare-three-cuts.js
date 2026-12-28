function minimumDeletions(nums) {
    const n = nums.length;
    // Positions of the smallest and the largest value so far.
    let low = 0;
    let high = 0;
    for (let i = 1; i < n; i++) {
        if (nums[i] < nums[low]) low = i;
        if (nums[i] > nums[high]) high = i;
    }
    const first = Math.min(low, high);
    const second = Math.max(low, high);
    const fromFront = second + 1;
    const fromBack = n - first;
    const oneEachEnd = (first + 1) + (n - second);
    const fewest = Math.min(fromFront, fromBack, oneEachEnd);
    return fewest;
}
