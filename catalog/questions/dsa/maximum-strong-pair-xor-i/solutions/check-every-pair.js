/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumStrongPairXor(nums) {
    let best = 0;
    for (const x of nums) {
        for (const y of nums) {
            if (Math.abs(x - y) <= Math.min(x, y)) {
                best = Math.max(best, x ^ y);
            }
        }
    }
    return best;
}
