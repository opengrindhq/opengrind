/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumStrongPairXor(nums) {
    let best = 0;
    for (let i = 0; i < nums.length; i++) {
        for (let j = 0; j < nums.length; j++) {
            const x = nums[i], y = nums[j];
            const gap = Math.abs(x - y);
            const smaller = Math.min(x, y);
            const value = x ^ y;
            if (gap <= smaller) {
                best = Math.max(best, value);
            }
        }
    }
    return best;
}
