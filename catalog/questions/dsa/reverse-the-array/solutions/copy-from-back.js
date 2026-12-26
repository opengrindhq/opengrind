/**
 * @param {number[]} nums
 * @return {number[]}
 */
function reverseArray(nums) {
    const result = [];
    for (let i = nums.length - 1; i >= 0; i--) {
        result.push(nums[i]);
    }
    return result;
}
