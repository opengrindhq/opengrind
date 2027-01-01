/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canReverseSort(nums) {
    for (let i = 0; i + 1 < nums.length; i++) {
        const left = nums[i];
        const right = nums[i + 1];
        if (left < right) return false;
    }
    return true;
}
