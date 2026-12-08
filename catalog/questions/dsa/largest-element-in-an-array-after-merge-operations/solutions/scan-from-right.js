/**
 * @param {number[]} nums
 * @return {number}
 */
function maxArrayValue(nums) {
    let best = 0;
    let total = nums[nums.length - 1];
    for (let i = nums.length - 2; i >= 0; i--) {
        if (nums[i] <= total) {
            total += nums[i];
        } else {
            best = Math.max(best, total);
            total = nums[i];
        }
    }
    return Math.max(best, total);
}
