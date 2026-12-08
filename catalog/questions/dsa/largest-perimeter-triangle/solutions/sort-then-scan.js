function largestPerimeter(nums) {
    nums.sort((a, b) => a - b);
    // Test each group from the largest side down; the first group that passes has the largest sum.
    for (let i = nums.length - 1; i >= 2; i--) {
        if (nums[i - 2] + nums[i - 1] > nums[i]) return nums[i - 2] + nums[i - 1] + nums[i];
    }
    return 0;
}
