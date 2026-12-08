function findMaximumScore(nums) {
    let total = 0, best = 0;
    for (let k = 0; k + 1 < nums.length; k++) {
        best = Math.max(best, nums[k]);
        total += best;
    }
    return total;
}
