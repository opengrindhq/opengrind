/**
 * @param {number[]} nums
 * @return {number}
 */
function longestMonotonicSubarray(nums) {
    let best = 1, climb = 1, drop = 1;
    for (let i = 1; i < nums.length; i++) {
        const before = nums[i - 1], now = nums[i];
        if (now > before) {
            climb++;
            drop = 1;
        } else if (now < before) {
            drop++;
            climb = 1;
        } else {
            climb = 1;
            drop = 1;
        }
        best = Math.max(best, climb, drop);
    }
    return best;
}
