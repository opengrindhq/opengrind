/**
 * @param {number[]} nums
 * @return {number}
 */
function bestEndsMinusMiddle(nums) {
    let best = nums[0];
    for (const x of nums) best = Math.max(best, x); // one element alone
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        let middle = 0;
        for (let j = i + 1; j < n; j++) {
            const value = nums[i] + nums[j] - middle;
            best = Math.max(best, value);
            middle += nums[j]; // only after scoring: nums[j] is in the middle for the next end
        }
    }
    return best;
}
