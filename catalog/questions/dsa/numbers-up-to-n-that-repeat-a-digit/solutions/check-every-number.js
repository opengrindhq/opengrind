/**
 * @param {number} n
 * @return {number}
 */
function numDupDigitsAtMostN(n) {
    let repeats = 0;
    for (let number = 1; number <= n; number++) {
        const digits = String(number);
        if (new Set(digits).size < digits.length) {
            repeats++;
            const repeat = number;  // a digit is there twice: this number counts
        }
    }
    return repeats;
}
