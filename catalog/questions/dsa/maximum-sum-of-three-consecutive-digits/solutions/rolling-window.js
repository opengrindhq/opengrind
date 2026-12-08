/**
 * @param {string} digits
 * @return {number}
 */
function maxThreeSum(digits) {
    let window = 0;
    for (let i = 0; i < 3; i++) window += Number(digits[i]);
    let best = window;
    for (let i = 3; i < digits.length; i++) {
        window += Number(digits[i]) - Number(digits[i - 3]);
        best = Math.max(best, window);
    }
    return best;
}
