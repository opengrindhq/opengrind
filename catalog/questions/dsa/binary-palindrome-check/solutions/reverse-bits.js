/**
 * @param {number} n
 * @return {boolean}
 */
function isBinaryPalindrome(n) {
    let rest = n, reversed = 0;
    while (rest > 0) {
        reversed = reversed * 2 + rest % 2;
        rest = Math.floor(rest / 2);
    }
    return reversed === n;
}
