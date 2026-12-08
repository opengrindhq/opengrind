function maxSmallestPairSum(nums) {
    let best = 0;
    for (let i = 0; i + 1 < nums.length; i++) {
        best = Math.max(best, nums[i] + nums[i + 1]);
    }
    return best;
}
