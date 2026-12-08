function findIndices(nums, indexDifference, valueDifference) {
    // positions of the smallest and largest value among the allowed earlier positions
    let low = -1, high = -1;
    for (let j = indexDifference; j < nums.length; j++) {
        const i = j - indexDifference;
        if (low < 0 || nums[i] < nums[low]) low = i;
        if (high < 0 || nums[i] > nums[high]) high = i;
        if (Math.abs(nums[j] - nums[low]) >= valueDifference) return [low, j];
        if (Math.abs(nums[j] - nums[high]) >= valueDifference) return [high, j];
    }
    return [-1, -1];
}
