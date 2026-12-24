/**
 * @param {number} x
 * @return {number}
 */
function reverse(x) {
    let rest = Math.abs(x);
    let flipped = 0;
    while (rest > 0) {
        const digit = rest % 10;
        flipped = flipped * 10 + digit;
        rest = Math.floor(rest / 10);
    }
    const result = x < 0 ? -flipped : flipped;
    if (result < -(2 ** 31) || result > 2 ** 31 - 1) {
        return 0;
    }
    return result;
}
