/**
 * @param {number} n
 * @return {boolean}
 */
function isBinaryPalindrome(n) {
    let rest = n, backwards = 0;
    while (rest > 0) {
        const bit = rest % 2;
        backwards = backwards * 2 + bit;
        rest = Math.floor(rest / 2);
    }
    return backwards === n;
}
