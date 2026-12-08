/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxTotalValue(nums, k) {
    let hi = nums[0], lo = nums[0];
    for (const x of nums) {
        if (x > hi) hi = x;
        if (x < lo) lo = x;
    }
    return k * (hi - lo);
}
