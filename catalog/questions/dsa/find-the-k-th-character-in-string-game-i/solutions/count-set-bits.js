/**
 * @param {number} k
 * @return {string}
 */
function kthCharacter(k) {
    let rest = k - 1;  // the place, counted from 0
    let shifts = 0;
    while (rest > 0) {
        const digit = rest & 1;  // the last binary digit
        shifts += digit;
        rest >>= 1;  // drop that digit
    }
    return String.fromCharCode(97 + (shifts % 26));
}
