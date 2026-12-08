/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canReverseSort(nums) {
    for (let i = 0; i + 1 < nums.length; i++) {
        if (nums[i] < nums[i + 1]) return false;
    }
    return true;
}
