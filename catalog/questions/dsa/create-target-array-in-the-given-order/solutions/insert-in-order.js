function createTargetArray(nums, index) {
    const target = [];
    for (let i = 0; i < nums.length; i++) {
        // Insert at the position; later values shift right.
        target.splice(index[i], 0, nums[i]);
    }
    return target;
}
