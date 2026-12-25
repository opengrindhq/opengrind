/**
 * @param {number} n
 * @return {boolean}
 */
function checkPowersOfThree(n) {
    while (n > 0) {
        // Only the power 1 is not a multiple of 3, and it can be used only once.
        const leftover = n % 3;
        if (leftover === 2) return false;
        // Now 3, 9, 27 act as 1, 3, 9, so it is the same question on a smaller number.
        n = Math.floor(n / 3);
    }
    return true;
}
