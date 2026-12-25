/**
 * @param {number[]} nums
 * @return {number}
 */
function maxAbsoluteSum(nums) {
    let best = 0;
    const n = nums.length;
    for (let left = 0; left < n; left++) {
        let total = 0;
        for (let right = left; right < n; right++) {
            total += nums[right];
            best = Math.max(best, Math.abs(total));
        }
    }
    return best;
}
