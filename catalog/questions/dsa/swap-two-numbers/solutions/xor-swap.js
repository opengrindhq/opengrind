/**
 * @param {number} x
 * @param {number} y
 * @return {number[]}
 */
function swapTwoNumbers(x, y) {
    x ^= y;
    y ^= x;
    x ^= y;
    return [x, y];
}
