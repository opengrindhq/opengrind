/**
 * @param {number} x
 * @param {number} y
 * @return {number[]}
 */
function swapTwoNumbers(x, y) {
    // Now x marks the binary columns where the two old values differ.
    x ^= y;
    // Flipping the old y in those columns gives the old x.
    y ^= x;
    // Flipping the old x, now in y, in those columns gives the old y.
    x ^= y;
    return [x, y];
}
