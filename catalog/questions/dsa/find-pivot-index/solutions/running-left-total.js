function pivotIndex(nums) {
    const total = nums.reduce((sum, x) => sum + x, 0);
    let left = 0;
    for (let i = 0; i < nums.length; i++) {
        // The right side is the whole total without the left side and this number.
        const right = total - left - nums[i];
        if (left === right) {
            return i;
        }
        left += nums[i];
    }
    return -1;
}
