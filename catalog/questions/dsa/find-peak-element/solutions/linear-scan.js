/**
 * @param {number[]} nums
 * @return {number}
 */
function findPeakElement(nums) {
    for (let i = 0; i < nums.length - 1; i++) {
        const value = nums[i], after = nums[i + 1];
        if (value > after) return i;  // the walk climbed to here, so the value before is smaller too
    }
    return nums.length - 1;  // never dropped: the last value is the peak
}
