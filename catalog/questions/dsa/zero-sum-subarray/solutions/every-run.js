function hasZeroSumSubarray(nums) {
    for (let start = 0; start < nums.length; start++) {
        let total = 0;
        for (let end = start; end < nums.length; end++) {
            total += nums[end];  // the sum of the block from start to end
            if (total === 0) return true;
        }
    }
    return false;
}
