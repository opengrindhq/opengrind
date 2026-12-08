/**
 * @param {number} n
 * @return {number}
 */
function rightmostSetBit(n) {
    const lowest = n & -n;
    return 32 - Math.clz32(lowest);
}
