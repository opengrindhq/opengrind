/**
 * @param {number[]} nums
 * @param {number} m
 * @return {boolean}
 */
function canSplitArray(nums, m) {
    if (nums.length <= 2) {
        return true;
    }
    for (let i = 0; i + 1 < nums.length; i++) {
        if (nums[i] + nums[i + 1] >= m) {
            return true;
        }
    }
    return false;
}
