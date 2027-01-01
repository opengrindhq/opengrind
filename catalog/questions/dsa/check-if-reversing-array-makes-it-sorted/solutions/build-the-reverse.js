/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canReverseSort(nums) {
    const backwards = [];
    for (let at = nums.length - 1; at >= 0; at--) {
        backwards.push(nums[at]);
    }

    for (let i = 1; i < backwards.length; i++) {
        const before = backwards[i - 1];
        const after = backwards[i];
        if (after < before) return false;
    }
    return true;
}
