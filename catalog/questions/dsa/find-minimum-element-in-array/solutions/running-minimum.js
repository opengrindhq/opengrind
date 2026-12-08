function findMinimum(nums) {
    let low = nums[0];
    for (let i = 1; i < nums.length; i++) {
        if (nums[i] < low) {
            low = nums[i];
        }
    }
    return low;
}
