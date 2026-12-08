/**
 * @param {number} n
 * @return {boolean}
 */
function checkPowersOfThree(n) {
    // Each power may be used once, so every digit of n in base three must be 0 or 1.
    while (n > 0) {
        if (n % 3 === 2) return false;
        n = Math.floor(n / 3);
    }
    return true;
}
