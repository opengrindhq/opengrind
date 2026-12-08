function minimumDeletions(nums) {
    const n = nums.length;
    let low = 0;
    let high = 0;
    for (let i = 1; i < n; i++) {
        if (nums[i] < nums[low]) low = i;
        if (nums[i] > nums[high]) high = i;
    }
    const first = Math.min(low, high);
    const second = Math.max(low, high);
    const oneEachEnd = (first + 1) + (n - second);
    return Math.min(second + 1, n - first, oneEachEnd);
}
