/**
 * @param {number} n
 * @return {number}
 */
function rightmostSetBit(n) {
    let position = 1;
    while ((n & 1) === 0) {
        n >>= 1;
        position += 1;
    }
    return position;
}
