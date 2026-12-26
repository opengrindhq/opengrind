/**
 * @param {number[]} nums
 * @return {number}
 */
function maxAscendingSum(nums) {
    let best = nums[0], current = nums[0];
    for (let i = 1; i < nums.length; i++) {
        const before = nums[i - 1];
        const value = nums[i];
        current = value > before ? current + value : value;
        best = Math.max(best, current);
    }
    return best;
}
