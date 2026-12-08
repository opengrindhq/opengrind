function longestArithmeticSubarray(nums) {
    let best = 2, run = 2;
    let step = nums[1] - nums[0];
    for (let i = 2; i < nums.length; i++) {
        const newStep = nums[i] - nums[i - 1];
        if (newStep === step) {
            run++;
        } else {
            step = newStep;
            run = 2;
        }
        best = Math.max(best, run);
    }
    return best;
}
