function upperBound(nums, x) {
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        if (value > x) return i;
    }
    return nums.length;
}
