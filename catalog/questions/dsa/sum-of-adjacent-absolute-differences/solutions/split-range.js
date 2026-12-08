/**
 * @param {number[]} nums
 * @param {number} lo
 * @param {number} hi
 * @return {number}
 */
function sumAdjacentAbsDiffs(nums, lo, hi) {
    if (lo >= hi) return 0;
    const mid = Math.floor((lo + hi) / 2);
    return sumAdjacentAbsDiffs(nums, lo, mid) + sumAdjacentAbsDiffs(nums, mid + 1, hi) + Math.abs(nums[mid + 1] - nums[mid]);
}
