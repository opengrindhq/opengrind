function ascendingFlags(nums) {
    // shifted[i] is the element before nums[i]. Its first value is only a filler.
    const shifted = nums.slice();
    for (let i = 1; i < nums.length; i++) shifted[i] = nums[i - 1];
    const flags = new Array(nums.length).fill(0);
    if (nums.length > 0) flags[0] = 1;
    for (let i = 1; i < nums.length; i++) {
        const before = shifted[i];
        const flag = nums[i] > before ? 1 : 0;
        flags[i] = flag;
    }
    return flags;
}
