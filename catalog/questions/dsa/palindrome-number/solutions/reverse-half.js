/**
 * @param {number} x
 * @return {boolean}
 */
function isPalindrome(x) {
    if (x < 0 || (x % 10 === 0 && x !== 0)) {
        return false;
    }
    let half = 0;
    while (x > half) {
        const digit = x % 10;
        half = half * 10 + digit;
        x = Math.floor(x / 10);
    }
    const trimmed = Math.floor(half / 10);
    return x === half || x === trimmed;
}
