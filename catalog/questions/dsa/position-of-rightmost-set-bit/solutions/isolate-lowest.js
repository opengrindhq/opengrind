/**
 * @param {number} n
 * @return {number}
 */
function rightmostSetBit(n) {
    const rightmost = n & -n;
    return 32 - Math.clz32(rightmost);
}
