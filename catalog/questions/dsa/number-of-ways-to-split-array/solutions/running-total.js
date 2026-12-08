function waysToSplitArray(nums) {
    let total = 0;
    for (const x of nums) total += x;
    let prefix = 0;
    let count = 0;
    for (let i = 0; i < nums.length - 1; i++) {
        prefix += nums[i];
        if (2 * prefix >= total) count++;
    }
    return count;
}
