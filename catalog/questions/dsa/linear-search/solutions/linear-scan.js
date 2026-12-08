/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function linearSearch(nums, target) {
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] === target) {
            return i;
        }
    }
    return -1;
}
