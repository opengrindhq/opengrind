/**
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function hammingDistance(x, y) {
    // The differing positions are the set bits of x ^ y. Clearing the lowest set bit each time counts them.
    let diff = x ^ y;
    let count = 0;
    while (diff !== 0) {
        diff &= diff - 1;
        count++;
    }
    return count;
}
