/**
 * @param {number[]} nums
 * @param {number} lo
 * @param {number} hi
 * @return {number}
 */
function sumAdjacentAbsDiffs(nums, lo, hi) {
    if (lo >= hi) return 0;
    const mid = Math.floor((lo + hi) / 2);
    // The crossing pair has one value in each half, so neither half can count it.
    const crossing = Math.abs(nums[mid + 1] - nums[mid]);
    const left = sumAdjacentAbsDiffs(nums, lo, mid);
    const right = sumAdjacentAbsDiffs(nums, mid + 1, hi);
    const total = left + right + crossing;
    return total;
}
