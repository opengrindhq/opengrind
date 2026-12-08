/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSubArray(nums) {
    let best = nums[0];
    let current = nums[0];
    for (let i = 1; i < nums.length; i++) {
        // A run that ends here either extends the best run before it or starts fresh at this number.
        current = Math.max(nums[i], current + nums[i]);
        best = Math.max(best, current);
    }
    return best;
}
