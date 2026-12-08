function maximumDifference(nums) {
    let minVal = nums[0];
    let best = -1;
    for (let i = 1; i < nums.length; i++) {
        if (nums[i] > minVal) {
            best = Math.max(best, nums[i] - minVal);
        } else {
            minVal = nums[i];
        }
    }
    return best;
}
