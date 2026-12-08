function predecessorSum(nums) {
    const target = nums[nums.length - 1];
    let total = 0;
    for (const x of nums) {
        if (x < target) total += x;
    }
    return total;
}
