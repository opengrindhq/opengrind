/**
 * @param {number} n
 * @return {boolean}
 */
function isPowerOfThree(n) {
    // 1162261467 is three to the power 19, the largest power of three that fits in 32 bits.
    return n > 0 && 1162261467 % n === 0;
}
