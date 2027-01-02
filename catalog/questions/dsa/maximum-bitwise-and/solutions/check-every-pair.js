/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumBitwiseAnd(nums) {
    let best = 0;
    for (let i = 0; i < nums.length - 1; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const value = nums[i] & nums[j];
            best = Math.max(best, value);
        }
    }
    return best;
}
