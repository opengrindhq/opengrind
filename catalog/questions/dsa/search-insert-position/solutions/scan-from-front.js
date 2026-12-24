/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function searchInsert(nums, target) {
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        if (value >= target) {
            return i;
        }
    }
    return nums.length;
}
