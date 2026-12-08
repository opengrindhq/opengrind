function ascendingFlags(nums) {
    const flags = new Array(nums.length).fill(0);
    if (nums.length > 0) flags[0] = 1;
    for (let i = 1; i < nums.length; i++) {
        flags[i] = nums[i] > nums[i - 1] ? 1 : 0;
    }
    return flags;
}
