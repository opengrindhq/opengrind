/**
 * @param {string} digits
 * @return {number}
 */
function firstRepeatedDigit(digits) {
    for (let i = 0; i < digits.length; i++) {
        for (let j = 0; j < i; j++) {
            if (digits[j] === digits[i]) return Number(digits[i]);
        }
    }
    return -1;
}
