function ascendingFlags(nums) {
    const flags = new Array(nums.length).fill(0);
    if (nums.length > 0) flags[0] = 1;
    for (let i = 1; i < nums.length; i++) {
        const before = nums[i - 1];
        const flag = nums[i] > before ? 1 : 0;
        flags[i] = flag;
    }
    return flags;
}
