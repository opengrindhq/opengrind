function maximumDifference(nums) {
    let minVal = nums[0];
    let best = -1;
    for (let j = 1; j < nums.length; j++) {
        if (nums[j] > minVal) {
            const difference = nums[j] - minVal;  // the best pair that ends at j
            best = Math.max(best, difference);
        } else {
            minVal = nums[j];
        }
    }
    return best;
}
