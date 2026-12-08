/**
 * @param {number} num
 * @return {number}
 */
function splitNum(num) {
    const digits = String(num).split('').sort();
    let first = '', second = '';
    // Deal the sorted digits out in turn.
    digits.forEach((digit, i) => {
        if (i % 2 === 0) {
            first += digit;
        } else {
            second += digit;
        }
    });
    return Number(first) + Number(second);
}
