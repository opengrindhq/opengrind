/**
 * @param {number} n
 * @return {number}
 */
function findLoneSetBit(n) {
    if (n > 0 && (n & (n - 1)) === 0) {
        return 32 - Math.clz32(n);
    }
    return -1;
}
