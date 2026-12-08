/**
 * @param {string} number
 * @return {number}
 */
function remainderByEleven(number) {
    let remainder = 0;
    for (const digit of number) {
        remainder = (remainder * 10 + (digit.charCodeAt(0) - 48)) % 11;
    }
    return remainder;
}
