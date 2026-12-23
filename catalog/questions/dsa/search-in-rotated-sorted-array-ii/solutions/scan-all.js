/**
 * @param {number[]} nums
 * @param {number} target
 * @return {boolean}
 */
function search(nums, target) {
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        if (value === target) return true;
    }
    return false;
}
