/**
 * @param {number[]} nums
 * @return {number}
 */
function maxAscendingSum(nums) {
    let best = nums[0], current = nums[0];
    for (let i = 1; i < nums.length; i++) {
        current = nums[i] > nums[i - 1] ? current + nums[i] : nums[i];
        best = Math.max(best, current);
    }
    return best;
}
